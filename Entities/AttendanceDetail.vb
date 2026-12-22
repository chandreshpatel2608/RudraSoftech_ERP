<Serializable()> _
Public Class AttendanceDetail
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

    Private _YearDetailCode As Integer
    Public Property YearDetailCode() As Integer
        Get
            Return _YearDetailCode
        End Get
        Set(ByVal Value As Integer)
            _YearDetailCode = Value
        End Set
    End Property

    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal Value As DateTime)
            _DocumentDate = Value
        End Set
    End Property
    Private _EmpCode As Integer
    Public Property EmpCode() As Integer
        Get
            Return _EmpCode
        End Get
        Set(ByVal Value As Integer)
            _EmpCode = Value
        End Set
    End Property
    Private _HeaderCode As Integer
    Public Property HeaderCode() As Integer
        Get
            Return _HeaderCode
        End Get
        Set(ByVal Value As Integer)
            _HeaderCode = Value
        End Set
    End Property
    Private _CompCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompCode
        End Get
        Set(ByVal Value As Integer)
            _CompCode = Value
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

    Private _InOutType As Byte
    Public Property InOutType() As Byte
        Get
            Return _InOutType
        End Get
        Set(ByVal Value As Byte)
            _InOutType = Value
        End Set
    End Property

    Private _InOutTime As Double
    Public Property InOutTime() As Double
        Get
            Return _InOutTime
        End Get
        Set(ByVal Value As Double)
            _InOutTime = Value
        End Set
    End Property
    Private _workingHr As Double
    Public Property workingHr() As Double
        Get
            Return _workingHr
        End Get
        Set(ByVal Value As Double)
            _workingHr = Value
        End Set
    End Property

    Private _InTime As Double
    Public Property InTime() As Double
        Get
            Return _InTime
        End Get
        Set(ByVal Value As Double)
            _InTime = Value
        End Set
    End Property
    Private _LaunchIn As Double
    Public Property LaunchIn() As Double
        Get
            Return _LaunchIn
        End Get
        Set(ByVal Value As Double)
            _LaunchIn = Value
        End Set
    End Property
    Private _Out As Double
    Public Property Out() As Double
        Get
            Return _Out
        End Get
        Set(ByVal Value As Double)
            _Out = Value
        End Set
    End Property
    Private _In As Double
    Public Property extraIn() As Double
        Get
            Return _In
        End Get
        Set(ByVal Value As Double)
            _In = Value
        End Set
    End Property
    Private _LaunchOut As Double
    Public Property LaunchOut() As Double
        Get
            Return _LaunchOut
        End Get
        Set(ByVal Value As Double)
            _LaunchOut = Value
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
