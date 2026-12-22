Imports Entities
Public Interface IJobOrderDetail
    Function InsertRecord(ByVal ent As Entities.JobOrderDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobOrderDetail) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobOrderDetail
    Function SelectAllRecord(ByVal PassCode As Integer) As DataTable
    Function SelectAllRecordForJobIssue(ByVal PassCode As Integer) As DataTable
    Function SelectAllRecordForSales(ByVal PassCode As Integer) As DataTable
End Interface
