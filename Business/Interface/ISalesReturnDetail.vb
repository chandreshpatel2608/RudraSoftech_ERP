Imports Entities
Public Interface ISalesReturnDetail
    Function InsertRecord(ByVal ent As Entities.SalesReturnDetail) As DBError
    Function InsertIllegalRecord(ByVal ent As Entities.SalesReturnDetail) As DBError

    Function UpdateRecord(ByVal ent As Entities.SalesReturnDetail) As DBError
    Function DeleteAllRecord(ByVal PassCode As Integer) As DBError

    Function DeleteSingleRecord(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double) As DBError
    Function DeleteSingleRecordIllegal(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double) As DBError


    'Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesReturnDetail
    Function SelectAllRecord(ByVal PassCode As Integer) As DataTable
    Function SelectAllRecordWithIllegal(ByVal PassCode As Integer) As DataTable

End Interface
