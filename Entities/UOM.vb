<Serializable()> _
Public Class UOM
    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _Name As String
    Private _Symbol As String
    Private _DecimalPlace As Byte
    Private _CalculatorRequired As Byte
    Private _CalculatorFormula As Double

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

    Public Property Symbol() As String
        Get
            Return _Symbol
        End Get
        Set(ByVal Value As String)
            _Symbol = Value
        End Set
    End Property

    Public Property DecimalPlace() As Byte
        Get
            Return _DecimalPlace
        End Get
        Set(ByVal Value As Byte)
            _DecimalPlace = Value
        End Set
    End Property

    Public Property CalculatorRequired() As Byte
        Get
            Return _CalculatorRequired
        End Get
        Set(ByVal Value As Byte)
            _CalculatorRequired = Value
        End Set
    End Property
    Public Property CalculatorFormula() As Byte
        Get
            Return _CalculatorFormula
        End Get
        Set(ByVal Value As Byte)
            _CalculatorFormula = Value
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
