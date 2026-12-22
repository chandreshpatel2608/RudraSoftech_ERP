Imports Entities

Public Interface IJobInHeader

    Function InsertRecord(ByVal ent As Entities.JobInHeader, ByVal intCashLedgerAccount As Integer, ByVal intProductionLedgerAccount As Integer) As DBError
    Function UpdateRecord(ByVal ent As Entities.JobInHeader, ByVal intCashLedgerAccount As Integer, ByVal intProductionLedgerAccount As Integer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobInHeader
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal EntryType As Byte) As DataTable
    Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer
    Function PrintBill(ByVal Code As Integer) As DataTable
End Interface
