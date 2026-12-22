Imports Entities
Public Class CashPayment
    Inherits BaseBusinessComponent
    Implements ICashPayment

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError Implements ICashPayment.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("CashPayment_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal btyEntryType As Byte, ByVal intKasarAccount As Integer, ByVal ent As Entities.CashPayment) As DBError Implements ICashPayment.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)

            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashCode", SqlDbType.Int, ent.CashCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashCollectedUserCode", SqlDbType.Int, ent.CashCollectedUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 8)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@ReceiptCode", SqlDbType.Int, ent.ReceiptCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAccount", SqlDbType.Int, intKasarAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAmount", SqlDbType.Float, ent.KasarAmount, ParameterDirection.Input)


            objSQLDal.AddParameter("@AgainstBillCode", SqlDbType.Int, ent.AgainstBillCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("CashPayment_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ICashPayment.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@btyEntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("CashPayment_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements ICashPayment.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranCashEntry_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CashPayment Implements ICashPayment.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.CashPayment
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("CashPayment_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .AccountCode = CInt(dtb.Rows(0).Item("AccountCode"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
                    .CashCode = CInt(dtb.Rows(0).Item("CashCode"))
                    .CashCollectedUserCode = CInt(dtb.Rows(0).Item("CashCollectedUserCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .ReceiptCode = CInt(dtb.Rows(0).Item("ReceiptCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .KasarAmount = CDbl(dtb.Rows(0).Item("KasarAmount"))
                End With
                Return ent
            End If

            Return Nothing

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal btyEntryType As Byte, ByVal intKasarAccount As Integer, ByVal ent As Entities.CashPayment) As DBError Implements ICashPayment.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashCode", SqlDbType.Int, ent.CashCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashCollectedUserCode", SqlDbType.Int, ent.CashCollectedUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ReceiptCode", SqlDbType.Int, ent.ReceiptCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAccount", SqlDbType.Int, intKasarAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@KasarAmount", SqlDbType.Float, ent.KasarAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("CashPayment_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError Implements ICashPayment.UpdateDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, strDocumentNo, ParameterDirection.Input, 25)
            objDBError = objSQLDal.ExecuteNonQuery("CashPayment_UpdateDocumentNo", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
