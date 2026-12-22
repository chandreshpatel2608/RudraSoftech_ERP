Imports App = System.Configuration.ConfigurationSettings

Public Class BaseDataComponent

    Public ReadOnly Property ConnectionString() As String
        Get
            Return App.AppSettings("ConnectionString")
        End Get
    End Property

    Public ReadOnly Property SQLConnectionString() As String
        Get
            Return App.AppSettings("SQLConnectionString")
        End Get
    End Property

End Class
