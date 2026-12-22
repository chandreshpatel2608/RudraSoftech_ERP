Public Interface IGetRecordSet
    Function OpenRecordSet(ByVal strSql As String) As DataTable
    Function TruncateTable(ByVal strTableName As String) As DBError
    Function TruncatetmpSupplierGroupTable() As DBError
    Function InsertTmpCity(ByVal CityCode As Integer) As DBError
    Function InsertTmpSupplierGroup(ByVal SupplierGroupCode As Integer) As DBError
    Function InsertTmpCustomer(ByVal CustomerCode As Integer) As DBError
    Function PriceUpdate(ByVal ItemCode As String, ByVal Rate As Decimal, ByVal PartyCode As Integer) As DBError
End Interface
