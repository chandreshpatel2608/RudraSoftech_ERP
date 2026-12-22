Imports Entities
Public Interface ICity
    Function InsertRecord(ByVal ent As Entities.City) As DBError
    Function UpdateRecord(ByVal ent As Entities.City) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.City
    Function SelectAllRecord() As DataTable
    Function SelectAllCityHelp() As DataTable
End Interface
