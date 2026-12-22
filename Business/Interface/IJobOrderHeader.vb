Imports Entities
Public Interface IJobOrderHeader
    Function InsertRecord(ByVal ent As Entities.JobOrderHeader) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobOrderHeader) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobOrderHeader
    Function SelectAllRecord(ByVal btyEntryType As Byte, ByVal IntYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllRecordForJobIssue(ByVal intCompanyCode As Integer) As DataTable

    Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer
    Function PrintJobOrder(ByVal PassCode As String) As DataTable
    Function SelectCustomerWisePendingJobOrderForSales(ByVal intCustomerCode As Integer, ByVal intCompanyCode As Integer) As DataTable

    Function UpdateBillImage(ByVal ent As Entities.JobOrderHeader) As DBError

End Interface
