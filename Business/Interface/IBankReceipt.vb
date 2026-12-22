Imports Entities
Public Interface IBankReceipt

    Function InsertRecord(ByVal ent As Entities.BankReceipt, ByVal intBankChargesAccount As Integer, ByVal intKasarAccount As Integer) As DBError
    Function UpdateRecord(ByVal ent As Entities.BankReceipt, ByVal intBankChargesAccount As Integer, ByVal intKasarAccount As Integer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.BankReceipt
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer

    Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError

End Interface
