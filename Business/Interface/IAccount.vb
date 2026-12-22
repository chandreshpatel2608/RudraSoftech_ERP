Imports Entities
Public Interface IAccount

    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllARAPAccounts(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectInternalAccount(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllCustomerSupplierGeneralAccount(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllRecordsForAttendance(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectCashBankAccount(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable

    Function SelectAccountsWithNetLedger(ByVal intYearCode As Integer, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAccountsWithNetLedgerForAccountInquiry(ByVal intYearCode As Integer, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable

    Function SelectMasterTypeWiseRecord(ByVal strMasterType As Byte) As DataTable
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Account

    Function AccountBalanceLegal(ByVal intCustomerCode As Integer, ByVal intYearCode As Integer, ByVal datAsOnDate As DateTime, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function AccountBalanceIllegal(ByVal intCustomerCode As Integer, ByVal intYearCode As Integer, ByVal datAsOnDate As DateTime, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function AccountBalanceBoth(ByVal intAccountCode As Integer, ByVal intYearCode As Integer, ByVal datAsOnDate As DateTime, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable

    Function PrintLedgerJV(ByVal intHeaderCode As Integer, ByVal btyEntryType As Byte) As DataTable


End Interface
