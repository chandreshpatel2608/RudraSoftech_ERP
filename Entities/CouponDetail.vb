<Serializable()> _
Public Class CouponDetail
    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _CouponCode As Integer
    Private _IssueStatus As Byte
    Private _CouponAmount As Double

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal Value As Integer)
            _HeaderCode = Value
        End Set
    End Property

    Public Property CouponCode() As Integer
        Get
            Return _CouponCode
        End Get
        Set(ByVal Value As Integer)
            _CouponCode = Value
        End Set
    End Property

    Public Property IssueStatus() As Byte
        Get
            Return _IssueStatus
        End Get
        Set(ByVal Value As Byte)
            _IssueStatus = Value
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
