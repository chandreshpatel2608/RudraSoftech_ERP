<Serializable()> _
Public Class User
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String

    Private _Address1 As String
    Private _Address2 As String

    Private _CityCode As Integer

    Private _PinCode As String

    Private _PhoneNo As String
    Private _MobileNo As String

    Private _LoginID As String
    Private _Password As String

    Private _UserType As Byte
    Private _LoginOpen As Byte

    Private _LoginActive As Byte

    Private _TopLeftDashBoardCode As Integer
    Private _TopRightDashBoardCode As Integer
    Private _BottomLeftDashBoardCode As Integer
    Private _BottomRightDashBoardCode As Integer

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property LoginID() As String
        Get
            Return _LoginID
        End Get
        Set(ByVal value As String)
            _LoginID = value
        End Set
    End Property

    Public Property Password() As String
        Get
            Return _Password
        End Get
        Set(ByVal value As String)
            _Password = value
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

    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal value As String)
            _PhoneNo = value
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

    Public Property UserType() As Byte
        Get
            Return _UserType
        End Get
        Set(ByVal value As Byte)
            _UserType = value
        End Set
    End Property

    Public Property LoginOpen() As Byte
        Get
            Return _LoginOpen
        End Get
        Set(ByVal value As Byte)
            _LoginOpen = value
        End Set
    End Property

    Public Property LoginActive() As Byte
        Get
            Return _LoginActive
        End Get
        Set(ByVal value As Byte)
            _LoginActive = value
        End Set
    End Property

    Public Property TopLeftDashBoardCode() As Integer
        Get
            Return _TopLeftDashBoardCode
        End Get
        Set(ByVal value As Integer)
            _TopLeftDashBoardCode = value
        End Set
    End Property

    Public Property TopRightDashBoardCode() As Integer
        Get
            Return _TopRightDashBoardCode
        End Get
        Set(ByVal value As Integer)
            _TopRightDashBoardCode = value
        End Set
    End Property

    Public Property BottomLeftDashBoardCode() As Integer
        Get
            Return _BottomLeftDashBoardCode
        End Get
        Set(ByVal value As Integer)
            _BottomLeftDashBoardCode = value
        End Set
    End Property

    Public Property BottomRightDashBoardCode() As Integer
        Get
            Return _BottomRightDashBoardCode
        End Get
        Set(ByVal value As Integer)
            _BottomRightDashBoardCode = value
        End Set
    End Property

    Private _AllowBackDatedEntry As Byte
    Public Property AllowBackDatedEntry() As Byte
        Get
            Return _AllowBackDatedEntry
        End Get
        Set(ByVal value As Byte)
            _AllowBackDatedEntry = value
        End Set
    End Property

End Class

