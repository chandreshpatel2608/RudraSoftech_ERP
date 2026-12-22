
Imports System.Data
Imports System.Data.SqlClient
Imports System.ComponentModel 

Public Class frmReplacements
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
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents dgReceive As Platinum.platinumgrid
    Friend WithEvents dtpRecDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtItem As platinumTextbox.platinumTextBox
    Friend WithEvents txtQty As platinumTextbox.platinumTextBox
    Friend WithEvents txtLrNo As platinumTextbox.platinumTextBox
    Friend WithEvents txttransport As platinumTextbox.platinumTextBox
    Friend WithEvents btnSendAdd As System.Windows.Forms.Button
    Friend WithEvents txtqtysend As platinumTextbox.platinumTextBox
    Friend WithEvents dtpsendDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtitmsend As platinumTextbox.platinumTextBox
    Friend WithEvents txtlrnosend As platinumTextbox.platinumTextBox
    Friend WithEvents txtTransportsend As platinumTextbox.platinumTextBox
    Friend WithEvents dgSend As Platinum.platinumgrid
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents SearchGrid As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents docdate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents transport As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lrno As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Item As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nos As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents recdate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Qty As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkDone As System.Windows.Forms.CheckBox
    Friend WithEvents btnClose As System.Windows.Forms.Button
