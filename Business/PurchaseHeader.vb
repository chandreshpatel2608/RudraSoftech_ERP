Imports Entities

Public Class PurchaseHeader
    Inherits BaseBusinessComponent
    Implements IPurchaseHeader



    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IPurchaseHeader.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("TRANPURCHASEHEADER_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.PurchaseHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal CashLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal ExciseLedgerAccount As Integer, _
                          ByVal CessLedgerAccount As Integer, _
                          ByVal HigherCessLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError Implements IPurchaseHeader.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)

            objSQLDal.AddParameter("@PurchaseLedgerAccount", SqlDbType.Int, PurchaseLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashLedgerAccount", SqlDbType.Int, CashLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATLedgerAccount", SqlDbType.Int, VATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATLedgerAccount", SqlDbType.Int, AddVATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountLedgerAccount", SqlDbType.Int, DiscountLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTLedgerAccount", SqlDbType.Int, CSTLedgerAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ExciseLedgerAccount", SqlDbType.Int, ExciseLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessLedgerAccount", SqlDbType.Int, CessLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherLedgerAccount", SqlDbType.Int, HigherCessLedgerAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@PurchaseType", SqlDbType.TinyInt, ent.PurchaseType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, ent.SupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, ent.BillNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@ChallanNo", SqlDbType.NVarChar, ent.ChallanNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVATAmount", SqlDbType.Float, ent.AdditionalVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Discount", SqlDbType.Float, ent.Discount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOff", SqlDbType.Float, ent.RoundOff, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.Int, ent.TransportCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ExciseAmount", SqlDbType.Float, ent.ExciseAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EducationCessAmount", SqlDbType.Float, ent.EducationCessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherEducationCessAmount", SqlDbType.Float, ent.HigherEducationCessAmount, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("TRANSPURCHASEHEADER_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IPurchaseHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("tranPurchaseHeader_All", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PurchaseHeader Implements IPurchaseHeader.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.PurchaseHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("TRANPURCHASEHEADER_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .PurchaseType = CByte(dtb.Rows(0).Item("PurchaseType"))
                    .AdditionalCharges = CDbl(dtb.Rows(0).Item("AdditionalCharges"))
                    .AdditionalVATAmount = CDbl(dtb.Rows(0).Item("AdditionalVATAmount"))
                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    .DueDate = CDate(dtb.Rows(0).Item("DueDate"))
                    .ChallanNo = CStr(dtb.Rows(0).Item("ChallanNo"))
                    .BillNo = CStr(dtb.Rows(0).Item("BillNo"))
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DiscountPercentage = CInt(dtb.Rows(0).Item("DiscountPercentage"))
                    .Discount = CDbl(dtb.Rows(0).Item("Discount"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))

                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))

                    .RoundOff = CDbl(dtb.Rows(0).Item("RoundOff"))
                    .SupplierCode = CInt(dtb.Rows(0).Item("SupplierCode"))
                    .TransportCode = CInt(dtb.Rows(0).Item("TransportCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VATAmount = CDbl(dtb.Rows(0).Item("VATAmount"))
                    If IsDBNull(dtb.Rows(0).Item("InvoiceType")) Then
                        .InvoiceType = 0
                    Else
                        .InvoiceType = CByte(dtb.Rows(0).Item("InvoiceType"))
                    End If

                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .VATPercentage = CDbl(dtb.Rows(0).Item("VATPercentage"))
                    .AddVATPercentage = CDbl(dtb.Rows(0).Item("AddVATPercentage"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .CSTAmount = CDbl(dtb.Rows(0).Item("CSTAmount"))

                    .ExciseAmount = CDbl(dtb.Rows(0).Item("ExciseAmount"))
                    .EducationCessAmount = CDbl(dtb.Rows(0).Item("EducationCessAmount"))
                    .HigherEducationCessAmount = CDbl(dtb.Rows(0).Item("HigherEducationCessAmount"))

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

    Public Function UpdateRecord(ByVal ent As Entities.PurchaseHeader, _
                                ByVal PurchaseLedgerAccount As Integer, _
                                ByVal CashLedgerAccount As Integer, _
                                ByVal VATLedgerAccount As Integer, _
                                ByVal AddVATLedgerAccount As Integer, _
                                ByVal DiscountLedgerAccount As Integer, _
                                ByVal CSTLedgerAccount As Integer, _
                                ByVal ExciseLedgerAccount As Integer, _
                                ByVal CessLedgerAccount As Integer, _
                                ByVal HigherCessLedgerAccount As Integer, _
                                ByVal EntryType As Byte) As DBError Implements IPurchaseHeader.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseLedgerAccount", SqlDbType.Int, PurchaseLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashLedgerAccount", SqlDbType.Int, CashLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATLedgerAccount", SqlDbType.Int, VATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATLedgerAccount", SqlDbType.Int, AddVATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountLedgerAccount", SqlDbType.Int, DiscountLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTLedgerAccount", SqlDbType.Int, CSTLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ExciseLedgerAccount", SqlDbType.Int, ExciseLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessLedgerAccount", SqlDbType.Int, CessLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherLedgerAccount", SqlDbType.Int, HigherCessLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseType", SqlDbType.TinyInt, ent.PurchaseType, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, ent.SupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, ent.BillNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@ChallanNo", SqlDbType.NVarChar, ent.ChallanNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVATAmount", SqlDbType.Float, ent.AdditionalVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Discount", SqlDbType.Float, ent.Discount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOff", SqlDbType.Float, ent.RoundOff, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.Int, ent.TransportCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ExciseAmount", SqlDbType.Float, ent.ExciseAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EducationCessAmount", SqlDbType.Float, ent.EducationCessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherEducationCessAmount", SqlDbType.Float, ent.HigherEducationCessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("TRANSPURCHASEHEADER_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements IPurchaseHeader.SelectMaxBillNo

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseHeader_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
    Public Function SelectCompanyYearWiseRecord(ByVal intYearCode As Integer, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IPurchaseHeader.SelectCompanyYearWiseRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranPurchaseHeader_CompanyWiseYearWiseAll", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
     

    Public Function GetCompanyWiseSupplierWisePurchaseBill(ByVal intCompanyCode As Integer, ByVal intSupplierCode As Integer, ByVal btyEntryType As Byte) As System.Data.DataTable Implements IPurchaseHeader.GetCompanyWiseSupplierWisePurchaseBill
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, intSupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@bytEntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_CompanyWiseSupplierWisePurchaseHelp", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCompanyYearWiseIllegalRecord(ByVal intYearCode As Integer, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IPurchaseHeader.SelectCompanyYearWiseIllegalRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranPurchaseHeader_CompanyWiseYearWiseIllegalAll", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateBillImage(ByVal ent As Entities.PurchaseHeader) As DBError Implements IPurchaseHeader.UpdateBillImage
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@BillImage", SqlDbType.Image, ent.BillImage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseHeader_UpdateBillImage", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function ConvertPurchaseBill(ByVal EntryType As Byte, ByVal Code As Integer, ByVal strDocumentNoPrefix As String, ByVal strDocumentNo As String, ByVal strDocumentNoSufix As String) As DBError Implements IPurchaseHeader.ConvertPurchaseBill
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, strDocumentNoPrefix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, strDocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, strDocumentNoSufix, ParameterDirection.Input, 15)

            objDBError = objSQLDal.ExecuteNonQuery("PROC_ConvertPurchaseBill", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function PrintBill(ByVal Code As Integer, ByVal WithAll As Byte) As System.Data.DataTable Implements IPurchaseHeader.PrintBill

        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_PurchaseBill_Print", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function CheckSupplierBillNoExist(ByVal intSupplierCode As Integer, ByVal strBillNo As String, ByVal intYearCode As Integer, ByVal intCode As Integer) As DBError Implements IPurchaseHeader.CheckSupplierBillNoExist
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, intSupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, strBillNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("PurchaseHeader_CheckBillNoExist", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function 
End Class
