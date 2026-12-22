<Serializable()> _
Public Class ItemCategorySizeDetail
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

    Private _SizeCode As Integer
    Public Property SizeCode() As Integer
        Get
            Return _SizeCode
        End Get
        Set(ByVal Value As Integer)
            _SizeCode = Value
        End Set
    End Property

End Class
