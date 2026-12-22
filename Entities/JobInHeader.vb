<Serializable()> _
Public Class JobInHeader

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

    Private _JobOutHeaderCode As Integer
    Public Property JobOutHeaderCode() As Integer
        Get
            Return _JobOutHeaderCode
        End Get
        Set(ByVal value As Integer)
            _JobOutHeaderCode = value
        End Set
    End Property

    Private _GrossAmount As Double
    Public Property GrossAmount() As Double
        Get
            Return _GrossAmount
        End Get
        Set(ByVal value As Double)
            _GrossAmount = value
        End Set
    End Property

    Private _DiscountPercentage As Double
    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
            _DiscountPercentage = value
        End Set
    End Property

    Private _DiscountAmount As Double
    Public Property DiscountAmount() As Double
        Get
            Return _DiscountAmount
        End Get
        Set(ByVal value As Double)
            _DiscountAmount = value
        End Set
    End Property

    Private _NetAmount As Double
    Public Property NetAmount() As Double
        Get
            Return _NetAmount
        End Get
        Set(ByVal value As Double)
            _NetAmount = value
        End Set
    End Property

    Private _ProcessStatus As Byte
    Public Property ProcessStatus() As Double
        Get
            Return _ProcessStatus
        End Get
        Set(ByVal value As Double)
            _ProcessStatus = value
        End Set
    End Property

    Private _NextProcessCode As Integer
    Public Property NextProcessCode() As Integer
        Get
            Return _NextProcessCode
        End Get
        Set(ByVal value As Integer)
            _NextProcessCode = value
        End Set
    End Property

    Private _BillNo As String
    Public Property BillNo() As String
        Get
            Return _BillNo
        End Get
        Set(ByVal value As String)
            _BillNo = value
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

    Private _BillType As Byte
    Public Property BillType() As Byte
        Get
            Return _BillType
        End Get
        Set(ByVal value As Byte)
            _BillType = value
        End Set
    End Property

    Private _NextProcessWorkerCode As Integer
    Public Property NextProcessWorkerCode() As Integer
        Get
            Return _NextProcessWorkerCode
        End Get
        Set(ByVal value As Integer)
            _NextProcessWorkerCode = value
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

    Private _ProductionAccountCode As Integer
    Public Property ProductionAccountCode() As Integer
        Get
            Return _ProductionAccountCode
        End Get
        Set(ByVal value As Integer)
            _ProductionAccountCode = value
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

    Private _ImageName As String
    Public Property ImageName() As String
        Get
            Return _ImageName
        End Get
        Set(ByVal value As String)
            _ImageName = value
        End Set
    End Property

End Class
