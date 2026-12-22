<Serializable()> _
Public Class JobOutItemRecievedDetail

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

    Private _LotNoCode As Integer
    Public Property LotNoCode() As Integer
        Get
            Return _LotNoCode
        End Get
        Set(ByVal value As Integer)
            _LotNoCode = value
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

    Private _Quantity As Double
    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property

    Private _LabourPerQuantity As Double
    Public Property LabourPerQuantity() As Double
        Get
            Return _LabourPerQuantity
        End Get
        Set(ByVal value As Double)
            _LabourPerQuantity = value
        End Set
    End Property

    Private _JobOrderDetailCode As Integer
    Public Property JobOrderDetailCode() As Integer
        Get
            Return _JobOrderDetailCode
        End Get
        Set(ByVal value As Integer)
            _JobOrderDetailCode = value
        End Set
    End Property

End Class
