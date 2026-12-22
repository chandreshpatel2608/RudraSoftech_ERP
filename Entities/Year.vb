<Serializable()> _
Public Class Year
    Inherits BaseEntitiesComponent

    Private _Code As Integer
    Private _Name As String
    Private _ShortName As String
    Private _StartDate As Date
    Private _EndDate As Date
    Private _PreviousYearCode As Integer
    Private _NextYearCode As Integer

    Public Property Code() As Integer
        Get
            Return _Code
        End Get
        Set(ByVal Value As Integer)
            _Code = Value
        End Set
    End Property

    Public Property PreviousYearCode() As Integer
        Get
            Return _PreviousYearCode
        End Get
        Set(ByVal Value As Integer)
            _PreviousYearCode = Value
        End Set
    End Property

    Public Property NextYearCode() As Integer
        Get
            Return _NextYearCode
        End Get
        Set(ByVal Value As Integer)
            _NextYearCode = Value
        End Set
    End Property


    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal Value As String)
            _Name = Value
        End Set
    End Property

    Public Property ShortName() As String
        Get
            Return _ShortName
        End Get
        Set(ByVal Value As String)
            _ShortName = Value
        End Set
    End Property

    Public Property StartDate() As Date
        Get
            Return _StartDate

        End Get
        Set(ByVal value As Date)
            _StartDate = value
        End Set
    End Property

    Public Property EndDate() As Date
        Get
            Return _EndDate
        End Get
        Set(ByVal value As Date)
            _EndDate = value
        End Set
    End Property
End Class
