Imports Entities
Public Interface ICountry
    Function InsertRecord(ByVal ent As Entities.Country) As DBError
    Function UpdateRecord(ByVal ent As Entities.Country) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Country
    Function SelectAllRecord() As DataTable
End Interface
