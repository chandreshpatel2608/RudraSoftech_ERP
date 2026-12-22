Imports Entities
Public Interface IAgent

    Function InsertRecord(ByVal ent As Entities.Agent) As DBError
    Function UpdateRecord(ByVal ent As Entities.Agent) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Agent
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllAgentForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable

End Interface
