<Serializable()> _
Public Class Salesman
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property

    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    Private _Address1 As String
    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal Value As String)
            _Address1 = Value
        End Set
    End Property

    Private _Address2 As String
    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal Value As String)
            _Address2 = Value
        End Set
    End Property


    Private _CityCode As Integer
    Public Property CityCode() As Integer
        Get
            Return _CityCode
        End Get
        Set(ByVal Value As Integer)
            _CityCode = Value
        End Set
    End Property

    Private _PinCode As String
    Public Property PinCode() As String
        Get
            Return _PinCode
        End Get
        Set(ByVal Value As String)
            _PinCode = Value
        End Set
    End Property

    Private _PhoneNo As String
    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal Value As String)
            _PhoneNo = Value
        End Set
    End Property

    Private _MobileNo As String
    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal Value As String)
            _MobileNo = Value
        End Set
    End Property

    Private _EmailID As String
    Public Property EmailID() As String
        Get
            Return _EmailID
        End Get
        Set(ByVal Value As String)
            _EmailID = Value
        End Set
    End Property

    Private _Commission As Double
    Public Property Commission() As Double
        Get
            Return _Commission
        End Get
        Set(ByVal Value As Double)
            _Commission = Value
        End Set
    End Property

    Private _CommissionOn As Byte
    Public Property CommissionOn() As Byte
        Get
            Return _CommissionOn
        End Get
        Set(ByVal Value As Byte)
            _CommissionOn = Value
        End Set
    End Property

    Private _SalesManCode As String
    Public Property SalesManCode() As String
        Get
            Return _SalesManCode
        End Get
        Set(ByVal Value As String)
            _SalesManCode = Value
        End Set
    End Property

    Private _SalesManCodePrefix As String
    Public Property SalesManCodePrefix() As String
        Get
            Return _SalesManCodePrefix
        End Get
        Set(ByVal Value As String)
            _SalesManCodePrefix = Value
        End Set
    End Property

    Private _SalesManCodeSufix As String
    Public Property SalesManCodeSufix() As String
        Get
            Return _SalesManCodeSufix
        End Get
        Set(ByVal Value As String)
            _SalesManCodeSufix = Value
        End Set
    End Property

    Private _MonthlyTarget As Double
    Public Property MonthlyTarget() As Double
        Get
            Return _MonthlyTarget
        End Get
        Set(ByVal Value As Double)
            _MonthlyTarget = Value
        End Set
    End Property

End Class
