<Serializable()> _
Public Class Account

    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _ScheduleCode As Integer
    Private _MasterTypeCode As Integer
    Private _IsInternalAccount As Byte
    Private _NameGujarati As String
    Private _CityCode As Integer
    Private _ChartTypeCode As Integer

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

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    Public Property NameGujarati() As String
        Get
            Return _NameGujarati
        End Get
        Set(ByVal Value As String)
            _NameGujarati = Value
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


    Public Property ScheduleCode() As Integer
        Get
            Return _ScheduleCode
        End Get
        Set(ByVal Value As Integer)
            _ScheduleCode = Value
        End Set
    End Property

    Public Property MasterTypeCode() As Integer
        Get
            Return _MasterTypeCode
        End Get
        Set(ByVal Value As Integer)
            _MasterTypeCode = Value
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


End Class
