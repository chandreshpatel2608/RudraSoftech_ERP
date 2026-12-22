Imports Entities
Public Interface IWorker
    Function InsertRecord(ByVal ent As Entities.Worker) As DBError
    Function UpdateRecord(ByVal ent As Entities.Worker) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Worker
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxCode() As Integer
End Interface
