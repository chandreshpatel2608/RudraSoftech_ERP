Public Interface IGroupLevel1
    Function InsertRecord(ByVal ent As Entities.GroupLevel1) As DBError
    'Function UpdateRecord(ByVal ent As Entities.GroupLevel1) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    'Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GroupLevel1
    Function SelectAllRecord() As DataTable
End Interface
