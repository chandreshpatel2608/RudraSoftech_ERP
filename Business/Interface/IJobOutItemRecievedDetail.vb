Imports Entities
Public Interface IJobOutItemRecievedDetail
    Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.JobOutItemRecievedDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobOutItemRecievedDetail) As DBError
    Function SelectAllRecords(ByVal intHeaderCode As Integer) As DataTable
End Interface
