<Serializable()> _
Public Class Schedule

    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _UDFCode As String
    Private _Name As String
    Private _UnderCode As Integer
    Private _FixCode As Byte


    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property UDFCode() As String
        Get
            Return _UDFCode
        End Get
        Set(ByVal Value As String)
            _UDFCode = Value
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


    Public Property UnderCode() As Integer
        Get
            Return _UnderCode
        End Get
        Set(ByVal Value As Integer)
            _UnderCode = Value
        End Set
    End Property

    Public Property FixCode() As Byte
        Get
            Return _FixCode
        End Get
        Set(ByVal Value As Byte)
            _FixCode = Value
        End Set
    End Property

End Class
