<Serializable()> _
Public Class SalesDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _TagItemCode As Integer
    Private _Quantity As Double

    Private _Rate As Double
    Private _VATPercentage As Double
    Private _VATAmount As Double
    Private _AddVATPercentage As Double
    Private _AddVATAmount As Double
    Private _Amount As Double
    Private _dRate As Double
    Private _dAmount As Double
    Private _LessPercentage As Double
    Private _LessAmount As Double
    Private _NetRate As Double
    Private _AddCharges As Double
    Private _ProfitAmount As Double
    Private _ItemNotes As String
    Private _Pcs As Double
    Private _QuantityDescription As String
    Private _IsReturnItem As Byte
    Private _ItemCode As Integer

    Private _CSTPercentage As Double
    Private _CSTAmount As Double

    Private _SizeCode As Integer
    Private _ColorCode As Integer
    Private _DesignCode As Integer
    Private _LotNoCode As Integer
    Private _ChalanDate As Date
    Private _SalesStockEntryType As Byte
    Private _FreeQuantity As Double
    Private _Delivered As Byte
    Private _SalesManCode As Integer
    Private _JobOrderDetailCode As Integer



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

    Public Property TagItemCode() As Integer
        Get
            Return _TagItemCode
        End Get
        Set(ByVal value As Integer)
            _TagItemCode = value
        End Set
    End Property
   

    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property
    Public Property DRate() As Double
        Get
            Return _dRate
        End Get
        Set(ByVal value As Double)
            _dRate = value
        End Set
    End Property
    Public Property DAmt() As Double
        Get
            Return _dAmount
        End Get
        Set(ByVal value As Double)
            _dAmount = value
        End Set
    End Property
    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            _Rate = value
        End Set
    End Property


    Public Property VATPercentage() As Double
        Get
            Return _VATPercentage
        End Get
        Set(ByVal value As Double)
            _VATPercentage = value
        End Set
    End Property

    Public Property VATAmount() As Double
        Get
            Return _VATAmount
        End Get
        Set(ByVal value As Double)
            _VATAmount = value
        End Set
    End Property


    Public Property AddVATPercentage() As Double
        Get
            Return _AddVATPercentage
        End Get
        Set(ByVal value As Double)
            _AddVATPercentage = value
        End Set
    End Property

    Public Property AddVATAmount() As Double
        Get
            Return _AddVATAmount
        End Get
        Set(ByVal value As Double)
            _AddVATAmount = value
        End Set
    End Property

    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            _Amount = value
        End Set
    End Property

    Public Property ProfitAmount() As Double
        Get
            Return _ProfitAmount
        End Get
        Set(ByVal value As Double)
            _ProfitAmount = value
        End Set
    End Property

    Public Property LessPercentage() As Double
        Get
            Return _LessPercentage
        End Get
        Set(ByVal value As Double)
            _LessPercentage = value
        End Set
    End Property

    Public Property LessAmount() As Double
        Get
            Return _LessAmount
        End Get
        Set(ByVal value As Double)
            _LessAmount = value
        End Set
    End Property

    Public Property NetRate() As Double
        Get
            Return _NetRate
        End Get
        Set(ByVal value As Double)
            _NetRate = value
        End Set
    End Property

    Public Property AddCharges() As Double
        Get
            Return _AddCharges
        End Get
        Set(ByVal value As Double)
            _AddCharges = value
        End Set
    End Property

    Public Property ItemNotes() As String
        Get
            Return _ItemNotes
        End Get
        Set(ByVal value As String)
            _ItemNotes = value
        End Set
    End Property

    Public Property QuantityDescription() As String
        Get
            Return _QuantityDescription
        End Get
        Set(ByVal value As String)
            _QuantityDescription = value
        End Set
    End Property

    Public Property Pcs() As Double
        Get
            Return _Pcs
        End Get
        Set(ByVal value As Double)
            _Pcs = value
        End Set
    End Property

    Public Property IsReturnItem() As Byte
        Get
            Return _IsReturnItem
        End Get
        Set(ByVal value As Byte)
            _IsReturnItem = value
        End Set
    End Property

    Public Property ItemCode() As Integer
        Get
            Return _ItemCode
        End Get
        Set(ByVal value As Integer)
            _ItemCode = value
        End Set
    End Property

    Private _ItemName As String
    Public Property ItemName() As String
        Get
            Return _ItemName
        End Get
        Set(ByVal value As String)
            _ItemName = value
        End Set
    End Property

    Public Property CSTPercentage() As Double
        Get
            Return _CSTPercentage
        End Get
        Set(ByVal value As Double)
            _CSTPercentage = value
        End Set
    End Property

    Public Property CSTAmount() As Double
        Get
            Return _CSTAmount
        End Get
        Set(ByVal value As Double)
            _CSTAmount = value
        End Set
    End Property

    Public Property SizeCode() As Integer
        Get
            Return _SizeCode
        End Get
        Set(ByVal value As Integer)
            _SizeCode = value
        End Set
    End Property

    Public Property ColorCode() As Integer
        Get
            Return _ColorCode
        End Get
        Set(ByVal value As Integer)
            _ColorCode = value
        End Set
    End Property

    Public Property DesignCode() As Integer
        Get
            Return _DesignCode
        End Get
        Set(ByVal value As Integer)
            _DesignCode = value
        End Set
    End Property

    Public Property LotNoCode() As Integer
        Get
            Return _LotNoCode
        End Get
        Set(ByVal value As Integer)
            _LotNoCode = value
        End Set
    End Property
    Public Property ChalanDate() As Date
        Get
            Return _ChalanDate
        End Get
        Set(ByVal value As Date)
            _ChalanDate = value
        End Set
    End Property
    Public Property SalesStockEntryType() As Byte
        Get
            Return _SalesStockEntryType
        End Get
        Set(ByVal value As Byte)
            _SalesStockEntryType = value
        End Set
    End Property

    Public Property FreeQuantity() As Double
        Get
            Return _FreeQuantity
        End Get
        Set(ByVal value As Double)
            _FreeQuantity = value
        End Set
    End Property

    Public Property Delivered() As Byte
        Get
            Return _Delivered
        End Get
        Set(ByVal value As Byte)
            _Delivered = value
        End Set
    End Property

    Public Property SalesManCode() As Integer
        Get
            Return _SalesManCode
        End Get
        Set(ByVal value As Integer)
            _SalesManCode = value
        End Set
    End Property

    Public Property JobOrderDetailCode() As Integer
        Get
            Return _JobOrderDetailCode
        End Get
        Set(ByVal value As Integer)
            _JobOrderDetailCode = value
        End Set
    End Property



End Class

