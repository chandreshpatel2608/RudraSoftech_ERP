<Serializable()> _
Public Class State
    Inherits BaseEntitiesComponent
    Private _Code As Integer

    Private _Name As String
    Private _CountryCode As Integer
    Private _StateCode As Integer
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
    Public Property CountryCode() As Integer
        Get
            Return _CountryCode
        End Get
        Set(ByVal Value As Integer)
            _CountryCode = Value
        End Set
    End Property

End Class
