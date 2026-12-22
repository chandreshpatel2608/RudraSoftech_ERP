Imports Entities
Public Interface ILotNo
    Function InsertRecord(ByVal ent As Entities.LotNo) As DBError
    Function UpdateRecord(ByVal ent As Entities.LotNo) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.LotNo
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
