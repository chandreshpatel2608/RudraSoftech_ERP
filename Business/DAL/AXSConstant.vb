Module AXSConstant

    Public Const AXS_DEFAULT_ERRORCODE As Integer = 0
    Public Const AXS_DEFAULT_ERRORDESC As String = ""

    Public Const AXS_INTERNAL_CODE_MASTER As Byte = 1
    Public Const AXS_INTERNAL_CODE_TRANSACTION As Byte = 2

    Public Enum MasterType
        Customer = 1
        Supplier = 2
        GeneralAccount = 3
        Cash = 4
        Bank = 5
    End Enum

    Public Const AXS_DEBIT As Byte = 0
    Public Const AXS_CREDIT As Byte = 1

#Region "Account Setup Description Code"
    Public Enum AccountSetupDescCode
        PurchaseAccount = 401
        SalesAccount = 402
        VATAccount = 403
        AddTaxAccount = 404
        DiscountAccount = 405
        CCSalesAccount = 406
        AddChargeAccount = 407
        CashAccount = 408
    End Enum
#End Region

End Module
