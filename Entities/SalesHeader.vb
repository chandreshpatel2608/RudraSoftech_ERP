<Serializable()> _
Public Class SalesHeader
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

    Private _VoucherTypeCode As Integer
    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal value As Integer)
            _VoucherTypeCode = value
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

    Private _DocumentNoPrefix As String
    Public Property DocumentNoPrefix() As String
        Get
            Return _DocumentNoPrefix
        End Get
        Set(ByVal value As String)
            _DocumentNoPrefix = value
        End Set
    End Property

    Private _DocumentNo As String

    Public Property DocumentNo() As String
        Get
            Return _DocumentNo
        End Get
        Set(ByVal value As String)
            _DocumentNo = value
        End Set
    End Property


    Private _DocumentNoSufix As String
    Public Property DocumentNoSufix() As String
        Get
            Return _DocumentNoSufix
        End Get
        Set(ByVal value As String)
            _DocumentNoSufix = value
        End Set
    End Property


    Private _DocumentDate As Date
    Public Property DocumentDate() As Date
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As Date)
            _DocumentDate = value
        End Set
    End Property

    Private _SalesType As Byte
    Public Property SalesType() As Byte
        Get
            Return _SalesType
        End Get
        Set(ByVal value As Byte)
            _SalesType = value
        End Set
    End Property

    Private _InvoiceType As Byte
    Public Property InvoiceType() As Byte
        Get
            Return _InvoiceType
        End Get
        Set(ByVal value As Byte)
            _InvoiceType = value
        End Set
    End Property
    Private _UploadPic As String
    Public Property UploadPic() As String
        Get
            Return _UploadPic
        End Get
        Set(ByVal value As String)
            _UploadPic = value
        End Set
    End Property
    Private _DelearCode As Integer
    Public Property DelearCode() As Integer
        Get
            Return _DelearCode
        End Get
        Set(ByVal value As Integer)
            _DelearCode = value
        End Set
    End Property
    Private _CustomerCode As Integer
    Public Property CustomerCode() As Integer
        Get
            Return _CustomerCode
        End Get
        Set(ByVal value As Integer)
            _CustomerCode = value
        End Set
    End Property

    Private _CustomerCityCode As Integer
    Public Property CustomerCityCode() As Integer
        Get
            Return _CustomerCityCode
        End Get
        Set(ByVal value As Integer)
            _CustomerCityCode = value
        End Set
    End Property


    Private _DueDays As Integer
    Public Property DueDays() As Integer
        Get
            Return _DueDays
        End Get
        Set(ByVal value As Integer)
            _DueDays = value
        End Set
    End Property

    Private _DueDate As DateTime
    Public Property DueDate() As Date
        Get
            Return _DueDate
        End Get
        Set(ByVal value As Date)
            _DueDate = value
        End Set
    End Property

    Private _SalesManCode As Integer
    Public Property SalesManCode() As Integer
        Get
            Return _SalesManCode
        End Get
        Set(ByVal value As Integer)
            _SalesManCode = value
        End Set
    End Property
    Private _GrossDrAmount As Double
    Public Property GrossDrAmount() As Double
        Get
            Return _GrossDrAmount
        End Get
        Set(ByVal value As Double)
            _GrossDrAmount = value
        End Set
    End Property
    Private _GrossAmount As Double
    Public Property GrossAmount() As Double
        Get
            Return _GrossAmount
        End Get
        Set(ByVal value As Double)
            _GrossAmount = value
        End Set
    End Property

    Private _VATAmount As Double
    Public Property VATAmount() As Double
        Get
            Return _VATAmount
        End Get
        Set(ByVal value As Double)
            _VATAmount = value
        End Set
    End Property

    Private _AdditionalVAT As Double
    Public Property AdditionalVAT() As Double
        Get
            Return _AdditionalVAT
        End Get
        Set(ByVal value As Double)
            _AdditionalVAT = value
        End Set
    End Property



    Private _AdditionalCharges As Double
    Public Property AdditionalCharges() As Double
        Get
            Return _AdditionalCharges
        End Get
        Set(ByVal value As Double)
            _AdditionalCharges = value
        End Set
    End Property

    Private _DiscountAmount As Double
    Public Property DiscountAmount() As Double
        Get
            Return _DiscountAmount
        End Get
        Set(ByVal value As Double)
            _DiscountAmount = value
        End Set
    End Property

    '
    Private _DiscountPercentage As Double
    Public Property DiscountPercentage() As Double
        Get
            Return _DiscountPercentage
        End Get
        Set(ByVal value As Double)
            _DiscountPercentage = value
        End Set
    End Property

    Private _SalesReturnAmount As Double
    Public Property SalesReturnAmount() As Double
        Get
            Return _SalesReturnAmount
        End Get
        Set(ByVal value As Double)
            _SalesReturnAmount = value
        End Set
    End Property


    Private _RoundOffAmount As Double
    Public Property RoundOffAmount() As Double
        Get
            Return _RoundOffAmount
        End Get
        Set(ByVal value As Double)
            _RoundOffAmount = value
        End Set
    End Property

    Private _NetAmount As Double
    Public Property NetAmount() As Double
        Get
            Return _NetAmount
        End Get
        Set(ByVal value As Double)
            _NetAmount = value
        End Set
    End Property
    Private _DrNetAmount As Double
    Public Property DrNetAmount() As Double
        Get
            Return _DrNetAmount
        End Get
        Set(ByVal value As Double)
            _DrNetAmount = value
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

    Private _InterestRate As Double
    Public Property InterestRate() As Double
        Get
            Return _InterestRate
        End Get
        Set(ByVal value As Double)
            _InterestRate = value
        End Set
    End Property

    Private _PerDayInterest As Double
    Public Property PerDayInterest() As Double
        Get
            Return _PerDayInterest
        End Get
        Set(ByVal value As Double)
            _PerDayInterest = value
        End Set
    End Property

    Private _IsSettle As Byte
    Public Property IsSettle() As Byte
        Get
            Return _IsSettle
        End Get
        Set(ByVal value As Byte)
            _IsSettle = value
        End Set
    End Property

    Private _TotalProfitAmount As Double
    Public Property TotalProfitAmount() As Double
        Get
            Return _TotalProfitAmount
        End Get
        Set(ByVal value As Double)
            _TotalProfitAmount = value
        End Set
    End Property

    Private _CustomerName As String
    Public Property CustomerName() As String
        Get
            Return _CustomerName
        End Get
        Set(ByVal value As String)
            _CustomerName = value
        End Set
    End Property

    Private _Address1 As String
    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property

    'Address2
    Private _Address2 As String
    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
        End Set
    End Property

    Private _CityName As String
    Public Property CityName() As String
        Get
            Return _CityName
        End Get
        Set(ByVal value As String)
            _CityName = value
        End Set
    End Property

    Private _DeliveryDateTime As DateTime
    Public Property DeliveryDateTime() As DateTime
        Get
            Return _DeliveryDateTime
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDateTime = value
        End Set
    End Property

    Private _TrialDateTime As DateTime
    Public Property TrialDateTime() As DateTime
        Get
            Return _TrialDateTime
        End Get
        Set(ByVal value As DateTime)
            _TrialDateTime = value
        End Set
    End Property

    Private _ReceivedDrAmount As Double
    Public Property ReceivedDrAmount() As Double
        Get
            Return _ReceivedDrAmount
        End Get
        Set(ByVal value As Double)
            _ReceivedDrAmount = value
        End Set
    End Property
    Private _ReceivedAmount As Double
    Public Property ReceivedAmount() As Double
        Get
            Return _ReceivedAmount
        End Get
        Set(ByVal value As Double)
            _ReceivedAmount = value
        End Set
    End Property
    Private _OutStandingDrAmount As Double
    Public Property OutStandingDrAmount() As Double
        Get
            Return _OutStandingDrAmount
        End Get
        Set(ByVal value As Double)
            _OutStandingDrAmount = value
        End Set
    End Property
    Private _Warranty As Double
    Public Property Warranty() As Double
        Get
            Return _Warranty
        End Get
        Set(ByVal value As Double)
            _Warranty = value
        End Set
    End Property

    Private _OutStandingAmount As Double
    Public Property OutStandingAmount() As Double
        Get
            Return _OutStandingAmount
        End Get
        Set(ByVal value As Double)
            _OutStandingAmount = value
        End Set
    End Property 
    Private _ReceivedAmountCard As Double
    Public Property ReceivedAmountCard() As Double
        Get
            Return _ReceivedAmountCard
        End Get
        Set(ByVal value As Double)
            _ReceivedAmountCard = value
        End Set
    End Property

    Private _CardSwapPercentage As Double
    Public Property CardSwapPercentage() As Double
        Get
            Return _CardSwapPercentage
        End Get
        Set(ByVal value As Double)
            _CardSwapPercentage = value
        End Set
    End Property

    Private _VATPercentage As Double
    Public Property VATPercentage() As Double
        Get
            Return _VATPercentage
        End Get
        Set(ByVal value As Double)
            _VATPercentage = value
        End Set
    End Property

    Private _AddVATPercentage As Double
    Public Property AddVATPercentage() As Double
        Get
            Return _AddVATPercentage
        End Get
        Set(ByVal value As Double)
            _AddVATPercentage = value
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
    Private _EstimateCode As Integer
    Public Property EstimateCode() As Integer
        Get
            Return _EstimateCode
        End Get
        Set(ByVal value As Integer)
            _EstimateCode = value
        End Set
    End Property
    Private _BillCode As Integer
    Public Property BillCode() As Integer
        Get
            Return _BillCode
        End Get
        Set(ByVal value As Integer)
            _BillCode = value
        End Set
    End Property

    Private _AgentCode As Integer
    Public Property AgentCode() As Integer
        Get
            Return _AgentCode
        End Get
        Set(ByVal value As Integer)
            _AgentCode = value
        End Set
    End Property
    Private _TransportCode As Integer
    Public Property TransportCode() As Integer
        Get
            Return _TransportCode
        End Get
        Set(ByVal value As Integer)
            _TransportCode = value
        End Set
    End Property
    Private _Transport As String
    Public Property Transport() As String
        Get
            Return _Transport
        End Get
        Set(ByVal value As String)
            _Transport = value
        End Set
    End Property
    Private _Parcel As Integer
    Public Property Parcel() As Integer
        Get
            Return _Parcel
        End Get
        Set(ByVal value As Integer)
            _Parcel = value
        End Set
    End Property
    Private _LRNo As String
    Public Property LRNo() As String
        Get
            Return _LRNo
        End Get
        Set(ByVal value As String)
            _LRNo = value
        End Set
    End Property

    Private _FreightPercentage As Double
    Public Property FreightPercentage() As Double
        Get
            Return _FreightPercentage
        End Get
        Set(ByVal value As Double)
            _FreightPercentage = value
        End Set
    End Property

    Private _FreightAmount As Double
    Public Property FreightAmount() As Double
        Get
            Return _FreightAmount
        End Get
        Set(ByVal value As Double)
            _FreightAmount = value
        End Set
    End Property

    Private _EstimateNo As String
    Public Property EstimateNo() As String
        Get
            Return _EstimateNo
        End Get
        Set(ByVal value As String)
            _EstimateNo = value
        End Set
    End Property

    Private _EstimateDate As DateTime
    Public Property EstimateDate() As DateTime
        Get
            Return _EstimateDate
        End Get
        Set(ByVal value As DateTime)
            _EstimateDate = value
        End Set
    End Property

    Private _BaleNo As String
    Public Property BaleNo() As String
        Get
            Return _BaleNo
        End Get
        Set(ByVal value As String)
            _BaleNo = value
        End Set
    End Property

    Private _LRDate As DateTime
    Public Property LRDate() As DateTime
        Get
            Return _LRDate
        End Get
        Set(ByVal value As DateTime)
            _LRDate = value
        End Set
    End Property

    Private _TaxInRate As Byte
    Public Property TaxInRate() As Byte
        Get
            Return _TaxInRate
        End Get
        Set(ByVal value As Byte)
            _TaxInRate = value
        End Set
    End Property

    Private _EntryTime As DateTime
    Public Property EntryTime() As DateTime
        Get
            Return _EntryTime
        End Get
        Set(ByVal value As DateTime)
            _EntryTime = value
        End Set
    End Property

    Private _ServiceTaxPercentage As Double
    Public Property ServiceTaxPercentage() As Double
        Get
            Return _ServiceTaxPercentage
        End Get
        Set(ByVal value As Double)
            _ServiceTaxPercentage = value
        End Set
    End Property

    Private _ServiceTaxAmount As Double
    Public Property ServiceTaxAmount() As Double
        Get
            Return _ServiceTaxAmount
        End Get
        Set(ByVal value As Double)
            _ServiceTaxAmount = value
        End Set
    End Property

    Private _CessPercentage As Double
    Public Property CessPercentage() As Double
        Get
            Return _CessPercentage
        End Get
        Set(ByVal value As Double)
            _CessPercentage = value
        End Set
    End Property

    Private _CessAmount As Double
    Public Property CessAmount() As Double
        Get
            Return _CessAmount
        End Get
        Set(ByVal value As Double)
            _CessAmount = value
        End Set
    End Property

    Private _HigherCessPercentage As Double
    Public Property HigherCessPercentage() As Double
        Get
            Return _HigherCessPercentage
        End Get
        Set(ByVal value As Double)
            _HigherCessPercentage = value
        End Set
    End Property

    Private _HigherCessAmount As Double
    Public Property HigherCessAmount() As Double
        Get
            Return _HigherCessAmount
        End Get
        Set(ByVal value As Double)
            _HigherCessAmount = value
        End Set
    End Property

    Private _FromCouponCode As Integer
    Public Property FromCouponCode() As Integer
        Get
            Return _FromCouponCode
        End Get
        Set(ByVal value As Integer)
            _FromCouponCode = value
        End Set
    End Property


    Private _ToCouponCode As Integer
    Public Property ToCouponCode() As Integer
        Get
            Return _ToCouponCode
        End Get
        Set(ByVal value As Integer)
            _ToCouponCode = value
        End Set
    End Property


    Private _CouponAmount As Double
    Public Property CouponAmount() As Double
        Get
            Return _CouponAmount
        End Get
        Set(ByVal value As Double)
            _CouponAmount = value
        End Set
    End Property




End Class