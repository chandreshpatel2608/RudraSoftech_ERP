Imports Entities

Public Interface ICustomer

    Function InsertRecord(ByVal ent As Entities.Customer) As DBError
    Function UpdateRecord(ByVal ent As Entities.Customer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Customer

    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectItemRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer, ByVal intPartyCodeCode As Integer) As DataTable

    Function UpdateCustomerPhoto(ByVal ent As Entities.Customer) As DBError
    Function SelectMaxCustomerID(ByVal intCompanyCode As Integer) As Integer
End Interface

