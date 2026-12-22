Imports Entities
Public Class SalesReturnHeader
    Inherits BaseBusinessComponent
    Implements ISalesReturnHeader

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError Implements ISalesReturnHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.SalesReturnHeader, _
                                 ByVal SalesAccount As Integer, _
                                 ByVal CashAccount As Integer, _
                                 ByVal CardAccount As Integer, _
                                 ByVal VATAccount As Integer, _
                                 ByVal AddVATAccount As Integer, _
                                 ByVal DiscountAccount As Integer) As DBError Implements ISalesReturnHeader.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@TotalVatAmount", SqlDbType.Float, ent.TotalVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAddVatAmount", SqlDbType.Float, ent.TotalAddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReturnCharges", SqlDbType.Float, ent.ReturnCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@SalesAccount", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccount", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ISalesReturnHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.Int, 0, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranSalesReturnHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCompanyYearWiseRecord_Illegal(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As System.Data.DataTable Implements ISalesReturnHeader.SelectCompanyYearWiseRecord_Illegal
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesReturnHeader_CompanyWiseYearWiese_Illegal", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCompanyYearWiseRecord_Legal(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As System.Data.DataTable Implements ISalesReturnHeader.SelectCompanyYearWiseRecord_Legal
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesReturnHeader_CompanyWiseYearWiese_Legal", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements ISalesReturnHeader.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnHeader_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesReturnHeader Implements ISalesReturnHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.SalesReturnHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranSalesReturnHeader_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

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
                    .CustomerCityCode = CInt(dtb.Rows(0).Item("CustomerCityCode"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .ReturnCharges = CDbl(dtb.Rows(0).Item("ReturnCharges"))
                    .TotalAddVatAmount = CDbl(dtb.Rows(0).Item("TotalAddVatAmount"))
                    .TotalVatAmount = CDbl(dtb.Rows(0).Item("TotalVatAmount"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .SalesType = CByte(dtb.Rows(0).Item("SalesType"))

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

    Public Function UpdateRecord(ByVal ent As Entities.SalesReturnHeader, _
                          ByVal SalesAccount As Integer, _
                          ByVal CashAccount As Integer, _
                          ByVal CardAccount As Integer, _
                          ByVal VATAccount As Integer, _
                          ByVal AddVATAccount As Integer, _
                          ByVal DiscountAccount As Integer) As DBError Implements ISalesReturnHeader.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalVatAmount", SqlDbType.Float, ent.TotalVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAddVatAmount", SqlDbType.Float, ent.TotalAddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReturnCharges", SqlDbType.Float, ent.ReturnCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@SalesAccount", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccount", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.Int, ent.SalesType, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertIllegalRecord(ByVal PassCode As Integer, ByVal ent As Entities.SalesReturnHeader, ByVal SalesAccount As Integer, ByVal CashAccount As Integer, ByVal CardAccount As Integer, ByVal DiscountAccount As Integer) As DBError Implements ISalesReturnHeader.InsertIllegalRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@TotalVatAmount", SqlDbType.Float, ent.TotalVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAddVatAmount", SqlDbType.Float, ent.TotalAddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReturnCharges", SqlDbType.Float, ent.ReturnCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@SalesAccount", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccount", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnHeaderI_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateIllegalRecord(ByVal ent As Entities.SalesReturnHeader, _
                                        ByVal SalesAccount As Integer, _
                                        ByVal CashAccount As Integer, _
                                        ByVal CardAccount As Integer, _
                                        ByVal DiscountAccount As Integer) As DBError Implements ISalesReturnHeader.UpdateIllegalRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)


            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalVatAmount", SqlDbType.Float, ent.TotalVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAddVatAmount", SqlDbType.Float, ent.TotalAddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReturnCharges", SqlDbType.Float, ent.ReturnCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@SalesAccount", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccount", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.Int, ent.SalesType, ParameterDirection.Input)


            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesReturnHeaderI_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    
    Public Function SelectAllRecordWithIllegal(ByVal IntYearCode As Integer) As System.Data.DataTable Implements ISalesReturnHeader.SelectAllRecordWithIllegal
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, IntYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesReturnHeader_All_WithIllgal", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    'Agam Shah - Whole Function
    Public Function SelectSingleRecordWithIllegal(ByVal PassCode As Integer) As Entities.SalesReturnHeader Implements ISalesReturnHeader.SelectSingleRecordWithIllegal
        Dim dtb As New DataTable
        Dim ent As New Entities.SalesReturnHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranSalesReturnHeader_Single_With_Illegal", CommandType.StoredProcedure)   'oData.SelectRecord(params)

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
                    .CustomerCityCode = CInt(dtb.Rows(0).Item("CustomerCityCode"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .ReturnCharges = CDbl(dtb.Rows(0).Item("ReturnCharges"))
                    .TotalAddVatAmount = CDbl(dtb.Rows(0).Item("TotalAddVatAmount"))
                    .TotalVatAmount = CDbl(dtb.Rows(0).Item("TotalVatAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .SalesType = CByte(dtb.Rows(0).Item("SalesType"))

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

    Public Function PrintBill(ByVal Code As Integer, ByVal WithAll As Byte) As System.Data.DataTable Implements ISalesReturnHeader.PrintBill
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@WithAll", SqlDbType.TinyInt, WithAll, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_SalesReturn_Print", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class
