Public Class preview
    Dim strFile As String
    Public Sub New(ByVal fileName As String)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        strFile = fileName
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub preview_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        WebBrowser1.Navigate(ObjInfoCtl.StockImagePath & strFile)
    End Sub
End Class