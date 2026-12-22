Imports Entities
Public Interface IJobOutItemIssueDetail
    Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.JobOutItemIssueDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobOutItemIssueDetail) As DBError
    Function SelectAllRecords(ByVal intHeaderCode As Integer) As DataTable
    Function SelectAllPendingRecords(ByVal intHeaderCode As Integer) As DataTable
End Interface
