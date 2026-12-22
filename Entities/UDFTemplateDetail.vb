<Serializable()> _
Public Class UDFTemplateDetail
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _CompanyCode As Integer
    Private _TemplateCode As Integer
    Private _FieldCode As Integer
    Private _FieldName As String
    Private _SequenceNo As Byte

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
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
    Public Property TemplateCode() As Integer
        Get
            Return _TemplateCode
        End Get
        Set(ByVal Value As Integer)
            _TemplateCode = Value
        End Set
    End Property

    Public Property FieldCode() As Integer
        Get
            Return _FieldCode
        End Get
        Set(ByVal Value As Integer)
            _FieldCode = Value
        End Set
    End Property

    Public Property FieldName() As String
        Get
            Return _FieldName
        End Get
        Set(ByVal Value As String)
            _FieldName = Value
        End Set
    End Property

    Public Property SequenceNo() As Byte
        Get
            Return _SequenceNo
        End Get
        Set(ByVal Value As Byte)
            _SequenceNo = Value
        End Set
    End Property

End Class
