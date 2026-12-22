Imports Entities

Public Interface ICouponHeader
    Function InsertRecord(ByVal ent As Entities.CouponHeader) As DBError
    Function SelectAllRecord(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As DataTable
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CouponHeader
    Function GetDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer
End Interface