#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        'ConStr = "data source=" & strserverName & ";initial catalog=" & strDbName & ";persist security info=False;user id=sa;password=" & strPassword & ""
        cnnAuto = New SqlClient.SqlConnection(ConStr)
        cnnAuto.Open()
        'Add any initialization after the InitializeComponent() call

    End Sub
    Public Sub New(ByVal strForm As String)
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        strForms = strForm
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Btn_Save As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Cmb As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_Name As System.Windows.Forms.Label
    Friend WithEvents Btn_Cancel As System.Windows.Forms.Button
    Friend WithEvents Btn_OK As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReplacements))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Btn_Save = New System.Windows.Forms.Button
        Me.Cmb = New System.Windows.Forms.ComboBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.lbl_Name = New System.Windows.Forms.Label
        Me.Btn_Cancel = New System.Windows.Forms.Button
        Me.Btn_OK = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkDone = New System.Windows.Forms.CheckBox
        Me.btnSendAdd = New System.Windows.Forms.Button
        Me.txtqtysend = New platinumTextbox.platinumTextBox
        Me.dtpsendDt = New System.Windows.Forms.DateTimePicker
        Me.txtitmsend = New platinumTextbox.platinumTextBox
        Me.txtlrnosend = New platinumTextbox.platinumTextBox
        Me.txtTransportsend = New platinumTextbox.platinumTextBox
        Me.dgSend = New Platinum.platinumgrid(Me.components)
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Qty = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.dgReceive = New Platinum.platinumgrid(Me.components)
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.docdate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.transport = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.lrno = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Item = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.nos = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.recdate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dtpRecDt = New System.Windows.Forms.DateTimePicker
        Me.dtpDate = New System.Windows.Forms.DateTimePicker
        Me.txtItem = New platinumTextbox.platinumTextBox
        Me.txtQty = New platinumTextbox.platinumTextBox
        Me.txtLrNo = New platinumTextbox.platinumTextBox
        Me.txttransport = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.btnClose = New System.Windows.Forms.Button
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.SearchGrid = New GUI.SearchControl
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgSend, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgReceive, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(92, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(120, 23)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Party Name :-"
        '
        'Btn_Save
        '
        Me.Btn_Save.BackColor = System.Drawing.Color.Blue
        Me.Btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Save.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Save.ForeColor = System.Drawing.Color.White
        Me.Btn_Save.Location = New System.Drawing.Point(418, 473)
        Me.Btn_Save.Name = "Btn_Save"
        Me.Btn_Save.Size = New System.Drawing.Size(91, 27)
        Me.Btn_Save.TabIndex = 19
        Me.Btn_Save.Text = "Save"
        Me.Btn_Save.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Btn_Save.UseVisualStyleBackColor = False
        '
        'Cmb
        '
        Me.Cmb.Location = New System.Drawing.Point(217, 12)
        Me.Cmb.Name = "Cmb"
        Me.Cmb.Size = New System.Drawing.Size(280, 24)
        Me.Cmb.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Blue
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.Label4.Location = New System.Drawing.Point(11, 43)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(919, 19)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "RECEIVE"
        '
        'lbl_Name
        '
        Me.lbl_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lbl_Name.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Name.ForeColor = System.Drawing.Color.Blue
        Me.lbl_Name.Location = New System.Drawing.Point(217, 12)
        Me.lbl_Name.Name = "lbl_Name"
        Me.lbl_Name.Size = New System.Drawing.Size(280, 23)
        Me.lbl_Name.TabIndex = 1
        Me.lbl_Name.Visible = False
        '
        'Btn_Cancel
        '
        Me.Btn_Cancel.BackColor = System.Drawing.Color.LightCoral
        Me.Btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_Cancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Cancel.ForeColor = System.Drawing.Color.White
        Me.Btn_Cancel.Location = New System.Drawing.Point(568, 14)
        Me.Btn_Cancel.Name = "Btn_Cancel"
        Me.Btn_Cancel.Size = New System.Drawing.Size(75, 23)
        Me.Btn_Cancel.TabIndex = 3
        Me.Btn_Cancel.Text = "Cancel"
        Me.Btn_Cancel.UseVisualStyleBackColor = False
        Me.Btn_Cancel.Visible = False
        '
        'Btn_OK
        '
        Me.Btn_OK.BackColor = System.Drawing.Color.LightCoral
        Me.Btn_OK.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Btn_OK.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_OK.ForeColor = System.Drawing.Color.White
        Me.Btn_OK.Location = New System.Drawing.Point(522, 14)
        Me.Btn_OK.Name = "Btn_OK"
        Me.Btn_OK.Size = New System.Drawing.Size(40, 23)
        Me.Btn_OK.TabIndex = 2
        Me.Btn_OK.Text = "OK"
        Me.Btn_OK.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Pink
        Me.GroupBox1.Controls.Add(Me.chkDone)
        Me.GroupBox1.Controls.Add(Me.btnSendAdd)
        Me.GroupBox1.Controls.Add(Me.txtqtysend)
        Me.GroupBox1.Controls.Add(Me.dtpsendDt)
        Me.GroupBox1.Controls.Add(Me.txtitmsend)
        Me.GroupBox1.Controls.Add(Me.txtlrnosend)
        Me.GroupBox1.Controls.Add(Me.txtTransportsend)
        Me.GroupBox1.Controls.Add(Me.dgSend)
        Me.GroupBox1.Controls.Add(Me.btnDetailAdd)
        Me.GroupBox1.Controls.Add(Me.dgReceive)
        Me.GroupBox1.Controls.Add(Me.dtpRecDt)
        Me.GroupBox1.Controls.Add(Me.dtpDate)
        Me.GroupBox1.Controls.Add(Me.txtItem)
        Me.GroupBox1.Controls.Add(Me.txtQty)
        Me.GroupBox1.Controls.Add(Me.txtLrNo)
        Me.GroupBox1.Controls.Add(Me.txttransport)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.btnClose)
        Me.GroupBox1.Controls.Add(Me.lbl_Name)
        Me.GroupBox1.Controls.Add(Me.Btn_OK)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Cmb)
        Me.GroupBox1.Controls.Add(Me.Btn_Cancel)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Btn_Save)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Blue
        Me.GroupBox1.Location = New System.Drawing.Point(8, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(945, 513)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Replacement"
        '
        'chkDone
        '
        Me.chkDone.AutoSize = True
        Me.chkDone.Location = New System.Drawing.Point(245, 473)
        Me.chkDone.Name = "chkDone"
        Me.chkDone.Size = New System.Drawing.Size(144, 20)
        Me.chkDone.TabIndex = 109
        Me.chkDone.Text = "Replacement Done"
        Me.chkDone.UseVisualStyleBackColor = True
        '
        'btnSendAdd
        '
        Me.btnSendAdd.AutoSize = True
        Me.btnSendAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnSendAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnSendAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSendAdd.Location = New System.Drawing.Point(896, 272)
        Me.btnSendAdd.Name = "btnSendAdd"
        Me.btnSendAdd.Size = New System.Drawing.Size(34, 24)
        Me.btnSendAdd.TabIndex = 18
        Me.btnSendAdd.UseVisualStyleBackColor = True
        '
        'txtqtysend
        '
        Me.txtqtysend.BackColor = System.Drawing.Color.White
        Me.txtqtysend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtqtysend.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtqtysend.Location = New System.Drawing.Point(828, 274)
        Me.txtqtysend.MaxLength = 50
        Me.txtqtysend.Name = "txtqtysend"
        Me.txtqtysend.Required = False
        Me.txtqtysend.ShowErrorIcon = True
        Me.txtqtysend.Size = New System.Drawing.Size(62, 21)
        Me.txtqtysend.TabIndex = 17
        Me.txtqtysend.TextBox = ""
        Me.txtqtysend.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dtpsendDt
        '
        Me.dtpsendDt.CalendarFont = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpsendDt.Checked = False
        Me.dtpsendDt.CustomFormat = "dd/MM/yyyy"
        Me.dtpsendDt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpsendDt.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpsendDt.Location = New System.Drawing.Point(97, 274)
        Me.dtpsendDt.Name = "dtpsendDt"
        Me.dtpsendDt.Size = New System.Drawing.Size(100, 22)
        Me.dtpsendDt.TabIndex = 13
        '
        'txtitmsend
        '
        Me.txtitmsend.BackColor = System.Drawing.Color.White
        Me.txtitmsend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtitmsend.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtitmsend.Location = New System.Drawing.Point(482, 274)
        Me.txtitmsend.MaxLength = 50
        Me.txtitmsend.Name = "txtitmsend"
        Me.txtitmsend.Required = False
        Me.txtitmsend.ShowErrorIcon = True
        Me.txtitmsend.Size = New System.Drawing.Size(340, 21)
        Me.txtitmsend.TabIndex = 16
        Me.txtitmsend.TextBox = ""
        Me.txtitmsend.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtlrnosend
        '
        Me.txtlrnosend.BackColor = System.Drawing.Color.White
        Me.txtlrnosend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtlrnosend.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlrnosend.Location = New System.Drawing.Point(349, 274)
        Me.txtlrnosend.MaxLength = 50
        Me.txtlrnosend.Name = "txtlrnosend"
        Me.txtlrnosend.Required = False
        Me.txtlrnosend.ShowErrorIcon = True
        Me.txtlrnosend.Size = New System.Drawing.Size(127, 21)
        Me.txtlrnosend.TabIndex = 15
        Me.txtlrnosend.TextBox = ""
        Me.txtlrnosend.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtTransportsend
        '
        Me.txtTransportsend.BackColor = System.Drawing.Color.White
        Me.txtTransportsend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTransportsend.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTransportsend.Location = New System.Drawing.Point(203, 274)
        Me.txtTransportsend.MaxLength = 50
        Me.txtTransportsend.Name = "txtTransportsend"
        Me.txtTransportsend.Required = False
        Me.txtTransportsend.ShowErrorIcon = True
        Me.txtTransportsend.Size = New System.Drawing.Size(140, 21)
        Me.txtTransportsend.TabIndex = 14
        Me.txtTransportsend.TextBox = ""
        Me.txtTransportsend.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgSend
        '
        Me.dgSend.AllowUserToAddRows = False
        Me.dgSend.BackgroundColor = System.Drawing.Color.SeaShell
        Me.dgSend.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgSend.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn6, Me.Qty})
        Me.dgSend.DefaultGotFocus = Nothing
        Me.dgSend.Location = New System.Drawing.Point(6, 298)
        Me.dgSend.lockcolumn = ""
        Me.dgSend.LockcontinuecolNo = ""
        Me.dgSend.lockfirstcolumn = True
        Me.dgSend.Name = "dgSend"
        Me.dgSend.Size = New System.Drawing.Size(924, 169)
        Me.dgSend.TabIndex = 99
        Me.dgSend.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "No."
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.DataGridViewTextBoxColumn1.Width = 50
        '
        'DataGridViewTextBoxColumn2
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewTextBoxColumn2.HeaderText = "Date"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "Transport"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn3.Width = 150
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "Lrno"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn4.Width = 130
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.FillWeight = 70.0!
        Me.DataGridViewTextBoxColumn6.HeaderText = "Item"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewTextBoxColumn6.Width = 350
        '
        'Qty
        '
        Me.Qty.HeaderText = "Qty"
        Me.Qty.Name = "Qty"
        Me.Qty.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(896, 65)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(34, 24)
        Me.btnDetailAdd.TabIndex = 10
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        '
        'dgReceive
        '
        Me.dgReceive.AllowUserToAddRows = False
        Me.dgReceive.BackgroundColor = System.Drawing.Color.SeaShell
        Me.dgReceive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgReceive.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SrNo, Me.docdate, Me.transport, Me.lrno, Me.Item, Me.nos, Me.recdate})
        Me.dgReceive.DefaultGotFocus = Nothing
        Me.dgReceive.Location = New System.Drawing.Point(6, 93)
        Me.dgReceive.lockcolumn = ""
        Me.dgReceive.LockcontinuecolNo = ""
        Me.dgReceive.lockfirstcolumn = True
        Me.dgReceive.Name = "dgReceive"
        Me.dgReceive.Size = New System.Drawing.Size(924, 153)
        Me.dgReceive.TabIndex = 97
        Me.dgReceive.TabStop = False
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
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.docdate.DefaultCellStyle = DataGridViewCellStyle2
        Me.docdate.HeaderText = "Date"
        Me.docdate.Name = "docdate"
        Me.docdate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'transport
        '
        Me.transport.HeaderText = "Transport"
        Me.transport.Name = "transport"
        Me.transport.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'lrno
        '
        Me.lrno.HeaderText = "Lrno"
        Me.lrno.Name = "lrno"
        Me.lrno.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.lrno.Width = 130
        '
        'Item
        '
        Me.Item.FillWeight = 70.0!
        Me.Item.HeaderText = "Item"
        Me.Item.Name = "Item"
        Me.Item.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Item.Width = 300
        '
        'nos
        '
        Me.nos.HeaderText = "Qty"
        Me.nos.Name = "nos"
        Me.nos.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.nos.Width = 70
        '
        'recdate
        '
        Me.recdate.HeaderText = "Recdate"
        Me.recdate.Name = "recdate"
        Me.recdate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'dtpRecDt
        '
        Me.dtpRecDt.CalendarFont = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpRecDt.Checked = False
        Me.dtpRecDt.CustomFormat = "dd/MM/yyyy"
        Me.dtpRecDt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpRecDt.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpRecDt.Location = New System.Drawing.Point(801, 67)
        Me.dtpRecDt.Name = "dtpRecDt"
        Me.dtpRecDt.Size = New System.Drawing.Size(89, 22)
        Me.dtpRecDt.TabIndex = 9
        '
        'dtpDate
        '
        Me.dtpDate.CalendarFont = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDate.Checked = False
        Me.dtpDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDate.Location = New System.Drawing.Point(102, 67)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(89, 22)
        Me.dtpDate.TabIndex = 4
        '
        'txtItem
        '
        Me.txtItem.BackColor = System.Drawing.Color.White
        Me.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItem.Location = New System.Drawing.Point(431, 67)
        Me.txtItem.MaxLength = 50
        Me.txtItem.Name = "txtItem"
        Me.txtItem.Required = False
        Me.txtItem.ShowErrorIcon = True
        Me.txtItem.Size = New System.Drawing.Size(293, 21)
        Me.txtItem.TabIndex = 7
        Me.txtItem.TextBox = ""
        Me.txtItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtQty
        '
        Me.txtQty.BackColor = System.Drawing.Color.White
        Me.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQty.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQty.Location = New System.Drawing.Point(730, 67)
        Me.txtQty.MaxLength = 50
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Required = False
        Me.txtQty.ShowErrorIcon = True
        Me.txtQty.Size = New System.Drawing.Size(65, 21)
        Me.txtQty.TabIndex = 8
        Me.txtQty.TextBox = ""
        Me.txtQty.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtLrNo
        '
        Me.txtLrNo.BackColor = System.Drawing.Color.White
        Me.txtLrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLrNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLrNo.Location = New System.Drawing.Point(296, 67)
        Me.txtLrNo.MaxLength = 50
        Me.txtLrNo.Name = "txtLrNo"
        Me.txtLrNo.Required = False
        Me.txtLrNo.ShowErrorIcon = True
        Me.txtLrNo.Size = New System.Drawing.Size(129, 21)
        Me.txtLrNo.TabIndex = 6
        Me.txtLrNo.TextBox = ""
        Me.txtLrNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txttransport
        '
        Me.txttransport.BackColor = System.Drawing.Color.White
        Me.txttransport.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttransport.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttransport.Location = New System.Drawing.Point(197, 67)
        Me.txttransport.MaxLength = 50
        Me.txttransport.Name = "txttransport"
        Me.txttransport.Required = False
        Me.txttransport.ShowErrorIcon = True
        Me.txttransport.Size = New System.Drawing.Size(93, 21)
        Me.txttransport.TabIndex = 5
        Me.txttransport.TextBox = ""
        Me.txttransport.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Blue
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(4, 249)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(926, 19)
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
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.SearchGrid)
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(7, 16)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(536, 351)
        Me.pnlHelpGrid.TabIndex = 108
        Me.pnlHelpGrid.Visible = False
        '
        'SearchGrid
        '
        Me.SearchGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchGrid.dtTable = Nothing
        Me.SearchGrid.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SearchGrid.HelpField = Nothing
        Me.SearchGrid.LoadData = False
        Me.SearchGrid.LoadDataTableData = False
        Me.SearchGrid.Location = New System.Drawing.Point(1, 31)
        Me.SearchGrid.Name = "SearchGrid"
        Me.SearchGrid.Size = New System.Drawing.Size(621, 346)
        Me.SearchGrid.TabIndex = 0
        Me.SearchGrid.TableName = Nothing
        Me.SearchGrid.TableQuery = Nothing
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(550, 1)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(34, 24)
        Me.btnRefreshHelp.TabIndex = 41
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'btnHelpExit
        '
        Me.btnHelpExit.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpExit.Location = New System.Drawing.Point(590, 2)
        Me.btnHelpExit.Name = "btnHelpExit"
        Me.btnHelpExit.Size = New System.Drawing.Size(32, 23)
        Me.btnHelpExit.TabIndex = 26
        Me.btnHelpExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnHelpExit.UseVisualStyleBackColor = True
        '
        'lblHelpName
        '
        Me.lblHelpName.AutoSize = True
        Me.lblHelpName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHelpName.Location = New System.Drawing.Point(10, 10)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'frmReplacements
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.BackColor = System.Drawing.Color.Pink
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(960, 533)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmReplacements"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Replacement"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgSend, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgReceive, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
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
    Public Sub AutoCompleteCombo_KeyUp(ByVal cbo As ComboBox, ByVal e As KeyEventArgs)
        Dim sTypedText As String
        Dim iFoundIndex As Integer
        Dim oFoundItem As Object
        Dim sFoundText As String
        Dim sAppendText As String

        'Allow select keys without Autocompleting
        Select Case e.KeyCode
            Case Keys.Back, Keys.Left, Keys.Right, Keys.Up, Keys.Delete, Keys.Down
                Return
        End Select

        'Get the Typed Text and Find it in the list
        sTypedText = cbo.Text
        iFoundIndex = cbo.FindString(sTypedText)

        'If we found the Typed Text in the list then Autocomplete
        If iFoundIndex >= 0 Then

            'Get the Item from the list (Return Type depends if Datasource was bound 
            ' or List Created)
            oFoundItem = cbo.Items(iFoundIndex)

            'Use the ListControl.GetItemText to resolve the Name in case the Combo 
            ' was Data bound
            sFoundText = cbo.GetItemText(oFoundItem)

            'Append then found text to the typed text to preserve case
            sAppendText = sFoundText.Substring(sTypedText.Length)
            cbo.Text = sTypedText & sAppendText

            'Select the Appended Text
            cbo.SelectionStart = sTypedText.Length
            cbo.SelectionLength = sAppendText.Length

        End If

    End Sub


    Public Sub AutoCompleteCombo_Leave(ByVal cbo As ComboBox)
        Dim iFoundIndex As Integer

        iFoundIndex = cbo.FindStringExact(cbo.Text)

        cbo.SelectedIndex = iFoundIndex

    End Sub
    Private Sub frm_Made_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try


            Dim dt As New DataTable

            dt = get_Datatable("SELECT Code,Name FROM mstCustomer WHERE CompanyCode=" & ObjInfoCtl.CompanyCode)

            Cmb.DataSource = dt
            Cmb.DisplayMember = "Name"
            Cmb.ValueMember = "Code"
            CLEAR()
            If strForms <> "" Then
                Cmb.Text = strForms
                Btn_OK_Click(Nothing, Nothing)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub Used_Parts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Btn_Save.Visible = True
    End Sub



    Private Sub ComboBox1_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Cmb.KeyPress
        If Asc(e.KeyChar) = 13 Then
            Call Btn_OK_Click(Me, New EventArgs)
        End If
    End Sub

    Private Sub Cmb_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb.SelectedIndexChanged
        'Call FILL_PARTS()
        'Edit_Flag = True
    End Sub

    Private Sub dgReceive_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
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
        dgSend.ReadOnly = False
        dgSend.Rows.Clear()

    End Sub
    Private Sub Btn_OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_OK.Click
        MyDClass = New MyDataClass

        StartUp.Griddesign(dgSend)
        StartUp.Griddesign(dgReceive)
        P_K.Clear()
        P_V.Clear()
        P_K.Add("@Code")
        P_V.Add(Cmb.SelectedValue)
        P_K.Add("@Cmp_Code")
        P_V.Add(ObjInfoCtl.CompanyCode)
        dt = MyDClass.Get_Result("SP_Receivereplace", P_K, P_V)
        For i As Integer = 0 To dt.Rows.Count - 1
            dgReceive.Rows.Add(1)
            dgReceive.Item(0, i).Value = i + 1
            dgReceive.Item(1, i).Value = Format(dt.Rows(i)("docdate"), "dd/MM/yyyy")
            dgReceive.Item(2, i).Value = dt.Rows(i)("transport")
            dgReceive.Item(3, i).Value = dt.Rows(i)("lrno")
            dgReceive.Item(4, i).Value = dt.Rows(i)("description")
            dgReceive.Item(5, i).Value = dt.Rows(i)("nos")
            dgReceive.Item(6, i).Value = Format(dt.Rows(i)("recdate"), "dd/MM/yyyy")
        Next

        P_K.Clear()
        P_V.Clear()
        P_K.Add("@Code")
        P_V.Add(Cmb.SelectedValue)
        P_K.Add("@Cmp_Code")
        P_V.Add(ObjInfoCtl.CompanyCode)
        dtUsed = MyDClass.Get_Result("SP_Sendreplace", P_K, P_V)
        For i As Integer = 0 To dtUsed.Rows.Count - 1
            dgSend.Rows.Add(1)
            dgSend.Item(0, i).Value = i + 1
            dgSend.Item(1, i).Value = Format(dtUsed.Rows(i)("docdate"), "dd/MM/yyyy")
            dgSend.Item(2, i).Value = dtUsed.Rows(i)("transport")
            dgSend.Item(3, i).Value = dtUsed.Rows(i)("lrno")
            dgSend.Item(4, i).Value = dtUsed.Rows(i)("description")
            dgSend.Item(5, i).Value = dtUsed.Rows(i)("nos")
        Next
        lbl_Name.Text = Cmb.Text
        Btn_Cancel.Visible = True
        lbl_Name.Visible = True
        Cmb.Visible = False
        Btn_OK.Visible = False

    End Sub

    Private Sub Btn_Save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Save.Click
        If Cmb.Text = "" Then
            MessageBox.Show("Please write Party Name.", "Dynamic", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Cmb.Focus()
            Return
        End If
        If dtUsed.Rows.Count > 0 Then
            ExecuteQuery("Delete from tbl_sendReplacement WHERE  PartyId=" & Cmb.SelectedValue & "")
            ExecuteQuery("Delete from tbl_receivereplacement WHERE  PartyId=" & Cmb.SelectedValue & "")
        End If
        Call INSERT_RECORD()
    End Sub
    Public Function checknull(ByVal cl_no As String) As String
        Dim str As String = "select * from part_body where claim_no='" & cl_no & "' and a_r is null or a_r = ''"
        Dim con As New SqlConnection(ConStr)
        Dim cmd As New SqlCommand(str, con)
        Dim chk As String
        con.Open()
        Dim rd As SqlDataReader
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
    Public Function INSERT_RECORD()
        Dim i As Integer = 0
        
        For i = 0 To dgReceive.Rows.Count - 1
            P_K.Clear()
            P_V.Clear()
            P_K.Add("@PartyId")
            P_V.Add(Cmb.SelectedValue)

            P_K.Add("@docdate")
            P_V.Add(Convert.ToDateTime(Me.dgReceive.Item(1, i).Value))

            P_K.Add("@transport")
            P_V.Add(Me.dgReceive.Item(2, i).Value)

            P_K.Add("@lrNo")
            P_V.Add(Me.dgReceive.Item(3, i).Value)

            P_K.Add("@description")
            P_V.Add(Me.dgReceive(4, i).Value)
            P_K.Add("@nos")
            P_V.Add(Me.dgReceive(5, i).Value)
            P_K.Add("@recdate")
            P_V.Add(Convert.ToDateTime(Me.dgReceive(6, i).Value))

            P_K.Add("@USERCode")
            P_V.Add(ObjInfoCtl.UserCode)

            P_K.Add("@CompanyCode")
            P_V.Add(ObjInfoCtl.CompanyCode)

            P_K.Add("@isDone")
            P_V.Add(IIf(chkDone.Checked = True, 1, 0))


            MyDClass.SPExecute("SP_receivereplacement_INSERT", P_K, P_V)
        Next
        i = 0
        For i = 0 To dgSend.Rows.Count - 1
            P_K.Clear()
            P_V.Clear()
            P_K.Add("@PartyId")
            P_V.Add(Cmb.SelectedValue)

            P_K.Add("@docdate")
            P_V.Add(Convert.ToDateTime(Me.dgSend(1, i).Value))

            P_K.Add("@transport")
            P_V.Add(Me.dgSend(2, i).Value)

            P_K.Add("@lrNo")
            P_V.Add(Me.dgSend(3, i).Value)

            P_K.Add("@description")
            P_V.Add(dgSend(4, i).Value)
            P_K.Add("@nos")
            P_V.Add(dgSend(5, i).Value)

            P_K.Add("@recdate")
            P_V.Add(System.DateTime.Now.ToString("MM/dd/yyyy"))

            P_K.Add("@USERCode")
            P_V.Add(ObjInfoCtl.UserCode)

            P_K.Add("@CompanyCode")
            P_V.Add(ObjInfoCtl.CompanyCode)

            P_K.Add("@isDone")
            P_V.Add(IIf(chkDone.Checked = True, 1, 0))

            MyDClass.SPExecute("SP_sendReplacement_INSERT", P_K, P_V)
        Next


        MessageBox.Show("Record successfuly Inserted !", "Insert Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Call Clrscr()
    End Function
    Private Sub Btn_Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Cancel.Click
        Call Clrscr()
    End Sub

    Public Sub Clrscr()
        CLEAR()
        cnt = 0
        dgReceive.Enabled = True
        lbl_Name.Text = ""
        Btn_Cancel.Visible = False
        lbl_Name.Visible = False
        Cmb.Visible = True
        Btn_OK.Visible = True
        Cmb.SelectedIndex = -1
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    'Private Sub btnRemove_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '    Dim dlgResult As DialogResult
    '    dlgResult = MessageBox.Show("Delete this record: ", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
    '    Dim i As Integer = 0
    '    If dlgResult = DialogResult.Yes Then
    '        cnt = cnt - 1
    '        Btn_Save.Visible = True
    '        '   dgSend.RemoveItem(dgSend.Row)
    '        If cnt = 0 Then
    '            btnRemove.Enabled = False
    '            dgReceive.Enabled = True
    '        End If
    '        '            i = StartUp.ExecuteQuery("Delete from Part_Master WHERE M_P_ID=" & Cmb.SelectedValue & " AND Part_ID=" & dgSend(dgSend.Row, 0) & " ")

    '    End If
    'End Sub


    Private Sub dgSend_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            keydw = True
        Else
            keydw = False
        End If
    End Sub
    Private Sub ClearFields()
        txtItem.Text = ""
        txtLrNo.Text = ""
        txtlrnosend.Text = ""
        txtQty.Text = ""
        txtqtysend.Text = ""
        txttransport.Text = ""
        txtTransportsend.Text = ""
        txtitmsend.Text = ""
    End Sub
    Private Sub btnSendAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSendAdd.Click
        If txtitmsend.Text <> "" Then

            Dim intRowPosition As Integer
            dgSend.Rows.Add(1)
            intRowPosition = dgSend.Rows.Count - 1
            dgSend.Item(0, intRowPosition).Value = dgSend.RowCount
            dgSend.Item(1, intRowPosition).Value = Format(dtpsendDt.Value, "dd/MM/yyyy")
            dgSend.Item(2, intRowPosition).Value = txtTransportsend.Text
            dgSend.Item(3, intRowPosition).Value = txtlrnosend.Text
            dgSend.Item(4, intRowPosition).Value = txtitmsend.Text
            dgSend.Item(5, intRowPosition).Value = txtqtysend.Text
            ClearFields()
        Else
            StartUp.genmsg("Please enter Item", 1)
            txtitmsend.Focus()
        End If
        dtpsendDt.Focus()
    End Sub
    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        If txtItem.Text <> "" Then
            Dim intRowPosition As Integer
            dgReceive.Rows.Add(1)
            intRowPosition = dgReceive.Rows.Count - 1
            dgReceive.Item(0, intRowPosition).Value = dgReceive.RowCount
            dgReceive.Item(1, intRowPosition).Value = Format(dtpDate.Value, "dd/MM/yyyy")
            dgReceive.Item(2, intRowPosition).Value = txttransport.Text
            dgReceive.Item(3, intRowPosition).Value = txtLrNo.Text
            dgReceive.Item(4, intRowPosition).Value = txtItem.Text
            dgReceive.Item(5, intRowPosition).Value = txtQty.Text
            dgReceive.Item(6, intRowPosition).Value = Format(dtpRecDt.Value, "dd/MM/yyyy")
            ClearFields()
        Else
            StartUp.genmsg("Please enter Item", 1)
            txtItem.Focus()
        End If
        dtpDate.Focus()
    End Sub

    Private Sub txtItem_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtItem.KeyUp
        If e.KeyCode <> Keys.Tab And txtItem.Text <> "" Then
            fillItem()
        ElseIf e.KeyCode = Keys.Escape Then
            txtItem.Focus()
        End If
    End Sub
#Region " Search Control Grid Double Click "
    Private Sub fillItem()
        Dim dtbWithoutStockItem As New DataTable
        Dim oItemData As New Business.Item
        dtbWithoutStockItem = oItemData.SelectAllItemForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()
        SearchGrid.txtSearch.Text = ""
        SearchGrid.dtTable = dtbWithoutStockItem
        SearchGrid.HelpField = "ItemName"
        SearchGrid.LoadDataTableData = True
        SearchGrid.SearchGridNew.Columns(0).Visible = False
        SearchGrid.SearchGridNew.Columns(4).Visible = False
        SearchGrid.SearchGridNew.Columns(5).Visible = False
        SearchGrid.SearchGridNew.Columns(6).Visible = False
        SearchGrid.SearchGridNew.Columns(7).Visible = False
        If blnSend = True Then
            SearchGrid.txtSearch.Text = txtitmsend.Text
        Else
            SearchGrid.txtSearch.Text = txtItem.Text
        End If

        SearchGrid.txtSearch.Focus()

        lblHelpName.Text = "Item Help"
    End Sub
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchGrid.SearchGridNew_Click
        If blnSend = True Then
            txtitmsend.Tag = r(0)
            txtitmsend.Text = r(1)
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            txtqtysend.Focus()
        Else
            txtItem.Tag = r(0)
            txtItem.Text = r(1)
            pnlHelpGrid.Visible = False
            pnlHelpGrid.SendToBack()
            txtQty.Focus()
        End If

    End Sub

#End Region

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()

    End Sub

    Private Sub btnRefreshHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefreshHelp.Click
        fillItem()
    End Sub

    Private Sub txitemsend_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtitmsend.KeyUp
        If e.KeyCode <> Keys.Tab And txtitmsend.Text <> "" Then
            blnSend = True
            fillItem()
        ElseIf e.KeyCode = Keys.Escape Then
            txtitmsend.Focus()
        End If
    End Sub

    Private Sub frmReplacements_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        cnnAuto.Close()
        cmdMain.Dispose()
    End Sub

    Private Sub dtpRecDt_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpRecDt.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            btnDetailAdd.Focus()
        End If
    End Sub

    Private Sub dtpsendDt_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles dtpsendDt.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(13) Then
            txttransport.Focus()
        End If
    End Sub

    Private Sub Cmb_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Cmb.KeyUp
        AutoCompleteCombo_KeyUp(Cmb, e)
    End Sub

    Private Sub Cmb_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cmb.Leave
        Dim recRowView As DataRowView
        '   Dim recName As DB.tblNameRow

        AutoCompleteCombo_Leave(Cmb)

        'OPTIONAL: Now you can  do some extra handling if you want

        'Get the Selected Record from my Data Bound Combo (Return Type is DataRowView)
        recRowView = Cmb.SelectedItem
        If recRowView Is Nothing Then Exit Sub
    End Sub
End Class
