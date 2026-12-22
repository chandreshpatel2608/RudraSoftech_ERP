<Serializable()> _
Public Class InvoiceHeader
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _InvoiceNoPrefix As String
    Private _InvoiceNo As Integer
    Private _InvoiceNoSuffix As String
    Private _InvoiceDate As Date
    Private _TrialDate As Date
    Private _DeliveryDate As Date
    Private _CustomerCode As Integer
    Private _GrossAmount As Double
    Private _DiscountAmount As Double
    Private _NetAmount As Double
    Private _Notes As String

    Private _PaymentMode As Integer
    Private _PaymentAmount As Double

    Private _CompanyCode As Integer
    Private _YearCode As Integer

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value
        End Set
    End Property

    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal value As Integer)
            _YearCode = value
        End Set
    End Property

    Public Property InvoiceNoPrefix() As String
        Get
            Return _InvoiceNoPrefix
        End Get
        Set(ByVal value As String)
            _InvoiceNoPrefix = value
        End Set
    End Property

    Public Property InvoiceNo() As Integer
        Get
            Return _InvoiceNo
        End Get
        Set(ByVal value As Integer)
            _InvoiceNo = value
        End Set
    End Property

    Public Property InvoiceNoSuffix() As String
        Get
            Return _InvoiceNoSuffix
        End Get
        Set(ByVal value As String)
            _InvoiceNoSuffix = value
        End Set
    End Property

    Public Property InvoiceDate() As Date
        Get
            Return _InvoiceDate
        End Get
        Set(ByVal value As Date)
            _InvoiceDate = value
        End Set
    End Property

    Public Property TrialDate() As Date
        Get
            Return _TrialDate
        End Get
        Set(ByVal value As Date)
            _TrialDate = value
        End Set
    End Property

    Public Property DeliveryDate() As Date
        Get
            Return _DeliveryDate
        End Get
        Set(ByVal value As Date)
            _DeliveryDate = value
        End Set
    End Property

    Public Property CustomerCode() As Integer
        Get
            Return _CustomerCode
        End Get
        Set(ByVal value As Integer)
            _CustomerCode = value
        End Set
    End Property

    Public Property GrossAmount() As Double
        Get
            Return _GrossAmount
        End Get
        Set(ByVal value As Double)
            _GrossAmount = value
        End Set
    End Property

    Public Property DiscountAmount() As Double
        Get
            Return _DiscountAmount
        End Get
        Set(ByVal value As Double)
            _DiscountAmount = value
        End Set
    End Property

    Public Property NetAmount() As Double
        Get
            Return _NetAmount
        End Get
        Set(ByVal value As Double)
            _NetAmount = value
        End Set
    End Property

    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal value As String)
            _Notes = value
        End Set
    End Property

    Public Property PaymentMode() As Integer
        Get
            Return _PaymentMode
        End Get
        Set(ByVal value As Integer)
            _PaymentMode = value
        End Set
    End Property

    Public Property PaymentAmount() As Double
        Get
            Return _PaymentAmount
        End Get
        Set(ByVal value As Double)
            _PaymentAmount = value
        End Set
    End Property


End Class
