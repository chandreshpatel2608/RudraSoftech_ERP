Imports Entities

Public Interface IParameterSetup

    Function UpdateRecord(ByVal ent As Entities.ParameterSetup) As DBError
    Function SelectAllRecord() As DataTable
    Function SelectSingleRecord(ByVal ParamterCode As Integer) As Entities.ParameterSetup

End Interface
