Imports Entities
Public Interface IJobInNewItemDetail
    Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.JobInNewItemDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobInNewItemDetail) As DBError
    Function SelectAllRecords(ByVal intHeaderCode As Integer) As DataTable
End Interface
