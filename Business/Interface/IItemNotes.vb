Imports Entities
Public Interface IItemNotes
    Function InsertRecord(ByVal ent As Entities.ItemNotes) As DBError
    Function UpdateRecord(ByVal ent As Entities.ItemNotes) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.ItemNotes
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
