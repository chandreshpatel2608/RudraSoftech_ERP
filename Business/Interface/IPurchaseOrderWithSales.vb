Imports Entities
Public Interface IPurchaseOrderWithSales
    Function InsertRecord(ByVal ent As Entities.PurchaseOrderWithSales) As DBError
    Function UpdateRecord(ByVal ent As Entities.PurchaseOrderWithSales) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectAllRecord(ByVal datDocumentDate As DateTime, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    Function SelectOrderWiseRecord(ByVal strOrderNo As String) As DataTable
    Function UpdateStatus(ByVal PassCode As Integer, ByVal btyStatus As Byte, ByVal intUserCode As Integer) As DBError

End Interface

