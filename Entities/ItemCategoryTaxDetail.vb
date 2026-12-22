<Serializable()> _
Public Class ItemCategoryTaxDetail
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

    Private _HeaderCode As Integer
    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal Value As Integer)
            _HeaderCode = Value
        End Set
    End Property

    Private _TaxCode As Integer
    Public Property TaxCode() As Integer
        Get
            Return _TaxCode
        End Get
        Set(ByVal Value As Integer)
            _TaxCode = Value
        End Set
    End Property

    Private _TaxDetailCode As Integer
    Public Property TaxDetailCode() As Integer
        Get
            Return _TaxDetailCode
        End Get
        Set(ByVal Value As Integer)
            _TaxDetailCode = Value
        End Set
    End Property


    Private _TaxRate As Double
    Public Property TaxRate() As Double
        Get
            Return _TaxRate
        End Get
        Set(ByVal Value As Double)
            _TaxRate = Value
        End Set
    End Property

    Private _EffectiveDate As DateTime
    Public Property EffectiveDate() As DateTime
        Get
            Return _EffectiveDate
        End Get
        Set(ByVal Value As DateTime)
            _EffectiveDate = Value
        End Set
    End Property


End Class
