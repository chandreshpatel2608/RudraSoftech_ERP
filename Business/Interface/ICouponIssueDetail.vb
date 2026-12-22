Imports Entities
Public Interface ICouponIssueDetail
    Function InsertRecord(ByVal ent As Entities.CouponIssueDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.CouponIssueDetail) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal intCode As Integer) As Entities.CouponIssueDetail
    Function SelectAllRecord(ByVal intHeaderCode As Integer) As DataTable

    Function SelectCustomerIssueCoupon(ByVal intCustomerCode As Integer) As DataTable
    Function SelectCustomerWiseCouponAmount(ByVal intCustomerCode As Integer, ByVal intStartCouponCode As Integer, ByVal intEndCouponCode As Integer) As DataTable
End Interface
