Imports Entities
Public Interface IProcess
    Function InsertRecord(ByVal ent As Entities.Process) As DBError
    Function UpdateRecord(ByVal ent As Entities.Process) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Process
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
