Imports Entities

Public Interface ITagItem


    Function SelectMaxCode() As Integer
    Function TruncateTable(ByVal strTableName As String) As DBError
    Function InsertRecords(ByVal HeaderCode As Integer, ByVal CostEncryptMethodCode As Integer) As DBError
    Function InsertManualRecord(ByVal ent As Entities.TagItem) As DBError
    Function SelectAllForSalesRecord(ByVal intCustCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllItemRecord(ByVal btyShowCompanyWiseItem As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable

    Function GetBarCodeWiseItem(ByVal strBarCode As String, _
                                     ByVal BillDate As DateTime, _
                                     ByVal btyShowCompanyWiseItem As Byte, _
                                     ByVal intCompanyCode As Integer) As DataTable

    Function GetTagItemByCode(ByVal intCode As Integer, _
                                     ByVal BillDate As DateTime, _
                                     ByVal btyShowCompanyWiseItem As Byte, _
                                     ByVal intCompanyCode As Integer) As DataTable


    Function GetBarCodeWiseReturnItem(ByVal strBarCode As String, _
                                     ByVal btyShowCompanyWiseItem As Byte, _
                                     ByVal intCompanyCode As Integer, _
                                     ByVal intCustomerCode As Integer) As DataTable


    Function GetBarCodeWiseReturnItemFromStock(ByVal strBarCode As String) As DataTable



    Function SelectAllRecords(ByVal btyShowCompanyWiseRecords As Byte, ByVal btyStockEntryType As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectSingleCustRecord(ByVal PassCode As Integer, ByVal CustCode As Integer) As Entities.TagItem
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.TagItem
    Function GetRecordByBarCode(ByVal strBarcode As String) As Entities.TagItem
    Function UpdateRecord(ByVal ent As Entities.TagItem) As DBError
    Function UpdateProductionQuantity(ByVal intTagItemCode As Integer, ByVal dblProductionQuantity As Double) As DBError
    Function UpdateBarcodePrintStatus(ByVal intCode As Integer) As DBError
    'Function UpdateItemImage(ByVal ent As Entities.TagItem) As DBError

    Function DeleteRecord(ByVal PassCode As Integer) As DBError


    'Sales Return Item Help Companywise/BillWise/Customerwise
    Function SelectCustomerWiseSoldItemHelp(ByVal intCompanyCode As Integer, _
                                            ByVal btyShowCompanyWiseItem As Byte, _
                                            ByVal intCustomerCode As Integer) As DataTable

    Function SelectRetailSoldItemHelp(ByVal intCompanyCode As Integer, _
                                      ByVal btyShowCompanyWiseItem As Byte, _
                                      ByVal intCustomerCode As Integer) As DataTable


    Function SelectSupplierWisePurchaseItemHelp(ByVal intCompanyCode As Integer, _
                                                ByVal intPurchaseCode As Integer, _
                                                ByVal intSupplierCode As Integer, _
                                                ByVal btyEntryType As Byte) As DataTable


    Function SelectAllRecordsForHelp() As DataTable
    Function SelectAllRecordsWithImage() As DataTable

End Interface
