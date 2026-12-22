<Serializable()> _
Public Class PurchaseDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _HeaderCode As Integer
    Private _ItemCode As Integer
    Private _ColorCode As Integer
    Private _SizeCode As Integer
    Private _LotNoCode As Integer
    Private _Quantity As Double
    Private _Pcs As Double
    Private _Rate As Double
    Private _CostRate As Double
    Private _MRPPercentage As Double
    Private _MRPAmount As Double
    Private _SellRate As Double
    Private _TotalAmount As Double
    Private _ReferenceNo As String
    Private _SrNo As String
    Private _IsItemInExistingStock As Byte
    Private _SecreatCode As String
    Private _VatPercentage As Double
    Private _AddVatPercentage As Double
    Private _VatAmount As Double
    Private _AddVatAmount As Double
    Private _ItemShortName As String
    Private _DesignCode As Integer
    Private _CompanyBarcode As String
    Private _WholeSalesRate As Double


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

    Public Property ItemCode() As Integer
        Get
            Return _ItemCode
        End Get
        Set(ByVal value As Integer)
            _ItemCode = value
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

    Public Property SizeCode() As Integer
        Get
            Return _SizeCode
        End Get
        Set(ByVal value As Integer)
            _SizeCode = value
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

    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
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


    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            _Rate = value
        End Set
    End Property

    Public Property CostRate() As Double
        Get
            Return _CostRate
        End Get
        Set(ByVal value As Double)
            _CostRate = value
        End Set
    End Property

    Public Property MRPAmount() As Double
        Get
            Return _MRPAmount
        End Get
        Set(ByVal value As Double)
            _MRPAmount = value
        End Set
    End Property
    '
    Public Property SellRate() As Double
        Get
            Return _SellRate
        End Get
        Set(ByVal value As Double)
            _SellRate = value
        End Set
    End Property

    Public Property TotalAmount() As Double
        Get
            Return _TotalAmount
        End Get
        Set(ByVal value As Double)
            _TotalAmount = value
        End Set
    End Property
    Public Property SrNo() As String
        Get
            Return _SrNo
        End Get
        Set(ByVal value As String)
            _SrNo = value
        End Set
    End Property
    Public Property ReferenceNo() As String
        Get
            Return _ReferenceNo
        End Get
        Set(ByVal value As String)
            _ReferenceNo = value
        End Set
    End Property

    Public Property IsItemInExistingStock() As Byte
        Get
            Return _IsItemInExistingStock
        End Get
        Set(ByVal value As Byte)
            _IsItemInExistingStock = value
        End Set
    End Property

    Public Property SecreatCode() As String
        Get
            Return _SecreatCode
        End Get
        Set(ByVal value As String)
            _SecreatCode = value
        End Set
    End Property

    Public Property VatPercentage() As Double
        Get
            Return _VatPercentage
        End Get
        Set(ByVal value As Double)
            _VatPercentage = value
        End Set
    End Property

    Public Property AddVatPercentage() As Double
        Get
            Return _AddVatPercentage
        End Get
        Set(ByVal value As Double)
            _AddVatPercentage = value
        End Set
    End Property

    Public Property VatAmount() As Double
        Get
            Return _VatAmount
        End Get
        Set(ByVal value As Double)
            _VatAmount = value
        End Set
    End Property

    Public Property AddVatAmount() As Double
        Get
            Return _AddVatAmount
        End Get
        Set(ByVal value As Double)
            _AddVatAmount = value
        End Set
    End Property

    Public Property ItemShortName() As String
        Get
            Return _ItemShortName
        End Get
        Set(ByVal value As String)
            _ItemShortName = value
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

    Private _CSTPercentage As Double
    Public Property CSTPercentage() As Double
        Get
            Return _CSTPercentage
        End Get
        Set(ByVal value As Double)
            _CSTPercentage = value
        End Set
    End Property

    Private _CSTAmount As Double
    Public Property CSTAmount() As Double
        Get
            Return _CSTAmount
        End Get
        Set(ByVal value As Double)
            _CSTAmount = value
        End Set
    End Property

    Public Property CompanyBarcode() As String
        Get
            Return _CompanyBarcode
        End Get
        Set(ByVal value As String)
            _CompanyBarcode = value
        End Set
    End Property


    Public Property WholeSalesRate() As Double
        Get
            Return _WholeSalesRate
        End Get
        Set(ByVal value As Double)
            _WholeSalesRate = value
        End Set
    End Property

End Class
