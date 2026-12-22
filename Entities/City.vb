<Serializable()> _
Public Class City
    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _Name As String
    Private _StateCode As Integer
    Private _STDCode As String
    Private _DistrictCode As String
    Private _PinCode As String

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

    Public Property StateCode() As Integer
        Get
            Return _StateCode
        End Get
        Set(ByVal Value As Integer)
            _StateCode = Value
        End Set
    End Property
    Public Property DistrictCode() As Integer
        Get
            Return _DistrictCode
        End Get
        Set(ByVal Value As Integer)
            _DistrictCode = Value
        End Set
    End Property

    Public Property STDCode() As String
        Get
            Return _STDCode
        End Get
        Set(ByVal Value As String)
            _STDCode = Value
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

End Class
