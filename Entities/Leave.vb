<Serializable()> _
Public Class Leave 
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
    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value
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
    Private _LeaveType As String 
    Public Property LeaveType() As String
        Get
            Return _LeaveType
        End Get
        Set(ByVal Value As String)
            _LeaveType = Value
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
    Private _NofDaysLeave As Integer
    Public Property NofDaysLeave() As Integer
        Get
            Return _NofDaysLeave
        End Get
        Set(ByVal value As Integer)
            _NofDaysLeave = value
        End Set
    End Property
    Private _LeaveBalance As Integer
    Public Property LeaveBalance() As Integer
        Get
            Return _LeaveBalance
        End Get
        Set(ByVal value As Integer)
            _LeaveBalance = value
        End Set
    End Property
    Private _ApprovedUser As Integer
    Public Property ApprovedUser() As Integer
        Get
            Return _ApprovedUser
        End Get
        Set(ByVal value As Integer)
            _ApprovedUser = value
        End Set
    End Property
    Private _ApprovedDate As Date
    Public Property ApprovedDate() As Date
        Get
            Return _ApprovedDate
        End Get
        Set(ByVal value As Date)
            _ApprovedDate = value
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
    Private _LeaveDesc As String
    Public Property LeaveDesc() As String
        Get
            Return _LeaveDesc
        End Get
        Set(ByVal Value As String)
            _LeaveDesc = Value
        End Set
    End Property
    Private _ApplicableAmount As Double
    Public Property ApplicableAmount() As Double
        Get
            Return _ApplicableAmount
        End Get
        Set(ByVal value As Double)
            _ApplicableAmount = value
        End Set
    End Property
End Class
