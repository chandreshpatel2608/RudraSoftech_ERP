Imports Entities
Public Interface IUDFEntry
    Function InsertRecord(ByVal ent As Entities.UDFEntry) As DBError
    Function UpdateRecord(ByVal ent As Entities.UDFEntry) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectAllRecord(ByVal intHeaderCode As Integer) As DataTable
End Interface
