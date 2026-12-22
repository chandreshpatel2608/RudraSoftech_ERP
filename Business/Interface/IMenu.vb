Imports Entities
Public Interface IMenu
    
    Function SelectAllRecord() As DataTable
    Function SelectByUserCode(ByVal UserCode As Integer) As DataTable
    Function InsertUserMenuRecords(ByVal UserCode As Integer, ByVal strMenuCode As String) As DBError
    Function UpdateMenuStatus(ByVal intMenuID As Integer, ByVal btyStatus As Byte) As DBError

End Interface
