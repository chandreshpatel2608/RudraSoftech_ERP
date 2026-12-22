Imports Entities
Public Interface IPurchaseDetail
    Function InsertRecord(ByVal ent As Entities.PurchaseDetail, ByVal intTagItemCode As Integer) As DBError
    Function UpdateRecord(ByVal ent As Entities.PurchaseDetail) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PurchaseDetail
    Function SelectAllRecord(ByVal PassCode As Integer) As DataTable
End Interface
