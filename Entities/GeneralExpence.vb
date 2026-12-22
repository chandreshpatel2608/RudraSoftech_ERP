<Serializable()> _
Public Class GeneralExpence
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _VoucherTypeCode As Integer
    Private _CompanyCode As Integer
    Private _YearCode As Integer
    Private _UserCode As Integer
    Private _DocumentDate As DateTime
    Private _ReferenceDate As DateTime
    Private _CGSTAmount As Double
    Private _DocumentNo As String
    Private _SGSTAmount As Double
    Private _VATAccount As Integer
    Private _AddVATAccount As Integer
    Private _ReferenceNo As String
    Private _ExpenceAccountCode As Integer
    Private _AccountCode As Integer
    Private _Amount As Double
    Private _Notes As String
    Private _NotesGujarati As String
    Private _Percentage As Integer


    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal value As Integer)
            _VoucherTypeCode = value
        End Set
    End Property



    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value
        End Set
    End Property


    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal value As Integer)
            _YearCode = value
        End Set
    End Property


    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value
        End Set
    End Property


    Public Property TAXAmount() As Double
        Get
            Return _SGSTAmount
        End Get
        Set(ByVal value As Double)
            _SGSTAmount = value
        End Set
    End Property



    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal value As String)
            _DocumentNo = value
        End Set
    End Property  
    Public Property Percentage() As Double
        Get
            Return _CGSTAmount
        End Get
        Set(ByVal value As Double)
            _CGSTAmount = value
        End Set
    End Property
    Public Property DocumentDate() As Date
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As Date)
            _DocumentDate = value
        End Set
    End Property

    Public Property ReferenceDate() As Date
        Get
            Return _ReferenceDate
        End Get
        Set(ByVal value As Date)
            _ReferenceDate = value
        End Set
    End Property

    Public Property ReferenceNo() As String
        Get
            Return _ReferenceNo
        End Get
        Set(ByVal value As String)
            _ReferenceNo = value
        End Set
    End Property

    Public Property ExpenceAccountCode() As Integer
        Get
            Return _ExpenceAccountCode
        End Get
        Set(ByVal value As Integer)
            _ExpenceAccountCode = value
        End Set
    End Property

    Public Property AccountCode() As Integer
        Get
            Return _AccountCode
        End Get
        Set(ByVal value As Integer)
            _AccountCode = value
        End Set
    End Property
    Public Property VATAccount() As Integer
        Get
            Return _VATAccount
        End Get
        Set(ByVal value As Integer)
            _VATAccount = value
        End Set
    End Property
    Public Property AddVATAccount() As Integer
        Get
            Return _AddVATAccount
        End Get
        Set(ByVal value As Integer)
            _AddVATAccount = value
        End Set
    End Property
    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            _Amount = value
        End Set
    End Property

    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal value As String)
            _Notes = value
        End Set
    End Property


End Class
