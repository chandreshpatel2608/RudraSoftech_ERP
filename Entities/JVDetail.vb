<Serializable()> _
Public Class JVDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Private _HeaderCode As Integer
    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal Value As Integer)
            _HeaderCode = Value
        End Set
    End Property

    Private _AccountCode As Integer
    Public Property AccountCode() As Integer
        Get
            Return _AccountCode
        End Get
        Set(ByVal Value As Integer)
            _AccountCode = Value
        End Set
    End Property

    Private _Amount As Double
    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal Value As Double)
            _Amount = Value
        End Set
    End Property

    Private _NTType As Byte
    Public Property NTType() As Byte
        Get
            Return _NTType
        End Get
        Set(ByVal Value As Byte)
            _NTType = Value
        End Set
    End Property


End Class
