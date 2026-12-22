<Serializable()> _
Public Class PurchaseOrderWithSales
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

    Private _VoucherTypeCode As Integer
    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal Value As Integer)
            _VoucherTypeCode = Value
        End Set
    End Property

    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property

    Private _YearCode As Integer
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal Value As Integer)
            _YearCode = Value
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

    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal Value As DateTime)
            _DocumentDate = Value
        End Set
    End Property

    Private _DocumentNoPrefix As String
    Public Property DocumentNoPrefix() As String
        Get
            Return _DocumentNoPrefix
        End Get
        Set(ByVal Value As String)
            _DocumentNoPrefix = Value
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

    Private _DocumentNoSufix As String
    Public Property DocumentNoSufix() As String
        Get
            Return _DocumentNoSufix
        End Get
        Set(ByVal Value As String)
            _DocumentNoSufix = Value
        End Set
    End Property

    Private _SupplierCode As Integer
    Public Property SupplierCode() As Integer
        Get
            Return _SupplierCode
        End Get
        Set(ByVal Value As Integer)
            _SupplierCode = Value
        End Set
    End Property

    Private _CustomerCode As Integer
    Public Property CustomerCode() As Integer
        Get
            Return _CustomerCode
        End Get
        Set(ByVal Value As Integer)
            _CustomerCode = Value
        End Set
    End Property

    Private _ItemCode As Integer
    Public Property ItemCode() As Integer
        Get
            Return _ItemCode
        End Get
        Set(ByVal Value As Integer)
            _ItemCode = Value
        End Set
    End Property

    Private _SizeCode As Integer
    Public Property SizeCode() As Integer
        Get
            Return _SizeCode
        End Get
        Set(ByVal Value As Integer)
            _SizeCode = Value
        End Set
    End Property

    Private _Quantity As Double
    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal Value As Double)
            _Quantity = Value
        End Set
    End Property

    Private _Rate As Double
    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal Value As Double)
            _Rate = Value
        End Set
    End Property

    Private _Amount As Double
    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal Value As Double)
            _Amount = Value
        End Set
    End Property

    Private _ApprovedBy As Integer
    Public Property ApprovedBy() As Integer
        Get
            Return _ApprovedBy
        End Get
        Set(ByVal Value As Integer)
            _ApprovedBy = Value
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

End Class