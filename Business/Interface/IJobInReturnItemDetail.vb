Imports Entities
Public Interface IJobInReturnItemDetail
    Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.JobInReturnItemDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobInReturnItemDetail) As DBError
    Function SelectAllRecords(ByVal intHeaderCode As Integer) As DataTable
End Interface
