<Serializable()> _
Public Class GroupLevel2
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _GroupLevel1Code As Integer
    Private _Name As String

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property GroupLevel1Code() As Integer
        Get
            Return _GroupLevel1Code
        End Get
        Set(ByVal Value As Integer)
            _GroupLevel1Code = Value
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

    Private _FixedLevel As Byte
    Public Property FixedLevel() As Byte
        Get
            Return _FixedLevel
        End Get
        Set(ByVal Value As Byte)
            _FixedLevel = Value
        End Set
    End Property

End Class
