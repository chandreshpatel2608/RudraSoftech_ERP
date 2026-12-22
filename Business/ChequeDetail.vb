Imports Entities
Public Class ChequeDetail
    Inherits BaseBusinessComponent
    Implements IChequeDetail

    Public Function InsertRecord(ByVal ent As Entities.ChequeDetail) As DBError Implements IChequeDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankCode", SqlDbType.Int, ent.BankCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeNo", SqlDbType.Int, ent.ChequeNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@ChequeStatus", SqlDbType.TinyInt, ent.ChequeStatus, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstChequeDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
