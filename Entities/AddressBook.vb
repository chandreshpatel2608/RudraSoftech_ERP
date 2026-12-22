<Serializable()> _
Public Class AddressBook
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _Address1 As String
    Private _Address2 As String
    Private _CityCode As Integer
    Private _PinCode As String
    Private _MobileNo As String
    Private _PhoneNo As String
    Private _EmailID As String
    Private _WebSite As String

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal Value As String)
            _Address1 = Value
        End Set
    End Property

    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal Value As String)
            _Address2 = Value
        End Set
    End Property

    Public Property CityCode() As Integer
        Get
            Return _CityCode
        End Get
        Set(ByVal Value As Integer)
            _CityCode = Value
        End Set
    End Property


    Public Property PinCode() As String
        Get
            Return _PinCode
        End Get
        Set(ByVal Value As String)
            _PinCode = Value
        End Set
    End Property

    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal Value As String)
            _MobileNo = Value
        End Set
    End Property

    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal Value As String)
            _PhoneNo = Value
        End Set
    End Property

    Public Property EmailID() As String
        Get
            Return _EmailID
        End Get
        Set(ByVal Value As String)
            _EmailID = Value
        End Set
    End Property

    Public Property WebSite() As String
        Get
            Return _WebSite
        End Get
        Set(ByVal Value As String)
            _WebSite = Value
        End Set
    End Property

End Class
