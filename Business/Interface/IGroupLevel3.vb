Public Interface IGroupLevel3
    Function InsertRecord(ByVal ent As Entities.GroupLevel3) As DBError
    ' Function UpdateRecord(ByVal ent As Entities.GroupLevel3) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GroupLevel3
    Function SelectAllRecord(ByVal intGroupLevel2Code As Integer) As DataTable
    Function SelectAllRecordForHelp() As DataTable
End Interface
