Imports Entities
Public Interface IItemCategoryTaxDetail
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.ItemCategoryTaxDetail) As DBError
    Function SelectAllRecordsForItemCategory(ByVal intItemCategoryCode As Integer) As DataTable
    Function GetAsOnDateTaxRate(ByVal intTaxCode As Integer, ByVal intItemCategoryCode As Integer, ByVal EffectiveDate As DateTime) As Double
End Interface
