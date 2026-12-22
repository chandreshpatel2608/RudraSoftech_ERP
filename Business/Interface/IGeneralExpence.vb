Imports Entities
Public Interface IGeneralExpence
    Function InsertRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.GeneralExpence) As DBError
    Function UpdateRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.GeneralExpence) As DBError
    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.GeneralExpence
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, _
                             ByVal intYearCode As Integer, _
                             ByVal intVoucherTypeCode As Integer) As Integer

    Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError

End Interface
