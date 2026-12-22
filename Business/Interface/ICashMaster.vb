Imports Entities
Public Interface ICashMaster
    Function InsertRecord(ByVal ent As Entities.CashMaster) As DBError
    Function UpdateRecord(ByVal ent As Entities.CashMaster) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CashMaster
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
