<Serializable()> _
Public Class ItemCategory
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _ShortName As String
    Private _UOMCode As Integer
    Private _UserCode As Integer
    Private _BarCodeStyle As Byte
    Private _CompanyCode As Integer

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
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

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    
    Public Property UOMCode() As Integer
        Get
            Return _UOMCode
        End Get
        Set(ByVal Value As Integer)
            _UOMCode = Value
        End Set
    End Property


    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal value As Integer)
            _UserCode = value
        End Set
    End Property

    Public Property BarCodeStyle() As Integer
        Get
            Return _BarCodeStyle
        End Get
        Set(ByVal value As Integer)
            _BarCodeStyle = value
        End Set
    End Property
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value
        End Set
    End Property

End Class
