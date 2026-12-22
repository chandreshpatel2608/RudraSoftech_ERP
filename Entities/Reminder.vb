<Serializable()> _
Public Class Reminder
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

    Private _ReminderDate As DateTime
    Public Property ReminderDate() As DateTime
        Get
            Return _ReminderDate
        End Get
        Set(ByVal Value As DateTime)
            _ReminderDate = Value
        End Set
    End Property

    Private _ReminderTime As DateTime
    Public Property ReminderTime() As DateTime
        Get
            Return _ReminderTime
        End Get
        Set(ByVal Value As DateTime)
            _ReminderTime = Value
        End Set
    End Property

    Private _Subject As String
    Public Property Subject() As String
        Get
            Return _Subject
        End Get
        Set(ByVal Value As String)
            _Subject = Value
        End Set
    End Property

    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal Value As String)
            _Description = Value
        End Set
    End Property

    Private _Status As Byte
    Public Property Status() As Byte
        Get
            Return _Status
        End Get
        Set(ByVal Value As Byte)
            _Status = Value
        End Set
    End Property

    Private _Priority As Byte
    Public Property Priority() As Byte
        Get
            Return _Priority
        End Get
        Set(ByVal Value As Byte)
            _Priority = Value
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

End Class
