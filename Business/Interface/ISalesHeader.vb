Imports Entities
Public Interface ISalesHeader

    Function InsertRecord(ByVal ent As Entities.SalesHeader, _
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
                          ByVal CouponAccount As Integer) As DBError

    Function InsertRecordWholeSales(ByVal ent As Entities.SalesHeader, _
                                    ByVal SalesAccount As Integer, _
                                    ByVal CashAccount As Integer, _
                                    ByVal CardSalesAccount As Integer, _
                                    ByVal VATAccount As Integer, _
                                    ByVal AddVATAccount As Integer, _
                                    ByVal CSTAccount As Integer, _
                                    ByVal FreightAccount As Integer, _
                                    ByVal DiscountAccount As Integer, _
                                    ByVal ServiceTaxAccount As Integer, _
                                    ByVal CessAccount As Integer, _
                                    ByVal HigherCessAccount As Integer, Optional ByVal blnDrAmt As Boolean = False _
                                    ) As DBError

    Function InsertIllegalRecord(ByVal PassCode As Integer, _
                                 ByVal ent As Entities.SalesHeader, _
                                 ByVal SalesAccount As Integer, _
                                 ByVal CashAccount As Integer, _
                                 ByVal CardAccount As Integer, _
                                 ByVal CardChargesAccount As Integer, _
                                 ByVal DiscountAccount As Integer, _
                                 ByVal BadDebtsAccount As Integer, _
                                 ByVal CouponAccount As Integer) As DBError

    Function InsertIllegalRecordWholeSales(ByVal ent As Entities.SalesHeader, _
                                           ByVal SalesAccount As Integer, _
                                           ByVal CashAccount As Integer, _
                                           ByVal DiscountAccount As Integer) As DBError

    Function UpdateRecord(ByVal ent As Entities.SalesHeader, _
                          ByVal SalesAccount As Integer, _
                          ByVal CashAccount As Integer, _
                          ByVal CardAccount As Integer, _
                          ByVal VATAccount As Integer, _
                          ByVal AddVATAccount As Integer) As DBError

    Function UpdateRecordWholeSales(ByVal ent As Entities.SalesHeader, _
                                    ByVal SalesAccount As Integer, _
                                    ByVal CashAccount As Integer, _
                                    ByVal CardAccount As Integer, _
                                    ByVal VATAccount As Integer, _
                                    ByVal AddVATAccount As Integer, _
                                    ByVal CSTAccount As Integer, _
                                    ByVal FreightAccount As Integer, _
                                    ByVal DiscountAccount As Integer) As DBError

    Function UpdateIllegalRecord(ByVal ent As Entities.SalesHeader, _
                                 ByVal SalesAccount As Integer, _
                                 ByVal CashAccount As Integer, _
                                 ByVal CardAccount As Integer, _
                                 ByVal VATAccount As Integer, _
                                 ByVal AddVATAccount As Integer, _
                                 ByVal BadDebtsAccount As Integer, _
                                 ByVal CardChargesAccount As Integer) As DBError

    Function UpdateIllegalRecordWholeSales(ByVal ent As Entities.SalesHeader, _
                                           ByVal SalesAccount As Integer, _
                                           ByVal CashAccount As Integer, _
                                           ByVal DiscountAccount As Integer) As DBError

    Function DeleteRecord(ByVal PassCode As Integer, ByVal intCompanyCode As Integer) As DBError
    Function DeleteAllIllegalCashSalesBill(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime) As DBError

    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesHeader
    Function SelectSingleRecordWithIllegal(ByVal PassCode As Integer) As Entities.SalesHeader

    Function SelectAllRecord(ByVal IntYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllRecordWithIllegal(ByVal IntYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllWholeSalesRecordLegal(ByVal IntYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime, ByVal intCompanyCode As Integer, ByVal btyShowCompanyWiseRecords As Byte) As DataTable
    Function SelectAllWholeSalesRecordIllegal(ByVal IntYearCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime, ByVal intCompanyCode As Integer, ByVal btyShowCompanyWiseRecords As Byte) As DataTable


    Function SelectCompanyYearWiseRecord(ByVal intCompanyCode As Integer, _
                                         ByVal intYearCode As Integer, _
                                         ByVal btyInvoiceType As Byte, _
                                         ByVal btySalesType As Byte) As DataTable

    Function SelectCompanyYearWiseRecord_Illegal(ByVal intCompanyCode As Integer, _
                                         ByVal intYearCode As Integer, _
                                         ByVal btyInvoiceType As Byte, _
                                         ByVal btySalesType As Byte) As DataTable

    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, _
                             ByVal intYearCode As Integer, _
                             ByVal btyInvoiceType As Byte) As Integer


    Function SelectMaxBillNoIllegal(ByVal intCompanyCode As Integer, _
                                    ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer


    Function GetCustomerCompanyWiseYearWisePendingBills(ByVal intCustomerCode As Integer, _
                                                        ByVal intCompanyCode As Integer, _
                                                        ByVal intYearCode As Integer _
                                                        ) As DataTable

    Function UpdateSettleStatus(ByVal PassCode As Integer, ByVal btySettle As Byte) As DBError

    Function GetCompanyWiseCustomerWiseSalesBill(ByVal intCompanyCode As Integer, ByVal intCustomerCode As Integer) As DataTable


    'Print Bill
    Function PrintBill(ByVal PassCode As String, ByVal WithAll As Byte, ByVal PassProcedureName As String) As DataTable
    Function PrintSalesBill(ByVal PassCode As String) As System.Data.DataTable
    Function PurchaseBill(ByVal PassCode As String) As System.Data.DataTable
    Function SelectMaxEstimateNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer
    Function SelectMaxEstimateNoDuplicate(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    Function CheckDocumentNoExist(ByVal intCode As Integer, _
                                  ByVal intDocumentNo As Integer, _
                                  ByVal intVoucherTypeCode As Integer, _
                                  ByVal intYearCode As Integer, _
                                  ByVal IntCompanyCode As Integer) As DBError

    Function CheckChallanNoExist(ByVal intCode As Integer, _
                                  ByVal strChallanNo As String, _
                                  ByVal intYearCode As Integer, _
                                  ByVal IntCompanyCode As Integer) As DBError

    Function InsertRecordImages(ByVal ent As Entities.SalesHeader, ByVal SalesAccount As Integer, ByVal CardAccount As Integer, ByVal CashAccount As Integer, ByVal VATAccount As Integer, ByVal AddVATAccount As Integer, ByVal CSTAccount As Integer) As DBError
End Interface
