<Serializable()> _
Public Class Item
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

    Private _ShortName As String
    Public Property ShortName() As String
        Get
            Return _ShortName
        End Get
        Set(ByVal value As String)
            _ShortName = value
        End Set
    End Property

    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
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


    Private _DepartmentCode As Integer
    Public Property DepartmentCode() As Integer
        Get
            Return _DepartmentCode
        End Get
        Set(ByVal value As Integer)
            _DepartmentCode = value
        End Set
    End Property

    Private _BrandCode As Integer
    Public Property BrandCode() As Integer
        Get
            Return _BrandCode
        End Get
        Set(ByVal value As Integer)
            _BrandCode = value
        End Set
    End Property

    Private _ItemCategoryCode As Integer
    Public Property ItemCategoryCode() As Integer
        Get
            Return _ItemCategoryCode
        End Get
        Set(ByVal value As Integer)
            _ItemCategoryCode = value
        End Set
    End Property


    Private _StyleCode As Integer
    Public Property StyleCode() As Integer
        Get
            Return _StyleCode
        End Get
        Set(ByVal value As Integer)
            _StyleCode = value
        End Set
    End Property

    Private _PatternCode As Integer
    Public Property PatternCode() As Integer
        Get
            Return _PatternCode
        End Get
        Set(ByVal value As Integer)
            _PatternCode = value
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

    Private _MinSellQuantity As Double
    Public Property MinSellQuantity() As Double
        Get
            Return _MinSellQuantity
        End Get
        Set(ByVal value As Double)
            _MinSellQuantity = value
        End Set
    End Property

    Private _DefaultMRP As Double
    Public Property DefaultMRP() As Double
        Get
            Return _DefaultMRP
        End Get
        Set(ByVal value As Double)
            _DefaultMRP = value
        End Set
    End Property

    Private _ItemNameGujarati As String
    Public Property ItemNameGujarati() As String
        Get
            Return _ItemNameGujarati
        End Get
        Set(ByVal value As String)
            _ItemNameGujarati = value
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
    Private _BillImage As Byte()
    Public Property BillImage() As Byte()
        Get
            Return _BillImage
        End Get
        Set(ByVal value As Byte())
            _BillImage = value
        End Set
    End Property


End Class
