Imports Entities
Public Interface IEmbrodaryDetail
    Function InsertSalesDetailRecord(ByVal ent As Entities.SalesDetail) As DBError
    Function InsertSalesIllegalRecord(ByVal ent As Entities.SalesDetail) As DBError

    Function UpdateRecord(ByVal ent As Entities.SalesDetail) As DBError
    Function UpdateRecordIllegal(ByVal ent As Entities.SalesDetail) As DBError
    Function DeleteSingleRecord(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double, ByVal FreeQuantity As Double, ByVal IsReturnItem As Byte) As DBError
    Function DeleteSingleRecordIllegal(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double, ByVal FreeQuantity As Double, ByVal IsReturnItem As Byte) As DBError

    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesDetail
    Function SelectSingleRecordIllegal(ByVal PassCode As Integer) As Entities.SalesDetail
    Function SelectAllRecord(ByVal PassCode As Integer) As DataTable
    Function SelectAllRecordWithIllegal(ByVal PassCode As Integer) As DataTable

    Function InsertTempSalesItemRecord(ByVal intItemCode As Integer, _
                                       ByVal intUserCode As Integer, _
                                       ByVal dblQuantity As Double) As DBError

    Function DeleteTempSalesItemRecord(ByVal intItemCode As Integer, ByVal intUserCode As Integer) As DBError
    Function DeleteAllTempSalesItemRecords(ByVal intUserCode As Integer) As DBError

    Function UpdateTagItemCodeAndStatus(ByVal intDetailCode As Integer, ByVal intTagItemCode As Integer, ByVal btyEntryType As Byte) As DBError

End Interface
