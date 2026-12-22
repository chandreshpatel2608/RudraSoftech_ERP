<Serializable()> _
Public Class ChequeHeader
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

    Private _BankCode As Integer
    Public Property BankCode() As Integer
        Get
            Return _BankCode
        End Get
        Set(ByVal Value As Integer)
            _BankCode = Value
        End Set
    End Property


    Private _ReceivedDate As DateTime
    Public Property ReceivedDate() As DateTime
        Get
            Return _ReceivedDate
        End Get
        Set(ByVal Value As DateTime)
            _ReceivedDate = Value
        End Set
    End Property

    Private _FromChequeNo As Integer
    Public Property FromChequeNo() As Integer
        Get
            Return _FromChequeNo
        End Get
        Set(ByVal Value As Integer)
            _FromChequeNo = Value
        End Set
    End Property

    Private _ToChequeNo As Integer
    Public Property ToChequeNo() As Integer
        Get
            Return _ToChequeNo
        End Get
        Set(ByVal Value As Integer)
            _ToChequeNo = Value
        End Set
    End Property

    Private _NoOfCheques As Integer
    Public Property NoOfCheques() As Integer
        Get
            Return _NoOfCheques
        End Get
        Set(ByVal Value As Integer)
            _NoOfCheques = Value
        End Set
    End Property







End Class
