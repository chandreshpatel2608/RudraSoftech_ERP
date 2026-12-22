<Serializable()> _
Public Class PurchaseHeader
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

    Private _DocumentDate As Date
    Public Property DocumentDate() As Date
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As Date)
            _DocumentDate = value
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

    Private _ChallanNo As String
    Public Property ChallanNo() As String
        Get
            Return _ChallanNo
        End Get
        Set(ByVal value As String)
            _ChallanNo = value
        End Set
    End Property

    Private _DueDate As Date
    Public Property DueDate() As Date
        Get
            Return _DueDate
        End Get
        Set(ByVal value As Date)
            _DueDate = value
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

    Private _AdditionalVATAmount As Double
    Public Property AdditionalVATAmount() As Double
        Get
            Return _AdditionalVATAmount
        End Get
        Set(ByVal value As Double)
            _AdditionalVATAmount = value
        End Set
    End Property


    Private _AdditionalCharges As Double
    Public Property AdditionalCharges() As Double
        Get
            Return _AdditionalCharges
        End Get
        Set(ByVal value As Double)
            _AdditionalCharges = value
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

 

    Private _Discount As Double
    Public Property Discount() As Double
        Get
            Return _Discount
        End Get
        Set(ByVal value As Double)
            _Discount = value
        End Set
    End Property


    Private _RoundOff As Double
    Public Property RoundOff() As Double
        Get
            Return _RoundOff
        End Get
        Set(ByVal value As Double)
            _RoundOff = value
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


    Private _TransportCode As Integer
    Public Property TransportCode() As Integer
        Get
            Return _TransportCode
        End Get
        Set(ByVal value As Integer)
            _TransportCode = value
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

    Private _PurchaseType As Byte
    Public Property PurchaseType() As Byte
        Get
            Return _PurchaseType
        End Get
        Set(ByVal value As Byte)
            _PurchaseType = value
        End Set
    End Property
    Private _InvoiceType As Byte
    Public Property InvoiceType() As Byte
        Get
            Return _InvoiceType
        End Get
        Set(ByVal value As Byte)
            _InvoiceType = value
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

    Private _DiscountPercentage As Double
    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
            _DiscountPercentage = value
        End Set
    End Property

    Private _ExciseAmount As Double
    Public Property ExciseAmount() As Double
        Get
            Return _ExciseAmount
        End Get
        Set(ByVal value As Double)
            _ExciseAmount = value
        End Set
    End Property

    Private _EducationCessAmount As Double
    Public Property EducationCessAmount() As Double
        Get
            Return _EducationCessAmount
        End Get
        Set(ByVal value As Double)
            _EducationCessAmount = value
        End Set
    End Property

    Private _HigherEducationCessAmount As Double
    Public Property HigherEducationCessAmount() As Double
        Get
            Return _HigherEducationCessAmount
        End Get
        Set(ByVal value As Double)
            _HigherEducationCessAmount = value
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

    Private _BillNo As String
    Public Property BillNo() As String
        Get
            Return _BillNo
        End Get
        Set(ByVal value As String)
            _BillNo = value
        End Set
    End Property


End Class