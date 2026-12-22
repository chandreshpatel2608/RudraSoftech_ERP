<Serializable()> _
Public Class UDFEntry
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _FieldCode As Integer
    Private _FieldValue As String
    Private _FieldAmount As Double

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal Value As Integer)
            _HeaderCode = Value
        End Set
    End Property

    Public Property FieldCode() As Integer
        Get
            Return _FieldCode
        End Get
        Set(ByVal Value As Integer)
            _FieldCode = Value
        End Set
    End Property

    Public Property FieldValue() As String
        Get
            Return _FieldValue
        End Get
        Set(ByVal Value As String)
            _FieldValue = Value
        End Set
    End Property

    Public Property FieldAmount() As Double
        Get
            Return _FieldAmount
        End Get
        Set(ByVal Value As Double)
            _FieldAmount = Value
        End Set
    End Property

End Class
