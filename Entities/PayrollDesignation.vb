<Serializable()> _
Public Class PayrollDesignation
    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _DesignationName As String

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property DesignationName() As String
        Get
            Return _DesignationName
        End Get
        Set(ByVal Value As String)
            _DesignationName = Value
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
