Imports Entities
Public Interface IPrintAddressLabel
    Function InsertRecord(ByVal ent As Entities.PrintAddressLabel) As DBError
    Function UpdateRecord() As DBError
    Function SelectAllRecord() As DataTable
    Function TruncateTable(ByVal strTableName As String) As DBError
End Interface
