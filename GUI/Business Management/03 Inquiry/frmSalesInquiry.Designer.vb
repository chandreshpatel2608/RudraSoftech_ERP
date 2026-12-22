<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSalesInquiry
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
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesInquiry))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.dtpToDate = New Platinum.platinumDateTextBox(Me.components)
        Me.dtpFromDate = New Platinum.platinumDateTextBox(Me.components)
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnProcess = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnCompanyHelp = New System.Windows.Forms.Button
        Me.txtCompany = New System.Windows.Forms.TextBox
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CompanyName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.InvoiceType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReceivedAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PendingAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.btnRemoveLedger = New System.Windows.Forms.Button
        Me.txtSearchSalesType = New platinumTextbox.platinumTextBox
        Me.txtSearchNetAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchCustomer = New platinumTextbox.platinumTextBox
        Me.txtSearchBillNo = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.Panel1.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dtpToDate)
        Me.Panel1.Controls.Add(Me.dtpFromDate)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.btnProcess)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.btnCompanyHelp)
        Me.Panel1.Controls.Add(Me.txtCompany)
        Me.Panel1.Location = New System.Drawing.Point(1, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(841, 50)
        Me.Panel1.TabIndex = 10
        '
        'dtpToDate
        '
        Me.dtpToDate.AllowBlank = False
        Me.dtpToDate.AllowForwardDate = True
        Me.dtpToDate.AllowPreious = True
        Me.dtpToDate.BackColor = System.Drawing.Color.White
        Me.dtpToDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpToDate.CheckAcPeriod = True
        Me.dtpToDate.CheckLockMonth = False
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpToDate.ForeColor = System.Drawing.Color.Black
        Me.dtpToDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite
        Me.dtpToDate.IsReadOnly = False
        Me.dtpToDate.IsSendKey = True
        Me.dtpToDate.Location = New System.Drawing.Point(593, 13)
        Me.dtpToDate.Mask = "00/00/0000"
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(112, 21)
        Me.dtpToDate.TabIndex = 21
        '
        'dtpFromDate
        '
        Me.dtpFromDate.AllowBlank = False
        Me.dtpFromDate.AllowForwardDate = True
        Me.dtpFromDate.AllowPreious = True
        Me.dtpFromDate.BackColor = System.Drawing.Color.White
        Me.dtpFromDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpFromDate.CheckAcPeriod = True
        Me.dtpFromDate.CheckLockMonth = False
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDate.ForeColor = System.Drawing.Color.Black
        Me.dtpFromDate.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Overwrite
        Me.dtpFromDate.IsReadOnly = False
        Me.dtpFromDate.IsSendKey = True
        Me.dtpFromDate.Location = New System.Drawing.Point(408, 13)
        Me.dtpFromDate.Mask = "00/00/0000"
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(112, 21)
        Me.dtpFromDate.TabIndex = 19
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "Company"
        '
        'btnProcess
        '
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Location = New System.Drawing.Point(711, 13)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(70, 23)
        Me.btnProcess.TabIndex = 22
        Me.btnProcess.Text = "Process"
        Me.btnProcess.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(532, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 13)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "To Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(328, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 13)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "From Date"
        '
        'btnCompanyHelp
        '
        Me.btnCompanyHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCompanyHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCompanyHelp.Location = New System.Drawing.Point(297, 12)
        Me.btnCompanyHelp.Name = "btnCompanyHelp"
        Me.btnCompanyHelp.Size = New System.Drawing.Size(27, 23)
        Me.btnCompanyHelp.TabIndex = 5
        Me.btnCompanyHelp.UseVisualStyleBackColor = True
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.SystemColors.Window
        Me.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCompany.Location = New System.Drawing.Point(79, 13)
        Me.txtCompany.MaxLength = 100
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.ReadOnly = True
        Me.txtCompany.Size = New System.Drawing.Size(217, 21)
        Me.txtCompany.TabIndex = 4
        Me.txtCompany.TabStop = False
        Me.txtCompany.Tag = "0"
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuBar
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSearch.ColumnHeadersHeight = 22
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BillDate, Me.BillNo, Me.SupplierName, Me.CompanyName, Me.SalesType, Me.InvoiceType, Me.BillAmount, Me.ReceivedAmount, Me.PendingAmount})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 82)
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Navy
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.InactiveCaption
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgSearch.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(842, 419)
        Me.dgSearch.TabIndex = 11
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'BillDate
        '
        DataGridViewCellStyle2.Format = "dd-MM-yyyy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.BillDate.HeaderText = "Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        Me.BillDate.Width = 80
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "Document No"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 130
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "Customer Name"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.ReadOnly = True
        Me.SupplierName.Width = 300
        '
        'CompanyName
        '
        Me.CompanyName.HeaderText = "CompanyName"
        Me.CompanyName.Name = "CompanyName"
        Me.CompanyName.ReadOnly = True
        Me.CompanyName.Visible = False
        '
        'SalesType
        '
        Me.SalesType.HeaderText = "Type"
        Me.SalesType.Name = "SalesType"
        Me.SalesType.ReadOnly = True
        Me.SalesType.Width = 60
        '
        'InvoiceType
        '
        Me.InvoiceType.HeaderText = "InvoiceType"
        Me.InvoiceType.Name = "InvoiceType"
        Me.InvoiceType.ReadOnly = True
        Me.InvoiceType.Visible = False
        '
        'BillAmount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.BillAmount.DefaultCellStyle = DataGridViewCellStyle3
        Me.BillAmount.HeaderText = "Net Amount"
        Me.BillAmount.Name = "BillAmount"
        Me.BillAmount.ReadOnly = True
        '
        'ReceivedAmount
        '
        Me.ReceivedAmount.HeaderText = "ReceivedAmount"
        Me.ReceivedAmount.Name = "ReceivedAmount"
        Me.ReceivedAmount.ReadOnly = True
        Me.ReceivedAmount.Visible = False
        '
        'PendingAmount
        '
        Me.PendingAmount.HeaderText = "PendingAmount"
        Me.PendingAmount.Name = "PendingAmount"
        Me.PendingAmount.ReadOnly = True
        Me.PendingAmount.Visible = False
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(1, 82)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(842, 419)
        Me.pnlHelpGrid.TabIndex = 42
        Me.pnlHelpGrid.Visible = False
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(805, 8)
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
        Me.lblHelpName.Location = New System.Drawing.Point(10, 14)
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
        Me.SearchControl.Location = New System.Drawing.Point(1, 41)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(838, 384)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'btnRemoveLedger
        '
        Me.btnRemoveLedger.BackgroundImage = Global.GUI.My.Resources.Resources.Delete3
        Me.btnRemoveLedger.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnRemoveLedger.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemoveLedger.Location = New System.Drawing.Point(789, 57)
        Me.btnRemoveLedger.Name = "btnRemoveLedger"
        Me.btnRemoveLedger.Size = New System.Drawing.Size(50, 23)
        Me.btnRemoveLedger.TabIndex = 43
        Me.btnRemoveLedger.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRemoveLedger.UseVisualStyleBackColor = True
        Me.btnRemoveLedger.Visible = False
        '
        'txtSearchSalesType
        '
        Me.txtSearchSalesType.BackColor = System.Drawing.Color.White
        Me.txtSearchSalesType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSalesType.Enabled = False
        Me.txtSearchSalesType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSalesType.Location = New System.Drawing.Point(513, 58)
        Me.txtSearchSalesType.MaxLength = 50
        Me.txtSearchSalesType.Name = "txtSearchSalesType"
        Me.txtSearchSalesType.Required = False
        Me.txtSearchSalesType.ShowErrorIcon = True
        Me.txtSearchSalesType.Size = New System.Drawing.Size(59, 21)
        Me.txtSearchSalesType.TabIndex = 114
        Me.txtSearchSalesType.TextBox = ""
        Me.txtSearchSalesType.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Enabled = False
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(573, 58)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(99, 21)
        Me.txtSearchNetAmount.TabIndex = 113
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchCustomer
        '
        Me.txtSearchCustomer.BackColor = System.Drawing.Color.White
        Me.txtSearchCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCustomer.Enabled = False
        Me.txtSearchCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCustomer.Location = New System.Drawing.Point(215, 58)
        Me.txtSearchCustomer.MaxLength = 50
        Me.txtSearchCustomer.Name = "txtSearchCustomer"
        Me.txtSearchCustomer.Required = False
        Me.txtSearchCustomer.ShowErrorIcon = True
        Me.txtSearchCustomer.Size = New System.Drawing.Size(297, 21)
        Me.txtSearchCustomer.TabIndex = 112
        Me.txtSearchCustomer.TextBox = ""
        Me.txtSearchCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchBillNo
        '
        Me.txtSearchBillNo.BackColor = System.Drawing.Color.White
        Me.txtSearchBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBillNo.Enabled = False
        Me.txtSearchBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBillNo.Location = New System.Drawing.Point(84, 58)
        Me.txtSearchBillNo.MaxLength = 50
        Me.txtSearchBillNo.Name = "txtSearchBillNo"
        Me.txtSearchBillNo.Required = False
        Me.txtSearchBillNo.ShowErrorIcon = True
        Me.txtSearchBillNo.Size = New System.Drawing.Size(130, 21)
        Me.txtSearchBillNo.TabIndex = 111
        Me.txtSearchBillNo.TextBox = ""
        Me.txtSearchBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchDate
        '
        Me.txtSearchDate.BackColor = System.Drawing.Color.White
        Me.txtSearchDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDate.Enabled = False
        Me.txtSearchDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDate.Location = New System.Drawing.Point(1, 58)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(82, 21)
        Me.txtSearchDate.TabIndex = 110
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'frmSalesInquiry
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(844, 503)
        Me.Controls.Add(Me.txtSearchSalesType)
        Me.Controls.Add(Me.txtSearchNetAmount)
        Me.Controls.Add(Me.txtSearchCustomer)
        Me.Controls.Add(Me.txtSearchBillNo)
        Me.Controls.Add(Me.txtSearchDate)
        Me.Controls.Add(Me.btnRemoveLedger)
        Me.Controls.Add(Me.dgSearch)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmSalesInquiry"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Inquiry"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCompanyHelp As System.Windows.Forms.Button
    Friend WithEvents txtCompany As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CompanyName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoiceType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReceivedAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PendingAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnRemoveLedger As System.Windows.Forms.Button
    Friend WithEvents txtSearchSalesType As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents dtpToDate As Platinum.platinumDateTextBox
    Friend WithEvents dtpFromDate As Platinum.platinumDateTextBox
End Class
