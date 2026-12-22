Imports Entities
Public Interface IJVDetail
    Function InsertRecord(ByVal HeaderEnt As Entities.JVHeader, ByVal ent As Entities.JVDetail, ByVal btyEntryTypeCode As Byte) As DBError
    Function UpdateAgainstAccountCode(ByVal intHeaderCode As Integer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer, ByVal btyEntryTypeCode As Byte) As DBError
End Interface
