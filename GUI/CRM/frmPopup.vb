
Imports System.Data
Imports System.Data.SqlClient
Imports System.ComponentModel 

Public Class frmPopup
    Inherits System.Windows.Forms.Form
    Dim GridEnter As Boolean = False
    Dim keydw As Boolean
    Dim MyDClass As New MyDataClass
    Dim dt As New DataTable
    Dim dtUsed As New DataTable
    Dim P_K As New ArrayList(5)
    Dim P_V As New ArrayList(5)
    Dim cnt As Integer = 0
    Dim blnSend As Boolean = False
    Dim strForms As String
    Private cnnAuto As New SqlClient.SqlConnection
    Private cmdMain As New SqlClient.SqlCommand
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dgReceive As Platinum.platinumgrid
    Friend WithEvents dgSend As Platinum.platinumgrid
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents rDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents rParty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents docdate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents party As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnClose As System.Windows.Forms.Button
#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        'ConStr = "data source=" & ConStr & ";initial catalog=" & strDbName & ";persist security info=False;user id=sa;password=" & strPassword & ""
        cnnAuto = New SqlClient.SqlConnection(ConStr)
        cnnAuto.Open()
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
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPopup))
        Me.Label4 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgSend = New Platinum.platinumgrid(Me.components)
        Me.dgReceive = New Platinum.platinumgrid(Me.components)
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnClose = New System.Windows.Forms.Button
        Me.Button1 = New System.Windows.Forms.Button
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.rDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.rParty = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.docdate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.party = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgSend, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgReceive, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Blue
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label4.Location = New System.Drawing.Point(3, 17)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(504, 19)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "RECEIVE"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Pink
        Me.GroupBox1.Controls.Add(Me.dgSend)
        Me.GroupBox1.Controls.Add(Me.dgReceive)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.btnClose)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Blue
        Me.GroupBox1.Location = New System.Drawing.Point(5, 1)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(959, 230)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Alert"
        '
        'dgSend
        '
        Me.dgSend.AllowUserToAddRows = False
        Me.dgSend.BackgroundColor = System.Drawing.Color.SeaShell
        Me.dgSend.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgSend.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.rDate, Me.rParty})
        Me.dgSend.DefaultGotFocus = Nothing
        Me.dgSend.Location = New System.Drawing.Point(513, 35)
        Me.dgSend.lockcolumn = ""
        Me.dgSend.LockcontinuecolNo = ""
        Me.dgSend.lockfirstcolumn = True
        Me.dgSend.Name = "dgSend"
        Me.dgSend.Size = New System.Drawing.Size(440, 187)
        Me.dgSend.TabIndex = 99
        Me.dgSend.TabStop = False
        '
        'dgReceive
        '
        Me.dgReceive.AllowUserToAddRows = False
        Me.dgReceive.BackgroundColor = System.Drawing.Color.SeaShell
        Me.dgReceive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgReceive.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SrNo, Me.docdate, Me.party})
        Me.dgReceive.DefaultGotFocus = Nothing
        Me.dgReceive.Location = New System.Drawing.Point(3, 35)
        Me.dgReceive.lockcolumn = ""
        Me.dgReceive.LockcontinuecolNo = ""
        Me.dgReceive.lockfirstcolumn = True
        Me.dgReceive.Name = "dgReceive"
        Me.dgReceive.Size = New System.Drawing.Size(504, 187)
        Me.dgReceive.TabIndex = 97
        Me.dgReceive.TabStop = False
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Blue
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(513, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(440, 19)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "SEND"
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
        'Button1
        '
        Me.Button1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Button1.Location = New System.Drawing.Point(-100, -100)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "No."
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.DataGridViewTextBoxColumn1.Width = 50
        '
        'rDate
        '
        Me.rDate.HeaderText = "Date"
        Me.rDate.Name = "rDate"
        Me.rDate.ReadOnly = True
        '
        'rParty
        '
        Me.rParty.HeaderText = "Party"
        Me.rParty.Name = "rParty"
        Me.rParty.ReadOnly = True
        Me.rParty.Width = 230
        '
        'SrNo
        '
        Me.SrNo.HeaderText = "No."
        Me.SrNo.Name = "SrNo"
        Me.SrNo.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.SrNo.Width = 50
        '
        'docdate
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.docdate.DefaultCellStyle = DataGridViewCellStyle1
        Me.docdate.HeaderText = "Date"
        Me.docdate.Name = "docdate"
        Me.docdate.ReadOnly = True
        Me.docdate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'party
        '
        Me.party.HeaderText = "Party"
        Me.party.Name = "party"
        Me.party.ReadOnly = True
        Me.party.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.party.Width = 250
        '
        'frmPopup
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.BackColor = System.Drawing.Color.Pink
        Me.CancelButton = Me.Button1
        Me.ClientSize = New System.Drawing.Size(969, 230)
        Me.ControlBox = False
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmPopup"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Alerts"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgSend, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgReceive, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
#Region "Connection"
    Public Function get_dset(ByVal str As String)
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter(str, cnnAuto)
        da.Fill(ds)
        Return ds
    End Function
    Public Function get_Datatable(ByVal str As String)
        Dim dt As New DataTable
        Dim da As New SqlDataAdapter(str, cnnAuto)
        da.Fill(dt)
        Return dt
    End Function
    Public Function selectscalerbool(ByVal strsql As String) As Boolean
        Dim cmd As New SqlCommand(strsql, cnnAuto)
        Dim val As Boolean
        val = Convert.ToBoolean(cmd.ExecuteScalar())
        Return val
    End Function
    Public Function readoncewithNull(ByVal str As String, ByVal con As SqlConnection) As String
        ' Dim con As New SqlConnection(strSql)
        Dim cmd As New SqlCommand(str, con)
        Dim ret As String = ""
        Dim rd As SqlDataReader
        Try
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            rd = cmd.ExecuteReader
            If rd.Read = True Then
                ret = rd.Item(0).ToString()
            Else
                ret = ""
            End If
            rd.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Function
        End Try
        Return ret
    End Function

    Public Function ExecuteQuery(ByVal str As String) As Object
        Dim i As Integer
        Dim cmd As New SqlClient.SqlCommand
        Dim con As New SqlConnection(ConStr)
        cmd.CommandText = str
        cmd.Connection = con
        con.Open()
        i = cmd.ExecuteNonQuery
        con.Close()
        Return i
    End Function
    Public Function checkduplicate(ByVal str) As String



        Dim con As New SqlConnection(ConStr)
        Dim cmd As New SqlCommand(str, con)
        Dim chk As String
        Dim rd As SqlDataReader
        con.Open()
        rd = cmd.ExecuteReader
        If rd.Read = True Then
            chk = "Y"
        Else
            chk = "N"
        End If
        rd.Close()
        con.Close()
        Return chk
    End Function
    Public Function readonce(ByVal str As String) As String
        Dim con As New SqlConnection(ConStr)
        Dim cmd As New SqlCommand(str, con)
        Dim ret As String = ""
        Try
            con.Open()
            ret = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Return ret
    End Function
    Public Sub datahandle(ByVal str As String)
        Try
            Rollbacktrans = cnnAuto.BeginTransaction
            Dim cmd As New SqlCommand(str, cnnAuto)
            cmd.Transaction = Rollbacktrans
            cmd.ExecuteNonQuery()
            Rollbacktrans.Commit()
        Catch ex As Exception
            Rollbacktrans.Rollback()
            genmsg(ex.Message, 1)
            Exit Sub
        End Try
    End Sub
#End Region

    Private Sub frm_Made_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            MyDClass = New MyDataClass

            StartUp.Griddesign(dgSend)
            StartUp.Griddesign(dgReceive)
            dt = get_Datatable("SELECT  DISTINCT mstCustomer.Name, tbl_receivereplacement.docdate FROM         tbl_receivereplacement INNER JOIN mstCustomer ON tbl_receivereplacement.PartyId = mstCustomer.Code  WHERE     (tbl_receivereplacement.isDone = 0) AND tbl_receivereplacement.CompanyCode =" & ObjInfoCtl.CompanyCode)
            dtUsed = get_Datatable("SELECT   DISTINCT  mstCustomer.Name, tbl_sendReplacement.docdate, tbl_sendReplacement.CompanyCode  FROM         tbl_sendReplacement INNER JOIN mstCustomer ON tbl_sendReplacement.PartyId = mstCustomer.Code  WHERE     (tbl_sendReplacement.isDone = 0) And  tbl_sendReplacement.CompanyCode=" & ObjInfoCtl.CompanyCode)
            For i As Integer = 0 To dt.Rows.Count - 1
                dgReceive.Rows.Add(1)
                dgReceive.Item(0, i).Value = i + 1
                dgReceive.Item(1, i).Value = Format(dt.Rows(i)("docdate"), "dd/MM/yyyy")
                dgReceive.Item(2, i).Value = dt.Rows(i)("Name")
            Next


            For i As Integer = 0 To dtUsed.Rows.Count - 1
                dgSend.Rows.Add(1)
                dgSend.Item(0, i).Value = i + 1
                dgSend.Item(1, i).Value = Format(dtUsed.Rows(i)("docdate"), "dd/MM/yyyy")
                dgSend.Item(2, i).Value = dtUsed.Rows(i)("Name")
            Next


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub Used_Parts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub dgReceive_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgReceive.CellClick

        Dim frm As New frmReplacements(Me.dgReceive.Item(2, dgReceive.CurrentRow.Index).Value)
        Me.Close()
        frm.Show()
    End Sub

    Private Sub dgSend_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSend.CellClick
        Try
            Dim frm As New frmReplacements(Me.dgSend.Item(2, dgSend.CurrentRow.Index).Value)
            frm.BringToFront()
            frm.Show()
            Me.Close()
        Catch ex As Exception
            Me.Close()
        End Try
       
    End Sub
End Class
