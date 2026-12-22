<Serializable()> _
Public Class InvoiceDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _ItemCode As Integer
    Private _Rate As Double
    Private _Quantity As Double
    Private _VATPercentage As Integer
    Private _VATAmount As Double
    Private _DiscountPercentage As Integer
    Private _DiscountAmount As Double
    Private _NetRate As Double
    Private _NetAmount As Double

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal value As Integer)
            _HeaderCode = value
        End Set
    End Property

    Public Property ItemCode() As Integer
        Get
            Return _ItemCode
        End Get
        Set(ByVal value As Integer)
            _ItemCode = value
        End Set
    End Property

    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            _Rate = value
        End Set
    End Property

    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property


    Public Property VATPercentage() As Integer
        Get
            Return _VATPercentage
        End Get
        Set(ByVal value As Integer)
            _VATPercentage = value
        End Set
    End Property

    Public Property VATAmount() As Double
        Get
            Return _VATAmount
        End Get
        Set(ByVal value As Double)
            _VATAmount = value
        End Set
    End Property

    Public Property DiscountPercentage() As Integer
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Integer)
            _DiscountPercentage = value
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

    Public Property NetRate() As Double
        Get
            Return _NetRate
        End Get
        Set(ByVal value As Double)
            _NetRate = value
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

End Class
