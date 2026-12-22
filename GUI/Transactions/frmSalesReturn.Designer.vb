<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSalesReturn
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
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesReturn))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.pnlEntry = New System.Windows.Forms.Panel
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker
        Me.txtSalesBillNo = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.cmbSalesType = New System.Windows.Forms.ComboBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.pnlDetailEntry = New System.Windows.Forms.Panel
        Me.btnDetailDelete = New System.Windows.Forms.Button
        Me.dgSalesReturn = New System.Windows.Forms.DataGridView
        Me.RowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.InvoiceDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BarCodeSales = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UOM = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Pcs = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LessPercentage = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LessAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NetRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VatPercentage = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VatAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AddVatPercentage = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AddVatAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ProftAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AddCharges = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemNotesCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.QuantityDesc = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.OrigionalQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesStockType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemImage = New System.Windows.Forms.DataGridViewButtonColumn
        Me.SalesDelete = New System.Windows.Forms.DataGridViewButtonColumn
        Me.SalesHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnItemHelp = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblItemUOM = New System.Windows.Forms.Label
        Me.txtBarCode = New platinumTextbox.platinumTextBox
        Me.btnDetailAdd = New System.Windows.Forms.Button
        Me.lblBillDay = New System.Windows.Forms.Label
        Me.txtCustomer = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.tabBillSummary = New System.Windows.Forms.TabControl
        Me.tabTotal = New System.Windows.Forms.TabPage
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtCSTPercentage = New platinumTextbox.platinumTextBox
        Me.txtCSTAmount = New platinumTextbox.platinumTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtAddVATPercentage = New platinumTextbox.platinumTextBox
        Me.txtVATPercentage = New platinumTextbox.platinumTextBox
        Me.txtAddVATAmount = New platinumTextbox.platinumTextBox
        Me.txtVATAmount = New platinumTextbox.platinumTextBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtReturnCharges = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtNotes = New platinumTextbox.platinumTextBox
        Me.Label27 = New System.Windows.Forms.Label
        Me.txtDiscountPercentage = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtDiscountAmount = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtTotalPcs = New platinumTextbox.platinumTextBox
        Me.Label42 = New System.Windows.Forms.Label
        Me.lblTransportCharges = New System.Windows.Forms.Label
        Me.txtRoundOffAmount = New platinumTextbox.platinumTextBox
        Me.txtGrossAmount = New platinumTextbox.platinumTextBox
        Me.Label30 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtNetBillAmount = New System.Windows.Forms.TextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.pnlSearch = New System.Windows.Forms.Panel
        Me.txtSearchNetAmount = New platinumTextbox.platinumTextBox
        Me.txtSearchCity = New platinumTextbox.platinumTextBox
        Me.txtSearchCustomer = New platinumTextbox.platinumTextBox
        Me.txtSearchBillNo = New platinumTextbox.platinumTextBox
        Me.txtSearchDate = New platinumTextbox.platinumTextBox
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SupplierCity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BillAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UserName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnAdd = New System.Windows.Forms.ToolStripButton
        Me.btnAddSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnEdit = New System.Windows.Forms.ToolStripButton
        Me.btnEditSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnDelete = New System.Windows.Forms.ToolStripButton
        Me.btnDeleteSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnCancel = New System.Windows.Forms.ToolStripButton
        Me.btnCancelSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.btnJVSeperator = New System.Windows.Forms.ToolStripSeparator
        Me.btnJV = New System.Windows.Forms.ToolStripButton
        Me.btnPrintSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.lblInstruction = New System.Windows.Forms.ToolStripLabel
        Me.lbjHeader = New System.Windows.Forms.ToolStripLabel
        Me.lblDocumentNo = New System.Windows.Forms.ToolStripLabel
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpExit = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchGrid = New GUI.SearchControl
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.pnlEntry.SuspendLayout()
        Me.pnlDetailEntry.SuspendLayout()
        CType(Me.dgSalesReturn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabBillSummary.SuspendLayout()
        Me.tabTotal.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.pnlSearch.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HeaderToolBar.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 49)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(1029, 528)
        Me.TabControlMain.TabIndex = 0
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.pnlEntry)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(1021, 502)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'pnlEntry
        '
        Me.pnlEntry.BackColor = System.Drawing.Color.LightGray
        Me.pnlEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEntry.Controls.Add(Me.dtpBillDate)
        Me.pnlEntry.Controls.Add(Me.txtSalesBillNo)
        Me.pnlEntry.Controls.Add(Me.Label13)
        Me.pnlEntry.Controls.Add(Me.cmbSalesType)
        Me.pnlEntry.Controls.Add(Me.Label22)
        Me.pnlEntry.Controls.Add(Me.cmbCompany)
        Me.pnlEntry.Controls.Add(Me.Label44)
        Me.pnlEntry.Controls.Add(Me.pnlDetailEntry)
        Me.pnlEntry.Controls.Add(Me.lblBillDay)
        Me.pnlEntry.Controls.Add(Me.txtCustomer)
        Me.pnlEntry.Controls.Add(Me.Label4)
        Me.pnlEntry.Controls.Add(Me.Label1)
        Me.pnlEntry.Controls.Add(Me.tabBillSummary)
        Me.pnlEntry.Location = New System.Drawing.Point(4, 4)
        Me.pnlEntry.Name = "pnlEntry"
        Me.pnlEntry.Size = New System.Drawing.Size(1013, 495)
        Me.pnlEntry.TabIndex = 1
        '
        'dtpBillDate
        '
        Me.dtpBillDate.Location = New System.Drawing.Point(92, 6)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Size = New System.Drawing.Size(134, 21)
        Me.dtpBillDate.TabIndex = 5
        '
        'txtSalesBillNo
        '
        Me.txtSalesBillNo.BackColor = System.Drawing.Color.White
        Me.txtSalesBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalesBillNo.ForeColor = System.Drawing.Color.Blue
        Me.txtSalesBillNo.Location = New System.Drawing.Point(831, 6)
        Me.txtSalesBillNo.MaxLength = 50
        Me.txtSalesBillNo.Name = "txtSalesBillNo"
        Me.txtSalesBillNo.Required = False
        Me.txtSalesBillNo.ShowErrorIcon = True
        Me.txtSalesBillNo.Size = New System.Drawing.Size(138, 21)
        Me.txtSalesBillNo.TabIndex = 176
        Me.txtSalesBillNo.TextBox = ""
        Me.txtSalesBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(778, 10)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(48, 13)
        Me.Label13.TabIndex = 175
        Me.Label13.Text = "Bill No"
        '
        'cmbSalesType
        '
        Me.cmbSalesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSalesType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSalesType.FormattingEnabled = True
        Me.cmbSalesType.Items.AddRange(New Object() {"Cash", "Credit"})
        Me.cmbSalesType.Location = New System.Drawing.Point(468, 32)
        Me.cmbSalesType.Name = "cmbSalesType"
        Me.cmbSalesType.Size = New System.Drawing.Size(104, 21)
        Me.cmbSalesType.TabIndex = 173
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label22.Location = New System.Drawing.Point(395, 36)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(39, 13)
        Me.Label22.TabIndex = 174
        Me.Label22.Text = "Type"
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(92, 31)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(280, 22)
        Me.cmbCompany.TabIndex = 3
        Me.cmbCompany.TabStop = False
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label44.Location = New System.Drawing.Point(5, 36)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(67, 13)
        Me.Label44.TabIndex = 2
        Me.Label44.Text = "Company"
        '
        'pnlDetailEntry
        '
        Me.pnlDetailEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDetailEntry.Controls.Add(Me.btnDetailDelete)
        Me.pnlDetailEntry.Controls.Add(Me.dgSalesReturn)
        Me.pnlDetailEntry.Controls.Add(Me.btnItemHelp)
        Me.pnlDetailEntry.Controls.Add(Me.Label2)
        Me.pnlDetailEntry.Controls.Add(Me.lblItemUOM)
        Me.pnlDetailEntry.Controls.Add(Me.txtBarCode)
        Me.pnlDetailEntry.Controls.Add(Me.btnDetailAdd)
        Me.pnlDetailEntry.Location = New System.Drawing.Point(5, 58)
        Me.pnlDetailEntry.Name = "pnlDetailEntry"
        Me.pnlDetailEntry.Size = New System.Drawing.Size(1004, 252)
        Me.pnlDetailEntry.TabIndex = 12
        '
        'btnDetailDelete
        '
        Me.btnDetailDelete.AutoSize = True
        Me.btnDetailDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnDetailDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailDelete.Location = New System.Drawing.Point(941, 5)
        Me.btnDetailDelete.Name = "btnDetailDelete"
        Me.btnDetailDelete.Size = New System.Drawing.Size(59, 24)
        Me.btnDetailDelete.TabIndex = 47
        Me.btnDetailDelete.Text = "Delete"
        Me.btnDetailDelete.UseVisualStyleBackColor = True
        Me.btnDetailDelete.Visible = False
        '
        'dgSalesReturn
        '
        Me.dgSalesReturn.AllowUserToAddRows = False
        Me.dgSalesReturn.AllowUserToDeleteRows = False
        Me.dgSalesReturn.AllowUserToResizeRows = False
        Me.dgSalesReturn.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgSalesReturn.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSalesReturn.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSalesReturn.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSalesReturn.ColumnHeadersHeight = 25
        Me.dgSalesReturn.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RowStatus, Me.InvoiceDetailCode, Me.HeaderCode, Me.TagItemCode, Me.BarCodeSales, Me.ItemName, Me.Quantity, Me.UOM, Me.Pcs, Me.Rate, Me.LessPercentage, Me.LessAmount, Me.NetRate, Me.VatPercentage, Me.VatAmount, Me.AddVatPercentage, Me.AddVatAmount, Me.TotalAmount, Me.ProftAmount, Me.AddCharges, Me.ItemNotesCode, Me.QuantityDesc, Me.OrigionalQuantity, Me.SalesStockType, Me.ItemImage, Me.SalesDelete, Me.SalesHeaderCode})
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSalesReturn.DefaultCellStyle = DataGridViewCellStyle12
        Me.dgSalesReturn.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSalesReturn.Location = New System.Drawing.Point(1, 30)
        Me.dgSalesReturn.MultiSelect = False
        Me.dgSalesReturn.Name = "dgSalesReturn"
        Me.dgSalesReturn.RowHeadersVisible = False
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle13.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.White
        Me.dgSalesReturn.RowsDefaultCellStyle = DataGridViewCellStyle13
        Me.dgSalesReturn.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dgSalesReturn.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSalesReturn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgSalesReturn.Size = New System.Drawing.Size(1000, 219)
        Me.dgSalesReturn.TabIndex = 46
        Me.dgSalesReturn.TabStop = False
        '
        'RowStatus
        '
        Me.RowStatus.HeaderText = "No."
        Me.RowStatus.Name = "RowStatus"
        Me.RowStatus.Width = 40
        '
        'InvoiceDetailCode
        '
        Me.InvoiceDetailCode.HeaderText = "Code"
        Me.InvoiceDetailCode.Name = "InvoiceDetailCode"
        Me.InvoiceDetailCode.ReadOnly = True
        Me.InvoiceDetailCode.Visible = False
        '
        'HeaderCode
        '
        Me.HeaderCode.HeaderText = "HeaderCode"
        Me.HeaderCode.Name = "HeaderCode"
        Me.HeaderCode.ReadOnly = True
        Me.HeaderCode.Visible = False
        '
        'TagItemCode
        '
        Me.TagItemCode.HeaderText = "ItemCode"
        Me.TagItemCode.Name = "TagItemCode"
        Me.TagItemCode.ReadOnly = True
        Me.TagItemCode.Visible = False
        '
        'BarCodeSales
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BarCodeSales.DefaultCellStyle = DataGridViewCellStyle2
        Me.BarCodeSales.HeaderText = "BarCode"
        Me.BarCodeSales.Name = "BarCodeSales"
        Me.BarCodeSales.ReadOnly = True
        Me.BarCodeSales.Width = 150
        '
        'ItemName
        '
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemName.HeaderText = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 250
        '
        'Quantity
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle4
        Me.Quantity.HeaderText = "Quantity"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.Width = 70
        '
        'UOM
        '
        Me.UOM.HeaderText = ""
        Me.UOM.Name = "UOM"
        Me.UOM.ReadOnly = True
        Me.UOM.Visible = False
        Me.UOM.Width = 40
        '
        'Pcs
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.Pcs.DefaultCellStyle = DataGridViewCellStyle5
        Me.Pcs.HeaderText = "Pcs"
        Me.Pcs.Name = "Pcs"
        Me.Pcs.ReadOnly = True
        Me.Pcs.Visible = False
        Me.Pcs.Width = 70
        '
        'Rate
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.Rate.DefaultCellStyle = DataGridViewCellStyle6
        Me.Rate.HeaderText = "Rate"
        Me.Rate.Name = "Rate"
        Me.Rate.Width = 70
        '
        'LessPercentage
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.LessPercentage.DefaultCellStyle = DataGridViewCellStyle7
        Me.LessPercentage.HeaderText = "Dis %"
        Me.LessPercentage.Name = "LessPercentage"
        Me.LessPercentage.ReadOnly = True
        Me.LessPercentage.Width = 60
        '
        'LessAmount
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LessAmount.DefaultCellStyle = DataGridViewCellStyle8
        Me.LessAmount.HeaderText = "Discount"
        Me.LessAmount.Name = "LessAmount"
        Me.LessAmount.ReadOnly = True
        Me.LessAmount.Width = 70
        '
        'NetRate
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.Format = "N2"
        DataGridViewCellStyle9.NullValue = Nothing
        Me.NetRate.DefaultCellStyle = DataGridViewCellStyle9
        Me.NetRate.HeaderText = "Net Rate"
        Me.NetRate.Name = "NetRate"
        Me.NetRate.ReadOnly = True
        Me.NetRate.Width = 70
        '
        'VatPercentage
        '
        Me.VatPercentage.HeaderText = "VatPercentage"
        Me.VatPercentage.Name = "VatPercentage"
        Me.VatPercentage.ReadOnly = True
        Me.VatPercentage.Visible = False
        '
        'VatAmount
        '
        Me.VatAmount.HeaderText = "VatAmount"
        Me.VatAmount.Name = "VatAmount"
        Me.VatAmount.ReadOnly = True
        Me.VatAmount.Visible = False
        '
        'AddVatPercentage
        '
        Me.AddVatPercentage.HeaderText = "AddVatPercentage"
        Me.AddVatPercentage.Name = "AddVatPercentage"
        Me.AddVatPercentage.ReadOnly = True
        Me.AddVatPercentage.Visible = False
        '
        'AddVatAmount
        '
        Me.AddVatAmount.HeaderText = "AddVatAmount"
        Me.AddVatAmount.Name = "AddVatAmount"
        Me.AddVatAmount.ReadOnly = True
        Me.AddVatAmount.Visible = False
        '
        'TotalAmount
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = Nothing
        Me.TotalAmount.DefaultCellStyle = DataGridViewCellStyle10
        Me.TotalAmount.HeaderText = "Amount"
        Me.TotalAmount.Name = "TotalAmount"
        Me.TotalAmount.ReadOnly = True
        Me.TotalAmount.Width = 80
        '
        'ProftAmount
        '
        Me.ProftAmount.HeaderText = "ProfitAmount"
        Me.ProftAmount.Name = "ProftAmount"
        Me.ProftAmount.ReadOnly = True
        Me.ProftAmount.Visible = False
        '
        'AddCharges
        '
        Me.AddCharges.HeaderText = "AddCharges"
        Me.AddCharges.Name = "AddCharges"
        Me.AddCharges.ReadOnly = True
        Me.AddCharges.Visible = False
        '
        'ItemNotesCode
        '
        Me.ItemNotesCode.HeaderText = "ItemNotesCode"
        Me.ItemNotesCode.Name = "ItemNotesCode"
        Me.ItemNotesCode.ReadOnly = True
        Me.ItemNotesCode.Visible = False
        '
        'QuantityDesc
        '
        Me.QuantityDesc.HeaderText = "QuantityDesc"
        Me.QuantityDesc.Name = "QuantityDesc"
        Me.QuantityDesc.ReadOnly = True
        Me.QuantityDesc.Visible = False
        Me.QuantityDesc.Width = 1000
        '
        'OrigionalQuantity
        '
        Me.OrigionalQuantity.HeaderText = "OrigionalQuantity"
        Me.OrigionalQuantity.Name = "OrigionalQuantity"
        Me.OrigionalQuantity.Visible = False
        '
        'SalesStockType
        '
        Me.SalesStockType.HeaderText = "StockType"
        Me.SalesStockType.Name = "SalesStockType"
        Me.SalesStockType.Visible = False
        '
        'ItemImage
        '
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.LightGray
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black
        Me.ItemImage.DefaultCellStyle = DataGridViewCellStyle11
        Me.ItemImage.HeaderText = ""
        Me.ItemImage.Name = "ItemImage"
        Me.ItemImage.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ItemImage.Text = "I"
        Me.ItemImage.ToolTipText = "Click Here To See Item Image"
        Me.ItemImage.UseColumnTextForButtonValue = True
        Me.ItemImage.Width = 20
        '
        'SalesDelete
        '
        Me.SalesDelete.HeaderText = ""
        Me.SalesDelete.Name = "SalesDelete"
        Me.SalesDelete.Text = "D"
        Me.SalesDelete.ToolTipText = "Press To Delete Record"
        Me.SalesDelete.UseColumnTextForButtonValue = True
        Me.SalesDelete.Width = 20
        '
        'SalesHeaderCode
        '
        Me.SalesHeaderCode.HeaderText = "SalesHeaderCode"
        Me.SalesHeaderCode.Name = "SalesHeaderCode"
        Me.SalesHeaderCode.Visible = False
        '
        'btnItemHelp
        '
        Me.btnItemHelp.AutoSize = True
        Me.btnItemHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnItemHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnItemHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemHelp.Location = New System.Drawing.Point(235, 5)
        Me.btnItemHelp.Name = "btnItemHelp"
        Me.btnItemHelp.Size = New System.Drawing.Size(30, 23)
        Me.btnItemHelp.TabIndex = 18
        Me.btnItemHelp.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Item"
        '
        'lblItemUOM
        '
        Me.lblItemUOM.AutoSize = True
        Me.lblItemUOM.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItemUOM.ForeColor = System.Drawing.Color.Blue
        Me.lblItemUOM.Location = New System.Drawing.Point(677, 12)
        Me.lblItemUOM.Name = "lblItemUOM"
        Me.lblItemUOM.Size = New System.Drawing.Size(0, 12)
        Me.lblItemUOM.TabIndex = 26
        Me.lblItemUOM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtBarCode
        '
        Me.txtBarCode.BackColor = System.Drawing.Color.White
        Me.txtBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarCode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarCode.Location = New System.Drawing.Point(86, 6)
        Me.txtBarCode.MaxLength = 50
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.Required = False
        Me.txtBarCode.ShowErrorIcon = True
        Me.txtBarCode.Size = New System.Drawing.Size(149, 21)
        Me.txtBarCode.TabIndex = 17
        Me.txtBarCode.TabStop = False
        Me.txtBarCode.TextBox = ""
        Me.txtBarCode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnDetailAdd
        '
        Me.btnDetailAdd.AutoSize = True
        Me.btnDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnDetailAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDetailAdd.Location = New System.Drawing.Point(883, 5)
        Me.btnDetailAdd.Name = "btnDetailAdd"
        Me.btnDetailAdd.Size = New System.Drawing.Size(59, 24)
        Me.btnDetailAdd.TabIndex = 25
        Me.btnDetailAdd.Text = "Add"
        Me.btnDetailAdd.UseVisualStyleBackColor = True
        Me.btnDetailAdd.Visible = False
        '
        'lblBillDay
        '
        Me.lblBillDay.AutoSize = True
        Me.lblBillDay.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillDay.ForeColor = System.Drawing.Color.Black
        Me.lblBillDay.Location = New System.Drawing.Point(587, 63)
        Me.lblBillDay.Name = "lblBillDay"
        Me.lblBillDay.Size = New System.Drawing.Size(0, 12)
        Me.lblBillDay.TabIndex = 94
        Me.lblBillDay.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtCustomer
        '
        Me.txtCustomer.BackColor = System.Drawing.Color.White
        Me.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomer.ForeColor = System.Drawing.Color.Blue
        Me.txtCustomer.Location = New System.Drawing.Point(468, 6)
        Me.txtCustomer.MaxLength = 50
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Required = False
        Me.txtCustomer.ShowErrorIcon = True
        Me.txtCustomer.Size = New System.Drawing.Size(258, 21)
        Me.txtCustomer.TabIndex = 10
        Me.txtCustomer.TextBox = ""
        Me.txtCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(395, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Customer"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(5, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Date"
        '
        'tabBillSummary
        '
        Me.tabBillSummary.Controls.Add(Me.tabTotal)
        Me.tabBillSummary.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabBillSummary.HotTrack = True
        Me.tabBillSummary.Location = New System.Drawing.Point(5, 312)
        Me.tabBillSummary.Name = "tabBillSummary"
        Me.tabBillSummary.SelectedIndex = 0
        Me.tabBillSummary.Size = New System.Drawing.Size(1005, 178)
        Me.tabBillSummary.TabIndex = 36
        Me.tabBillSummary.TabStop = False
        '
        'tabTotal
        '
        Me.tabTotal.BackColor = System.Drawing.Color.LightGray
        Me.tabTotal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.tabTotal.Controls.Add(Me.Label14)
        Me.tabTotal.Controls.Add(Me.txtCSTPercentage)
        Me.tabTotal.Controls.Add(Me.txtCSTAmount)
        Me.tabTotal.Controls.Add(Me.Label15)
        Me.tabTotal.Controls.Add(Me.Label16)
        Me.tabTotal.Controls.Add(Me.Label17)
        Me.tabTotal.Controls.Add(Me.txtAddVATPercentage)
        Me.tabTotal.Controls.Add(Me.txtVATPercentage)
        Me.tabTotal.Controls.Add(Me.txtAddVATAmount)
        Me.tabTotal.Controls.Add(Me.txtVATAmount)
        Me.tabTotal.Controls.Add(Me.Label18)
        Me.tabTotal.Controls.Add(Me.Label20)
        Me.tabTotal.Controls.Add(Me.Label9)
        Me.tabTotal.Controls.Add(Me.txtReturnCharges)
        Me.tabTotal.Controls.Add(Me.Label11)
        Me.tabTotal.Controls.Add(Me.txtNotes)
        Me.tabTotal.Controls.Add(Me.Label27)
        Me.tabTotal.Controls.Add(Me.txtDiscountPercentage)
        Me.tabTotal.Controls.Add(Me.Label8)
        Me.tabTotal.Controls.Add(Me.Label7)
        Me.tabTotal.Controls.Add(Me.Label6)
        Me.tabTotal.Controls.Add(Me.Label5)
        Me.tabTotal.Controls.Add(Me.txtDiscountAmount)
        Me.tabTotal.Controls.Add(Me.Label3)
        Me.tabTotal.Controls.Add(Me.txtTotalPcs)
        Me.tabTotal.Controls.Add(Me.Label42)
        Me.tabTotal.Controls.Add(Me.lblTransportCharges)
        Me.tabTotal.Controls.Add(Me.txtRoundOffAmount)
        Me.tabTotal.Controls.Add(Me.txtGrossAmount)
        Me.tabTotal.Controls.Add(Me.Label30)
        Me.tabTotal.Controls.Add(Me.Label12)
        Me.tabTotal.Controls.Add(Me.txtNetBillAmount)
        Me.tabTotal.Controls.Add(Me.Label10)
        Me.tabTotal.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tabTotal.Location = New System.Drawing.Point(4, 22)
        Me.tabTotal.Name = "tabTotal"
        Me.tabTotal.Padding = New System.Windows.Forms.Padding(3)
        Me.tabTotal.Size = New System.Drawing.Size(997, 152)
        Me.tabTotal.TabIndex = 0
        Me.tabTotal.Text = "Bill Summary"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(551, 72)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(21, 13)
        Me.Label14.TabIndex = 171
        Me.Label14.Text = "%"
        '
        'txtCSTPercentage
        '
        Me.txtCSTPercentage.BackColor = System.Drawing.Color.White
        Me.txtCSTPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCSTPercentage.Location = New System.Drawing.Point(575, 68)
        Me.txtCSTPercentage.MaxLength = 15
        Me.txtCSTPercentage.Name = "txtCSTPercentage"
        Me.txtCSTPercentage.Required = False
        Me.txtCSTPercentage.ShowErrorIcon = True
        Me.txtCSTPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtCSTPercentage.TabIndex = 170
        Me.txtCSTPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCSTPercentage.TextBox = ""
        Me.txtCSTPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCSTAmount
        '
        Me.txtCSTAmount.BackColor = System.Drawing.Color.White
        Me.txtCSTAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCSTAmount.Location = New System.Drawing.Point(615, 68)
        Me.txtCSTAmount.MaxLength = 15
        Me.txtCSTAmount.Name = "txtCSTAmount"
        Me.txtCSTAmount.Required = False
        Me.txtCSTAmount.ShowErrorIcon = True
        Me.txtCSTAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtCSTAmount.TabIndex = 169
        Me.txtCSTAmount.TabStop = False
        Me.txtCSTAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtCSTAmount.TextBox = ""
        Me.txtCSTAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(455, 72)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(38, 13)
        Me.Label15.TabIndex = 168
        Me.Label15.Text = "IGST"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(551, 33)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(21, 13)
        Me.Label16.TabIndex = 167
        Me.Label16.Text = "%"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(551, 10)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(21, 13)
        Me.Label17.TabIndex = 166
        Me.Label17.Text = "%"
        '
        'txtAddVATPercentage
        '
        Me.txtAddVATPercentage.BackColor = System.Drawing.Color.White
        Me.txtAddVATPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddVATPercentage.Location = New System.Drawing.Point(575, 29)
        Me.txtAddVATPercentage.MaxLength = 15
        Me.txtAddVATPercentage.Name = "txtAddVATPercentage"
        Me.txtAddVATPercentage.Required = False
        Me.txtAddVATPercentage.ShowErrorIcon = True
        Me.txtAddVATPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtAddVATPercentage.TabIndex = 165
        Me.txtAddVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAddVATPercentage.TextBox = ""
        Me.txtAddVATPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtVATPercentage
        '
        Me.txtVATPercentage.BackColor = System.Drawing.Color.White
        Me.txtVATPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVATPercentage.Location = New System.Drawing.Point(575, 6)
        Me.txtVATPercentage.MaxLength = 15
        Me.txtVATPercentage.Name = "txtVATPercentage"
        Me.txtVATPercentage.Required = False
        Me.txtVATPercentage.ShowErrorIcon = True
        Me.txtVATPercentage.Size = New System.Drawing.Size(38, 21)
        Me.txtVATPercentage.TabIndex = 164
        Me.txtVATPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtVATPercentage.TextBox = ""
        Me.txtVATPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtAddVATAmount
        '
        Me.txtAddVATAmount.BackColor = System.Drawing.Color.White
        Me.txtAddVATAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddVATAmount.Location = New System.Drawing.Point(615, 29)
        Me.txtAddVATAmount.MaxLength = 15
        Me.txtAddVATAmount.Name = "txtAddVATAmount"
        Me.txtAddVATAmount.Required = False
        Me.txtAddVATAmount.ShowErrorIcon = True
        Me.txtAddVATAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtAddVATAmount.TabIndex = 163
        Me.txtAddVATAmount.TabStop = False
        Me.txtAddVATAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAddVATAmount.TextBox = ""
        Me.txtAddVATAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtVATAmount
        '
        Me.txtVATAmount.BackColor = System.Drawing.Color.White
        Me.txtVATAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVATAmount.Location = New System.Drawing.Point(615, 6)
        Me.txtVATAmount.MaxLength = 15
        Me.txtVATAmount.Name = "txtVATAmount"
        Me.txtVATAmount.Required = False
        Me.txtVATAmount.ShowErrorIcon = True
        Me.txtVATAmount.Size = New System.Drawing.Size(57, 21)
        Me.txtVATAmount.TabIndex = 161
        Me.txtVATAmount.TabStop = False
        Me.txtVATAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtVATAmount.TextBox = ""
        Me.txtVATAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(454, 33)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(40, 13)
        Me.Label18.TabIndex = 162
        Me.Label18.Text = "CGST"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(456, 10)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(40, 13)
        Me.Label20.TabIndex = 160
        Me.Label20.Text = "SGST"
        '
        'Label9
        '
        Me.Label9.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(833, 74)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(21, 22)
        Me.Label9.TabIndex = 159
        Me.Label9.Text = "`"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtReturnCharges
        '
        Me.txtReturnCharges.BackColor = System.Drawing.Color.White
        Me.txtReturnCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReturnCharges.Location = New System.Drawing.Point(858, 75)
        Me.txtReturnCharges.MaxLength = 15
        Me.txtReturnCharges.Name = "txtReturnCharges"
        Me.txtReturnCharges.Required = False
        Me.txtReturnCharges.ShowErrorIcon = True
        Me.txtReturnCharges.Size = New System.Drawing.Size(132, 21)
        Me.txtReturnCharges.TabIndex = 41
        Me.txtReturnCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtReturnCharges.TextBox = ""
        Me.txtReturnCharges.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(706, 79)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(123, 13)
        Me.Label11.TabIndex = 157
        Me.Label11.Text = "Additional Charge"
        '
        'txtNotes
        '
        Me.txtNotes.BackColor = System.Drawing.Color.White
        Me.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotes.Location = New System.Drawing.Point(70, 8)
        Me.txtNotes.MaxLength = 255
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Required = False
        Me.txtNotes.ShowErrorIcon = True
        Me.txtNotes.Size = New System.Drawing.Size(353, 133)
        Me.txtNotes.TabIndex = 156
        Me.txtNotes.TextBox = ""
        Me.txtNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(16, 10)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(44, 13)
        Me.Label27.TabIndex = 155
        Me.Label27.Text = "Notes"
        '
        'txtDiscountPercentage
        '
        Me.txtDiscountPercentage.BackColor = System.Drawing.Color.White
        Me.txtDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountPercentage.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscountPercentage.Location = New System.Drawing.Point(803, 51)
        Me.txtDiscountPercentage.MaxLength = 15
        Me.txtDiscountPercentage.Name = "txtDiscountPercentage"
        Me.txtDiscountPercentage.Required = False
        Me.txtDiscountPercentage.ShowErrorIcon = True
        Me.txtDiscountPercentage.Size = New System.Drawing.Size(33, 20)
        Me.txtDiscountPercentage.TabIndex = 39
        Me.txtDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountPercentage.TextBox = ""
        Me.txtDiscountPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label8
        '
        Me.Label8.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(834, 123)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(21, 22)
        Me.Label8.TabIndex = 121
        Me.Label8.Text = "`"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(834, 98)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(21, 22)
        Me.Label7.TabIndex = 120
        Me.Label7.Text = "`"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(834, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(21, 22)
        Me.Label6.TabIndex = 119
        Me.Label6.Text = "`"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Rupee Foradian", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(834, 26)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(21, 22)
        Me.Label5.TabIndex = 118
        Me.Label5.Text = "`"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtDiscountAmount
        '
        Me.txtDiscountAmount.BackColor = System.Drawing.Color.White
        Me.txtDiscountAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountAmount.Location = New System.Drawing.Point(858, 51)
        Me.txtDiscountAmount.MaxLength = 15
        Me.txtDiscountAmount.Name = "txtDiscountAmount"
        Me.txtDiscountAmount.Required = False
        Me.txtDiscountAmount.ShowErrorIcon = True
        Me.txtDiscountAmount.Size = New System.Drawing.Size(132, 21)
        Me.txtDiscountAmount.TabIndex = 40
        Me.txtDiscountAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtDiscountAmount.TextBox = ""
        Me.txtDiscountAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(707, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 13)
        Me.Label3.TabIndex = 57
        Me.Label3.Text = "Discount %"
        '
        'txtTotalPcs
        '
        Me.txtTotalPcs.BackColor = System.Drawing.Color.White
        Me.txtTotalPcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotalPcs.Location = New System.Drawing.Point(858, 4)
        Me.txtTotalPcs.MaxLength = 15
        Me.txtTotalPcs.Name = "txtTotalPcs"
        Me.txtTotalPcs.ReadOnly = True
        Me.txtTotalPcs.Required = False
        Me.txtTotalPcs.ShowErrorIcon = True
        Me.txtTotalPcs.Size = New System.Drawing.Size(132, 21)
        Me.txtTotalPcs.TabIndex = 98
        Me.txtTotalPcs.TabStop = False
        Me.txtTotalPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtTotalPcs.TextBox = ""
        Me.txtTotalPcs.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        Me.txtTotalPcs.Visible = False
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.Location = New System.Drawing.Point(707, 8)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(66, 13)
        Me.Label42.TabIndex = 97
        Me.Label42.Text = "Total Pcs"
        Me.Label42.Visible = False
        '
        'lblTransportCharges
        '
        Me.lblTransportCharges.AutoSize = True
        Me.lblTransportCharges.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTransportCharges.Location = New System.Drawing.Point(858, 25)
        Me.lblTransportCharges.Name = "lblTransportCharges"
        Me.lblTransportCharges.Size = New System.Drawing.Size(0, 13)
        Me.lblTransportCharges.TabIndex = 92
        '
        'txtRoundOffAmount
        '
        Me.txtRoundOffAmount.BackColor = System.Drawing.Color.White
        Me.txtRoundOffAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRoundOffAmount.Location = New System.Drawing.Point(858, 99)
        Me.txtRoundOffAmount.MaxLength = 15
        Me.txtRoundOffAmount.Name = "txtRoundOffAmount"
        Me.txtRoundOffAmount.Required = False
        Me.txtRoundOffAmount.ShowErrorIcon = True
        Me.txtRoundOffAmount.Size = New System.Drawing.Size(132, 21)
        Me.txtRoundOffAmount.TabIndex = 42
        Me.txtRoundOffAmount.TabStop = False
        Me.txtRoundOffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtRoundOffAmount.TextBox = ""
        Me.txtRoundOffAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtGrossAmount
        '
        Me.txtGrossAmount.BackColor = System.Drawing.Color.White
        Me.txtGrossAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGrossAmount.Location = New System.Drawing.Point(858, 27)
        Me.txtGrossAmount.MaxLength = 15
        Me.txtGrossAmount.Name = "txtGrossAmount"
        Me.txtGrossAmount.Required = False
        Me.txtGrossAmount.ShowErrorIcon = True
        Me.txtGrossAmount.Size = New System.Drawing.Size(132, 21)
        Me.txtGrossAmount.TabIndex = 38
        Me.txtGrossAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtGrossAmount.TextBox = ""
        Me.txtGrossAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(707, 103)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(109, 13)
        Me.Label30.TabIndex = 59
        Me.Label30.Text = "Round Off (+/-)"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(707, 128)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(83, 13)
        Me.Label12.TabIndex = 61
        Me.Label12.Text = "Net Amount"
        '
        'txtNetBillAmount
        '
        Me.txtNetBillAmount.BackColor = System.Drawing.Color.Black
        Me.txtNetBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNetBillAmount.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNetBillAmount.ForeColor = System.Drawing.Color.Yellow
        Me.txtNetBillAmount.Location = New System.Drawing.Point(858, 122)
        Me.txtNetBillAmount.MaxLength = 15
        Me.txtNetBillAmount.Name = "txtNetBillAmount"
        Me.txtNetBillAmount.ReadOnly = True
        Me.txtNetBillAmount.Size = New System.Drawing.Size(131, 24)
        Me.txtNetBillAmount.TabIndex = 62
        Me.txtNetBillAmount.TabStop = False
        Me.txtNetBillAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(707, 31)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(98, 13)
        Me.Label10.TabIndex = 37
        Me.Label10.Text = "Gross Amount"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.pnlSearch)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabSearch.Size = New System.Drawing.Size(1021, 502)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'pnlSearch
        '
        Me.pnlSearch.BackColor = System.Drawing.Color.LightGray
        Me.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSearch.Controls.Add(Me.txtSearchNetAmount)
        Me.pnlSearch.Controls.Add(Me.txtSearchCity)
        Me.pnlSearch.Controls.Add(Me.txtSearchCustomer)
        Me.pnlSearch.Controls.Add(Me.txtSearchBillNo)
        Me.pnlSearch.Controls.Add(Me.txtSearchDate)
        Me.pnlSearch.Controls.Add(Me.dgSearch)
        Me.pnlSearch.Location = New System.Drawing.Point(3, 4)
        Me.pnlSearch.Name = "pnlSearch"
        Me.pnlSearch.Size = New System.Drawing.Size(1015, 496)
        Me.pnlSearch.TabIndex = 1
        '
        'txtSearchNetAmount
        '
        Me.txtSearchNetAmount.BackColor = System.Drawing.Color.White
        Me.txtSearchNetAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchNetAmount.Enabled = False
        Me.txtSearchNetAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchNetAmount.Location = New System.Drawing.Point(695, 5)
        Me.txtSearchNetAmount.MaxLength = 50
        Me.txtSearchNetAmount.Name = "txtSearchNetAmount"
        Me.txtSearchNetAmount.Required = False
        Me.txtSearchNetAmount.ShowErrorIcon = True
        Me.txtSearchNetAmount.Size = New System.Drawing.Size(95, 21)
        Me.txtSearchNetAmount.TabIndex = 64
        Me.txtSearchNetAmount.TextBox = ""
        Me.txtSearchNetAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSearchCity
        '
        Me.txtSearchCity.BackColor = System.Drawing.Color.White
        Me.txtSearchCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCity.Enabled = False
        Me.txtSearchCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCity.Location = New System.Drawing.Point(546, 5)
        Me.txtSearchCity.MaxLength = 50
        Me.txtSearchCity.Name = "txtSearchCity"
        Me.txtSearchCity.Required = False
        Me.txtSearchCity.ShowErrorIcon = True
        Me.txtSearchCity.Size = New System.Drawing.Size(146, 21)
        Me.txtSearchCity.TabIndex = 63
        Me.txtSearchCity.TextBox = ""
        Me.txtSearchCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchCustomer
        '
        Me.txtSearchCustomer.BackColor = System.Drawing.Color.White
        Me.txtSearchCustomer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchCustomer.Enabled = False
        Me.txtSearchCustomer.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchCustomer.Location = New System.Drawing.Point(257, 5)
        Me.txtSearchCustomer.MaxLength = 50
        Me.txtSearchCustomer.Name = "txtSearchCustomer"
        Me.txtSearchCustomer.Required = False
        Me.txtSearchCustomer.ShowErrorIcon = True
        Me.txtSearchCustomer.Size = New System.Drawing.Size(285, 21)
        Me.txtSearchCustomer.TabIndex = 62
        Me.txtSearchCustomer.TextBox = ""
        Me.txtSearchCustomer.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchBillNo
        '
        Me.txtSearchBillNo.BackColor = System.Drawing.Color.White
        Me.txtSearchBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchBillNo.Enabled = False
        Me.txtSearchBillNo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchBillNo.Location = New System.Drawing.Point(108, 5)
        Me.txtSearchBillNo.MaxLength = 50
        Me.txtSearchBillNo.Name = "txtSearchBillNo"
        Me.txtSearchBillNo.Required = False
        Me.txtSearchBillNo.ShowErrorIcon = True
        Me.txtSearchBillNo.Size = New System.Drawing.Size(145, 21)
        Me.txtSearchBillNo.TabIndex = 61
        Me.txtSearchBillNo.TextBox = ""
        Me.txtSearchBillNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchDate
        '
        Me.txtSearchDate.BackColor = System.Drawing.Color.White
        Me.txtSearchDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchDate.Enabled = False
        Me.txtSearchDate.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchDate.Location = New System.Drawing.Point(3, 5)
        Me.txtSearchDate.MaxLength = 50
        Me.txtSearchDate.Name = "txtSearchDate"
        Me.txtSearchDate.Required = False
        Me.txtSearchDate.ShowErrorIcon = True
        Me.txtSearchDate.Size = New System.Drawing.Size(102, 21)
        Me.txtSearchDate.TabIndex = 60
        Me.txtSearchDate.TextBox = ""
        Me.txtSearchDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BillDate, Me.BillNo, Me.SupplierName, Me.SupplierCity, Me.BillAmount, Me.UserName})
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle17
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(3, 32)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle18
        Me.dgSearch.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(1009, 458)
        Me.dgSearch.TabIndex = 1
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
        DataGridViewCellStyle15.Format = "dd-MM-yyyy"
        DataGridViewCellStyle15.NullValue = Nothing
        Me.BillDate.DefaultCellStyle = DataGridViewCellStyle15
        Me.BillDate.HeaderText = "Bill Date"
        Me.BillDate.Name = "BillDate"
        Me.BillDate.ReadOnly = True
        '
        'BillNo
        '
        Me.BillNo.HeaderText = "BillNo"
        Me.BillNo.Name = "BillNo"
        Me.BillNo.ReadOnly = True
        Me.BillNo.Width = 150
        '
        'SupplierName
        '
        Me.SupplierName.HeaderText = "Customer Name"
        Me.SupplierName.Name = "SupplierName"
        Me.SupplierName.ReadOnly = True
        Me.SupplierName.Width = 290
        '
        'SupplierCity
        '
        Me.SupplierCity.HeaderText = "City"
        Me.SupplierCity.Name = "SupplierCity"
        Me.SupplierCity.ReadOnly = True
        Me.SupplierCity.Width = 150
        '
        'BillAmount
        '
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle16.Format = "N2"
        DataGridViewCellStyle16.NullValue = Nothing
        Me.BillAmount.DefaultCellStyle = DataGridViewCellStyle16
        Me.BillAmount.HeaderText = "Net Amount"
        Me.BillAmount.Name = "BillAmount"
        Me.BillAmount.ReadOnly = True
        '
        'UserName
        '
        Me.UserName.HeaderText = "User"
        Me.UserName.Name = "UserName"
        Me.UserName.ReadOnly = True
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnAdd, Me.btnAddSeparator, Me.btnEdit, Me.btnEditSeparator, Me.btnSave, Me.btnSaveSeparator, Me.btnDelete, Me.btnDeleteSeparator, Me.btnCancel, Me.btnCancelSeparator, Me.btnPrint, Me.btnJVSeperator, Me.btnJV, Me.btnPrintSeparator, Me.btnExit, Me.lblInstruction, Me.lbjHeader, Me.lblDocumentNo})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, -1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(1028, 49)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 44
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnAdd
        '
        Me.btnAdd.AutoSize = False
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(55, 40)
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnAddSeparator
        '
        Me.btnAddSeparator.Name = "btnAddSeparator"
        Me.btnAddSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnEdit
        '
        Me.btnEdit.AutoSize = False
        Me.btnEdit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Image = CType(resources.GetObject("btnEdit.Image"), System.Drawing.Image)
        Me.btnEdit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(55, 40)
        Me.btnEdit.Text = "&Edit"
        Me.btnEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnEditSeparator
        '
        Me.btnEditSeparator.Name = "btnEditSeparator"
        Me.btnEditSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(55, 40)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnDelete
        '
        Me.btnDelete.AutoSize = False
        Me.btnDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.GUI.My.Resources.Resources.delete
        Me.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(55, 40)
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnDeleteSeparator
        '
        Me.btnDeleteSeparator.Name = "btnDeleteSeparator"
        Me.btnDeleteSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnCancel
        '
        Me.btnCancel.AutoSize = False
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Image = Global.GUI.My.Resources.Resources.cancel
        Me.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(55, 40)
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnCancelSeparator
        '
        Me.btnCancelSeparator.Name = "btnCancelSeparator"
        Me.btnCancelSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnPrint
        '
        Me.btnPrint.AutoSize = False
        Me.btnPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.GUI.My.Resources.Resources.print
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(55, 40)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnJVSeperator
        '
        Me.btnJVSeperator.Name = "btnJVSeperator"
        Me.btnJVSeperator.Size = New System.Drawing.Size(6, 49)
        '
        'btnJV
        '
        Me.btnJV.AutoSize = False
        Me.btnJV.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnJV.Image = Global.GUI.My.Resources.Resources.Settlement
        Me.btnJV.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnJV.Name = "btnJV"
        Me.btnJV.Size = New System.Drawing.Size(36, 42)
        Me.btnJV.Text = "&J.V"
        Me.btnJV.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnPrintSeparator
        '
        Me.btnPrintSeparator.Name = "btnPrintSeparator"
        Me.btnPrintSeparator.Size = New System.Drawing.Size(6, 49)
        '
        'btnExit
        '
        Me.btnExit.AutoSize = False
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(55, 40)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'lblInstruction
        '
        Me.lblInstruction.AutoSize = False
        Me.lblInstruction.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstruction.ForeColor = System.Drawing.Color.Red
        Me.lblInstruction.Name = "lblInstruction"
        Me.lblInstruction.Size = New System.Drawing.Size(200, 40)
        '
        'lbjHeader
        '
        Me.lbjHeader.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbjHeader.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.lbjHeader.Name = "lbjHeader"
        Me.lbjHeader.Size = New System.Drawing.Size(213, 46)
        Me.lbjHeader.Text = "Sales Return Entry"
        '
        'lblDocumentNo
        '
        Me.lblDocumentNo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDocumentNo.ForeColor = System.Drawing.Color.Red
        Me.lblDocumentNo.Name = "lblDocumentNo"
        Me.lblDocumentNo.Size = New System.Drawing.Size(0, 46)
        Me.lblDocumentNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpExit)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchGrid)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(0, -1)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(1028, 570)
        Me.pnlHelpGrid.TabIndex = 85
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(942, 4)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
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
        Me.btnHelpExit.Location = New System.Drawing.Point(975, 4)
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
        'SearchGrid
        '
        Me.SearchGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchGrid.dtTable = Nothing
        Me.SearchGrid.HelpField = Nothing
        Me.SearchGrid.LoadData = False
        Me.SearchGrid.LoadDataTableData = False
        Me.SearchGrid.Location = New System.Drawing.Point(1, 43)
        Me.SearchGrid.Name = "SearchGrid"
        Me.SearchGrid.Size = New System.Drawing.Size(1024, 524)
        Me.SearchGrid.TabIndex = 0
        Me.SearchGrid.TableName = Nothing
        Me.SearchGrid.TableQuery = Nothing
        '
        'frmSalesReturn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1028, 578)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmSalesReturn"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Return"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.pnlEntry.ResumeLayout(False)
        Me.pnlEntry.PerformLayout()
        Me.pnlDetailEntry.ResumeLayout(False)
        Me.pnlDetailEntry.PerformLayout()
        CType(Me.dgSalesReturn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabBillSummary.ResumeLayout(False)
        Me.tabTotal.ResumeLayout(False)
        Me.tabTotal.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.pnlSearch.ResumeLayout(False)
        Me.pnlSearch.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents pnlEntry As System.Windows.Forms.Panel
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents pnlDetailEntry As System.Windows.Forms.Panel
    Friend WithEvents lblItemUOM As System.Windows.Forms.Label
    Friend WithEvents txtBarCode As platinumTextbox.platinumTextBox
    Friend WithEvents btnDetailAdd As System.Windows.Forms.Button
    Friend WithEvents lblBillDay As System.Windows.Forms.Label
    Friend WithEvents txtCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tabBillSummary As System.Windows.Forms.TabControl
    Friend WithEvents tabTotal As System.Windows.Forms.TabPage
    Friend WithEvents lblTransportCharges As System.Windows.Forms.Label
    Friend WithEvents txtRoundOffAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtGrossAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtNetBillAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents pnlSearch As System.Windows.Forms.Panel
    Friend WithEvents txtSearchNetAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchCustomer As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSearchDate As platinumTextbox.platinumTextBox
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnAdd As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnAddSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnEdit As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnEditSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnDelete As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnDeleteSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnCancelSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnPrintSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents lblInstruction As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lbjHeader As System.Windows.Forms.ToolStripLabel
    Friend WithEvents lblDocumentNo As System.Windows.Forms.ToolStripLabel
    Friend WithEvents btnItemHelp As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SupplierCity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UserName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtTotalPcs As platinumTextbox.platinumTextBox
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbSalesType As System.Windows.Forms.ComboBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents dgSalesReturn As System.Windows.Forms.DataGridView
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents btnDetailDelete As System.Windows.Forms.Button
    Friend WithEvents txtDiscountPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtNotes As platinumTextbox.platinumTextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents RowStatus As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoiceDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents HeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BarCodeSales As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UOM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Pcs As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LessPercentage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LessAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NetRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VatPercentage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VatAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AddVatPercentage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AddVatAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProftAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AddCharges As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemNotesCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuantityDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OrigionalQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesStockType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemImage As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents SalesDelete As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents SalesHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtReturnCharges As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtSalesBillNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents btnJVSeperator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnJV As System.Windows.Forms.ToolStripButton
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents btnHelpExit As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchGrid As GUI.SearchControl
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtCSTPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtCSTAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtAddVATPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtVATPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtAddVATAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtVATAmount As platinumTextbox.platinumTextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents dtpBillDate As System.Windows.Forms.DateTimePicker
End Class
