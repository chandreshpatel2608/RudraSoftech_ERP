Imports Entities
Public Interface ITransport

    Function InsertRecord(ByVal ent As Entities.Transport) As DBError
    Function UpdateRecord(ByVal ent As Entities.Transport) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Transport
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllTransportForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable

End Interface