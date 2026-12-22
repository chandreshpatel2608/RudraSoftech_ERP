Imports Demo.Entities

Interface ISingleTableOperation

    ReadOnly Property TableName() As String
    Function InsertRecord(ByVal params() As AccessParameter) As Integer
    Function UpdateRecord(ByVal params() As AccessParameter, ByVal cmdWhere As String) As Integer
    Function DeleteRecord(ByVal cmdWhere As String) As Integer
    Function SelectRecord(ByVal params As SQLSelect) As DataTable

End Interface
