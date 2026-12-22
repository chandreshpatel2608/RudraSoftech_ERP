Imports Entities
Public Interface IPayrollDesignation
    Function InsertRecord(ByVal ent As Entities.PayrollDesignation) As DBError
    Function UpdateRecord(ByVal ent As Entities.PayrollDesignation) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PayrollDesignation
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
