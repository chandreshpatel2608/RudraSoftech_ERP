Imports Entities
Public Interface IShift
    Function InsertRecord(ByVal ent As Entities.Shift) As DBError
    Function UpdateRecord(ByVal ent As Entities.Shift) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Shift
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
