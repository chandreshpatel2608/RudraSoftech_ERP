Imports Entities
Public Interface IBankMaster
    Function InsertRecord(ByVal ent As Entities.BankMaster) As DBError
    Function UpdateRecord(ByVal ent As Entities.BankMaster) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.BankMaster
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectBankDetailsByName(ByVal strName As String) As Entities.BankMaster
End Interface
