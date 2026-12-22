<Serializable()> _
Public Class Salary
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
    Private _DocDate As Date
    Public Property DocDate() As Date
        Get
            Return _DocDate
        End Get
        Set(ByVal value As Date)
            _DocDate = value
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

    Private _Salary As Double
    Public Property Salary() As Double
        Get
            Return _Salary
        End Get
        Set(ByVal value As Double)
            _Salary = value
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
    Private _Present As Integer
    Public Property Present() As Integer
        Get
            Return _Present
        End Get
        Set(ByVal value As Integer)
            _Present = value
        End Set
    End Property


End Class
