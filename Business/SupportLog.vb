Imports Entities
Public Class SupportLog
    Inherits BaseBusinessComponent
    Implements ISupportLog

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ISupportLog.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstSupportLog_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.SupportLog) As DBError Implements ISupportLog.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.Int, ent.DocumentNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@ErrorDescription", SqlDbType.NVarChar, ent.ErrorDescription, ParameterDirection.Input, 1000)
            objSQLDal.AddParameter("@ErrorStatus", SqlDbType.TinyInt, ent.ErrorStatus, ParameterDirection.Input)
            objSQLDal.AddParameter("@ErrorType", SqlDbType.NVarChar, ent.ErrorType, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstSupportLog_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements ISupportLog.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstSupportLog_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxDocumentNo() As Integer Implements ISupportLog.SelectMaxDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objDBError = objSQLDal.ExecuteNonQuery("mstSupportLog_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectStatusWiseRecords(ByVal btyStatus As Byte) As System.Data.DataTable Implements ISupportLog.SelectStatusWiseRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@Status", SqlDbType.Int, btyStatus, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstSupportLog_StatusWiseRecords", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.SupportLog) As DBError Implements ISupportLog.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@ErrorStatus", SqlDbType.TinyInt, ent.ErrorStatus, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstSupportLog_Update", CommandType.StoredProcedure, False)

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class