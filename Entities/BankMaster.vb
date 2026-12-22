<Serializable()> _
Public Class BankMaster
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

    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property


    Private _AccountNo As String
    Public Property AccountNo() As String
        Get
            Return _AccountNo
        End Get
        Set(ByVal Value As String)
            _AccountNo = Value
        End Set
    End Property

    Private _Branch As String
    Public Property Branch() As String
        Get
            Return _Branch
        End Get
        Set(ByVal Value As String)
            _Branch = Value
        End Set
    End Property


    Private _AccountType As String
    Public Property AccountType() As String
        Get
            Return _AccountType
        End Get
        Set(ByVal Value As String)
            _AccountType = Value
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

    Private _WebSite As String
    Public Property WebSite() As String
        Get
            Return _WebSite
        End Get
        Set(ByVal Value As String)
            _WebSite = Value
        End Set
    End Property

    Private _CardSwapPercentage As Double
    Public Property CardSwapPercentage() As Double
        Get
            Return _CardSwapPercentage
        End Get
        Set(ByVal Value As Double)
            _CardSwapPercentage = Value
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

End Class
