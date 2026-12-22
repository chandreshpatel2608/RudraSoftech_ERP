Imports Entities
Public Interface ISlideShowItem
    Function InsertRecord(ByVal ent As Entities.SlideShowItems) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectAllRecord() As DataTable
End Interface
