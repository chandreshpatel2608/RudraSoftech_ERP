Imports Entities
Public Interface IStyle
    Function InsertRecord(ByVal ent As Entities.Style) As DBError
    Function UpdateRecord(ByVal ent As Entities.Style) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Style
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function GetListByName() As DataTable
End Interface
