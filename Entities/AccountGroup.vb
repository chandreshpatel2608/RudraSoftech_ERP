<Serializable()> _
Public Class AccountGroup
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _UnderGroupCode As Integer
    Private _IsFixedGroup As Byte
    Private _ChartType As Byte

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

    Public Property UnderGroupCode() As Integer
        Get
            Return _UnderGroupCode
        End Get
        Set(ByVal Value As Integer)
            _UnderGroupCode = Value
        End Set
    End Property

    Public Property IsFixedGroup() As Byte
        Get
            Return _IsFixedGroup
        End Get
        Set(ByVal Value As Byte)
            _IsFixedGroup = Value
        End Set
    End Property

    Public Property ChartType() As Byte
        Get
            Return _ChartType
        End Get
        Set(ByVal Value As Byte)
            _ChartType = Value
        End Set
    End Property


End Class
