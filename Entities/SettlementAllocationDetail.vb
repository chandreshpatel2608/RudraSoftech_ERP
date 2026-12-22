<Serializable()> _
Public Class SettlementAllocationDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _VoucherTypeCode As Integer
    Private _HeaderCode As Integer
    Private _AgainstVoucherTypeCode As Integer
    Private _AgainstCode As Integer
    Private _Amount As Double
    Private _UserCode As Integer
    Private _KasarAmount As Double

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal Value As Integer)
            _VoucherTypeCode = Value
        End Set
    End Property

    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal Value As Integer)
            _HeaderCode = Value
        End Set
    End Property

    Public Property AgainstVoucherTypeCode() As Integer
        Get
            Return _AgainstVoucherTypeCode
        End Get
        Set(ByVal Value As Integer)
            _AgainstVoucherTypeCode = Value
        End Set
    End Property

    Public Property AgainstCode() As Integer
        Get
            Return _AgainstCode
        End Get
        Set(ByVal Value As Integer)
            _AgainstCode = Value
        End Set
    End Property

    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal Value As Double)
            _Amount = Value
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

    Public Property KasarAmount() As Double
        Get
            Return _KasarAmount
        End Get
        Set(ByVal Value As Double)
            _KasarAmount = Value
        End Set
    End Property

End Class
