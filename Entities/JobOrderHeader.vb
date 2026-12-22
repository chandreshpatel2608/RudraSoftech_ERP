<Serializable()> _
Public Class JobOrderHeader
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

    Private _AgentCode As Integer
    Public Property AgentCode() As Integer
        Get
            Return _AgentCode
        End Get
        Set(ByVal value As Integer)
            _AgentCode = value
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

    Private _DiscountPercentage As Double
    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
            _DiscountPercentage = value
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

    Private _EntryTime As DateTime
    Public Property EntryTime() As DateTime
        Get
            Return _EntryTime
        End Get
        Set(ByVal value As DateTime)
            _EntryTime = value
        End Set
    End Property

    Private _GenerateSalesBill As Byte
    Public Property GenerateSalesBill() As Byte
        Get
            Return _GenerateSalesBill
        End Get
        Set(ByVal value As Byte)
            _GenerateSalesBill = value
        End Set
    End Property

    Private _BillImage As Byte()
    Public Property BillImage() As Byte()
        Get
            Return _BillImage
        End Get
        Set(ByVal value As Byte())
            _BillImage = value
        End Set
    End Property

    Private _OrderReceivedUserCode As Integer
    Public Property OrderReceivedUserCode() As Integer
        Get
            Return _OrderReceivedUserCode
        End Get
        Set(ByVal value As Integer)
            _OrderReceivedUserCode = value
        End Set
    End Property

    Private _DeliveryDate As DateTime
    Public Property DeliveryDate() As DateTime
        Get
            Return _DeliveryDate
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDate = value
        End Set
    End Property

    Private _WorkerCode As Integer
    Public Property WorkerCode() As Integer
        Get
            Return _WorkerCode
        End Get
        Set(ByVal value As Integer)
            _WorkerCode = value
        End Set
    End Property

End Class
