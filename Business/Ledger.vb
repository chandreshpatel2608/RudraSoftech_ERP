Imports Entities
Public Class Ledger
    Inherits BaseBusinessComponent
    Implements ILedger

    Public Function GetVoucherTypeWiseTransactionCode(ByVal intVoucherTypeCode As Integer, ByVal intCompanyCode As Integer, ByVal datFromDate As Date, ByVal datToDate As Date) As System.Data.DataTable Implements ILedger.GetVoucherTypeWiseTransactionCode
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("stmLedger_GetVoucherTypeWiseTransactionCode", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildRetailSalesLedger(ByVal intHeaderCode As Integer, ByVal intSalesAccountCode As Integer, ByVal intCashAccountCode As Integer, ByVal intCardAccountCode As Integer, ByVal intVATAccountCode As Integer, ByVal intAddVATAccountCode As Integer, ByVal intDiscountAccountCode As Integer, ByVal intBadDebtsAccountCode As Integer, ByVal intCardChargesAccountCode As Integer) As DBError Implements ILedger.RebuildRetailSalesLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesAccountCode", SqlDbType.Int, intSalesAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountCode", SqlDbType.Int, intCashAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccountCode", SqlDbType.Int, intCardAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccountCode", SqlDbType.Int, intVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccountCode", SqlDbType.Int, intAddVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccountCode", SqlDbType.Int, intDiscountAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccountCode", SqlDbType.Int, intBadDebtsAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardChargesAccountCode", SqlDbType.Int, intCardChargesAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@VatAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildRetailSalesLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildPurchaseLedger(ByVal intHeaderCode As Integer, ByVal intPurchaseAccountCode As Integer, ByVal intCashAccountCode As Integer, ByVal intVATAccountCode As Integer, ByVal intAddVATAccountCode As Integer, ByVal intCSTAccountCode As Integer, ByVal intDiscountAccountCode As Integer) As DBError Implements ILedger.RebuildPurchaseLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseAccountCode", SqlDbType.Int, intPurchaseAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountCode", SqlDbType.Int, intCashAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAccountCode", SqlDbType.Int, intCSTAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccountCode", SqlDbType.Int, intVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccountCode", SqlDbType.Int, intAddVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccountCode", SqlDbType.Int, intDiscountAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@PurchaseType", SqlDbType.TinyInt, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@SupplierAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@VatAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@AdditionalAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildPurchaseLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildBankPaymentLedger(ByVal intHeaderCode As Integer, ByVal intBankChargesAccount As Integer, ByVal intBadDebtsAccountCode As Integer) As DBError Implements ILedger.RebuildBankPaymentLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankChargesAccount", SqlDbType.Int, intBankChargesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccountCode", SqlDbType.Int, intBadDebtsAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@BankAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@LedgerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@BankChargesAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildBankPaymentLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildBankReceiptLedger(ByVal intHeaderCode As Integer, ByVal intBankChargesAccount As Integer, ByVal intBadDebtsAccountCode As Integer) As DBError Implements ILedger.RebuildBankReceiptLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BankChargesAccount", SqlDbType.Int, intBankChargesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccountCode", SqlDbType.Int, intBadDebtsAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@BankAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@LedgerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@BankChargesAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildBankReceiptLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildCashPaymentLedger(ByVal intHeaderCode As Integer, ByVal intBadDebtsAccountCode As Integer) As DBError Implements ILedger.RebuildCashPaymentLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccountCode", SqlDbType.Int, intBadDebtsAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@CashAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@LedgerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildCashPaymentLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildCashReceiptLedger(ByVal intHeaderCode As Integer, ByVal intBadDebtsAccountCode As Integer) As DBError Implements ILedger.RebuildCashReceiptLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccountCode", SqlDbType.Int, intBadDebtsAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@CashAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@LedgerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildCashReceiptLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildWholeSalesLedger(ByVal intHeaderCode As Integer, ByVal intSalesAccountCode As Integer, ByVal intCashAccountCode As Integer, ByVal intCardAccountCode As Integer, ByVal intVATAccountCode As Integer, ByVal intAddVATAccountCode As Integer, ByVal intCSTAccountCode As Integer, ByVal intBadDebtsAccountCode As Integer, ByVal intFreightAccountCode As Integer, ByVal intCardChargesAccountCode As Integer) As DBError Implements ILedger.RebuildWholeSalesLedger

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesAccountCode", SqlDbType.Int, intSalesAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountCode", SqlDbType.Int, intCashAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccountCode", SqlDbType.Int, intCardAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccountCode", SqlDbType.Int, intVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccountCode", SqlDbType.Int, intAddVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAccountCode", SqlDbType.Int, intCSTAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@BadDebtsAccountCode", SqlDbType.Int, intBadDebtsAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAccountCode", SqlDbType.Int, intFreightAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardChargesAccountCode", SqlDbType.Int, intCardChargesAccountCode, ParameterDirection.Input)


            objSQLDal.AddParameter("@CustomerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@VatAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)
            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, 0, ParameterDirection.Output)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildWholeSalesLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function RebuildPurchaseReturnLedger(ByVal intHeaderCode As Integer, ByVal intPurchaseAccountCode As Integer, ByVal intCashAccountCode As Integer, ByVal intVATAccountCode As Integer, ByVal intAddVATAccountCode As Integer, ByVal intCSTAccountCode As Integer, ByVal intDiscountAccountCode As Integer) As DBError Implements ILedger.RebuildPurchaseReturnLedger
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseAccountCode", SqlDbType.Int, intPurchaseAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountCode", SqlDbType.Int, intCashAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAccountCode", SqlDbType.Int, intCSTAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccountCode", SqlDbType.Int, intVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccountCode", SqlDbType.Int, intAddVATAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccountCode", SqlDbType.Int, intDiscountAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@PurchaseType", SqlDbType.TinyInt, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@SupplierAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@VatAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, 0, ParameterDirection.Output)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildPurchaseReturnLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function RebuildJobWorkReceivedLedger(ByVal intHeaderCode As Integer, ByVal intCashLedgerAccountCode As Integer, ByVal intProductionAccountCode As Integer) As DBError Implements ILedger.RebuildJobWorkReceivedLedger

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionAccountCode", SqlDbType.Int, intProductionAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashLedgerAccountCode", SqlDbType.Int, intCashLedgerAccountCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@LedgerAccountCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@BillType", SqlDbType.TinyInt, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, 0, ParameterDirection.Output, 25)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, "", ParameterDirection.Output, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, Date.Today, ParameterDirection.Output)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, 0, ParameterDirection.Output)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, "", ParameterDirection.Output, 255)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_RebuildJobWorkReceivedLedger", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function GetOpeningBalanceDifference(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As DataTable Implements ILedger.GetOpeningBalanceDifference
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_GetOpeningBalanceDifference", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
