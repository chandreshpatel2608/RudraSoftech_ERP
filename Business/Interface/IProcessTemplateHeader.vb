Imports Entities
Public Interface IProcessTemplateHeader
    Function InsertRecord(ByVal ent As Entities.ProcessTemplateHeader) As DBError
    Function UpdateRecord(ByVal ent As Entities.ProcessTemplateHeader) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.ProcessTemplateHeader
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
