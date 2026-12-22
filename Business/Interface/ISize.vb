Imports Entities
Public Interface ISize
    Function InsertRecord(ByVal ent As Entities.Size) As DBError
    Function UpdateRecord(ByVal ent As Entities.Size) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Size
    Function SelectNextSize(ByVal PassCode As Integer) As Entities.Size
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
