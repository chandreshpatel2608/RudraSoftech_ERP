Imports Entities
Public Interface ICustomerGroup
    Function InsertRecord(ByVal ent As Entities.CustomerGroup) As DBError
    Function UpdateRecord(ByVal ent As Entities.CustomerGroup) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CustomerGroup
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
