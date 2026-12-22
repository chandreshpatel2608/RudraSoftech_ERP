<Serializable()> _
Public Class Supplier
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _Address1 As String
    Private _Address2 As String
    Private _CityCode As Integer
    Private _PinCode As String
    Private _MobileNo As String
    Private _PhoneNo As String
    Private _EmailID As String
    Private _WebSite As String
    Private _AgentCode As Integer
    Private _AccountNo As String
    Private _BankName As String
    Private _BankBranchName As String
    Private _IFSCCode As String

    Private _ContactPerson As String

    Private _SupplierCode As String
    Private _SupplierCodePrefix As String
    Private _SupplierCodeSufix As String

    Private _DefaultMRPPercentage As Double

    Private _STNo As String
    Private _CSTNo As String
    Private _PANNo As String

    Private _STNoDate As DateTime
    Private _CSTNoDate As DateTime
    Private _PANNoDate As DateTime

    Private _BankAccountName As String
    Private _DueDays As Byte

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property

    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
        End Set
    End Property

    Public Property CityCode() As Integer
        Get
            Return _CityCode
        End Get
        Set(ByVal value As Integer)
            _CityCode = value
        End Set
    End Property


    Public Property PinCode() As String
        Get
            Return _PinCode
        End Get
        Set(ByVal value As String)
            _PinCode = value
        End Set
    End Property

    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal value As String)
            _MobileNo = value
        End Set
    End Property

    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal value As String)
            _PhoneNo = value
        End Set
    End Property

    Public Property EmailID() As String
        Get
            Return _EmailID
        End Get
        Set(ByVal value As String)
            _EmailID = value
        End Set
    End Property

    Public Property WebSite() As String
        Get
            Return _WebSite
        End Get
        Set(ByVal value As String)
            _WebSite = value
        End Set
    End Property

    Public Property AgentCode() As Integer
        Get
            Return _AgentCode
        End Get
        Set(ByVal value As Integer)
            _AgentCode = value
        End Set
    End Property

    Public Property AccountNo() As String
        Get
            Return _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property

    Public Property BankName() As String
        Get
            Return _BankName
        End Get
        Set(ByVal value As String)
            _BankName = value
        End Set
    End Property

    Public Property BankBranchName() As String
        Get
            Return _BankBranchName
        End Get
        Set(ByVal value As String)
            _BankBranchName = value
        End Set
    End Property

    Public Property IFSCCode() As String
        Get
            Return _IFSCCode
        End Get
        Set(ByVal value As String)
            _IFSCCode = value
        End Set
    End Property

    Public Property ContactPerson() As String
        Get
            Return _ContactPerson
        End Get
        Set(ByVal value As String)
            _ContactPerson = value
        End Set
    End Property



    Public Property SupplierCodePrefix() As String
        Get
            Return _SupplierCodePrefix
        End Get
        Set(ByVal value As String)
            _SupplierCodePrefix = value
        End Set
    End Property


    Public Property SupplierCode() As String
        Get
            Return _SupplierCode
        End Get
        Set(ByVal value As String)
            _SupplierCode = value
        End Set
    End Property

    Public Property SupplierCodeSufix() As String
        Get
            Return _SupplierCodeSufix
        End Get
        Set(ByVal value As String)
            _SupplierCodeSufix = value
        End Set
    End Property

    Public Property DefaultMRPPercentage() As Double
        Get
            Return _DefaultMRPPercentage
        End Get
        Set(ByVal value As Double)
            _DefaultMRPPercentage = value
        End Set
    End Property

    Public Property STNo() As String
        Get
            Return _STNo
        End Get
        Set(ByVal value As String)
            _STNo = value
        End Set
    End Property

    Public Property CSTNo() As String
        Get
            Return _CSTNo
        End Get
        Set(ByVal value As String)
            _CSTNo = value
        End Set
    End Property

    Public Property PANNo() As String
        Get
            Return _PANNo
        End Get
        Set(ByVal value As String)
            _PANNo = value
        End Set
    End Property

    Public Property STNoDate() As DateTime
        Get
            Return _STNoDate
        End Get
        Set(ByVal value As DateTime)
            _STNoDate = value
        End Set
    End Property

    Public Property CSTNoDate() As DateTime
        Get
            Return _CSTNoDate
        End Get
        Set(ByVal value As DateTime)
            _CSTNoDate = value
        End Set
    End Property

    Public Property PANNoDate() As DateTime
        Get
            Return _PANNoDate
        End Get
        Set(ByVal value As DateTime)
            _PANNoDate = value
        End Set
    End Property

    Public Property BankAccountName() As String
        Get
            Return _BankAccountName
        End Get
        Set(ByVal value As String)
            _BankAccountName = value
        End Set
    End Property

    Private _PaymentMode As Byte
    Public Property PaymentMode() As Integer
        Get
            Return _PaymentMode
        End Get
        Set(ByVal value As Integer)
            _PaymentMode = value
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


    Public Property DueDays() As Byte
        Get
            Return _DueDays
        End Get
        Set(ByVal value As Byte)
            _DueDays = value
        End Set
    End Property

End Class
