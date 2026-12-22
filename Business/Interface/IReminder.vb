Imports Entities
Public Interface IReminder
    Function InsertRecord(ByVal ent As Entities.Reminder) As DBError
    Function UpdateRecord(ByVal ent As Entities.Reminder) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Reminder
    Function SelectAllRecord() As DataTable
End Interface
