Imports Entities
Public Interface IStockPoint
    Function InsertRecord(ByVal ent As Entities.StockPoint) As DBError
    Function UpdateRecord(ByVal ent As Entities.StockPoint) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.StockPoint
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
End Interface
