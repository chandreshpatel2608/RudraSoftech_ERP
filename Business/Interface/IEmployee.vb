Imports Entities

Public Interface IEmployee

    Function InsertRecord(ByVal ent As Entities.Employee) As DBError
    Function UpdateRecord(ByVal ent As Entities.Employee) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Employee 
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable 
    Function UpdateEmployeePhoto(ByVal ent As Entities.Employee) As DBError
    Function SelectMaxEmployeeID() As Integer
End Interface

