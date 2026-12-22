Imports Entities
Public Interface IHoliday
    Function InsertRecord(ByVal ent As Entities.Holiday) As DBError
    Function UpdateRecord(ByVal ent As Entities.Holiday) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Holiday
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
