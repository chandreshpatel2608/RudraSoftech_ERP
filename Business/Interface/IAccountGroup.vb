Imports Entities
Public Interface IAccountGroup
    Function InsertRecord(ByVal ent As Entities.AccountGroup) As DBError
    Function UpdateRecord(ByVal ent As Entities.AccountGroup) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.AccountGroup
    Function SelectAllRecord() As DataTable
    Function SelectChartTypeData() As DataTable
End Interface
