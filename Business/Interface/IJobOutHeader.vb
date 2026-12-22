Imports Entities
Public Interface IJobOutHeader

    Function InsertRecord(ByVal ent As Entities.JobOutHeader) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobOutHeader) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobOutHeader
    Function SelectAllRecord(ByVal EntryType As Byte) As DataTable
    Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    Function PrintBill(ByVal Code As Integer) As DataTable

    Function SelectWorkerWisePendingRecords(ByVal btyEntryType As Byte, ByVal intWorkerCode As Integer, ByVal intCompanyCode As Integer) As DataTable

    Function GetNotIssuedPurchaseBill(ByVal btyEntryType As Byte, ByVal intYearCode As Integer) As DataTable

End Interface
