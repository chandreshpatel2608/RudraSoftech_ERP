Imports Entities
Public Interface IDepartment
    Function InsertRecord(ByVal ent As Entities.Department) As DBError
    Function UpdateRecord(ByVal ent As Entities.Department) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Department
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable
    Function SelectAllRecords() As DataTable
    Function SelectDesignRecord() As DataTable
    Function GetListByName() As DataTable
End Interface
