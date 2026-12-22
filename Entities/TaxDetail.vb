<Serializable()> _
Public Class TaxDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _Value As Double
    Private _EffectiveDate As DateTime
    Private _CompanyCode As Integer
    Private _IsDefaultTax As Byte

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal value As Integer)
            _HeaderCode = value
        End Set
    End Property

    Public Property Value() As Double
        Get
            Return _Value
        End Get
        Set(ByVal value As Double)
            _Value = value
        End Set
    End Property

    Public Property EffectiveDate() As DateTime
        Get
            Return _EffectiveDate
        End Get
        Set(ByVal value As DateTime)
            _EffectiveDate = value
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

    Public Property IsDefaultTax() As Byte
        Get
            Return _IsDefaultTax
        End Get
        Set(ByVal value As Byte)
            _IsDefaultTax = value
        End Set
    End Property

End Class
