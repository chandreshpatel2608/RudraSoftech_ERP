<Serializable()> _
Public Class SalesReturnDetail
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

    Private _SalesCode As Integer
    Public Property SalesCode() As Integer
        Get
            Return _SalesCode
        End Get
        Set(ByVal value As Integer)
            _SalesCode = value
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


    Private _Rate As Double
    Public Property Rate() As Double
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            _Rate = value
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

    Private _VATPercentage As Double
    Public Property VATPercentage() As Double
        Get
            Return _VATPercentage
        End Get
        Set(ByVal value As Double)
            _VATPercentage = value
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

    Private _AddVATPercentage As Double
    Public Property AddVATPercentage() As Double
        Get
            Return _AddVATPercentage
        End Get
        Set(ByVal value As Double)
            _AddVATPercentage = value
        End Set
    End Property

    Private _AddVATAmount As Double
    Public Property AddVATAmount() As Double
        Get
            Return _AddVATAmount
        End Get
        Set(ByVal value As Double)
            _AddVATAmount = value
        End Set
    End Property


    Private _LessPercentage As Double
    Public Property LessPercentage() As Double
        Get
            Return _LessPercentage
        End Get
        Set(ByVal value As Double)
            _LessPercentage = value
        End Set
    End Property

    Private _LessAmount As Double
    Public Property LessAmount() As Double
        Get
            Return _LessAmount
        End Get
        Set(ByVal value As Double)
            _LessAmount = value
        End Set
    End Property

    Private _NetRate As Double
    Public Property NetRate() As Double
        Get
            Return _NetRate
        End Get
        Set(ByVal value As Double)
            _NetRate = value
        End Set
    End Property


    Private _ItemNotes As String

    Public Property ItemNotes() As String
        Get
            Return _ItemNotes
        End Get
        Set(ByVal value As String)
            _ItemNotes = value
        End Set
    End Property
End Class
