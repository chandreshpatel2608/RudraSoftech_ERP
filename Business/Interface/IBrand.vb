Imports Entities
Public Interface IBrand
    Function InsertRecord(ByVal ent As Entities.Brand) As DBError
    Function UpdateRecord(ByVal ent As Entities.Brand) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Brand
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function GetListByName() As DataTable
End Interface
