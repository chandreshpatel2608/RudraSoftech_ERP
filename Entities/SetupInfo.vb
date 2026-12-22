<Serializable()> _
Public Class SetupInfo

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

    Private _SetupDate As DateTime
    Public Property SetupDate() As DateTime
        Get
            Return _SetupDate
        End Get
        Set(ByVal Value As DateTime)
            _SetupDate = Value
        End Set
    End Property

    Private _AMCDueDate As DateTime
    Public Property AMCDueDate() As DateTime
        Get
            Return _AMCDueDate
        End Get
        Set(ByVal Value As DateTime)
            _AMCDueDate = Value
        End Set
    End Property

    Private _AMCReceived As Byte
    Public Property AMCReceived() As Byte
        Get
            Return _AMCReceived
        End Get
        Set(ByVal Value As Byte)
            _AMCReceived = Value
        End Set
    End Property

    Private _SetupAmount As Double
    Public Property SetupAmount() As Double
        Get
            Return _SetupAmount
        End Get
        Set(ByVal Value As Double)
            _SetupAmount = Value
        End Set
    End Property

    Private _AMCPercentage As Byte
    Public Property AMCPercentage() As Byte
        Get
            Return _AMCPercentage
        End Get
        Set(ByVal Value As Byte)
            _AMCPercentage = Value
        End Set
    End Property

    Private _AMCAmount As Double
    Public Property AMCAmount() As Double
        Get
            Return _AMCAmount
        End Get
        Set(ByVal Value As Double)
            _AMCAmount = Value
        End Set
    End Property

End Class
