<Serializable()> _
Public Class PurchaseReturnDetail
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

    Private _HeaderCode As Integer
    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal value As Integer)
            _HeaderCode = value
        End Set
    End Property

    Private _PurchaseHeaderCode As Integer
    Public Property PurchaseHeaderCode() As Integer
        Get
            Return _PurchaseHeaderCode
        End Get
        Set(ByVal value As Integer)
            _PurchaseHeaderCode = value
        End Set
    End Property

    Private _PurchaseDetailCode As Integer
    Public Property PurchaseDetailCode() As Integer
        Get
            Return _PurchaseDetailCode
        End Get
        Set(ByVal value As Integer)
            _PurchaseDetailCode = value
        End Set
    End Property


    Private _TagItemCode As Integer
    Public Property TagItemCode() As Integer
        Get
            Return _TagItemCode
        End Get
        Set(ByVal value As Integer)
            _TagItemCode = value
        End Set
    End Property

    Private _Quantity As Double
    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property

    Private _Rate As Double
    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            _Rate = value
        End Set
    End Property

    Private _Amount As Double
    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            _Amount = value
        End Set
    End Property

    Private _ItemCode As Integer
    Public Property ItemCode() As Double
        Get
            Return _ItemCode
        End Get
        Set(ByVal value As Double)
            _ItemCode = value
        End Set
    End Property
    Private _GSTPer As Double
    Public Property GSTPer() As Double
        Get
            Return _GSTPer
        End Get
        Set(ByVal value As Double)
            _GSTPer = value
        End Set
    End Property
    Private _GSTAmount As Double
    Public Property GSTAmount() As Double
        Get
            Return _GSTAmount
        End Get
        Set(ByVal value As Double)
            _GSTAmount = value
        End Set
    End Property
    Private _IGSTPer As Double
    Public Property IGSTPer() As Double
        Get
            Return _IGSTPer
        End Get
        Set(ByVal value As Double)
            _IGSTPer = value
        End Set
    End Property
    Private _IGSTAmount As Double
    Public Property IGSTAmount() As Double
        Get
            Return _IGSTAmount
        End Get
        Set(ByVal value As Double)
            _IGSTAmount = value
        End Set
    End Property
End Class
