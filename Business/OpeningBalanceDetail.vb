Imports Entities
Public Class OpeningBalanceDetail
    Inherits BaseBusinessComponent
    Implements IOpeningBalanceDetail

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IOpeningBalanceDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalanceDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.OpeningBalanceDetail) As DBError Implements IOpeningBalanceDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Particulars", SqlDbType.NVarChar, ent.Particulars, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@NTType", SqlDbType.TinyInt, ent.NTType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalanceDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecords(ByVal intOpeningBalanceCode As Integer) As System.Data.DataTable Implements IOpeningBalanceDetail.SelectAllRecords
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@OpeningBalanceCode", SqlDbType.Int, intOpeningBalanceCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranOpeningBalanceDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
