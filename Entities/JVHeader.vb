<Serializable()> _
Public Class JVHeader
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

    Private _VoucherTypeCode As Integer
    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal Value As Integer)
            _VoucherTypeCode = Value
        End Set
    End Property

    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property

    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal Value As Integer)
            _UserCode = Value
        End Set
    End Property

    Private _YearCode As Integer
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal Value As Integer)
            _YearCode = Value
        End Set
    End Property
    Private _DocumentNoPrefix As String
    Public Property DocumentNoPrefix() As String
        Get
            Return _DocumentNoPrefix
        End Get
        Set(ByVal Value As String)
            _DocumentNoPrefix = Value
        End Set
    End Property


    Private _DocumentNo As String
    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal Value As String)
            _DocumentNo = Value
        End Set
    End Property

    Private _DocumentNoSufix As String
    Public Property DocumentNoSufix() As String
        Get
            Return _DocumentNoSufix
        End Get
        Set(ByVal Value As String)
            _DocumentNoSufix = Value
        End Set
    End Property


    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal Value As DateTime)
            _DocumentDate = Value
        End Set
    End Property

    Private _Notes As String
    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal Value As String)
            _Notes = Value
        End Set
    End Property

End Class
