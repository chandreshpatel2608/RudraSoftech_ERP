Imports Entities
Public Interface IUDFTemplateDetail
    Function InsertRecord(ByVal ent As Entities.UDFTemplateDetail) As DBError
    'Function UpdateRecord(ByVal ent As Entities.UDFTemplateDetail) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    'Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.UDFTemplate
    Function SelectAllRecord(ByVal intCompanyCode As Integer, ByVal intUDFTemplateCode As Integer) As DataTable
End Interface
