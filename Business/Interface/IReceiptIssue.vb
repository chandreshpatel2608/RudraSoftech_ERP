Imports Entities

Public Interface IReceiptIssue

    Function InsertRecord(ByVal ent As Entities.ReceiptIssue) As DBError
    Function SelectAllRecord(ByVal intUserCode As Integer, ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As DataTable
    Function SelectAllPendingReceipt(ByVal intUserCode As Integer, ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As DataTable
    Function UpdateRecord(ByVal PassCode As Integer, ByVal btyStatus As Byte) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.ReceiptIssue

End Interface
