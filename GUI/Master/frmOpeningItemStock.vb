Imports System.Data
Imports System.Data.SqlClient
Imports System.ComponentModel 

Public Class frmOpeningItemStock
    Inherits System.Windows.Forms.Form
    Dim GridEnter As Boolean = False
    Dim keydw As Boolean
    Dim oData As New Business.GetRecordSet
    Dim dt As New DataTable
    Dim dtUsed As New DataTable
    Dim cnt As Integer = 0
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgReceive As Platinum.platinumgrid
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents Btn_Save As System.Windows.Forms.Button
    Dim PartyCode As Integer
    Friend WithEvents ItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Item As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents stock As System.Windows.Forms.DataGridViewTextBoxColumn
    Dim blnCustomItem As Boolean
#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub
    Public Sub New(ByVal Party As Integer, Optional ByVal blnCustItem As Boolean = False)
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        PartyCode = Party
        blnCustomItem = blnCustItem
        'Add any initialization after the InitializeComponent() call

    End Sub
    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOpeningItemStock))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgReceive = New Platinum.platinumgrid(Me.components)
        Me.btnClose = New System.Windows.Forms.Button
        Me.Btn_Save = New System.Windows.Forms.Button
        Me.ItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Item = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.stock = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgReceive, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Teal
        Me.GroupBox1.Controls.Add(Me.dgReceive)
        Me.GroupBox1.Controls.Add(Me.btnClose)
        Me.GroupBox1.Controls.Add(Me.Btn_Save)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.GroupBox1.Location = New System.Drawing.Point(7, 21)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(863, 523)
        Me.GroupBox1.TabIndex = 19
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Item Price"
        '
        'dgReceive
        '
        Me.dgReceive.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ItemCode, Me.Item, Me.stock})
        Me.dgReceive.DefaultGotFocus = Nothing
        Me.dgReceive.Location = New System.Drawing.Point(6, 62)
        Me.dgReceive.lockcolumn = Nothing
        Me.dgReceive.LockcontinuecolNo = Nothing
        Me.dgReceive.lockfirstcolumn = False
        Me.dgReceive.Name = "dgReceive"
        Me.dgReceive.Size = New System.Drawing.Size(850, 455)
        Me.dgReceive.TabIndex = 0
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Location = New System.Drawing.Point(-750, 347)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(0, 23)
        Me.btnClose.TabIndex = 22
        Me.btnClose.Text = "Button1"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'Btn_Save
        '
        Me.Btn_Save.BackColor = System.Drawing.Color.Blue
        Me.Btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Save.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Save.ForeColor = System.Drawing.Color.White
        Me.Btn_Save.Location = New System.Drawing.Point(353, 21)
        Me.Btn_Save.Name = "Btn_Save"
        Me.Btn_Save.Size = New System.Drawing.Size(91, 29)
        Me.Btn_Save.TabIndex = 4
        Me.Btn_Save.Text = "Update"
        Me.Btn_Save.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_Save.UseVisualStyleBackColor = False
        '
        'ItemCode
        '
        Me.ItemCode.HeaderText = "ItemCode"
        Me.ItemCode.Name = "ItemCode"
        Me.ItemCode.Visible = False
        Me.ItemCode.Width = 140
        '
        'Item
        '
        Me.Item.HeaderText = "Item"
        Me.Item.Name = "Item"
        Me.Item.Width = 700
        '
        'stock
        '
        Me.stock.HeaderText = "Opening Stock"
        Me.stock.Name = "stock"
        Me.stock.Width = 150
        '
        'frmOpeningItemStock
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(876, 564)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmOpeningItemStock"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Item Price"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgReceive, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub frm_Made_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            CLEAR()
            Dim dt As New DataTable
            If blnCustomItem = True Then
                dt = oData.OpenRecordSet("SELECT mstItem.Code,mstItem.ShortName,mstItem.Name,tbl_PartyItem.Price as DefaultMRP FROM mstItem LEFT OUTER JOIN tbl_PartyItem ON mstItem.Code =tbl_PartyItem.ItemCode WHERE  mstItem.CompanyCode = " & ObjInfoCtl.CompanyCode)
            Else
                dt = oData.OpenRecordSet("select Code,ShortName,Name,DefaultMRP  from mstitem where PartyCode=" & PartyCode)
            End If

            dgReceive.Rows.Add(dt.Rows.Count)
            For i As Integer = 0 To dt.Rows.Count - 1
                dgReceive.Item(0, i).Value = dt.Rows(i)("Code")
                dgReceive.Item(1, i).Value = dt.Rows(i)("ShortName")
                dgReceive.Item(2, i).Value = dt.Rows(i)("Name")
                dgReceive.Item(3, i).Value = dt.Rows(i)("DefaultMRP")
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub dgReceive_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgReceive.KeyDown
        If e.KeyCode = Keys.Enter Then
            keydw = True
        Else
            keydw = False
        End If
    End Sub
    Private Sub dgReceive_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        If Me.keydw = True Then
            SendKeys.Send("{TAB}")
            SendKeys.Send("{up}")
        End If

    End Sub
    Private Sub dgReceive_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        Me.keydw = True

        If Me.keydw = True AndAlso e.ColumnIndex = 7 Then
            SendKeys.Send("{TAB}")
            SendKeys.Send("{up}")
        End If
    End Sub
    Private Sub CLEAR()
        dgReceive.ReadOnly = False
        dgReceive.Rows.Clear()
        Griddesign(dgReceive)
        'For i = 0 To 99
        '    If dgReceive.Item(0, 0).Value = "" Then
        '        Me.dgReceive.Item(0, 0).Value = "1"
        '    Else
        '        Me.dgReceive.Item(0, i).Value = dgReceive.Item(0, i - 1).Value + 1
        '    End If
        'Next

    End Sub
    Public Sub Griddesign(ByVal grd As DataGridView)
        With grd
            .BorderStyle = BorderStyle.FixedSingle
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .ColumnHeadersDefaultCellStyle.BackColor = Color.LemonChiffon
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Chocolate
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .BackgroundColor = Color.SeaShell
            .ForeColor = Color.Maroon
            .GridColor = Color.Gray
            .DefaultCellStyle.BackColor = Color.SeaShell
            .RowHeadersDefaultCellStyle.BackColor = Color.MistyRose

        End With

    End Sub
    Private Sub Btn_Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Save.Click

        Call Update()
    End Sub

    Public Function Update()
        Dim i As Integer = 0
        Dim oData As New Business.Item
        Dim item As New Entities.Item
        Dim objDBError As New Business.DBError
        For i = 0 To dgReceive.Rows.Count - 2
            item.CompanyCode = ObjInfoCtl.CompanyCode
            item.Code = Me.dgReceive.Item(0, i).Value
            item.ShortName = Me.dgReceive.Item(1, i).Value
            item.Name = Me.dgReceive.Item(2, i).Value
            If IsDBNull(Me.dgReceive.Item(3, i).Value) = True Then
                item.DefaultMRP = 0
            Else
                item.DefaultMRP = Me.dgReceive.Item(3, i).Value
            End If

            item.ItemNameGujarati = ""
            item.BrandCode = PartyCode
            If blnCustomItem = True Then
                objDBError = oData.UpdateRecord(item, True)
            Else
                objDBError = oData.UpdateRecord(item)
            End If

        Next
        MessageBox.Show("Record successfuly Updated !", "UPdated Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Function
    Private Sub dgSend_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            keydw = True
        Else
            keydw = False
        End If
    End Sub

End Class
