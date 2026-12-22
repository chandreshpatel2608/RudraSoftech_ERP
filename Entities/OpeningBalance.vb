<Serializable()> _
Public Class OpeningBalance
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _DocumentDate As DateTime
    Private _CompanyCode As Integer
    Private _VoucherTypeCode As Integer
    Private _YearCode As Integer
    Private _UserCode As Integer
    Private _AccountCode As Integer
    Private _NTType As Byte
    Private _Amount As Double
    Private _Notes As String
    Private _IsSettle As Byte

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property IsSettle() As Byte
        Get
            Return _IsSettle
        End Get
        Set(ByVal Value As Byte)
            _IsSettle = Value
        End Set
    End Property


    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal Value As DateTime)
            _DocumentDate = Value
        End Set
    End Property

    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property

    Public Property VoucherTypeCode() As Integer
        Get
            Return _VoucherTypeCode
        End Get
        Set(ByVal Value As Integer)
            _VoucherTypeCode = Value
        End Set
    End Property

    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal Value As Integer)
            _YearCode = Value
        End Set
    End Property

    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal Value As Integer)
            _UserCode = Value
        End Set
    End Property

    Public Property AccountCode() As Integer
        Get
            Return _AccountCode
        End Get
        Set(ByVal Value As Integer)
            _AccountCode = Value
        End Set
    End Property

    Public Property NTType() As Byte
        Get
            Return _NTType
        End Get
        Set(ByVal Value As Byte)
            _NTType = Value
        End Set
    End Property


    Public Property Amount() As Double
        Get
            Return _Amount
        End Get
        Set(ByVal Value As Double)
            _Amount = Value
        End Set
    End Property

    Public Property Notes() As String
        Get
            Return _Notes
        End Get
        Set(ByVal Value As String)
            _Notes = Value
        End Set
    End Property


End Class
