<Serializable()> _
Public Class EstimateHeader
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

    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value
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


    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As DateTime)
            _DocumentDate = value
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

    Private _SalesManCode As Integer
    Public Property SalesManCode() As Integer
        Get
            Return _SalesManCode
        End Get
        Set(ByVal value As Integer)
            _SalesManCode = value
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

    Private _DiscountAmount As Double
    Public Property DiscountAmount() As Double
        Get
            Return _DiscountAmount
        End Get
        Set(ByVal value As Double)
            _DiscountAmount = value
        End Set
    End Property

    '
    Private _DiscountPercentage As Double
    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
            _DiscountPercentage = value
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

    Private _CustomerName As String
    Public Property CustomerName() As String
        Get
            Return _CustomerName
        End Get
        Set(ByVal value As String)
            _CustomerName = value
        End Set
    End Property

    Private _Address1 As String
    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property


    Private _Address2 As String
    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
        End Set
    End Property

    Private _CityName As String
    Public Property CityName() As String
        Get
            Return _CityName
        End Get
        Set(ByVal value As String)
            _CityName = value
        End Set
    End Property

    Private _AgentCode As Integer
    Public Property AgentCode() As Integer
        Get
            Return _AgentCode
        End Get
        Set(ByVal value As Integer)
            _AgentCode = value
        End Set
    End Property
    Private _SGSTPercentage As Double
    Public Property SGSTPercentage() As Double
        Get
            Return _SGSTPercentage
        End Get
        Set(ByVal value As Double)
            _SGSTPercentage = value
        End Set
    End Property
    Private _CGSTPercentage As Double
    Public Property CGSTPercentage() As Double
        Get
            Return _CGSTPercentage
        End Get
        Set(ByVal value As Double)
            _CGSTPercentage = value
        End Set
    End Property
    Private _SGST As Double
    Public Property SGST() As Double
        Get
            Return _SGST
        End Get
        Set(ByVal value As Double)
            _SGST = value
        End Set
    End Property
    Private _CGST As Double
    Public Property CGST() As Double
        Get
            Return _CGST
        End Get
        Set(ByVal value As Double)
            _CGST = value
        End Set
    End Property
End Class
