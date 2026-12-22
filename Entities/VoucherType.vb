<Serializable()> _
Public Class VoucherType
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _Prefix As String
    Private _Sufix As String
    Private _Digit As Byte
    Private _CompanyCode As Integer
    Private _DocumentNoStartFrom As Integer
    Private _ShowYear As Byte

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property


    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    Public Property Prefix() As String
        Get
            Return _Prefix
        End Get
        Set(ByVal Value As String)
            _Prefix = Value
        End Set
    End Property

    Public Property Sufix() As String
        Get
            Return _Sufix
        End Get
        Set(ByVal Value As String)
            _Sufix = Value
        End Set
    End Property

    Public Property Digit() As Byte
        Get
            Return _Digit
        End Get
        Set(ByVal Value As Byte)
            _Digit = Value
        End Set
    End Property

    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property

    Public Property DocumentNoStartFrom() As Integer
        Get
            Return _DocumentNoStartFrom
        End Get
        Set(ByVal Value As Integer)
            _DocumentNoStartFrom = Value
        End Set
    End Property

    Public Property ShowYear() As Byte
        Get
            Return _ShowYear
        End Get
        Set(ByVal Value As Byte)
            _ShowYear = Value
        End Set
    End Property

End Class
