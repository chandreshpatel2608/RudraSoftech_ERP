<Serializable()> _
Public Class SupportLog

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

    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal Value As DateTime)
            _DocumentDate = Value
        End Set
    End Property

    Private _DocumentNo As String
    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal Value As String)
            _DocumentNo = Value
        End Set
    End Property

    Private _ErrorType As String
    Public Property ErrorType() As String
        Get
            Return _ErrorType
        End Get
        Set(ByVal Value As String)
            _ErrorType = Value
        End Set
    End Property

    Private _ErrorDescription As String
    Public Property ErrorDescription() As String
        Get
            Return _ErrorDescription
        End Get
        Set(ByVal Value As String)
            _ErrorDescription = Value
        End Set
    End Property

    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal Value As Integer)
            _UserCode = Value
        End Set
    End Property

    Private _ErrorStatus As Byte
    Public Property ErrorStatus() As Byte
        Get
            Return _ErrorStatus
        End Get
        Set(ByVal Value As Byte)
            _ErrorStatus = Value
        End Set
    End Property

End Class
