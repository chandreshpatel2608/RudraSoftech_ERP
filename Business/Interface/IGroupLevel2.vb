Public Interface IGroupLevel2
    Function InsertRecord(ByVal ent As Entities.GroupLevel2) As DBError
    'Function UpdateRecord(ByVal ent As Entities.GroupLevel2) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    'Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GroupLevel2
    Function SelectAllRecord(ByVal intGroupLevel1Code As Integer) As DataTable
End Interface
