<Serializable()> _
Public Class GeneralAccount
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String

    Private _Address1 As String

    Private _Address2 As String

    Private _CityCode As Integer

    Private _PinCode As String

    Private _PhoneNo As String
    Private _MobileNo As String

    Private _ScheduleCode As Integer

    Private _Notes As String

    Private _IsInternalAccount As Byte
    Private _ChartTypeCode As Integer
    Private _CompanyCode As Integer

    Public Property ChartTypeCode() As Integer
        Get
            Return _ChartTypeCode
        End Get
        Set(ByVal Value As Integer)
            _ChartTypeCode = Value
        End Set
    End Property

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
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

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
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


    Public Property ScheduleCode() As Integer
        Get
            Return _ScheduleCode
        End Get
        Set(ByVal Value As Integer)
            _ScheduleCode = Value
        End Set
    End Property

    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal Value As String)
            _Notes = Value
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

    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal Value As String)
            _MobileNo = Value
        End Set
    End Property

    Public Property IsInternalAccount() As Byte
        Get
            Return _IsInternalAccount
        End Get
        Set(ByVal Value As Byte)
            _IsInternalAccount = Value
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

End Class
