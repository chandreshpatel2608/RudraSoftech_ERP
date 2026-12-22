Imports Demo.Entities
Public Interface IInvoiceHeader
    Function SelectMaxCode() As Integer
    Function SelectMaxInvoiceNo(ByVal ent As Entities.InvoiceHeader, ByVal intYearCode As Integer) As Integer
    Function InsertRecord(ByVal ent As Entities.InvoiceHeader) As Boolean
    Function UpdateRecord(ByVal ent As Entities.InvoiceHeader) As Boolean
    Function DeleteRecord(ByVal PassCode As Integer) As Boolean
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.InvoiceHeader
    Function SelectAllRecord() As DataTable
    Function GetRecordSet(Optional ByVal strWhere As String = "") As DataTable
    Function OpenRecordSet(ByVal strSql As String) As DataTable
End Interface
