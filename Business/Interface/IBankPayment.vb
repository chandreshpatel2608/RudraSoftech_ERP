Imports Entities

Public Interface IBankPayment

    Function InsertRecord(ByVal ent As Entities.BankPayment, ByVal intBankChargesAccount As Integer, ByVal intBadDebtsAccount As Integer) As DBError
    Function UpdateRecord(ByVal ent As Entities.BankPayment, ByVal intBankChargesAccount As Integer, ByVal intBadDebtsAccount As Integer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.BankPayment
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer

    Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError


End Interface
