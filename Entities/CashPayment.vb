<Serializable()> _
Public Class CashPayment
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

    Private _VoucherTypeCode As Integer
    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal value As Integer)
            _VoucherTypeCode = value
        End Set
    End Property

    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value
        End Set
    End Property

    Private _YearCode As Integer
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal value As Integer)
            _YearCode = value
        End Set
    End Property

    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value
        End Set
    End Property

    Private _DocumentNoPrefix As String
    Public Property DocumentNoPrefix() As String
        Get
            Return _DocumentNoPrefix
        End Get
        Set(ByVal value As String)
            _DocumentNoPrefix = value
        End Set
    End Property

    Private _DocumentNo As String

    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal value As String)
            _DocumentNo = value
        End Set
    End Property


    Private _DocumentNoSufix As String
    Public Property DocumentNoSufix() As String
        Get
            Return _DocumentNoSufix
        End Get
        Set(ByVal value As String)
            _DocumentNoSufix = value
        End Set
    End Property


    Private _DocumentDate As Date
    Public Property DocumentDate() As Date
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As Date)
            _DocumentDate = value
        End Set
    End Property

    Private _CashCode As Integer
    Public Property CashCode() As Integer
        Get
            Return _CashCode
        End Get
        Set(ByVal value As Integer)
            _CashCode = value
        End Set
    End Property

    Private _AccountCode As Integer
    Public Property AccountCode() As Integer
        Get
            Return _AccountCode
        End Get
        Set(ByVal value As Integer)
            _AccountCode = value
        End Set
    End Property

    Private _Amount As Double
    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            _Amount = value
        End Set
    End Property

    Private _CashCollectedUserCode As Integer
    Public Property CashCollectedUserCode() As Integer
        Get
            Return _CashCollectedUserCode
        End Get
        Set(ByVal value As Integer)
            _CashCollectedUserCode = value
        End Set
    End Property

    Private _ReceiptCode As Integer
    Public Property ReceiptCode() As Integer
        Get
            Return _ReceiptCode
        End Get
        Set(ByVal value As Integer)
            _ReceiptCode = value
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

    Private _AgainstBillCode As Integer
    Public Property AgainstBillCode() As Integer
        Get
            Return _AgainstBillCode
        End Get
        Set(ByVal value As Integer)
            _AgainstBillCode = value
        End Set
    End Property

    Private _KasarAmount As Double
    Public Property KasarAmount() As Double
        Get
            Return _KasarAmount
        End Get
        Set(ByVal value As Double)
            _KasarAmount = value
        End Set
    End Property

End Class
