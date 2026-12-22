Imports Entities
Public Interface IState
    Function InsertRecord(ByVal ent As Entities.State) As DBError
    Function UpdateRecord(ByVal ent As Entities.State) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.State
    Function SelectAllRecord() As DataTable
End Interface
