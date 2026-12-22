Imports Entities
Public Interface IPurchaseReturnHeader

    Function InsertRecord(ByVal ent As Entities.PurchaseReturnHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError

    Function UpdateRecord(ByVal ent As Entities.PurchaseReturnHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError

    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError

    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PurchaseReturnHeader

    Function SelectAllRecord(ByVal intCompanyCode As Integer, _
                             ByVal intYearCode As Integer, _
                             ByVal btyEntryType As Byte, ByVal btyShowCompanyWiseRecords As Byte) As DataTable

    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, _
                             ByVal intYearCode As Integer) As Integer

End Interface
