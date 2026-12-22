Imports Entities
Public Interface IGeneralAccount
    Function InsertRecord(ByVal ent As Entities.GeneralAccount) As DBError
    Function UpdateRecord(ByVal ent As Entities.GeneralAccount) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GeneralAccount
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllInternalAccountsRecord() As DataTable
End Interface
