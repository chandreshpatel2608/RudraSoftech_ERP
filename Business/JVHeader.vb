Imports Entities
Public Class JVHeader

    Inherits BaseBusinessComponent
    Implements IJVHeader

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError Implements IJVHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranJVHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JVHeader) As DBError Implements IJVHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objDBError = objSQLDal.ExecuteNonQuery("tranJVHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IJVHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@btyEntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranJVHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements IJVHeader.SelectMaxDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJVHeader_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As DataTable Implements IJVHeader.SelectSingleRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.NVarChar, PassCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJVHeader_Single", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal ent As Entities.JVHeader) As DBError Implements IJVHeader.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJVHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError Implements IJVHeader.UpdateDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, strDocumentNo, ParameterDirection.Input, 25)
            objDBError = objSQLDal.ExecuteNonQuery("JournalVoucher_UpdateDocumentNo", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
