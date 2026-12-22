<Serializable()> _
Public Class Shift
    Inherits BaseEntitiesComponent
    Private _Code As Integer
    Private _YearCode As Integer
    Private _DayName As String
    Private _StartTime As String
    Private _EndTime As String
    Private _LunchTime As String
    Private _TotalHrs As String
    Private _ShiftCode As String 
    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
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
    Public Property StartTime() As String
        Get
            Return _StartTime
        End Get
        Set(ByVal Value As String)
            _StartTime = Value
        End Set
    End Property
    Public Property EndTime() As String
        Get
            Return _EndTime
        End Get
        Set(ByVal Value As String)
            _EndTime = Value
        End Set
    End Property 
    Public Property ShiftCode() As String
        Get
            Return _ShiftCode
        End Get
        Set(ByVal Value As String)
            _ShiftCode = Value
        End Set
    End Property

    Public Property LunchTime() As String
        Get
            Return _LunchTime
        End Get
        Set(ByVal Value As String)
            _LunchTime = Value
        End Set
    End Property 
    Public Property TotalHrs() As String
        Get
            Return _TotalHrs
        End Get
        Set(ByVal Value As String)
            _TotalHrs = Value
        End Set
    End Property
    Public Property DayName() As String
        Get
            Return _DayName
        End Get
        Set(ByVal Value As String)
            _DayName = Value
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
    Private _CompanyCode As Integer
    Public Property CompanyCode() As Integer
        Get
            Return _CompanyCode
        End Get
        Set(ByVal value As Integer)
            _CompanyCode = value
        End Set
    End Property 
End Class
