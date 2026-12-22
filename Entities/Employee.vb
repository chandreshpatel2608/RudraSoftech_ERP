<Serializable()> _
Public Class Employee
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
    Private _EmployeeCode As Integer
    Public Property EmployeeCode() As Integer
        Get
            Return _EmployeeCode
        End Get
        Set(ByVal value As Integer)
            _EmployeeCode = value
        End Set
    End Property
    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property 
    Private _Address1 As String
    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property  
    Private _Address2 As String
    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
        End Set
    End Property
    Private _Gender As String
    Public Property Gender() As String
        Get
            Return _Gender
        End Get
        Set(ByVal value As String)
            _Gender = value
        End Set
    End Property
    Private _PaymentMode As String
    Public Property PaymentMode() As String
        Get
            Return _PaymentMode
        End Get
        Set(ByVal value As String)
            _PaymentMode = value
        End Set
    End Property
    Private _Bank As String
    Public Property Bank() As String
        Get
            Return _Bank
        End Get
        Set(ByVal value As String)
            _Bank = value
        End Set
    End Property
    Private _BankAccount As String
    Public Property BankAccount() As String
        Get
            Return _BankAccount
        End Get
        Set(ByVal value As String)
            _BankAccount = value
        End Set
    End Property
    Private _CityCode As Integer
    Public Property CityCode() As Integer
        Get
            Return _CityCode
        End Get
        Set(ByVal value As Integer)
            _CityCode = value
        End Set
    End Property


    Private _PinCode As String
    Public Property PinCode() As String
        Get
            Return _PinCode
        End Get
        Set(ByVal value As String)
            _PinCode = value
        End Set
    End Property


    Private _MobileNo As String
    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal value As String)
            _MobileNo = value
        End Set
    End Property

    Private _PhoneNo As String
    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal value As String)
            _PhoneNo = value
        End Set
    End Property 
    Private _Email As String
    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property
    Private _Qualification As String
    Public Property Qualification() As String
        Get
            Return _Qualification
        End Get
        Set(ByVal value As String)
            _Qualification = value
        End Set
    End Property  
    Private _UploadPic As String
    Public Property UploadPic() As String
        Get
            Return _UploadPic
        End Get
        Set(ByVal value As String)
            _UploadPic = value
        End Set
    End Property
    Private _BirthDate As Date
    Public Property BirthDate() As Date
        Get
            Return _BirthDate
        End Get
        Set(ByVal value As Date)
            _BirthDate = value
        End Set
    End Property 
    Private _HireDate As Date
    Public Property HireDate() As Date
        Get
            Return _HireDate
        End Get
        Set(ByVal value As Date)
            _HireDate = value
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
    Private _DeptCode As Integer
    Public Property DeptCode() As Integer
        Get
            Return _DeptCode
        End Get
        Set(ByVal value As Integer)
            _DeptCode = value
        End Set
    End Property
    Private _Salary As Decimal
    Public Property Salary() As Decimal
        Get
            Return _Salary
        End Get
        Set(ByVal value As Decimal)
            _Salary = value
        End Set
    End Property
    Private _DesignationCode As Integer
    Public Property DesignationCode() As Integer
        Get
            Return _DesignationCode
        End Get
        Set(ByVal value As Integer)
            _DesignationCode = value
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
End Class
