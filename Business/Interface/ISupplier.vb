Imports Entities
Public Interface ISupplier
    Function CheckNameExist(ByVal intCode As Integer, ByVal strName As String) As DBError
    Function InsertRecord(ByVal ent As Entities.Supplier) As DBError
    Function UpdateRecord(ByVal ent As Entities.Supplier) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Supplier
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectRecordForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectCityWiseSupplierForHelp(ByVal IntCityCode As Integer) As DataTable
    Function SelectMaxSupplierCode() As Integer
End Interface
