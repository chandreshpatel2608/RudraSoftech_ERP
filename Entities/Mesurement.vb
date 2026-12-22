<Serializable()> _
Public Class Mesurement

    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String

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

End Class
