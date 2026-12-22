
Public Class frmDBConnections
    Public IsClose As Boolean = False
    Public IsLoadedFromStartup As Boolean = False
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New(ByVal _Startup As Boolean)

        ' This call is required by the designer.
        InitializeComponent()
        IsLoadedFromStartup = _Startup
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub btnConnect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConnect.Click

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click

    End Sub

    Private Sub frmDBConnections_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        BindData()
        If grd.Rows.Count > 0 Then
            btnConnect_Click(Nothing, Nothing)
        End If
    End Sub
    Private Sub BindData()
        Dim dt As New DataTable
        dt.Columns.Add("ID")
        dt.Columns.Add("Name")
        dt.Columns.Add("ServerName")
        dt.Columns.Add("Authentication")
        dt.Columns.Add("UserID")
        dt.Columns.Add("Password")
        dt.Columns.Add("DatabaseName")
        dt.AcceptChanges()
    End Sub
End Class