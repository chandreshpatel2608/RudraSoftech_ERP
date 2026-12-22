<Serializable()> _
Public Class SalesReturnHeader
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Private _VoucherTypeCode As Integer
    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal value As Integer)
            _VoucherTypeCode = value
        End Set
    End Property

    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As DateTime)
            _DocumentDate = value
        End Set
    End Property

    Private _DocumentNoPrefix As String
    Public Property DocumentNoPrefix() As String
        Get
            Return _DocumentNoPrefix
        End Get
        Set(ByVal value As String)
            _DocumentNoPrefix = value
        End Set
    End Property

    Private _DocumentNo As String

    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal value As String)
            _DocumentNo = value
        End Set
    End Property


    Private _DocumentNoSufix As String
    Public Property DocumentNoSufix() As String
        Get
            Return _DocumentNoSufix
        End Get
        Set(ByVal value As String)
            _DocumentNoSufix = value
        End Set
    End Property

    Private _CustomerCityCode As Integer
    Public Property CustomerCityCode() As Integer
        Get
            Return _CustomerCityCode
        End Get
        Set(ByVal value As Integer)
            _CustomerCityCode = value
        End Set
    End Property

    Private _CustomerCode As Integer
    Public Property CustomerCode() As Integer
        Get
            Return _CustomerCode
        End Get
        Set(ByVal value As Integer)
            _CustomerCode = value
        End Set
    End Property

    Private _GrossAmount As Double
    Public Property GrossAmount() As Double
        Get
            Return _GrossAmount
        End Get
        Set(ByVal value As Double)
            _GrossAmount = value
        End Set
    End Property

    Private _VATAmount As Double
    Public Property VATAmount() As Double
        Get
            Return _VATAmount
        End Get
        Set(ByVal value As Double)
            _VATAmount = value
        End Set
    End Property

    Private _AdditionalVAT As Double
    Public Property AdditionalVAT() As Double
        Get
            Return _AdditionalVAT
        End Get
        Set(ByVal value As Double)
            _AdditionalVAT = value
        End Set
    End Property

    Private _VATPercentage As Double
    Public Property VATPercentage() As Double
        Get
            Return _VATPercentage
        End Get
        Set(ByVal value As Double)
            _VATPercentage = value
        End Set
    End Property

    Private _AddVATPercentage As Double
    Public Property AddVATPercentage() As Double
        Get
            Return _AddVATPercentage
        End Get
        Set(ByVal value As Double)
            _AddVATPercentage = value
        End Set
    End Property
    Private _CSTPercentage As Double
    Public Property CSTPercentage() As Double
        Get
            Return _CSTPercentage
        End Get
        Set(ByVal value As Double)
            _CSTPercentage = value
        End Set
    End Property

    Private _CSTAmount As Double
    Public Property CSTAmount() As Double
        Get
            Return _CSTAmount
        End Get
        Set(ByVal value As Double)
            _CSTAmount = value
        End Set
    End Property
    Private _TotalVatAmount As Double
    Public Property TotalVatAmount() As Double
        Get
            Return _TotalVatAmount
        End Get
        Set(ByVal value As Double)
            _TotalVatAmount = value
        End Set
    End Property

    Private _TotalAddVatAmount As Double
    Public Property TotalAddVatAmount() As Double
        Get
            Return _TotalAddVatAmount
        End Get
        Set(ByVal value As Double)
            _TotalAddVatAmount = value
        End Set
    End Property

    Private _ReturnCharges As Double
    Public Property ReturnCharges() As Double
        Get
            Return _ReturnCharges
        End Get
        Set(ByVal value As Double)
            _ReturnCharges = value
        End Set
    End Property

    Private _NetAmount As Double
    Public Property NetAmount() As Double
        Get
            Return _NetAmount
        End Get
        Set(ByVal value As Double)
            _NetAmount = value
        End Set
    End Property

    Private _Notes As String
    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal value As String)
            _Notes = value
        End Set
    End Property

    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value
        End Set
    End Property

    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value
        End Set
    End Property

    Private _YearCode As Integer
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal value As Integer)
            _YearCode = value
        End Set
    End Property

    Private _DiscountAmount As Double
    Public Property DiscountAmount() As Double
        Get
            Return _DiscountAmount
        End Get
        Set(ByVal value As Double)
            _DiscountAmount = value
        End Set
    End Property

    Private _RoundOffAmount As Double
    Public Property RoundOffAmount() As Double
        Get
            Return _RoundOffAmount
        End Get
        Set(ByVal value As Double)
            _RoundOffAmount = value
        End Set
    End Property

    'Private _CashPayAmount As Double
    'Public Property CashPayAmount() As Double
    '    Get
    '        Return _CashPayAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _CashPayAmount = value
    '    End Set
    'End Property

    'Private _BankPayAmount As Double
    'Public Property BankPayAmount() As Double
    '    Get
    '        Return _BankPayAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _BankPayAmount = value
    '    End Set
    'End Property

    'Private _OutStandingAmount As Double
    'Public Property OutStandingAmount() As Double
    '    Get
    '        Return _OutStandingAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _OutStandingAmount = value
    '    End Set
    'End Property

    Private _SalesType As Byte
    Public Property SalesType() As Byte
        Get
            Return _SalesType
        End Get
        Set(ByVal value As Byte)
            _SalesType = value
        End Set
    End Property

End Class