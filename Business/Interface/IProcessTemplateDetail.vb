Imports Entities
Public Interface IProcessTemplateDetail
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function DeleteAllRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.ProcessTemplateDetail) As DBError
    Function SelectAllRecords(ByVal intHeaderCode As Integer) As DataTable
End Interface