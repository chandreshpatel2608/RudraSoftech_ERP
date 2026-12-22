Imports Entities
Public Interface IJVHeader

    Function InsertRecord(ByVal ent As Entities.JVHeader) As DBError
    Function UpdateRecord(ByVal ent As Entities.JVHeader) As DBError
    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As DataTable
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer

    Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError

End Interface
