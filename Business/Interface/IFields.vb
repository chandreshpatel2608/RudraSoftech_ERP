Imports Entities
Public Interface IFields
    Function InsertRecord(ByVal ent As Entities.Fields) As DBError
    Function UpdateRecord(ByVal ent As Entities.Fields) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Fields
    Function SelectAllRecord() As DataTable
End Interface

