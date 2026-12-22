<Serializable()> _
Public Class SMSSettings
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _SMSText As String
    Private _Active As Byte

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property


    Public Property SMSText() As String
        Get
            Return _SMSText
        End Get
        Set(ByVal Value As String)
            _SMSText = Value
        End Set
    End Property

    Public Property Active() As Byte
        Get
            Return _Active
        End Get
        Set(ByVal Value As Byte)
            _Active = Value
        End Set
    End Property

End Class
