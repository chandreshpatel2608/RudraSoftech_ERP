<Serializable()> _
Public Class JobInReturnItemDetail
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

    Private _JobOutItemIssueDetailCode As Integer
    Public Property JobOutItemIssueDetailCode() As Integer
        Get
            Return _JobOutItemIssueDetailCode
        End Get
        Set(ByVal value As Integer)
            _JobOutItemIssueDetailCode = value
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

    Private _IssueQuantity As Double
    Public Property IssueQuantity() As Double
        Get
            Return _IssueQuantity
        End Get
        Set(ByVal value As Double)
            _IssueQuantity = value
        End Set
    End Property

    Private _UsedQuantity As Double
    Public Property UsedQuantity() As Double
        Get
            Return _UsedQuantity
        End Get
        Set(ByVal value As Double)
            _UsedQuantity = value
        End Set
    End Property

    Private _ReturnQuantity As Double
    Public Property ReturnQuantity() As Double
        Get
            Return _ReturnQuantity
        End Get
        Set(ByVal value As Double)
            _ReturnQuantity = value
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

    Private _IssueRate As Double
    Public Property IssueRate() As Double
        Get
            Return _IssueRate
        End Get
        Set(ByVal value As Double)
            _IssueRate = value
        End Set
    End Property

    Private _IssueAmount As Double
    Public Property IssueAmount() As Double
        Get
            Return _IssueAmount
        End Get
        Set(ByVal value As Double)
            _IssueAmount = value
        End Set
    End Property

    Private _CalculateInAverageQuantity As Byte
    Public Property CalculateInAverageQuantity() As Byte
        Get
            Return _CalculateInAverageQuantity
        End Get
        Set(ByVal value As Byte)
            _CalculateInAverageQuantity = value
        End Set
    End Property

End Class
