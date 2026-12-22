Imports Entities
Public Interface ICouponIssueHeader
    Function InsertRecord(ByVal ent As Entities.CouponIssueHeader, ByVal intCouponIssueAccountCode As Integer, ByVal intCashAccountCode As Integer, ByVal intCouponExpenseAccountCode As Integer) As DBError
    Function UpdateRecord(ByVal ent As Entities.CouponIssueHeader, ByVal intCouponIssueAccountCode As Integer, ByVal intCashAccountCode As Integer, ByVal intCouponExpenseAccountCode As Integer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CouponIssueHeader
    Function SelectAllRecord(ByVal IntYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer
End Interface
