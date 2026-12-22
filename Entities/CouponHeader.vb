<Serializable()> _
Public Class CouponHeader
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _DocumentDate As DateTime
    Private _DocumentNo As String
    Private _UserCode As Integer
    Private _YearCode As Integer
    Private _CompanyCode As Integer
    Private _FromCouponNo As Integer
    Private _ToCouponNo As Integer
    Private _CouponAmount As Double

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property


    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal Value As DateTime)
            _DocumentDate = Value
        End Set
    End Property

    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal Value As String)
            _DocumentNo = Value
        End Set
    End Property

    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal Value As Integer)
            _UserCode = Value
        End Set
    End Property
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal Value As Integer)
            _YearCode = Value
        End Set
    End Property

    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property

    Public Property FromCouponNo() As Integer
        Get
            Return _FromCouponNo
        End Get
        Set(ByVal Value As Integer)
            _FromCouponNo = Value
        End Set
    End Property

    Public Property ToCouponNo() As Integer
        Get
            Return _ToCouponNo
        End Get
        Set(ByVal Value As Integer)
            _ToCouponNo = Value
        End Set
    End Property

    Public Property CouponAmount() As Double
        Get
            Return _CouponAmount
        End Get
        Set(ByVal Value As Double)
            _CouponAmount = Value
        End Set
    End Property


End Class
