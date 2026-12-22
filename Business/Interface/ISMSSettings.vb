Imports Entities
Public Interface ISMSSettings
    Function UpdateRecord(ByVal ent As Entities.SMSSettings) As DBError
    Function SelectAllRecord() As DataTable
    Function SelectSingleRecord(ByVal SMSCode As Integer) As Entities.SMSSettings
End Interface
