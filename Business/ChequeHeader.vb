Imports Entities
Public Class ChequeHeader
    Inherits BaseBusinessComponent
    Implements IChequeHeader


    Public Function InsertRecord(ByVal ent As Entities.ChequeHeader) As DBError Implements IChequeHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@BankCode", SqlDbType.Int, ent.BankCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedDate", SqlDbType.DateTime, ent.ReceivedDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromChequeNo", SqlDbType.Int, ent.FromChequeNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToChequeNo", SqlDbType.Int, ent.ToChequeNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@NoOfCheques", SqlDbType.Int, ent.NoOfCheques, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstChequeHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intBankCode As Integer) As System.Data.DataTable Implements IChequeHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@BankCode", SqlDbType.Int, intBankCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstChequeHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllPendingCheque(ByVal intBankCode As Integer) As System.Data.DataTable Implements IChequeHeader.SelectAllPendingCheque
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@BankCode", SqlDbType.Int, intBankCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstChequeDetail_All_PendingCheques", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
