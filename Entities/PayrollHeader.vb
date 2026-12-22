<Serializable()> _
Public Class PayrollHeader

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

    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As DateTime)
            _DocumentDate = value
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

    Private _FromDate As DateTime
    Public Property FromDate() As DateTime
        Get
            Return _FromDate
        End Get
        Set(ByVal value As DateTime)
            _FromDate = value
        End Set
    End Property

    Private _ToDate As DateTime
    Public Property ToDate() As DateTime
        Get
            Return _ToDate
        End Get
        Set(ByVal value As DateTime)
            _ToDate = value
        End Set
    End Property

    Private _WorkingDays As Integer
    Public Property WorkingDays() As Integer
        Get
            Return _WorkingDays
        End Get
        Set(ByVal value As Integer)
            _WorkingDays = value
        End Set
    End Property

    Private _WorkingHours As Double
    Public Property WorkingHours() As Double
        Get
            Return _WorkingHours
        End Get
        Set(ByVal value As Double)
            _WorkingHours = value
        End Set
    End Property

    Private _SalaryType As Byte
    Public Property SalaryType() As Byte
        Get
            Return _WorkingHours
        End Get
        Set(ByVal value As Byte)
            _SalaryType = value
        End Set
    End Property

    Private _BasicSalary As Double
    Public Property BasicSalary() As Double
        Get
            Return _BasicSalary
        End Get
        Set(ByVal value As Double)
            _BasicSalary = value
        End Set
    End Property
    Private _ESI As Double
    Public Property ESI() As Double
        Get
            Return _ESI
        End Get
        Set(ByVal value As Double)
            _ESI = value
        End Set
    End Property
    Private _Upad As Double
    Public Property Upad() As Double
        Get
            Return _Upad
        End Get
        Set(ByVal value As Double)
            _Upad = value
        End Set
    End Property
    Private _Loan As Double
    Public Property Loan() As Double
        Get
            Return _Loan
        End Get
        Set(ByVal value As Double)
            _Loan = value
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

    Private _Notes As String
    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal value As String)
            _Notes = value
        End Set
    End Property


End Class
