Imports Entities

Public Class SalesHeader
    Inherits BaseBusinessComponent
    Implements ISalesHeader

    Public Function DeleteRecord(ByVal PassCode As Integer, ByVal intCompanyCode As Integer) As DBError Implements ISalesHeader.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input) 
            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.SalesHeader, _
                                 ByVal SalesAccount As Integer, _
                                 ByVal CashAccount As Integer, _
                                 ByVal CardAccount As Integer, _
                                 ByVal VATAccount As Integer, _
                                 ByVal AddVATAccount As Integer, _
                                 ByVal DiscountAccount As Integer, _
                                 ByVal BadDebtsAccount As Integer, _
                                 ByVal CardChargesAccount As Integer, _
                                 ByVal ServiceTaxAccount As Integer, _
                                 ByVal CessAccount As Integer, _
                                 ByVal HigherCessAccount As Integer, _
                                 ByVal CouponAccount As Integer _
                                 ) As DBError Implements ISalesHeader.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccountPosting", SqlDbType.Int, CardAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, BadDebtsAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardChargesAccount", SqlDbType.Int, CardChargesAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ServiceTaxAccount", SqlDbType.Int, ServiceTaxAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessAccount", SqlDbType.Int, CessAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherCessAccount", SqlDbType.Int, HigherCessAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAccount", SqlDbType.Int, CouponAccount, ParameterDirection.Input)


            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.VarChar, ent.Transport, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ServiceTaxPercentage", SqlDbType.Float, ent.ServiceTaxPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@ServiceTaxAmount", SqlDbType.Float, ent.ServiceTaxAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessPercentage", SqlDbType.Float, ent.CessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessAmount", SqlDbType.Float, ent.CessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherCessPercentage", SqlDbType.Float, ent.HigherCessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherCessAmount", SqlDbType.Float, ent.HigherCessAmount, ParameterDirection.Input)


            objSQLDal.AddParameter("@FromCouponCode", SqlDbType.Float, ent.FromCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToCouponCode", SqlDbType.Float, ent.ToCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAmount", SqlDbType.Float, ent.CouponAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("TRANSALESHEADER_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal IntYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ISalesHeader.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, IntYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.Int, 0, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("MSTSALESHEADER_ALL", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesHeader Implements ISalesHeader.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.SalesHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("TRANSALESHEADER_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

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
                    .SalesType = CByte(dtb.Rows(0).Item("SalesType"))
                    .InvoiceType = CByte(dtb.Rows(0).Item("InvoiceType"))
                    .CustomerCityCode = CInt(dtb.Rows(0).Item("CustomerCityCode"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .DueDays = CInt(dtb.Rows(0).Item("DueDays"))
                    .DueDate = CDate(dtb.Rows(0).Item("DueDate"))
                    .SalesManCode = CInt(dtb.Rows(0).Item("SalesManCode"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .VATAmount = CDbl(dtb.Rows(0).Item("VATAmount"))
                    .AdditionalVAT = CDbl(dtb.Rows(0).Item("AdditionalVAT")) 
                    .AdditionalCharges = CDbl(dtb.Rows(0).Item("AdditionalCharges"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .TotalProfitAmount = CDbl(dtb.Rows(0).Item("TotalProfitAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .InterestRate = CDbl(dtb.Rows(0).Item("InterestRate")) 
                    .PerDayInterest = CDbl(dtb.Rows(0).Item("PerDayInterest"))
                    .IsSettle = CByte(dtb.Rows(0).Item("IsSettle"))
                    .CustomerName = CStr(dtb.Rows(0).Item("CustomerName"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityName = CStr(dtb.Rows(0).Item("CityName"))

                    .DeliveryDateTime = CDate(dtb.Rows(0).Item("DeliveryDateTime"))
                    .TrialDateTime = CDate(dtb.Rows(0).Item("TrialDateTime"))
                    'If Not IsDBNull(dtb.Rows(0).Item("billCode")) Then
                    '    .BillCode = CInt(dtb.Rows(0).Item("billCode"))
                    'Else
                    '    .BillCode = CInt(dtb.Rows(0).Item("billCode"))
                    'End If
                    
                    .ReceivedAmount = CDbl(dtb.Rows(0).Item("ReceivedAmount"))
                    .ReceivedAmountCard = CDbl(dtb.Rows(0).Item("ReceivedAmountCard"))
                    .OutStandingAmount = CDbl(dtb.Rows(0).Item("OutStandingAmount"))
                    .SalesReturnAmount = CDbl(dtb.Rows(0).Item("SalesReturnAmount"))
                      

                    .CardSwapPercentage = CDbl(dtb.Rows(0).Item("CardSwapPercentage"))

                    .VATPercentage = CDbl(dtb.Rows(0).Item("VATPercentage"))
                    .AddVATPercentage = CDbl(dtb.Rows(0).Item("AddVATPercentage"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .CSTAmount = CDbl(dtb.Rows(0).Item("CSTAmount"))
                    .EstimateCode = CInt(dtb.Rows(0).Item("EstimateCode"))
                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    .TransportCode = CInt(dtb.Rows(0).Item("TransportCode"))
                    .LRNo = CStr(dtb.Rows(0).Item("LRNo"))
                    .FreightPercentage = CInt(dtb.Rows(0).Item("FreightPercentage"))
                    .FreightAmount = CDbl(dtb.Rows(0).Item("FreightAmount"))
                    .EstimateNo = CStr(dtb.Rows(0).Item("EstimateNo"))
                    .EstimateDate = CDate(dtb.Rows(0).Item("EstimateDate"))
                    .BaleNo = CStr(dtb.Rows(0).Item("BaleNo"))
                    .LRDate = CDate(dtb.Rows(0).Item("LRDate"))
                    .TaxInRate = CByte(dtb.Rows(0).Item("TaxInRate"))
                    .EntryTime = CDate(dtb.Rows(0).Item("EntryTime"))

                    .ServiceTaxPercentage = CDbl(dtb.Rows(0).Item("ServiceTaxPercentage"))
                    .ServiceTaxAmount = CDbl(dtb.Rows(0).Item("ServiceTaxAmount"))
                    .CessPercentage = CDbl(dtb.Rows(0).Item("CessPercentage"))
                    .CessAmount = CDbl(dtb.Rows(0).Item("CessAmount"))
                    .HigherCessPercentage = CDbl(dtb.Rows(0).Item("HigherCessPercentage"))
                    .HigherCessAmount = CDbl(dtb.Rows(0).Item("HigherCessAmount"))

                    .FromCouponCode = CInt(dtb.Rows(0).Item("FromCouponCode"))
                    .ToCouponCode = CInt(dtb.Rows(0).Item("ToCouponCode"))
                    .CouponAmount = CDbl(dtb.Rows(0).Item("CouponAmount"))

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

    Public Function UpdateRecord(ByVal ent As Entities.SalesHeader, _
                                  ByVal SalesAccount As Integer, _
                                  ByVal CashAccount As Integer, _
                                  ByVal CardAccount As Integer, _
                                  ByVal VATAccount As Integer, _
                                  ByVal AddVATAccount As Integer) As DBError Implements ISalesHeader.UpdateRecord


        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CashAccount", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.VarChar, ent.Transport, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("TRANSALESHEADER_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal btyInvoiceType As Byte) As Integer Implements ISalesHeader.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, btyInvoiceType, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeader_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectCompanyYearWiseRecord(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal btyInvoiceType As Byte, ByVal btySalesType As Byte) As System.Data.DataTable Implements ISalesHeader.SelectCompanyYearWiseRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, btyInvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, btySalesType, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesHeader_CompanyWiseYearWieseAll", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function


    Public Function GetCustomerCompanyWiseYearWisePendingBills(ByVal intCustomerCode As Integer, ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As System.Data.DataTable Implements ISalesHeader.GetCustomerCompanyWiseYearWisePendingBills
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_CustomerWiseCompanyWiseYearWisePendingBills", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCompanyYearWiseRecord_Illegal(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal btyInvoiceType As Byte, ByVal btySalesType As Byte) As System.Data.DataTable Implements ISalesHeader.SelectCompanyYearWiseRecord_Illegal
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, btyInvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, btySalesType, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesHeader_CompanyWiseYearWieseAll_Illegal", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateSettleStatus(ByVal PassCode As Integer, ByVal btySettle As Byte) As DBError Implements ISalesHeader.UpdateSettleStatus
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@Settle", SqlDbType.TinyInt, btySettle, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeader_UpdateSettleStatus", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetCompanyWiseCustomerWiseSalesBill(ByVal intCompanyCode As Integer, ByVal intCustomerCode As Integer) As System.Data.DataTable Implements ISalesHeader.GetCompanyWiseCustomerWiseSalesBill
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_CompanyWiseCustomerWiseSalesHelp", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordWithIllegal(ByVal IntYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ISalesHeader.SelectAllRecordWithIllegal

        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, IntYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("MSTSALESHEADER_ALL_ILLEGAL", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertIllegalRecord(ByVal PassCode As Integer, ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CashAccount As Integer, ByVal CardAccount As Integer, ByVal CardChargesAccount As Integer, ByVal DiscountAccount As Integer, ByVal BadDebtsAccount As Integer, ByVal CouponAccount As Integer) As DBError Implements ISalesHeader.InsertIllegalRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccountPosting", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardChargesAccount", SqlDbType.Int, CardChargesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, BadDebtsAccount, ParameterDirection.Input)


            objSQLDal.AddParameter("@FromCouponCode", SqlDbType.Float, ent.FromCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToCouponCode", SqlDbType.Float, ent.ToCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAccount", SqlDbType.Float, CouponAccount, ParameterDirection.Input)


            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAmount", SqlDbType.Float, ent.CouponAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.Int, ent.TransportCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeaderI_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecordWithIllegal(ByVal PassCode As Integer) As Entities.SalesHeader Implements ISalesHeader.SelectSingleRecordWithIllegal

        Dim dtb As New DataTable
        Dim ent As New Entities.SalesHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranSalesHeader_Single_WithI", CommandType.StoredProcedure)   'oData.SelectRecord(params)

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
                    .SalesType = CByte(dtb.Rows(0).Item("SalesType"))
                    .InvoiceType = CByte(dtb.Rows(0).Item("InvoiceType"))
                    .CustomerCityCode = CInt(dtb.Rows(0).Item("CustomerCityCode"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .DueDays = CInt(dtb.Rows(0).Item("DueDays"))
                    .DueDate = CDate(dtb.Rows(0).Item("DueDate"))
                    .SalesManCode = CInt(dtb.Rows(0).Item("SalesManCode"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .VATAmount = CDbl(dtb.Rows(0).Item("VATAmount"))
                    .AdditionalVAT = CDbl(dtb.Rows(0).Item("AdditionalVAT"))

                    .AdditionalCharges = CDbl(dtb.Rows(0).Item("AdditionalCharges"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .TotalProfitAmount = CDbl(dtb.Rows(0).Item("TotalProfitAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .InterestRate = CDbl(dtb.Rows(0).Item("InterestRate"))
                    .PerDayInterest = CDbl(dtb.Rows(0).Item("PerDayInterest"))
                    .IsSettle = CByte(dtb.Rows(0).Item("IsSettle"))
                    .CustomerName = CStr(dtb.Rows(0).Item("CustomerName"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityName = CStr(dtb.Rows(0).Item("CityName"))

                    .DeliveryDateTime = CDate(dtb.Rows(0).Item("DeliveryDateTime"))
                    .TrialDateTime = CDate(dtb.Rows(0).Item("TrialDateTime"))

                    .ReceivedAmount = CDbl(dtb.Rows(0).Item("ReceivedAmount"))
                    .ReceivedAmountCard = CDbl(dtb.Rows(0).Item("ReceivedAmountCard"))
                    .OutStandingAmount = CDbl(dtb.Rows(0).Item("OutStandingAmount"))
                    .SalesReturnAmount = CDbl(dtb.Rows(0).Item("SalesReturnAmount"))
                    .CardSwapPercentage = CDbl(dtb.Rows(0).Item("CardSwapPercentage"))

                    .VATPercentage = CDbl(dtb.Rows(0).Item("VATPercentage"))
                    .AddVATPercentage = CDbl(dtb.Rows(0).Item("AddVATPercentage"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .CSTAmount = CDbl(dtb.Rows(0).Item("CSTAmount"))
                    .EstimateCode = CInt(dtb.Rows(0).Item("EstimateCode"))
                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    .TransportCode = CStr(dtb.Rows(0).Item("TransportCode"))
                    .LRNo = CStr(dtb.Rows(0).Item("LRNo"))
                    .FreightPercentage = CInt(dtb.Rows(0).Item("FreightPercentage"))
                    .FreightAmount = CDbl(dtb.Rows(0).Item("FreightAmount"))
                    .EstimateNo = CStr(dtb.Rows(0).Item("EstimateNo"))
                    .EstimateDate = CDate(dtb.Rows(0).Item("EstimateDate"))
                    .BaleNo = CStr(dtb.Rows(0).Item("BaleNo"))
                    .LRDate = CDate(dtb.Rows(0).Item("LRDate"))
                    .TaxInRate = CByte(dtb.Rows(0).Item("TaxInRate"))
                    .EntryTime = CDate(dtb.Rows(0).Item("EntryTime"))

                    .ServiceTaxPercentage = CDbl(dtb.Rows(0).Item("ServiceTaxPercentage"))
                    .ServiceTaxAmount = CDbl(dtb.Rows(0).Item("ServiceTaxAmount"))
                    .CessPercentage = CDbl(dtb.Rows(0).Item("CessPercentage"))
                    .CessAmount = CDbl(dtb.Rows(0).Item("CessAmount"))
                    .HigherCessPercentage = CDbl(dtb.Rows(0).Item("HigherCessPercentage"))
                    .HigherCessAmount = CDbl(dtb.Rows(0).Item("HigherCessAmount"))


                    .FromCouponCode = CInt(dtb.Rows(0).Item("FromCouponCode"))
                    .ToCouponCode = CInt(dtb.Rows(0).Item("ToCouponCode"))
                    .CouponAmount = CDbl(dtb.Rows(0).Item("CouponAmount"))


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

    Public Function UpdateIllegalRecord(ByVal ent As Entities.SalesHeader, _
                                        ByVal SalesAccount As Integer, _
                                        ByVal CashAccount As Integer, _
                                        ByVal CardAccount As Integer, _
                                        ByVal VATAccount As Integer, _
                                        ByVal AddVATAccount As Integer, _
                                        ByVal BadDebtsAccount As Integer, _
                                        ByVal CardChargesAccount As Integer) As DBError Implements ISalesHeader.UpdateIllegalRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CashAccount", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, BadDebtsAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardChargesAccount", SqlDbType.Int, CardChargesAccount, ParameterDirection.Input)


            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.VarChar, ent.Transport, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeaderI_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteAllIllegalCashSalesBill(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime) As DBError Implements ISalesHeader.DeleteAllIllegalCashSalesBill

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeaderI_DeleteAll", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    
    Public Function PrintBill(ByVal PassCode As String, ByVal WithAll As Byte, ByVal PassProcedureName As String) As System.Data.DataTable Implements ISalesHeader.PrintBill
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.NVarChar, PassCode, ParameterDirection.Input, 1000)
            objSQLDal.AddParameter("@WithAll", SqlDbType.TinyInt, WithAll, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable(PassProcedureName, CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function PrintSalesBill(ByVal PassCode As String) As System.Data.DataTable Implements ISalesHeader.PrintSalesBill
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.NVarChar, PassCode, ParameterDirection.Input, 1000)
            Return objSQLDal.ExecuteDataTable("SalesBillPrint", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function PurchaseBill(ByVal PassCode As String) As System.Data.DataTable Implements ISalesHeader.PurchaseBill
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.NVarChar, PassCode, ParameterDirection.Input, 1000)
            Return objSQLDal.ExecuteDataTable("BillPrint", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectAllWholeSalesRecordIllegal(ByVal IntYearCode As Integer, ByVal datFromDate As Date, ByVal datToDate As Date, ByVal intCompanyCode As Integer, ByVal btyShowCompanyWiseRecords As Byte) As System.Data.DataTable Implements ISalesHeader.SelectAllWholeSalesRecordIllegal
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, IntYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesHeaderIWholeSaleILLegal_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllWholeSalesRecordLegal(ByVal IntYearCode As Integer, ByVal datFromDate As Date, ByVal datToDate As Date, ByVal intCompanyCode As Integer, ByVal btyShowCompanyWiseRecords As Byte) As System.Data.DataTable Implements ISalesHeader.SelectAllWholeSalesRecordLegal
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, IntYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranSalesHeaderWholeSaleLegal_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertIllegalRecordWholeSales(ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CashAccount As Integer, ByVal DiscountAccount As Integer) As DBError Implements ISalesHeader.InsertIllegalRecordWholeSales
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.Int, ent.TransportCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@FromCouponCode", SqlDbType.Int, ent.FromCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToCouponCode", SqlDbType.Int, ent.ToCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAmount", SqlDbType.Float, ent.CouponAmount, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("WholeSaleHeaderIllegal_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function InsertRecordImages(ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CardAccount As Integer, ByVal CashAccount As Integer, ByVal VATAccount As Integer, ByVal AddVATAccount As Integer, ByVal CSTAccount As Integer) As DBError Implements ISalesHeader.InsertRecordImages

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)


            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSalesAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input) 
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAccount", SqlDbType.Int, CSTAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.VarChar, ent.Transport, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)


            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Parcel", SqlDbType.Int, ent.Parcel, ParameterDirection.Input)
            objSQLDal.AddParameter("@BillCode", SqlDbType.Int, ent.BillCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 30)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@UploadPic", SqlDbType.VarChar, ent.UploadPic, ParameterDirection.Input, 150)
            objDBError = objSQLDal.ExecuteNonQuery("SaleHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function InsertRecordWholeSales(ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CashAccount As Integer, ByVal CardSalesAccount As Integer, ByVal VATAccount As Integer, ByVal AddVATAccount As Integer, ByVal CSTAccount As Integer, ByVal FreightAccount As Integer, ByVal DiscountAccount As Integer, ByVal ServiceTaxAccount As Integer, ByVal CessAccount As Integer, ByVal HigherCessAccount As Integer, Optional ByVal blnDrAmt As Boolean = False) As DBError Implements ISalesHeader.InsertRecordWholeSales

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 5)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSalesAccount", SqlDbType.Int, CardSalesAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAccount", SqlDbType.Int, CSTAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAccount", SqlDbType.Int, FreightAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ServiceTaxAccount", SqlDbType.Int, ServiceTaxAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessAccount", SqlDbType.Int, CessAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherCessAccount", SqlDbType.Int, HigherCessAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)

            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.Int, ent.TransportCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@ServiceTaxPercentage", SqlDbType.Float, ent.ServiceTaxPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@ServiceTaxAmount", SqlDbType.Float, ent.ServiceTaxAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessPercentage", SqlDbType.Float, ent.CessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CessAmount", SqlDbType.Float, ent.CessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherCessPercentage", SqlDbType.Float, ent.HigherCessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@HigherCessAmount", SqlDbType.Float, ent.HigherCessAmount, ParameterDirection.Input)



            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)


            objSQLDal.AddParameter("@FromCouponCode", SqlDbType.Int, ent.FromCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToCouponCode", SqlDbType.Int, ent.ToCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAmount", SqlDbType.Float, ent.CouponAmount, ParameterDirection.Input)


 
            objDBError = objSQLDal.ExecuteNonQuery("WholeSaleHeader_Add", CommandType.StoredProcedure, True)


            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateIllegalRecordWholeSales(ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CashAccount As Integer, ByVal DiscountAccount As Integer) As DBError Implements ISalesHeader.UpdateIllegalRecordWholeSales
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.VarChar, ent.Transport, ParameterDirection.Input, 200)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)


            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("WholeSalesHeaderIllegal_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecordWholeSales(ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CashAccount As Integer, ByVal CardAccount As Integer, ByVal VATAccount As Integer, ByVal AddVATAccount As Integer, ByVal CSTAccount As Integer, ByVal FreightAccount As Integer, ByVal DiscountAccount As Integer) As DBError Implements ISalesHeader.UpdateRecordWholeSales
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesType", SqlDbType.TinyInt, ent.SalesType, ParameterDirection.Input)
            objSQLDal.AddParameter("@InvoiceType", SqlDbType.TinyInt, ent.InvoiceType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCityCode", SqlDbType.Int, ent.CustomerCityCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DueDays", SqlDbType.Int, ent.DueDays, ParameterDirection.Input)
            objSQLDal.AddParameter("@DueDate", SqlDbType.DateTime, ent.DueDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AdditionalVAT", SqlDbType.Float, ent.AdditionalVAT, ParameterDirection.Input)

            objSQLDal.AddParameter("@AdditionalCharges", SqlDbType.Float, ent.AdditionalCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalProfitAmount", SqlDbType.Float, ent.TotalProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@InterestRate", SqlDbType.Float, ent.InterestRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PerDayInterest", SqlDbType.Float, ent.PerDayInterest, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@DeliveryDateTime", SqlDbType.DateTime, ent.DeliveryDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@TrialDateTime", SqlDbType.DateTime, ent.TrialDateTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmount", SqlDbType.Float, ent.ReceivedAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceivedAmountCard", SqlDbType.Float, ent.ReceivedAmountCard, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutStandingAmount", SqlDbType.Float, ent.OutStandingAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnAmount", SqlDbType.Float, ent.SalesReturnAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSwapPercentage", SqlDbType.Float, ent.CardSwapPercentage, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EstimateCode", SqlDbType.Int, ent.EstimateCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TransportCode", SqlDbType.Int, ent.Transport, ParameterDirection.Input)
            objSQLDal.AddParameter("@LRNo", SqlDbType.NVarChar, ent.LRNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@FreightPercentage", SqlDbType.Float, ent.FreightPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAmount", SqlDbType.Float, ent.FreightAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@EstimateNo", SqlDbType.NVarChar, ent.EstimateNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@EstimateDate", SqlDbType.DateTime, ent.EstimateDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 250)
            objSQLDal.AddParameter("@BaleNo", SqlDbType.NVarChar, ent.BaleNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@LRDate", SqlDbType.DateTime, ent.LRDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TaxInRate", SqlDbType.TinyInt, ent.TaxInRate, ParameterDirection.Input)

            objSQLDal.AddParameter("@SalesAccountPosting", SqlDbType.Int, SalesAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CashAccountPosting", SqlDbType.Int, CashAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CardSalesAccount", SqlDbType.Int, CardAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATAccount", SqlDbType.Int, VATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAccount", SqlDbType.Int, AddVATAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@BadDebtsAccount", SqlDbType.Int, DiscountAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAccount", SqlDbType.Int, CSTAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreightAccount", SqlDbType.Int, FreightAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("WholeSalesHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxEstimateNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements ISalesHeader.SelectMaxEstimateNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeader_GetMaxEstimateNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxEstimateNoDuplicate(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements ISalesHeader.SelectMaxEstimateNoDuplicate
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeaderI_GetMaxEstimateNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function CheckDocumentNoExist(ByVal intCode As Integer, _
                                  ByVal intDocumentNo As Integer, _
                                  ByVal intVoucherTypeCode As Integer, _
                                  ByVal intYearCode As Integer, _
                                  ByVal IntCompanyCode As Integer) As DBError Implements ISalesHeader.CheckDocumentNoExist
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@DocumentNo", SqlDbType.Int, intDocumentNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, IntCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("SalesHeader_CheckDocumentNoExist", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxBillNoIllegal(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements ISalesHeader.SelectMaxBillNoIllegal
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesHeaderI_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function


    Public Function CheckChallanNoExist(ByVal intCode As Integer, ByVal strChallanNo As String, ByVal intYearCode As Integer, ByVal IntCompanyCode As Integer) As DBError Implements ISalesHeader.CheckChallanNoExist
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@ChallanNo", SqlDbType.NVarChar, strChallanNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, IntCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("SalesHeader_CheckChallanNoExist", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class