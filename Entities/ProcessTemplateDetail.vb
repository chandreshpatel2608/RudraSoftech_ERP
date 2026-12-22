<Serializable()> _
Public Class ProcessTemplateDetail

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

    Private _ProcessCode As Integer
    Public Property ProcessCode() As Integer
        Get
            Return _ProcessCode
        End Get
        Set(ByVal Value As Integer)
            _ProcessCode = Value
        End Set
    End Property

    Private _SequenceNo As Byte
    Public Property SequenceNo() As Byte
        Get
            Return _SequenceNo
        End Get
        Set(ByVal Value As Byte)
            _SequenceNo = Value
        End Set
    End Property

End Class
