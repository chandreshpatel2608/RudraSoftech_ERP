Imports Entities
Public Interface ISalesMan
    Function InsertRecord(ByVal ent As Entities.Salesman) As DBError
    Function UpdateRecord(ByVal ent As Entities.Salesman) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Salesman
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxSalesManCode() As Integer
End Interface
