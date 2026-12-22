Imports Entities

Public Interface IItem
    Function InsertRecord(ByVal ent As Entities.Item) As DBError
    Function UpdateRecord(ByVal ent As Entities.Item, Optional ByVal blnCustomItem As Boolean = False) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Item
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As DataTable
    Function SelectAllItemForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer, Optional ByVal blnPurchase As Boolean = False) As DataTable
    Function UpdateBillImage(ByVal ent As Entities.Item) As DBError
    Function CheckItemExist(ByVal intItemCategoryCode As Integer, _
                            ByVal intBrandCode As Integer, _
                            ByVal intStyleCode As Integer, _
                            ByVal intDepartmentcode As Integer, _
                            ByVal IntPatternCode As Integer _
                            ) As Boolean

    Function GetTopSalesRate(ByVal intItemCode As Integer) As Double

End Interface
