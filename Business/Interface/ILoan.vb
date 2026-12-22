Imports Entities
Public Interface ILoan
    Function InsertRecord(ByVal ent As Entities.Loan) As DBError
    Function UpdateRecord(ByVal ent As Entities.Loan) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Loan
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxLoanID() As Integer
End Interface
