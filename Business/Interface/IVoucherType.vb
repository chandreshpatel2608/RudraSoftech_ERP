Imports Entities
Public Interface IVoucherType

    Function UpdateRecord(ByVal ent As Entities.VoucherType) As DBError
    Function SelectAllRecord(ByVal CompanyCode As Integer) As DataTable
    Function SelectSingleRecord(ByVal CompanyCode As Integer, ByVal VoucherTypeCode As Integer) As Entities.VoucherType
    Function SelectLegalVoucherType(ByVal CompanyCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime) As DataTable
    Function SelectOtherVoucherType(ByVal CompanyCode As Integer) As DataTable
End Interface
