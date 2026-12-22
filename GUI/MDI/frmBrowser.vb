Public Class frmBrowser


    Private Sub frmBrowser_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim s As String = Application.StartupPath
        WebBrowser1.Navigate(s & "\help\help.mht")
    End Sub

End Class