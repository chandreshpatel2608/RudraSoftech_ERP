Imports Entities
Public Interface IMesurement
    Function InsertRecord(ByVal ent As Entities.Mesurement) As DBError
    Function UpdateRecord(ByVal ent As Entities.Mesurement) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Mesurement
    Function SelectAllRecord() As DataTable
End Interface
