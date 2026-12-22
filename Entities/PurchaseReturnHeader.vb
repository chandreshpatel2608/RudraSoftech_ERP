<Serializable()> _
Public Class PurchaseReturnHeader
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


    Private _SupplierCode As Integer
    Public Property SupplierCode() As Integer
        Get
            Return _SupplierCode
        End Get
        Set(ByVal value As Integer)
            _SupplierCode = value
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

    Private _RoundOffAmount As Double
    Public Property RoundOffAmount() As Double
        Get
            Return _RoundOffAmount
        End Get
        Set(ByVal value As Double)
            _RoundOffAmount = value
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


    Private _CalculatedBy As Integer
    Public Property CalculatedBy() As Integer
        Get
            Return _CalculatedBy
        End Get
        Set(ByVal value As Integer)
            _CalculatedBy = value
        End Set
    End Property

    Private _AuthorizedBy As Integer
    Public Property AuthorizedBy() As Integer
        Get
            Return _AuthorizedBy
        End Get
        Set(ByVal value As Integer)
            _AuthorizedBy = value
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

    Private _VatPercentage As Double
    Public Property VatPercentage() As Double
        Get
            Return _VatPercentage
        End Get
        Set(ByVal value As Double)
            _VatPercentage = value
        End Set
    End Property

    Private _AddVatPercentage As Double
    Public Property AddVatPercentage() As Double
        Get
            Return _AddVatPercentage
        End Get
        Set(ByVal value As Double)
            _AddVatPercentage = value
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

    Private _TotalCSTAmount As Double
    Public Property TotalCSTAmount() As Double
        Get
            Return _TotalCSTAmount
        End Get
        Set(ByVal value As Double)
            _TotalCSTAmount = value
        End Set
    End Property

    Private _ReferenceNo As String
    Public Property ReferenceNo() As String
        Get
            Return _ReferenceNo
        End Get
        Set(ByVal value As String)
            _ReferenceNo = value
        End Set
    End Property


End Class

