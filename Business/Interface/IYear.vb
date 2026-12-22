Imports Entities
Public Interface IYear
    Function InsertRecord(ByVal ent As Entities.Year) As DBError
    Function UpdateRecord(ByVal ent As Entities.Year) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Year
    Function SelectAllRecord() As DataTable
End Interface
