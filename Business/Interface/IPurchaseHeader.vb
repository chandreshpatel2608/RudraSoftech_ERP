Imports Entities
Public Interface IPurchaseHeader
    Function InsertRecord(ByVal ent As Entities.PurchaseHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal CashLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal ExciseLedgerAccount As Integer, _
                          ByVal CessLedgerAccount As Integer, _
                          ByVal HigherCessLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError

    Function ConvertPurchaseBill(ByVal EntryType As Byte, _
                                 ByVal Code As Integer, _
                                 ByVal strDocumentNoPrefix As String, _
                                 ByVal strDocumentNo As String, _
                                 ByVal strDocumentNoSufix As String) As DBError


    Function UpdateRecord(ByVal ent As Entities.PurchaseHeader, _
                          ByVal PurchaseLedgerAccount As Integer, _
                          ByVal CashLedgerAccount As Integer, _
                          ByVal VATLedgerAccount As Integer, _
                          ByVal AddVATLedgerAccount As Integer, _
                          ByVal DiscountLedgerAccount As Integer, _
                          ByVal CSTLedgerAccount As Integer, _
                          ByVal ExciseLedgerAccount As Integer, _
                          ByVal CessLedgerAccount As Integer, _
                          ByVal HigherCessLedgerAccount As Integer, _
                          ByVal EntryType As Byte) As DBError

    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PurchaseHeader
    Function SelectAllRecord() As DataTable
    Function SelectCompanyYearWiseRecord(ByVal intYearCode As Integer, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable
    Function SelectCompanyYearWiseIllegalRecord(ByVal intYearCode As Integer, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable

    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer
    Function GetCompanyWiseSupplierWisePurchaseBill(ByVal intCompanyCode As Integer, ByVal intSupplierCode As Integer, ByVal btyEntryType As Byte) As DataTable

    Function UpdateBillImage(ByVal ent As Entities.PurchaseHeader) As DBError


    Function PrintBill(ByVal Code As Integer, ByVal WithAll As Byte) As DataTable

    Function CheckSupplierBillNoExist(ByVal intSupplierCode As Integer, _
                                      ByVal strBillNo As String, _
                                      ByVal intYearCode As Integer, _
                                      ByVal intCode As Integer) As DBError

End Interface
