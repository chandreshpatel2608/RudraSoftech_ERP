Imports Entities
Public Interface IOpeningBalanceDetail
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.OpeningBalanceDetail) As DBError
    Function SelectAllRecords(ByVal intOpeningBalanceCode As Integer) As DataTable
End Interface
