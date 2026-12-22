<Serializable()> _
Public Class EstimateDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _TagItemCode As Integer
    Private _Quantity As Double

    Private _Rate As Double
    Private _VATPercentage As Double
    Private _VATAmount As Double
    Private _AddVATPercentage As Double
    Private _AddVATAmount As Double
    Private _Amount As Double

    Private _DiscountPercentage As Double
    Private _DiscountAmount As Double
    Private _NetRate As Double
    Private _ItemCode As Integer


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

    Public Property TagItemCode() As Integer
        Get
            Return _TagItemCode
        End Get
        Set(ByVal value As Integer)
            _TagItemCode = value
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


    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            _Rate = value
        End Set
    End Property


    Public Property VATPercentage() As Double
        Get
            Return _VATPercentage
        End Get
        Set(ByVal value As Double)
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


    Public Property AddVATPercentage() As Double
        Get
            Return _AddVATPercentage
        End Get
        Set(ByVal value As Double)
            _AddVATPercentage = value
        End Set
    End Property

    Public Property AddVATAmount() As Double
        Get
            Return _AddVATAmount
        End Get
        Set(ByVal value As Double)
            _AddVATAmount = value
        End Set
    End Property

    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            _Amount = value
        End Set
    End Property

    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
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

    Public Property ItemCode() As Integer
        Get
            Return _ItemCode
        End Get
        Set(ByVal value As Integer)
            _ItemCode = value
        End Set
    End Property

End Class
