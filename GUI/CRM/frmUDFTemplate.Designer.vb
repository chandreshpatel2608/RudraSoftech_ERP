<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUDFTemplate
    Inherits GUI.frmParent

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUDFTemplate))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.dgFields = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Code = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FieldCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FieldName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SequenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.txtFields = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCompany = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnCouponExpenseAcHelp = New System.Windows.Forms.Button
        Me.btnCouponIssueAcHelp = New System.Windows.Forms.Button
        Me.btnSalesCSTAc = New System.Windows.Forms.Button
        Me.btnSalesAddVATAc = New System.Windows.Forms.Button
        Me.btnSalesVATAc = New System.Windows.Forms.Button
        Me.btnProductionAcHelp = New System.Windows.Forms.Button
        Me.btnSalaryAcHelp = New System.Windows.Forms.Button
        Me.btnFreightAcHelp = New System.Windows.Forms.Button
        Me.btnCardSalesAc = New System.Windows.Forms.Button
        Me.btnCashSalesAcHelp = New System.Windows.Forms.Button
        Me.btnSalesAcHelp = New System.Windows.Forms.Button
        Me.txtTemplate = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.pnlHeader = New DividerPanel.DividerPanel
        Me.lblInstructions = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.pnlFooter = New DividerPanel.DividerPanel
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgFields, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(-1, 32)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(640, 412)
        Me.TabControlMain.TabIndex = 20
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(632, 386)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.txtCompany)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.btnCouponExpenseAcHelp)
        Me.Panel1.Controls.Add(Me.btnCouponIssueAcHelp)
        Me.Panel1.Controls.Add(Me.btnSalesCSTAc)
        Me.Panel1.Controls.Add(Me.btnSalesAddVATAc)
        Me.Panel1.Controls.Add(Me.btnSalesVATAc)
        Me.Panel1.Controls.Add(Me.btnProductionAcHelp)
        Me.Panel1.Controls.Add(Me.btnSalaryAcHelp)
        Me.Panel1.Controls.Add(Me.btnFreightAcHelp)
        Me.Panel1.Controls.Add(Me.btnCardSalesAc)
        Me.Panel1.Controls.Add(Me.btnCashSalesAcHelp)
        Me.Panel1.Controls.Add(Me.btnSalesAcHelp)
        Me.Panel1.Controls.Add(Me.txtTemplate)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(626, 380)
        Me.Panel1.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.dgFields)
        Me.Panel2.Controls.Add(Me.btnDetailAdd)
        Me.Panel2.Controls.Add(Me.txtFields)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(1, 35)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(622, 342)
        Me.Panel2.TabIndex = 114
        '
        'dgFields
        '
        Me.dgFields.AllowUserToAddRows = False
        Me.dgFields.AllowUserToDeleteRows = False
        Me.dgFields.AllowUserToResizeRows = False
        Me.dgFields.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgFields.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgFields.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgFields.ColumnHeadersHeight = 25
        Me.dgFields.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.Code, Me.FieldCode, Me.FieldName, Me.SequenceNo})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgFields.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgFields.EnableHeadersVisualStyles = False
        Me.dgFields.GridColor = System.Drawing.Color.LightSlateGray
        Me.dgFields.Location = New System.Drawing.Point(2, 35)
        Me.dgFields.MultiSelect = False
        Me.dgFields.Name = "dgFields"
        Me.dgFields.ReadOnly = True
        Me.dgFields.RowHeadersVisible = False
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        Me.dgFields.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgFields.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgFields.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgFields.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgFields.Size = New System.Drawing.Size(616, 304)
        Me.dgFields.TabIndex = 63
        '
        'RowStatus
        '
        Me.RowStatus.HeaderText = "RowStatus"
        Me.RowStatus.Name = "RowStatus"
        Me.RowStatus.ReadOnly = True
        Me.RowStatus.Visible = False
        '
        'Code
        '
        Me.Code.HeaderText = "Code"
        Me.Code.Name = "Code"
        Me.Code.ReadOnly = True
        Me.Code.Visible = False
        '
        'FieldCode
        '
        Me.FieldCode.HeaderText = "FieldCode"
        Me.FieldCode.Name = "FieldCode"
        Me.FieldCode.ReadOnly = True
        Me.FieldCode.Visible = False
        '
        'FieldName
        '
        Me.FieldName.HeaderText = "Field Name"
        Me.FieldName.Name = "FieldName"
        Me.FieldName.ReadOnly = True
        Me.FieldName.Width = 400
        '
        'SequenceNo
        '
        Me.SequenceNo.HeaderText = "Sequence"
        Me.SequenceNo.Name = "SequenceNo"
        Me.SequenceNo.ReadOnly = True
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnDetailAdd.BackColor = System.Drawing.SystemColors.Control
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(546, 5)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(72, 24)
        Me.btnDetailAdd.TabIndex = 56
        Me.btnDetailAdd.Text = "&Add"
        Me.btnDetailAdd.UseVisualStyleBackColor = False
        '
        'txtFields
        '
        Me.txtFields.BackColor = System.Drawing.Color.White
        Me.txtFields.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFields.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFields.Location = New System.Drawing.Point(77, 7)
        Me.txtFields.MaxLength = 50
        Me.txtFields.Name = "txtFields"
        Me.txtFields.Required = False
        Me.txtFields.ShowErrorIcon = True
        Me.txtFields.Size = New System.Drawing.Size(427, 21)
        Me.txtFields.TabIndex = 55
        Me.txtFields.TextBox = ""
        Me.txtFields.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "Field"
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.Color.White
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCompany.Location = New System.Drawing.Point(79, 7)
        Me.txtCompany.MaxLength = 50
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.Required = False
        Me.txtCompany.ShowErrorIcon = True
        Me.txtCompany.Size = New System.Drawing.Size(243, 21)
        Me.txtCompany.TabIndex = 113
        Me.txtCompany.TextBox = ""
        Me.txtCompany.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 112
        Me.Label1.Text = "Company"
        '
        'btnCouponExpenseAcHelp
        '
        Me.btnCouponExpenseAcHelp.AutoSize = True
        Me.btnCouponExpenseAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCouponExpenseAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCouponExpenseAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCouponExpenseAcHelp.Location = New System.Drawing.Point(809, 302)
        Me.btnCouponExpenseAcHelp.Name = "btnCouponExpenseAcHelp"
        Me.btnCouponExpenseAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCouponExpenseAcHelp.TabIndex = 111
        Me.btnCouponExpenseAcHelp.UseVisualStyleBackColor = True
        '
        'btnCouponIssueAcHelp
        '
        Me.btnCouponIssueAcHelp.AutoSize = True
        Me.btnCouponIssueAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCouponIssueAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCouponIssueAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCouponIssueAcHelp.Location = New System.Drawing.Point(809, 277)
        Me.btnCouponIssueAcHelp.Name = "btnCouponIssueAcHelp"
        Me.btnCouponIssueAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCouponIssueAcHelp.TabIndex = 108
        Me.btnCouponIssueAcHelp.UseVisualStyleBackColor = True
        '
        'btnSalesCSTAc
        '
        Me.btnSalesCSTAc.AutoSize = True
        Me.btnSalesCSTAc.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSalesCSTAc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSalesCSTAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalesCSTAc.Location = New System.Drawing.Point(809, 106)
        Me.btnSalesCSTAc.Name = "btnSalesCSTAc"
        Me.btnSalesCSTAc.Size = New System.Drawing.Size(30, 24)
        Me.btnSalesCSTAc.TabIndex = 105
        Me.btnSalesCSTAc.UseVisualStyleBackColor = True
        '
        'btnSalesAddVATAc
        '
        Me.btnSalesAddVATAc.AutoSize = True
        Me.btnSalesAddVATAc.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSalesAddVATAc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSalesAddVATAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalesAddVATAc.Location = New System.Drawing.Point(809, 81)
        Me.btnSalesAddVATAc.Name = "btnSalesAddVATAc"
        Me.btnSalesAddVATAc.Size = New System.Drawing.Size(30, 24)
        Me.btnSalesAddVATAc.TabIndex = 102
        Me.btnSalesAddVATAc.UseVisualStyleBackColor = True
        '
        'btnSalesVATAc
        '
        Me.btnSalesVATAc.AutoSize = True
        Me.btnSalesVATAc.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSalesVATAc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSalesVATAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalesVATAc.Location = New System.Drawing.Point(809, 56)
        Me.btnSalesVATAc.Name = "btnSalesVATAc"
        Me.btnSalesVATAc.Size = New System.Drawing.Size(30, 24)
        Me.btnSalesVATAc.TabIndex = 99
        Me.btnSalesVATAc.UseVisualStyleBackColor = True
        '
        'btnProductionAcHelp
        '
        Me.btnProductionAcHelp.AutoSize = True
        Me.btnProductionAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnProductionAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnProductionAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProductionAcHelp.Location = New System.Drawing.Point(809, 229)
        Me.btnProductionAcHelp.Name = "btnProductionAcHelp"
        Me.btnProductionAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnProductionAcHelp.TabIndex = 96
        Me.btnProductionAcHelp.UseVisualStyleBackColor = True
        '
        'btnSalaryAcHelp
        '
        Me.btnSalaryAcHelp.AutoSize = True
        Me.btnSalaryAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSalaryAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSalaryAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalaryAcHelp.Location = New System.Drawing.Point(809, 204)
        Me.btnSalaryAcHelp.Name = "btnSalaryAcHelp"
        Me.btnSalaryAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnSalaryAcHelp.TabIndex = 93
        Me.btnSalaryAcHelp.UseVisualStyleBackColor = True
        '
        'btnFreightAcHelp
        '
        Me.btnFreightAcHelp.AutoSize = True
        Me.btnFreightAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnFreightAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFreightAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFreightAcHelp.Location = New System.Drawing.Point(809, 179)
        Me.btnFreightAcHelp.Name = "btnFreightAcHelp"
        Me.btnFreightAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnFreightAcHelp.TabIndex = 87
        Me.btnFreightAcHelp.UseVisualStyleBackColor = True
        '
        'btnCardSalesAc
        '
        Me.btnCardSalesAc.AutoSize = True
        Me.btnCardSalesAc.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCardSalesAc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCardSalesAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCardSalesAc.Location = New System.Drawing.Point(809, 132)
        Me.btnCardSalesAc.Name = "btnCardSalesAc"
        Me.btnCardSalesAc.Size = New System.Drawing.Size(30, 24)
        Me.btnCardSalesAc.TabIndex = 66
        Me.btnCardSalesAc.UseVisualStyleBackColor = True
        '
        'btnCashSalesAcHelp
        '
        Me.btnCashSalesAcHelp.AutoSize = True
        Me.btnCashSalesAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCashSalesAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCashSalesAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCashSalesAcHelp.Location = New System.Drawing.Point(809, 31)
        Me.btnCashSalesAcHelp.Name = "btnCashSalesAcHelp"
        Me.btnCashSalesAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCashSalesAcHelp.TabIndex = 58
        Me.btnCashSalesAcHelp.UseVisualStyleBackColor = True
        '
        'btnSalesAcHelp
        '
        Me.btnSalesAcHelp.AutoSize = True
        Me.btnSalesAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnSalesAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSalesAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalesAcHelp.Location = New System.Drawing.Point(809, 6)
        Me.btnSalesAcHelp.Name = "btnSalesAcHelp"
        Me.btnSalesAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnSalesAcHelp.TabIndex = 54
        Me.btnSalesAcHelp.UseVisualStyleBackColor = True
        '
        'txtTemplate
        '
        Me.txtTemplate.BackColor = System.Drawing.Color.White
        Me.txtTemplate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTemplate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTemplate.Location = New System.Drawing.Point(401, 7)
        Me.txtTemplate.MaxLength = 50
        Me.txtTemplate.Name = "txtTemplate"
        Me.txtTemplate.Required = False
        Me.txtTemplate.ShowErrorIcon = True
        Me.txtTemplate.Size = New System.Drawing.Size(221, 21)
        Me.txtTemplate.TabIndex = 53
        Me.txtTemplate.TextBox = ""
        Me.txtTemplate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(325, 11)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(68, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Template"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(0, 1)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(639, 471)
        Me.pnlHelpGrid.TabIndex = 40
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(563, 5)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 29
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(596, 5)
        Me.btnHelpClose.Name = "btnHelpClose"
        Me.btnHelpClose.Size = New System.Drawing.Size(32, 23)
        Me.btnHelpClose.TabIndex = 26
        Me.btnHelpClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnHelpClose.UseVisualStyleBackColor = True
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
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(1, 33)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(635, 435)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'pnlHeader
        '
        Me.pnlHeader.AllowDrop = True
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHeader.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.pnlHeader.Controls.Add(Me.lblInstructions)
        Me.pnlHeader.Controls.Add(Me.Label8)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "dividerPanel2"
        Me.pnlHeader.Size = New System.Drawing.Size(639, 32)
        Me.pnlHeader.TabIndex = 41
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.Location = New System.Drawing.Point(169, 11)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(364, 13)
        Me.lblInstructions.TabIndex = 1
        Me.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.Location = New System.Drawing.Point(3, 6)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(146, 18)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Template Detail"
        '
        'pnlFooter
        '
        Me.pnlFooter.AllowDrop = True
        Me.pnlFooter.BackColor = System.Drawing.SystemColors.Window
        Me.pnlFooter.BorderSide = System.Windows.Forms.Border3DSide.Top
        Me.pnlFooter.Controls.Add(Me.btnExit)
        Me.pnlFooter.Controls.Add(Me.btnSave)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 442)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(639, 30)
        Me.pnlFooter.TabIndex = 42
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(320, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 24)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(243, 3)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 24)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'frmUDFTemplate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(639, 472)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmUDFTemplate"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgFields, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFooter.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCouponExpenseAcHelp As System.Windows.Forms.Button
    Friend WithEvents btnCouponIssueAcHelp As System.Windows.Forms.Button
    Friend WithEvents btnSalesCSTAc As System.Windows.Forms.Button
    Friend WithEvents btnSalesAddVATAc As System.Windows.Forms.Button
    Friend WithEvents btnSalesVATAc As System.Windows.Forms.Button
    Friend WithEvents btnProductionAcHelp As System.Windows.Forms.Button
    Friend WithEvents btnSalaryAcHelp As System.Windows.Forms.Button
    Friend WithEvents btnFreightAcHelp As System.Windows.Forms.Button
    Friend WithEvents btnCardSalesAc As System.Windows.Forms.Button
    Friend WithEvents btnCashSalesAcHelp As System.Windows.Forms.Button
    Friend WithEvents btnSalesAcHelp As System.Windows.Forms.Button
    Friend WithEvents txtTemplate As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents txtCompany As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Private WithEvents pnlHeader As DividerPanel.DividerPanel
    Private WithEvents lblInstructions As System.Windows.Forms.Label
    Private WithEvents Label8 As System.Windows.Forms.Label
    Private WithEvents pnlFooter As DividerPanel.DividerPanel
    Private WithEvents btnExit As System.Windows.Forms.Button
    Private WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtFields As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Private WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents dgFields As System.Windows.Forms.DataGridView
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Code As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FieldCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FieldName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SequenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
