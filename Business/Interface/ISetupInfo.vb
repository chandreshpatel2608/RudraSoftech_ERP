Imports Entities
Public Interface ISetupInfo
    Function InsertRecord(ByVal ent As Entities.SetupInfo) As DBError
    Function UpdateRecord(ByVal ent As Entities.SetupInfo) As DBError
    Function SelectAllRecord() As DataTable
End Interface
