<Serializable()> _
Public Class ChequeDetail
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

    Private _BankCode As Integer
    Public Property BankCode() As Integer
        Get
            Return _BankCode
        End Get
        Set(ByVal Value As Integer)
            _BankCode = Value
        End Set
    End Property


    Private _ChequeNo As Integer
    Public Property ChequeNo() As Integer
        Get
            Return _ChequeNo
        End Get
        Set(ByVal Value As Integer)
            _ChequeNo = Value
        End Set
    End Property

    Private _ChequeStatus As Byte
    Public Property ChequeStatus() As Byte
        Get
            Return _ChequeStatus
        End Get
        Set(ByVal Value As Byte)
            _ChequeStatus = Value
        End Set
    End Property

End Class
