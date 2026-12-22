Imports Entities
Public Interface IIncomeEntry

    Function InsertRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.IncomeEntry) As DBError
    Function UpdateRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.IncomeEntry) As DBError
    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryType As Byte) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.IncomeEntry
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    Function UpdateDocumentNo(ByVal intCode As Integer, ByVal strDocumentNo As String) As DBError

End Interface
