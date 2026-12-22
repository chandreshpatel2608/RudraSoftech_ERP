Public Interface ICostEncryptMethod

    Function UpdateRecord(ByVal Num1 As String, _
                          ByVal Num2 As String, _
                          ByVal Num3 As String, _
                          ByVal Num4 As String, _
                          ByVal Num5 As String, _
                          ByVal Num6 As String, _
                          ByVal Num7 As String, _
                          ByVal Num8 As String, _
                          ByVal Num9 As String, _
                          ByVal Num0 As String _
                          ) As DBError

    Function SelectAllRecord() As Entities.CostEncryptMethod
    'Function SelectSingleRecord(ByVal CompanyCode As Integer, ByVal VoucherTypeCode As Integer) As Entities.VoucherType

End Interface
