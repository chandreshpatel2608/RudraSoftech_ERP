Imports Entities

Public Class PurchaseReturnHeader

    Inherits BaseBusinessComponent
    Implements IPurchaseReturnHeader

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError Implements IPurchaseReturnHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.PurchaseReturnHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError Implements IPurchaseReturnHeader.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 35)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseHeaderCode", SqlDbType.Int, ent.PurchaseHeaderCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, ent.SupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@VatPercentage", SqlDbType.Float, ent.VatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVatPercentage", SqlDbType.Float, ent.AddVatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@TotalCSTAmount", SqlDbType.Float, ent.TotalCSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalVatAmount", SqlDbType.Float, ent.TotalVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAddVatAmount", SqlDbType.Float, ent.TotalAddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CalculatedBy", SqlDbType.Int, ent.CalculatedBy, ParameterDirection.Input)
            objSQLDal.AddParameter("@AuthorizedBy", SqlDbType.Int, ent.AuthorizedBy, ParameterDirection.Input)

            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@PurchaseAccount", SqlDbType.Int, PurchaseLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATLedgerAccount", SqlDbType.Int, VATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATLedgerAccount", SqlDbType.Int, AddVATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTLedgerAccount", SqlDbType.Int, CSTLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountLedgerAccount", SqlDbType.Int, DiscountLedgerAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 50)

            '

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal blnShowCompanyWiseRecords As Byte) As System.Data.DataTable Implements IPurchaseReturnHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Float, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.NVarChar, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.NVarChar, blnShowCompanyWiseRecords, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranPurchaseReturnHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements IPurchaseReturnHeader.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnHeader_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PurchaseReturnHeader Implements IPurchaseReturnHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.PurchaseReturnHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranPurchaseReturnHeader_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .SupplierCode = CInt(dtb.Rows(0).Item("SupplierCode"))
                    .AuthorizedBy = CInt(dtb.Rows(0).Item("AuthorizedBy"))
                    .CalculatedBy = CInt(dtb.Rows(0).Item("CalculatedBy"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .TotalAddVatAmount = CDbl(dtb.Rows(0).Item("TotalAddVatAmount"))
                    .TotalVatAmount = CDbl(dtb.Rows(0).Item("TotalVatAmount"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))

                    .PurchaseHeaderCode = CInt(dtb.Rows(0).Item("PurchaseHeaderCode"))
                    .VatPercentage = CDbl(dtb.Rows(0).Item("VatPercentage"))
                    .AddVatPercentage = CDbl(dtb.Rows(0).Item("AddVatPercentage"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .TotalCSTAmount = CDbl(dtb.Rows(0).Item("TotalCSTAmount"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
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

    Public Function UpdateRecord(ByVal ent As Entities.PurchaseReturnHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError Implements IPurchaseReturnHeader.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)


            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, ent.SupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseHeaderCode", SqlDbType.Int, ent.PurchaseHeaderCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@VatPercentage", SqlDbType.Float, ent.VatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVatPercentage", SqlDbType.Float, ent.AddVatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@TotalVatAmount", SqlDbType.Float, ent.TotalVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAddVatAmount", SqlDbType.Float, ent.TotalAddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalCSTAmount", SqlDbType.Float, ent.TotalCSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CalculatedBy", SqlDbType.Int, ent.CalculatedBy, ParameterDirection.Input)
            objSQLDal.AddParameter("@AuthorizedBy", SqlDbType.Int, ent.AuthorizedBy, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@PurchaseLedgerAccount", SqlDbType.Int, PurchaseLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATLedgerAccount", SqlDbType.Int, VATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATLedgerAccount", SqlDbType.Int, AddVATLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTLedgerAccount", SqlDbType.Int, CSTLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountLedgerAccount", SqlDbType.Int, DiscountLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranPurchaseReturnHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class