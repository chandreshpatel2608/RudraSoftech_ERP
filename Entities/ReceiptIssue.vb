<Serializable()> _
Public Class ReceiptIssue
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Private _UserCode As Integer
    Public Property UserCode() As Integer
        Get
            Return _UserCode
        End Get
        Set(ByVal Value As Integer)
            _UserCode = Value
        End Set
    End Property

    Private _YearCode As Integer
    Public Property YearCode() As Integer
        Get
            Return _YearCode
        End Get
        Set(ByVal Value As Integer)
            _YearCode = Value
        End Set
    End Property


    Private _IssueDate As DateTime
    Public Property IssueDate() As DateTime
        Get
            Return _IssueDate
        End Get
        Set(ByVal Value As DateTime)
            _IssueDate = Value
        End Set
    End Property

    Private _ReceiptNo As String
    Public Property ReceiptNo() As String
        Get
            Return _ReceiptNo
        End Get
        Set(ByVal Value As String)
            _ReceiptNo = Value
        End Set
    End Property

    Private _IssueByUserCode As Integer
    Public Property IssueByUserCode() As Integer
        Get
            Return _IssueByUserCode
        End Get
        Set(ByVal Value As Integer)
            _IssueByUserCode = Value
        End Set
    End Property


    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal Value As Integer)
            _CompanyCode = Value
        End Set
    End Property


    Private _Status As Byte
    Public Property Status() As Byte
        Get
            Return _Status
        End Get
        Set(ByVal Value As Byte)
            _Status = Value
        End Set
    End Property

    Private _Remarks As String
    Public Property Remarks() As String
        Get
            Return _Remarks
        End Get
        Set(ByVal Value As String)
            _Remarks = Value
        End Set
    End Property

End Class
