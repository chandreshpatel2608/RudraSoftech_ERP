Imports Entities
Public Interface IColor
    Function InsertRecord(ByVal ent As Entities.Color) As DBError
    Function UpdateRecord(ByVal ent As Entities.Color) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Color
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
