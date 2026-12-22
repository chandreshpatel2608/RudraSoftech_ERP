Imports Entities
Public Interface ISalary
    Function InsertRecord(ByVal ent As Entities.Salary) As DBError
    Function UpdateRecord(ByVal ent As Entities.Salary) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Salary
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
