Imports Demo.Entities
Public Interface IInvoiceDetail
    Function InsertRecord(ByVal ent As Entities.InvoiceDetail) As Boolean
    Function UpdateRecord(ByVal ent As Entities.InvoiceDetail) As Boolean
    Function DeleteRecord(ByVal PassCode As Integer) As Boolean
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.InvoiceDetail
    Function SelectAllRecord(Optional ByVal strWhere As String = "") As DataTable
End Interface
