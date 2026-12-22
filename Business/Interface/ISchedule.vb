Imports Demo.Entities
Public Interface ISchedule
    Function InsertRecord(ByVal ent As Entities.Schedule) As DBError
    Function UpdateRecord(ByVal ent As Entities.Schedule) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Schedule
    Function SelectAllRecord() As DataTable
End Interface
