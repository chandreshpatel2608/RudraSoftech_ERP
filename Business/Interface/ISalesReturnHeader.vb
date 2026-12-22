Imports Entities
Public Interface ISalesReturnHeader

    Function InsertRecord(ByVal ent As Entities.SalesReturnHeader, _
                          ByVal SalesAccount As Integer, _
                          ByVal CashAccount As Integer, _
                          ByVal CardAccount As Integer, _
                          ByVal VATAccount As Integer, _
                          ByVal AddVATAccount As Integer, _
                          ByVal DiscountAccount As Integer) As DBError

    Function InsertIllegalRecord(ByVal PassCode As Integer, _
                                ByVal ent As Entities.SalesReturnHeader, _
                                ByVal SalesAccount As Integer, _
                                ByVal CashAccount As Integer, _
                                ByVal CardAccount As Integer, _
                                ByVal DiscountAccount As Integer) As DBError

    Function UpdateRecord(ByVal ent As Entities.SalesReturnHeader, _
                          ByVal SalesAccount As Integer, _
                          ByVal CashAccount As Integer, _
                          ByVal CardAccount As Integer, _
                          ByVal VATAccount As Integer, _
                          ByVal AddVATAccount As Integer, _
                          ByVal DiscountAccount As Integer) As DBError

    Function UpdateIllegalRecord(ByVal ent As Entities.SalesReturnHeader, _
                         ByVal SalesAccount As Integer, _
                         ByVal CashAccount As Integer, _
                         ByVal CardAccount As Integer, _
                         ByVal DiscountAccount As Integer) As DBError

    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesReturnHeader
    Function SelectSingleRecordWithIllegal(ByVal PassCode As Integer) As Entities.SalesReturnHeader

    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllRecordWithIllegal(ByVal IntYearCode As Integer) As DataTable

    Function SelectCompanyYearWiseRecord_Legal(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As DataTable
    Function SelectCompanyYearWiseRecord_Illegal(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    'Agam Shah - Whole Line
    Function PrintBill(ByVal Code As Integer, ByVal WithAll As Byte) As DataTable
End Interface
