<Serializable()> _
Public Class Loan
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
    Private _EmployeeCode As Integer
    Public Property EmployeeCode() As Integer
        Get
            Return _EmployeeCode
        End Get
        Set(ByVal value As Integer)
            _EmployeeCode = value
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
    Private _DepartmentCode As Integer
    Public Property DepartmentCode() As Integer
        Get
            Return _DepartmentCode
        End Get
        Set(ByVal value As Integer)
            _DepartmentCode = value
        End Set
    End Property
    Private _LoanType As String
    Public Property LoanType() As String
        Get
            Return _LoanType
        End Get
        Set(ByVal Value As String)
            _LoanType = Value
        End Set
    End Property
    Private _StartDate As Date
    Public Property StartDate() As Date
        Get
            Return _StartDate
        End Get
        Set(ByVal value As Date)
            _StartDate = value
        End Set
    End Property
    Private _EndDate As Date
    Public Property EndDate() As Date
        Get
            Return _EndDate
        End Get
        Set(ByVal value As Date)
            _EndDate = value
        End Set
    End Property

    Private _LoanAmount As Decimal
    Public Property LoanAmount() As Decimal
        Get
            Return _LoanAmount
        End Get
        Set(ByVal value As Decimal)
            _LoanAmount = value
        End Set
    End Property
    Private _MonthlyDeduction As Integer
    Public Property MonthlyDeduction() As Integer
        Get
            Return _MonthlyDeduction
        End Get
        Set(ByVal value As Integer)
            _MonthlyDeduction = value
        End Set
    End Property 
    Private _Status As String
    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal Value As String)
            _Status = Value
        End Set
    End Property
    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal Value As String)
            _Description = Value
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
    Private _Loanaccount As Integer
    Public Property Loanaccount() As Integer
        Get
            Return _Loanaccount
        End Get
        Set(ByVal value As Integer)
            _Loanaccount = value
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
 
    Private _VoucherTypeCode As Integer
    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal value As Integer)
            _VoucherTypeCode = value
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
End Class
