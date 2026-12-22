Imports Entities
Public Interface IDesignNo
    Function InsertRecord(ByVal ent As Entities.DesignNo) As DBError
    Function UpdateRecord(ByVal ent As Entities.DesignNo) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.DesignNo
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
