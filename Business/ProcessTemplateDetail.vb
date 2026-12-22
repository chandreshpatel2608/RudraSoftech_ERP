Imports Entities
Public Class ProcessTemplateDetail
    Inherits BaseBusinessComponent
    Implements IProcessTemplateDetail

    Public Function DeleteAllRecord(ByVal PassCode As Integer) As DBError Implements IProcessTemplateDetail.DeleteAllRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstProcessTemplateDetail_Delete_All", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IProcessTemplateDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstProcessTemplateDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.ProcessTemplateDetail) As DBError Implements IProcessTemplateDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProcessCode", SqlDbType.Int, ent.ProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SequenceNo", SqlDbType.TinyInt, ent.SequenceNo, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstProcessTemplateDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecords(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements IProcessTemplateDetail.SelectAllRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstProcessTemplateDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
