<Serializable()> _
Public Class Company
    Inherits BaseEntitiesComponent

    Private _Code As Integer

    Private _ShortName As String

    Private _Name As String
    Private _Address1 As String
    Private _Address2 As String
    Private _CityCode As Integer
    Private _PinCode As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _STNo As String
    Private _CSTNo As String
    Private _EmailID As String
    Private _WebSite As String

    Private _SalesBillFileName As String
    Private _WholeSaleBillFileName As String

    Private _PrintMode As Byte
    Private _PanNo As String

    Public Property PanNo() As String
        Get
            Return _PanNo
        End Get
        Set(ByVal value As String)
            _PanNo = value
        End Set
    End Property


    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property ShortName() As String
        Get
            Return _ShortName
        End Get
        Set(ByVal value As String)
            _ShortName = value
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


    Public Property SalesBillFileName() As String
        Get
            Return _SalesBillFileName
        End Get
        Set(ByVal value As String)
            _SalesBillFileName = value
        End Set
    End Property

    Public Property WholeSaleBillFileName() As String
        Get
            Return _WholeSaleBillFileName
        End Get
        Set(ByVal value As String)
            _WholeSaleBillFileName = value
        End Set
    End Property


    Public Property PrintMode() As Byte
        Get
            Return _PrintMode
        End Get
        Set(ByVal value As Byte)
            _PrintMode = value
        End Set
    End Property


End Class
