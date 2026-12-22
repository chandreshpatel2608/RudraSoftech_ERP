Imports Entities

Public Interface ICouponDetail
    Function InsertRecord(ByVal ent As Entities.CouponDetail) As DBError
    Function SelectAllRecord(ByVal intHeaderCode As Integer) As DataTable
    Function SelectAllRecordForIssue() As DataTable

    Function SelectRecordsBetweenCouponCode(ByVal intStartCouponCode As Integer, ByVal intEndCouponCode As Integer) As DataTable

End Interface
