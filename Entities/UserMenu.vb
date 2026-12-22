<Serializable()> _
Public Class UserMenu

    Inherits BaseEntitiesComponent

    Private _intUserMenuId As Integer
    Public Property intUserMenuId() As Integer
        Get
            Return _intUserMenuId
        End Get
        Set(ByVal value As Integer)
            _intUserMenuId = value
        End Set
    End Property

    Private _intUserId As Integer
    Public Property intUserId() As Integer
        Get
            Return _intUserId
        End Get
        Set(ByVal value As Integer)
            _intUserId = value
        End Set
    End Property

    Private _intMenuId As Integer
    Public Property intMenuId() As Integer
        Get
            Return _intMenuId
        End Get
        Set(ByVal value As Integer)
            _intMenuId = value
        End Set
    End Property

    Private _blnView As Byte
    Public Property blnView() As Byte
        Get
            Return _blnView
        End Get
        Set(ByVal value As Byte)
            _blnView = value
        End Set
    End Property

    Private _blnAdd As Byte
    Public Property blnAdd() As Byte
        Get
            Return _blnAdd
        End Get
        Set(ByVal value As Byte)
            _blnAdd = value
        End Set
    End Property

    Private _blnEdit As Byte
    Public Property blnEdit() As Byte
        Get
            Return _blnEdit
        End Get
        Set(ByVal value As Byte)
            _blnEdit = value
        End Set
    End Property

    Private _blnDelete As Byte
    Public Property blnDelete() As Byte
        Get
            Return _blnEdit
        End Get
        Set(ByVal value As Byte)
            _blnDelete = value
        End Set
    End Property

End Class
