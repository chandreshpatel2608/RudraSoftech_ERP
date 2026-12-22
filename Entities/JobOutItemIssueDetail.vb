<Serializable()> _
Public Class JobOutItemIssueDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal value As Integer)
            _Code = value
        End Set
    End Property

    Private _HeaderCode As Integer
    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal value As Integer)
            _HeaderCode = value
        End Set
    End Property

    Private _ItemCode As Integer
    Public Property ItemCode() As Integer
        Get
            Return _ItemCode
        End Get
        Set(ByVal value As Integer)
            _ItemCode = value
        End Set
    End Property

    Private _TagItemCode As Integer
    Public Property TagItemCode() As Integer
        Get
            Return _TagItemCode
        End Get
        Set(ByVal value As Integer)
            _TagItemCode = value
        End Set
    End Property

    Private _Quantity As Double
    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property

    Private _Pcs As Double
    Public Property Pcs() As Double
        Get
            Return _Pcs
        End Get
        Set(ByVal value As Double)
            _Pcs = value
        End Set
    End Property

    Private _CostRate As Double
    Public Property CostRate() As Double
        Get
            Return _CostRate
        End Get
        Set(ByVal value As Double)
            _CostRate = value
        End Set
    End Property

    Private _Amount As Double
    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            _Amount = value
        End Set
    End Property

    Private _ItemStatus As Byte
    Public Property ItemStatus() As Byte
        Get
            Return _ItemStatus
        End Get
        Set(ByVal value As Byte)
            _ItemStatus = value
        End Set
    End Property

    Private _SizeCode As Integer
    Public Property SizeCode() As Integer
        Get
            Return _SizeCode
        End Get
        Set(ByVal value As Integer)
            _SizeCode = value
        End Set
    End Property

    Private _ColorCode As Integer
    Public Property ColorCode() As Integer
        Get
            Return _ColorCode
        End Get
        Set(ByVal value As Integer)
            _ColorCode = value
        End Set
    End Property

    Private _DesignCode As Integer
    Public Property DesignCode() As Integer
        Get
            Return _DesignCode
        End Get
        Set(ByVal value As Integer)
            _DesignCode = value
        End Set
    End Property

    Private _LotNoCode As Integer
    Public Property LotNoCode() As Integer
        Get
            Return _LotNoCode
        End Get
        Set(ByVal value As Integer)
            _LotNoCode = value
        End Set
    End Property

    Private _CalculateInAverageQuantity As Byte
    Public Property CalculateInAverageQuantity() As Integer
        Get
            Return _CalculateInAverageQuantity
        End Get
        Set(ByVal value As Integer)
            _CalculateInAverageQuantity = value
        End Set
    End Property

End Class
