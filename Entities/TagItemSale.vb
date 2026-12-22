<Serializable()> _
Public Class TagItemSale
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

    Private _TagItemCode As Integer
    Public Property TagItemCode() As Integer
        Get
            Return _TagItemCode
        End Get
        Set(ByVal value As Integer)
            _TagItemCode = value
        End Set
    End Property

    Private _SalesDate As DateTime
    Public Property SalesDate() As DateTime
        Get
            Return _SalesDate
        End Get
        Set(ByVal value As DateTime)
            _SalesDate = value
        End Set
    End Property

    Private _SalesQuantity As Double
    Public Property SalesQuantity() As Double
        Get
            Return _SalesQuantity
        End Get
        Set(ByVal value As Double)
            _SalesQuantity = value
        End Set
    End Property

    Private _SalesCode As Integer
    Public Property SalesCode() As Integer
        Get
            Return _SalesCode
        End Get
        Set(ByVal value As Integer)
            _SalesCode = value
        End Set
    End Property

    Private _StockEntryType As Byte
    Public Property StockEntryType() As Integer
        Get
            Return _StockEntryType
        End Get
        Set(ByVal value As Integer)
            _StockEntryType = value
        End Set
    End Property

End Class
