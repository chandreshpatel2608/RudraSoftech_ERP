<Serializable()> _
Public Class Worker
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

    Private _ShortName As String
    Public Property ShortName() As String
        Get
            Return _ShortName
        End Get
        Set(ByVal value As String)
            _ShortName = value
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

    Private _UDFCode As String
    Public Property UDFCode() As String
        Get
            Return _UDFCode
        End Get
        Set(ByVal value As String)
            _UDFCode = value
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

    Private _ProcessCode As Integer
    Public Property ProcessCode() As Integer
        Get
            Return _ProcessCode
        End Get
        Set(ByVal value As Integer)
            _ProcessCode = value
        End Set
    End Property

    Private _DefaultLabourCharge As Double
    Public Property DefaultLabourCharge() As Double
        Get
            Return _DefaultLabourCharge
        End Get
        Set(ByVal value As Double)
            _DefaultLabourCharge = value
        End Set
    End Property

    Private _ManagePayroll As Byte
    Public Property ManagePayroll() As Byte
        Get
            Return _ManagePayroll
        End Get
        Set(ByVal value As Byte)
            _ManagePayroll = value
        End Set
    End Property

    Private _SalaryType As Byte
    Public Property SalaryType() As Byte
        Get
            Return _SalaryType
        End Get
        Set(ByVal value As Byte)
            _SalaryType = value
        End Set
    End Property

    Private _InTime As DateTime
    Public Property InTime() As DateTime
        Get
            Return _InTime
        End Get
        Set(ByVal value As DateTime)
            _InTime = value
        End Set
    End Property

    Private _OutTime As DateTime
    Public Property OutTime() As DateTime
        Get
            Return _OutTime
        End Get
        Set(ByVal value As DateTime)
            _OutTime = value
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

End Class
