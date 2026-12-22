<Serializable()> _
Public Class JobOutHeader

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

    Private _WorkerCode As Integer
    Public Property WorkerCode() As Integer
        Get
            Return _WorkerCode
        End Get
        Set(ByVal value As Integer)
            _WorkerCode = value
        End Set
    End Property

    Private _ProcessCode As Integer
    Public Property ProcessCode() As Integer
        Get
            Return _ProcessCode
        End Get
        Set(ByVal value As Integer)
            _ProcessCode = value
        End Set
    End Property

    Private _DeliveryDate As DateTime
    Public Property DeliveryDate() As DateTime
        Get
            Return _DeliveryDate
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDate = value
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

    Private _Status As Byte
    Public Property Status() As Byte
        Get
            Return _Status
        End Get
        Set(ByVal value As Byte)
            _Status = value
        End Set
    End Property

    Private _ReferenceNo As String
    Public Property ReferenceNo() As String
        Get
            Return _ReferenceNo
        End Get
        Set(ByVal value As String)
            _ReferenceNo = value
        End Set
    End Property

    Private _PurchaseHeaderCode As Integer
    Public Property PurchaseHeaderCode() As Integer
        Get
            Return _PurchaseHeaderCode
        End Get
        Set(ByVal value As Integer)
            _PurchaseHeaderCode = value
        End Set
    End Property

    Private _JobOrderCode As Integer
    Public Property JobOrderCode() As Integer
        Get
            Return _JobOrderCode
        End Get
        Set(ByVal value As Integer)
            _JobOrderCode = value
        End Set
    End Property


    Private _CalculateAverageQuantity As Byte
    Public Property CalculateAverageQuantity() As Byte
        Get
            Return _CalculateAverageQuantity
        End Get
        Set(ByVal value As Byte)
            _CalculateAverageQuantity = value
        End Set
    End Property

End Class
