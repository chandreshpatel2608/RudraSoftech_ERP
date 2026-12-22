<Serializable()> _
Public Class SlideShowItems
    Inherits BaseEntitiesComponent

    Private _TagItemCode As Integer
    Private _UserCode As Integer

    Public Property TagItemCode() As Integer
        Get
            Return _TagItemCode
        End Get
        Set(ByVal Value As Integer)
            _TagItemCode = Value
        End Set
    End Property

    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal Value As Integer)
            _UserCode = Value
        End Set
    End Property

End Class
