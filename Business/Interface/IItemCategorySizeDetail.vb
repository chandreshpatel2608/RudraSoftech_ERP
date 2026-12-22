Imports Entities
Public Interface IItemCategorySizeDetail
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function DeleteAllRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecord(ByVal ent As Entities.ItemCategorySizeDetail) As DBError
    Function SelectAllRecordsForItemCategory(ByVal intItemCategoryCode As Integer) As DataTable
End Interface
