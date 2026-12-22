<Serializable()> _
Public Class Followup

    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Private _Inq As String
    Public Property Inq() As String
        Get
            Return _Inq
        End Get
        Set(ByVal value As String)
            _Inq = value
        End Set
    End Property

    Private _Notes As String
    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal value As String)
            _Notes = value
        End Set
    End Property

    Private _FollowDate As String
    Public Property FollowDate() As String
        Get
            Return _FollowDate
        End Get
        Set(ByVal value As String)
            _FollowDate = value
        End Set
    End Property

End Class
