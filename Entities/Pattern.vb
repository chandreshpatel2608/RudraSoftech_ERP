<Serializable()> _
Public Class Pattern
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _ShortName As String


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

    Public Property ShortName() As String
        Get
            Return _ShortName
        End Get
        Set(ByVal Value As String)
            _ShortName = Value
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


End Class
