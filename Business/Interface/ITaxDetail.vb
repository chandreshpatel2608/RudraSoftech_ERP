Imports Entities
Public Interface ITaxDetail

    Function InsertRecord(ByVal ent As Entities.TaxDetail) As DBError

    Function SelectAllRecordByTaxType(ByVal intTaxCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectLatestTaxRate(ByVal intTaxCode As Integer, ByVal datEffectiveDate As DateTime, ByVal intCompanyCode As Integer) As Double
    Function SelectAllTaxRecords() As DataTable
    Function SelectAllTaxDetailRecords(ByVal intCompanyCode As Integer) As DataTable
    Function GetAsOnDateTaxRate(ByVal EffectiveDate As DateTime, ByVal intCompanyCode As Integer) As DataTable

    Function DeleteRecord(ByVal PassCode As Integer) As DBError
End Interface
