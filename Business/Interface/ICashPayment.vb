Imports Entities
Public Interface ICashPayment
    Function InsertRecord(ByVal btyEntryType As Byte, ByVal intKasarAccount As Integer, ByVal ent As Entities.CashPayment) As DBError
    Function UpdateRecord(ByVal btyEntryType As Byte, ByVal intKasarAccount As Integer, ByVal ent As Entities.CashPayment) As DBError
    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CashPayment
    Function SelectAllRecord(ByVal intYearCode As Integer, _
                             ByVal btyEntryType As Byte, _
                             ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, _
                             ByVal intYearCode As Integer, _
                             ByVal intVoucherTypeCode As Integer) As Integer

    Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError

End Interface
