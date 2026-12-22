<Serializable()> _
Public Class Menu
    Inherits BaseEntitiesComponent
    Private _intMenuID As Integer
    Public Property MenuID() As Integer
        Get
            Return _intMenuID
        End Get
        Set(ByVal Value As Integer)
            _intMenuID = Value
        End Set
    End Property

    Private _fkMenuID As Integer
    Public Property FkMenuID() As Integer
        Get
            Return _fkMenuID
        End Get
        Set(ByVal Value As Integer)
            _fkMenuID = Value
        End Set
    End Property

    Private _strMenuText As String
    Public Property MenuText() As String
        Get
            Return _strMenuText
        End Get
        Set(ByVal Value As String)
            _strMenuText = Value
        End Set
    End Property

    Private _strFormName As String
    Public Property FormName() As String
        Get
            Return _strFormName
        End Get
        Set(ByVal Value As String)
            _strFormName = Value
        End Set
    End Property

    Private _strImgPath As String
    Public Property ImgPath() As String
        Get
            Return _strImgPath
        End Get
        Set(ByVal Value As String)
            _strImgPath = Value
        End Set
    End Property


    Private _blnActive As Integer
    Public Property Active() As Integer
        Get
            Return _blnActive
        End Get
        Set(ByVal Value As Integer)
            _blnActive = Value
        End Set
    End Property



End Class
