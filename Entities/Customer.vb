<Serializable()> _
Public Class Customer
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

    Private _Price As Integer
    Public Property Price() As Integer
        Get
            Return _Price
        End Get
        Set(ByVal value As Integer)
            _Price = value
        End Set
    End Property
    Private _CustomerID As Integer
    Public Property CustomerID() As Integer
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Integer)
            _CustomerID = value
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

    Private _EmailID As String
    Public Property EmailID() As String
        Get
            Return _EmailID
        End Get
        Set(ByVal value As String)
            _EmailID = value
        End Set
    End Property

    Private _WebSite As String
    Public Property WebSite() As String
        Get
            Return _WebSite
        End Get
        Set(ByVal value As String)
            _WebSite = value
        End Set
    End Property

    Private _CustomerGroupCode As Integer
    Public Property CustomerGroupCode() As Integer
        Get
            Return _CustomerGroupCode
        End Get
        Set(ByVal value As Integer)
            _CustomerGroupCode = value
        End Set
    End Property

    Private _GSTNo As String
    Public Property GSTNo() As String
        Get
            Return _GSTNo
        End Get
        Set(ByVal value As String)
            _GSTNo = value
        End Set
    End Property

    Private _CSTNo As String
    Public Property CSTNo() As String
        Get
            Return _CSTNo
        End Get
        Set(ByVal value As String)
            _CSTNo = value
        End Set
    End Property

    Private _InterestRate As Double
    Public Property InterestRate() As Double
        Get
            Return _InterestRate
        End Get
        Set(ByVal value As Double)
            _InterestRate = value
        End Set
    End Property

    Private _RefCustomerCode As Integer
    Public Property RefCustomerCode() As Integer
        Get
            Return _RefCustomerCode
        End Get
        Set(ByVal value As Integer)
            _RefCustomerCode = value
        End Set
    End Property

    Private _Photo As Byte()
    Public Property Photo() As Byte()
        Get
            Return _Photo
        End Get
        Set(ByVal value As Byte())
            _Photo = value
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

    Private _AnniversaryDate As Date
    Public Property AnniversaryDate() As Date
        Get
            Return _AnniversaryDate
        End Get
        Set(ByVal value As Date)
            _AnniversaryDate = value
        End Set
    End Property

    Private _CreditLimit As Double
    Public Property CreditLimit() As Double
        Get
            Return _CreditLimit
        End Get
        Set(ByVal value As Double)
            _CreditLimit = value
        End Set
    End Property

    Private _CreditDays As Integer
    Public Property CreditDays() As Integer
        Get
            Return _CreditDays
        End Get
        Set(ByVal value As Integer)
            _CreditDays = value
        End Set
    End Property

    Private _PANNo As String
    Public Property PANNo() As String
        Get
            Return _PANNo
        End Get
        Set(ByVal value As String)
            _PANNo = value
        End Set
    End Property

    Private _ReceiptMode As Byte
    Public Property ReceiptMode() As Integer
        Get
            Return _ReceiptMode
        End Get
        Set(ByVal value As Integer)
            _ReceiptMode = value
        End Set
    End Property

    Private _ContactPerson As String
    Public Property ContactPerson() As String
        Get
            Return _ContactPerson
        End Get
        Set(ByVal value As String)
            _ContactPerson = value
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

    Private _AgentCode As Integer
    Public Property AgentCode() As Integer
        Get
            Return _AgentCode
        End Get
        Set(ByVal value As Integer)
            _AgentCode = value
        End Set
    End Property

    Private _IsDebtor As Byte
    Public Property IsDebtor() As Byte
        Get
            Return _IsDebtor
        End Get
        Set(ByVal value As Byte)
            _IsDebtor = value
        End Set
    End Property


End Class
