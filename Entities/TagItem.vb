<Serializable()> _
Public Class TagItem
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

    Private _ShortName As String
    Public Property ShortName() As String
        Get
            Return _ShortName
        End Get
        Set(ByVal value As String)
            _ShortName = value
        End Set
    End Property

    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Private _BarCode As String
    Public Property BarCode() As String
        Get
            Return _BarCode
        End Get
        Set(ByVal value As String)
            _BarCode = value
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

    Private _ColorCode As Integer
    Public Property ColorCode() As Integer
        Get
            Return _ColorCode
        End Get
        Set(ByVal value As Integer)
            _ColorCode = value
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

    Private _DesignCode As Integer
    Public Property DesignCode() As Integer
        Get
            Return _DesignCode
        End Get
        Set(ByVal value As Integer)
            _DesignCode = value
        End Set
    End Property


    Private _PurchaseCode As Integer
    Public Property PurchaseCode() As Integer
        Get
            Return _PurchaseCode
        End Get
        Set(ByVal value As Integer)
            _PurchaseCode = value
        End Set
    End Property

    Private _PurchaseDetailCode As Integer
    Public Property PurchaseDetailCode() As Integer
        Get
            Return _PurchaseDetailCode
        End Get
        Set(ByVal value As Integer)
            _PurchaseDetailCode = value
        End Set
    End Property

    Private _PurchaseDate As Date
    Public Property PurchaseDate() As Date
        Get
            Return _PurchaseDate
        End Get
        Set(ByVal value As Date)
            _PurchaseDate = value
        End Set
    End Property

    Private _SupplierCode As Integer
    Public Property SupplierCode() As Integer
        Get
            Return _SupplierCode
        End Get
        Set(ByVal value As Integer)
            _SupplierCode = value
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

    Private _SaleQuantity As Double
    Public Property SaleQuantity() As Double
        Get
            Return _SaleQuantity
        End Get
        Set(ByVal value As Double)
            _SaleQuantity = value
        End Set
    End Property

    Private _CostPrice As Double
    Public Property CostPrice() As Double
        Get
            Return _CostPrice
        End Get
        Set(ByVal value As Double)
            _CostPrice = value
        End Set
    End Property

    Private _PurchasePrice As Double
    Public Property PurchasePrice() As Double
        Get
            Return _PurchasePrice
        End Get
        Set(ByVal value As Double)
            _PurchasePrice = value
        End Set
    End Property

    Private _MarkUpValue As Double
    Public Property MarkUpValue() As Double
        Get
            Return _MarkUpValue
        End Get
        Set(ByVal value As Double)
            _MarkUpValue = value
        End Set
    End Property

    Private _MarkUpPercentage As Integer
    Public Property MarkUpPercentage() As Integer
        Get
            Return _MarkUpPercentage
        End Get
        Set(ByVal value As Integer)
            _MarkUpPercentage = value
        End Set
    End Property

    Private _DiscountPercentage As Double
    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
            _DiscountPercentage = value
        End Set
    End Property

   
    Private _TagPrice As Double
    Public Property TagPrice() As Double
        Get
            Return _TagPrice
        End Get
        Set(ByVal value As Double)
            _TagPrice = value
        End Set
    End Property


    Private _SellRate As Double
    Public Property SellRate() As Double
        Get
            Return _SellRate
        End Get
        Set(ByVal value As Double)
            _SellRate = value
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

    Private _YearCode As Integer
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal value As Integer)
            _YearCode = value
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

    Private _Notes As String
    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal value As String)
            _Notes = value
        End Set
    End Property

    Private _BarCodePrinted As Byte
    Public Property BarCodePrinted() As Byte
        Get
            Return _BarCodePrinted
        End Get
        Set(ByVal value As Byte)
            _BarCodePrinted = value
        End Set
    End Property

    Private _ReferenceNo As String
    Public Property ReferenceNo() As String
        Get
            Return _ReferenceNo
        End Get
        Set(ByVal value As String)
            _ReferenceNo = value
        End Set
    End Property

    Private _SupplierGroupCode As Integer
    Public Property SupplierGroupCode() As Integer
        Get
            Return _SupplierGroupCode
        End Get
        Set(ByVal value As Integer)
            _SupplierGroupCode = value
        End Set
    End Property

    Private _IsWeightable As Byte
    Public Property IsWeightable() As Byte
        Get
            Return _IsWeightable
        End Get
        Set(ByVal value As Byte)
            _IsWeightable = value
        End Set
    End Property

    Private _Weight As Double
    Public Property Weight() As Double
        Get
            Return _Weight
        End Get
        Set(ByVal value As Double)
            _Weight = value
        End Set
    End Property

    Private _AllowSellAsFree As Byte
    Public Property AllowSellAsFree() As Byte
        Get
            Return _AllowSellAsFree
        End Get
        Set(ByVal value As Byte)
            _AllowSellAsFree = value
        End Set
    End Property


    Private _MinQuantity As Double
    Public Property MinQuantity() As Double
        Get
            Return _MinQuantity
        End Get
        Set(ByVal value As Double)
            _MinQuantity = value
        End Set
    End Property

    Private _MaxQuantity As Double
    Public Property MaxQuantity() As Double
        Get
            Return _MaxQuantity
        End Get
        Set(ByVal value As Double)
            _MaxQuantity = value
        End Set
    End Property

    Private _ReOrderQuantityLevel As Double
    Public Property ReOrderQuantityLevel() As Double
        Get
            Return _ReOrderQuantityLevel
        End Get
        Set(ByVal value As Double)
            _ReOrderQuantityLevel = value
        End Set
    End Property

    Private _MinReOrderQuantity As Double
    Public Property MinReOrderQuantity() As Double
        Get
            Return _MinReOrderQuantity
        End Get
        Set(ByVal value As Double)
            _MinReOrderQuantity = value
        End Set
    End Property


    Private _IsDeleted As Byte
    Public Property IsDeleted() As Byte
        Get
            Return _IsDeleted
        End Get
        Set(ByVal value As Byte)
            _IsDeleted = value
        End Set
    End Property


    Private _SecreatCode As String
    Public Property SecreatCode() As String
        Get
            Return _SecreatCode
        End Get
        Set(ByVal value As String)
            _SecreatCode = value
        End Set
    End Property

    Private _StockEntryType As Byte
    Public Property StockEntryType() As Byte
        Get
            Return _StockEntryType
        End Get
        Set(ByVal value As Byte)
            _StockEntryType = value
        End Set
    End Property

    Private _SalesManCommission As Double
    Public Property SalesManCommission() As Double
        Get
            Return _SalesManCommission
        End Get
        Set(ByVal value As Double)
            _SalesManCommission = value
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

    Private _ProductionQuantity As Double
    Public Property ProductionQuantity() As Double
        Get
            Return _ProductionQuantity
        End Get
        Set(ByVal value As Double)
            _ProductionQuantity = value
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

    Private _PurchaseReturnQuantity As Double
    Public Property PurchaseReturnQuantity() As Double
        Get
            Return _PurchaseReturnQuantity
        End Get
        Set(ByVal value As Double)
            _PurchaseReturnQuantity = value
        End Set
    End Property

    Private _SalesReturnQuantity As Double
    Public Property SalesReturnQuantity() As Double
        Get
            Return _SalesReturnQuantity
        End Get
        Set(ByVal value As Double)
            _SalesReturnQuantity = value
        End Set
    End Property

    Private _CurrentStock As Double
    Public Property CurrentStock() As Double
        Get
            Return _CurrentStock
        End Get
        Set(ByVal value As Double)
            _CurrentStock = value
        End Set
    End Property

    Private _ImageName As String
    Public Property ImageName() As String
        Get
            Return _ImageName
        End Get
        Set(ByVal value As String)
            _ImageName = value
        End Set
    End Property

    Private _ProductionHeaderCode As Integer
    Public Property ProductionHeaderCode() As Integer
        Get
            Return _ProductionHeaderCode
        End Get
        Set(ByVal value As Integer)
            _ProductionHeaderCode = value
        End Set
    End Property

    Private _ProductionDetailCode As Integer
    Public Property ProductionDetailCode() As Integer
        Get
            Return _ProductionDetailCode
        End Get
        Set(ByVal value As Integer)
            _ProductionDetailCode = value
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

    Private _WholeSalesRate As Double
    Public Property WholeSalesRate() As Double
        Get
            Return _WholeSalesRate
        End Get
        Set(ByVal value As Double)
            _WholeSalesRate = value
        End Set
    End Property

End Class
