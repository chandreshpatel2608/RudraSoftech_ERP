Imports Entities
Public Interface IDistrict
    Function InsertRecord(ByVal ent As Entities.District) As DBError
    Function UpdateRecord(ByVal ent As Entities.District) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.District
    Function SelectAllRecord() As DataTable
End Interface
