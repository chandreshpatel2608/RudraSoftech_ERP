Imports Entities
Public Interface Ifollowup

    Function InsertRecord(ByVal ent As Entities.Followup) As DBError
    Function UpdateRecord(ByVal ent As Entities.Followup) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Followup
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllFollowupForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable

End Interface