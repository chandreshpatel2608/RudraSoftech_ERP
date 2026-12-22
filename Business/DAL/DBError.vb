Public Class DBError

    Private _ErrorCode As Integer = AXS_DEFAULT_ERRORCODE
    Private _ErrorDesc As String = AXS_DEFAULT_ERRORDESC
    Private _ReturnCode As Double

    Public Property ErrorCode() As Integer
        Get
            Return _ErrorCode
        End Get
        Set(ByVal value As Integer)
            _ErrorCode = value
        End Set
    End Property

    Public Property ErrorDesc() As String
        Get
            Return _ErrorDesc
        End Get
        Set(ByVal value As String)
            _ErrorDesc = value
        End Set
    End Property

    Public Property ReturnCode() As Double
        Get
            Return _ReturnCode
        End Get
        Set(ByVal value As Double)
            _ReturnCode = value
        End Set
    End Property

    Public Sub New()

    End Sub

End Class
