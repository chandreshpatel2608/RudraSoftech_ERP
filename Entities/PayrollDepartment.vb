<Serializable()> _
Public Class PayrollDepartment
    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _Department_Name As String

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property Department_Name() As String
        Get
            Return _Department_Name
        End Get
        Set(ByVal Value As String)
            _Department_Name = Value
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
