Imports Entities

Public Interface IPurchaseReturnDetail
    Function InsertRecord(ByVal ent As Entities.PurchaseReturnDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.PurchaseReturnDetail) As DBError
    Function DeleteAllRecord(ByVal PassCode As Integer) As DBError
    Function DeleteSingleRecord(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double) As DBError
    Function SelectAllRecord(ByVal PassCode As Integer) As DataTable

    Function InsertTempPurchaseItemRecord(ByVal intPurchaseCode As Integer, _
                                          ByVal intItemCode As Integer, _
                                          ByVal intUserCode As Integer, _
                                          ByVal dblQuantity As Double) As DBError

    Function DeleteTempPurchaseReturnItemRecord(ByVal intItemCode As Integer, ByVal intUserCode As Integer) As DBError
    Function DeleteAllTempPurchaseReturnItemRecords(ByVal intUserCode As Integer) As DBError


End Interface
