<Serializable()> _
Public Class ParameterSetup
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _ParameterName As String
    Private _Value As String


    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property ParameterName() As String
        Get
            Return _ParameterName
        End Get
        Set(ByVal Value As String)
            _ParameterName = Value
        End Set
    End Property

    Public Property Value() As String
        Get
            Return _Value
        End Get
        Set(ByVal Value As String)
            _Value = Value
        End Set
    End Property

End Class
