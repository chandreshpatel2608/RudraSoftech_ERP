<Serializable()> _
Public Class CustomerGroup
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _PrivateGroup As Byte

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

    Public Property PrivateGroup() As Byte
        Get
            Return _PrivateGroup
        End Get
        Set(ByVal Value As Byte)
            _PrivateGroup = Value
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
