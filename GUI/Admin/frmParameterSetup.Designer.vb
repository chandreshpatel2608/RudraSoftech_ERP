<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmParameterSetup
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmParameterSetup))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.cmbRecordSearchType = New System.Windows.Forms.ComboBox
        Me.Label41 = New System.Windows.Forms.Label
        Me.cmbActivateCompanyBarcode = New System.Windows.Forms.ComboBox
        Me.Label39 = New System.Windows.Forms.Label
        Me.cmbShowCompanyWiseMasters = New System.Windows.Forms.ComboBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.cmbCreditorsPaymentMode = New System.Windows.Forms.ComboBox
        Me.Label23 = New System.Windows.Forms.Label
        Me.cmbDebtorsReceiptMode = New System.Windows.Forms.ComboBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.cmbAskBackupOnExit = New System.Windows.Forms.ComboBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.cmbDefaultBarCodeSize = New System.Windows.Forms.ComboBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.btnBackupPath = New System.Windows.Forms.Button
        Me.txtBackupPath = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.btnSetDefault = New System.Windows.Forms.Button
        Me.btnColorDialog = New System.Windows.Forms.Button
        Me.txtPanelColor = New platinumTextbox.platinumTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.cmbDefaultLanguage = New System.Windows.Forms.ComboBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.cmbCompany = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.tabSales = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel5 = New System.Windows.Forms.Panel
        Me.Label45 = New System.Windows.Forms.Label
        Me.cmbAutoIncrementSizeInPurchase = New System.Windows.Forms.ComboBox
        Me.DividerPanel3 = New DividerPanel.DividerPanel
        Me.Label46 = New System.Windows.Forms.Label
        Me.Label47 = New System.Windows.Forms.Label
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.Label34 = New System.Windows.Forms.Label
        Me.cmbItemwiseTaxInWholeSales = New System.Windows.Forms.ComboBox
        Me.Label32 = New System.Windows.Forms.Label
        Me.cmbCashDiscountOnWholeSale = New System.Windows.Forms.ComboBox
        Me.Label26 = New System.Windows.Forms.Label
        Me.cmbTaxInRate = New System.Windows.Forms.ComboBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.cmbItemSearchBy = New System.Windows.Forms.ComboBox
        Me.DividerPanel2 = New DividerPanel.DividerPanel
        Me.Label35 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.txtRetailSalesNotes = New platinumTextbox.platinumTextBox
        Me.Label42 = New System.Windows.Forms.Label
        Me.cmbShowItemWiseSalesMan = New System.Windows.Forms.ComboBox
        Me.Label38 = New System.Windows.Forms.Label
        Me.cmbManualConfigureSalesBill = New System.Windows.Forms.ComboBox
        Me.Label37 = New System.Windows.Forms.Label
        Me.cmbShowRetailSalesLastBill = New System.Windows.Forms.ComboBox
        Me.Label33 = New System.Windows.Forms.Label
        Me.cmbCompanyWiseItemSell = New System.Windows.Forms.ComboBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.cmbShowCostRateInRetail = New System.Windows.Forms.ComboBox
        Me.Label29 = New System.Windows.Forms.Label
        Me.cmbCheckReturnItemIsSold = New System.Windows.Forms.ComboBox
        Me.Label19 = New System.Windows.Forms.Label
        Me.cmbShowExchangeAmountPanel = New System.Windows.Forms.ComboBox
        Me.Label31 = New System.Windows.Forms.Label
        Me.DividerPanel1 = New DividerPanel.DividerPanel
        Me.lblLedgerName = New System.Windows.Forms.Label
        Me.Label30 = New System.Windows.Forms.Label
        Me.cmbBillPrintMode = New System.Windows.Forms.ComboBox
        Me.Label12 = New System.Windows.Forms.Label
        Me.cmbShowPrintPreview = New System.Windows.Forms.ComboBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.cmbShowZeroStock = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.WebSysTextBox1 = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.cmbInvoiceType = New System.Windows.Forms.ComboBox
        Me.Label43 = New System.Windows.Forms.Label
        Me.cmbSalesType = New System.Windows.Forms.ComboBox
        Me.Label22 = New System.Windows.Forms.Label
        Me.tabAdmin = New System.Windows.Forms.TabPage
        Me.pnlAdmin = New System.Windows.Forms.Panel
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.cmbCRMEnable = New System.Windows.Forms.ComboBox
        Me.Label40 = New System.Windows.Forms.Label
        Me.btnGenerateLicence = New System.Windows.Forms.Button
        Me.GroupBox9 = New System.Windows.Forms.GroupBox
        Me.cmbSensorDetection = New System.Windows.Forms.ComboBox
        Me.Label28 = New System.Windows.Forms.Label
        Me.GroupBox8 = New System.Windows.Forms.GroupBox
        Me.cmbPayrollEnable = New System.Windows.Forms.ComboBox
        Me.Label27 = New System.Windows.Forms.Label
        Me.GroupBox7 = New System.Windows.Forms.GroupBox
        Me.txtAMCAmount = New platinumTextbox.platinumTextBox
        Me.btnAMCDetailAdd = New System.Windows.Forms.Button
        Me.txtAMCPercentage = New platinumTextbox.platinumTextBox
        Me.txtSoftwareCost = New platinumTextbox.platinumTextBox
        Me.dtpSetupDate = New System.Windows.Forms.DateTimePicker
        Me.dgSetUpInfo = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SetupDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SetUpCost = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AMCPercentage = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AMCAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AMDDueDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AMDReceived = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.cmbDashBoardActivated = New System.Windows.Forms.ComboBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.cmbDefaultEntryType = New System.Windows.Forms.ComboBox
        Me.lblEntryType = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.txtPortName = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.cmbSMSEnabled = New System.Windows.Forms.ComboBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.cmbBusinessType = New System.Windows.Forms.ComboBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtNoOfCompaniesLicence = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtStockImagePath = New platinumTextbox.platinumTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtReportPath = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtLicenceTo = New platinumTextbox.platinumTextBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtUsageTime = New platinumTextbox.platinumTextBox
        Me.lblUsa = New System.Windows.Forms.Label
        Me.cmbLicenceType = New System.Windows.Forms.ComboBox
        Me.lblLicence = New System.Windows.Forms.Label
        Me.GroupBox6 = New System.Windows.Forms.GroupBox
        Me.cmbProductionEnable = New System.Windows.Forms.ComboBox
        Me.Label20 = New System.Windows.Forms.Label
        Me.pnlNormalUser = New System.Windows.Forms.Panel
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog
        Me.dlgBackupPath = New System.Windows.Forms.FolderBrowserDialog
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.tabSales.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.DividerPanel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.DividerPanel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.DividerPanel1.SuspendLayout()
        Me.tabAdmin.SuspendLayout()
        Me.pnlAdmin.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        CType(Me.dgSetUpInfo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.HeaderToolBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSales)
        Me.TabControlMain.Controls.Add(Me.tabAdmin)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(1, 44)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(733, 454)
        Me.TabControlMain.TabIndex = 19
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(725, 428)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Global"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.cmbRecordSearchType)
        Me.Panel1.Controls.Add(Me.Label41)
        Me.Panel1.Controls.Add(Me.cmbActivateCompanyBarcode)
        Me.Panel1.Controls.Add(Me.Label39)
        Me.Panel1.Controls.Add(Me.cmbShowCompanyWiseMasters)
        Me.Panel1.Controls.Add(Me.Label24)
        Me.Panel1.Controls.Add(Me.cmbCreditorsPaymentMode)
        Me.Panel1.Controls.Add(Me.Label23)
        Me.Panel1.Controls.Add(Me.cmbDebtorsReceiptMode)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.cmbAskBackupOnExit)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.cmbDefaultBarCodeSize)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.btnBackupPath)
        Me.Panel1.Controls.Add(Me.txtBackupPath)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.btnSetDefault)
        Me.Panel1.Controls.Add(Me.btnColorDialog)
        Me.Panel1.Controls.Add(Me.txtPanelColor)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.cmbDefaultLanguage)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.cmbCompany)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(719, 422)
        Me.Panel1.TabIndex = 0
        '
        'cmbRecordSearchType
        '
        Me.cmbRecordSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRecordSearchType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbRecordSearchType.FormattingEnabled = True
        Me.cmbRecordSearchType.Items.AddRange(New Object() {"Smart Search", "Search Start With"})
        Me.cmbRecordSearchType.Location = New System.Drawing.Point(206, 376)
        Me.cmbRecordSearchType.Name = "cmbRecordSearchType"
        Me.cmbRecordSearchType.Size = New System.Drawing.Size(142, 21)
        Me.cmbRecordSearchType.TabIndex = 219
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label41.Location = New System.Drawing.Point(6, 380)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(137, 13)
        Me.Label41.TabIndex = 218
        Me.Label41.Text = "Record Search Type"
        '
        'cmbActivateCompanyBarcode
        '
        Me.cmbActivateCompanyBarcode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbActivateCompanyBarcode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbActivateCompanyBarcode.FormattingEnabled = True
        Me.cmbActivateCompanyBarcode.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbActivateCompanyBarcode.Location = New System.Drawing.Point(206, 191)
        Me.cmbActivateCompanyBarcode.Name = "cmbActivateCompanyBarcode"
        Me.cmbActivateCompanyBarcode.Size = New System.Drawing.Size(74, 21)
        Me.cmbActivateCompanyBarcode.TabIndex = 217
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.Location = New System.Drawing.Point(6, 195)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(182, 13)
        Me.Label39.TabIndex = 216
        Me.Label39.Text = "Activate Company Barcode"
        '
        'cmbShowCompanyWiseMasters
        '
        Me.cmbShowCompanyWiseMasters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowCompanyWiseMasters.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowCompanyWiseMasters.FormattingEnabled = True
        Me.cmbShowCompanyWiseMasters.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowCompanyWiseMasters.Location = New System.Drawing.Point(206, 349)
        Me.cmbShowCompanyWiseMasters.Name = "cmbShowCompanyWiseMasters"
        Me.cmbShowCompanyWiseMasters.Size = New System.Drawing.Size(142, 21)
        Me.cmbShowCompanyWiseMasters.TabIndex = 73
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(6, 353)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(191, 13)
        Me.Label24.TabIndex = 72
        Me.Label24.Text = "Show CompanyWise Masters"
        '
        'cmbCreditorsPaymentMode
        '
        Me.cmbCreditorsPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCreditorsPaymentMode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCreditorsPaymentMode.FormattingEnabled = True
        Me.cmbCreditorsPaymentMode.Items.AddRange(New Object() {"On Account", "Bill To Bill"})
        Me.cmbCreditorsPaymentMode.Location = New System.Drawing.Point(206, 293)
        Me.cmbCreditorsPaymentMode.Name = "cmbCreditorsPaymentMode"
        Me.cmbCreditorsPaymentMode.Size = New System.Drawing.Size(142, 21)
        Me.cmbCreditorsPaymentMode.TabIndex = 71
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(6, 297)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(166, 13)
        Me.Label23.TabIndex = 70
        Me.Label23.Text = "Creditors Payment Mode"
        '
        'cmbDebtorsReceiptMode
        '
        Me.cmbDebtorsReceiptMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDebtorsReceiptMode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDebtorsReceiptMode.FormattingEnabled = True
        Me.cmbDebtorsReceiptMode.Items.AddRange(New Object() {"On Account", "Bill To Bill"})
        Me.cmbDebtorsReceiptMode.Location = New System.Drawing.Point(206, 266)
        Me.cmbDebtorsReceiptMode.Name = "cmbDebtorsReceiptMode"
        Me.cmbDebtorsReceiptMode.Size = New System.Drawing.Size(142, 21)
        Me.cmbDebtorsReceiptMode.TabIndex = 69
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(6, 270)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(148, 13)
        Me.Label21.TabIndex = 68
        Me.Label21.Text = "Debtors Receipt Mode"
        '
        'cmbAskBackupOnExit
        '
        Me.cmbAskBackupOnExit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAskBackupOnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAskBackupOnExit.FormattingEnabled = True
        Me.cmbAskBackupOnExit.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbAskBackupOnExit.Location = New System.Drawing.Point(206, 152)
        Me.cmbAskBackupOnExit.Name = "cmbAskBackupOnExit"
        Me.cmbAskBackupOnExit.Size = New System.Drawing.Size(142, 21)
        Me.cmbAskBackupOnExit.TabIndex = 67
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(6, 156)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(132, 13)
        Me.Label18.TabIndex = 66
        Me.Label18.Text = "Ask Backup On Exit"
        '
        'cmbDefaultBarCodeSize
        '
        Me.cmbDefaultBarCodeSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDefaultBarCodeSize.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDefaultBarCodeSize.FormattingEnabled = True
        Me.cmbDefaultBarCodeSize.Items.AddRange(New Object() {"", "8 Stickers", "12 Stickers", "16 Stickers", "24 Stickers", "30 Stickers", "40 Stickers", "48 Stickers", "65 Stickers", "84 Stickers", "1 Sticker", "2 Sticker"})
        Me.cmbDefaultBarCodeSize.Location = New System.Drawing.Point(206, 218)
        Me.cmbDefaultBarCodeSize.Name = "cmbDefaultBarCodeSize"
        Me.cmbDefaultBarCodeSize.Size = New System.Drawing.Size(142, 21)
        Me.cmbDefaultBarCodeSize.TabIndex = 65
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(6, 222)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(112, 13)
        Me.Label8.TabIndex = 64
        Me.Label8.Text = "Default BarCode"
        '
        'btnBackupPath
        '
        Me.btnBackupPath.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnBackupPath.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBackupPath.Location = New System.Drawing.Point(478, 123)
        Me.btnBackupPath.Name = "btnBackupPath"
        Me.btnBackupPath.Size = New System.Drawing.Size(34, 23)
        Me.btnBackupPath.TabIndex = 61
        Me.btnBackupPath.UseVisualStyleBackColor = True
        '
        'txtBackupPath
        '
        Me.txtBackupPath.BackColor = System.Drawing.Color.White
        Me.txtBackupPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBackupPath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBackupPath.Location = New System.Drawing.Point(206, 123)
        Me.txtBackupPath.MaxLength = 4
        Me.txtBackupPath.Multiline = True
        Me.txtBackupPath.Name = "txtBackupPath"
        Me.txtBackupPath.ReadOnly = True
        Me.txtBackupPath.Required = False
        Me.txtBackupPath.ShowErrorIcon = True
        Me.txtBackupPath.Size = New System.Drawing.Size(271, 23)
        Me.txtBackupPath.TabIndex = 60
        Me.txtBackupPath.TextBox = ""
        Me.txtBackupPath.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(6, 128)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(87, 13)
        Me.Label7.TabIndex = 59
        Me.Label7.Text = "Backup Path"
        '
        'btnSetDefault
        '
        Me.btnSetDefault.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSetDefault.Location = New System.Drawing.Point(347, 62)
        Me.btnSetDefault.Name = "btnSetDefault"
        Me.btnSetDefault.Size = New System.Drawing.Size(95, 23)
        Me.btnSetDefault.TabIndex = 58
        Me.btnSetDefault.Text = "Set Default"
        Me.btnSetDefault.UseVisualStyleBackColor = True
        '
        'btnColorDialog
        '
        Me.btnColorDialog.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnColorDialog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnColorDialog.Location = New System.Drawing.Point(314, 62)
        Me.btnColorDialog.Name = "btnColorDialog"
        Me.btnColorDialog.Size = New System.Drawing.Size(34, 23)
        Me.btnColorDialog.TabIndex = 57
        Me.btnColorDialog.UseVisualStyleBackColor = True
        '
        'txtPanelColor
        '
        Me.txtPanelColor.BackColor = System.Drawing.Color.White
        Me.txtPanelColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPanelColor.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPanelColor.Location = New System.Drawing.Point(206, 62)
        Me.txtPanelColor.MaxLength = 4
        Me.txtPanelColor.Multiline = True
        Me.txtPanelColor.Name = "txtPanelColor"
        Me.txtPanelColor.ReadOnly = True
        Me.txtPanelColor.Required = False
        Me.txtPanelColor.ShowErrorIcon = True
        Me.txtPanelColor.Size = New System.Drawing.Size(107, 23)
        Me.txtPanelColor.TabIndex = 56
        Me.txtPanelColor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPanelColor.TextBox = ""
        Me.txtPanelColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(6, 67)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Panel Color"
        '
        'cmbDefaultLanguage
        '
        Me.cmbDefaultLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDefaultLanguage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDefaultLanguage.FormattingEnabled = True
        Me.cmbDefaultLanguage.Items.AddRange(New Object() {"Gujarati", "English"})
        Me.cmbDefaultLanguage.Location = New System.Drawing.Point(206, 33)
        Me.cmbDefaultLanguage.Name = "cmbDefaultLanguage"
        Me.cmbDefaultLanguage.Size = New System.Drawing.Size(142, 21)
        Me.cmbDefaultLanguage.TabIndex = 12
        Me.cmbDefaultLanguage.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 37)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(121, 13)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "Default Language"
        Me.Label3.Visible = False
        '
        'cmbCompany
        '
        Me.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompany.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.FormattingEnabled = True
        Me.cmbCompany.Location = New System.Drawing.Point(206, 6)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Size = New System.Drawing.Size(369, 21)
        Me.cmbCompany.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(6, 10)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(118, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Default Company"
        '
        'tabSales
        '
        Me.tabSales.Controls.Add(Me.Panel2)
        Me.tabSales.Location = New System.Drawing.Point(4, 22)
        Me.tabSales.Name = "tabSales"
        Me.tabSales.Size = New System.Drawing.Size(725, 428)
        Me.tabSales.TabIndex = 1
        Me.tabSales.Text = "Sales"
        Me.tabSales.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Panel5)
        Me.Panel2.Controls.Add(Me.Panel4)
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Controls.Add(Me.cmbBillPrintMode)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Controls.Add(Me.cmbShowPrintPreview)
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.cmbShowZeroStock)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.WebSysTextBox1)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.cmbInvoiceType)
        Me.Panel2.Controls.Add(Me.Label43)
        Me.Panel2.Controls.Add(Me.cmbSalesType)
        Me.Panel2.Controls.Add(Me.Label22)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(725, 428)
        Me.Panel2.TabIndex = 1
        '
        'Panel5
        '
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.Label45)
        Me.Panel5.Controls.Add(Me.cmbAutoIncrementSizeInPurchase)
        Me.Panel5.Controls.Add(Me.DividerPanel3)
        Me.Panel5.Location = New System.Drawing.Point(3, 235)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(364, 189)
        Me.Panel5.TabIndex = 204
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label45.Location = New System.Drawing.Point(4, 38)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(156, 13)
        Me.Label45.TabIndex = 201
        Me.Label45.Text = "1. Auto Increment Size"
        '
        'cmbAutoIncrementSizeInPurchase
        '
        Me.cmbAutoIncrementSizeInPurchase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAutoIncrementSizeInPurchase.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAutoIncrementSizeInPurchase.FormattingEnabled = True
        Me.cmbAutoIncrementSizeInPurchase.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbAutoIncrementSizeInPurchase.Location = New System.Drawing.Point(221, 34)
        Me.cmbAutoIncrementSizeInPurchase.Name = "cmbAutoIncrementSizeInPurchase"
        Me.cmbAutoIncrementSizeInPurchase.Size = New System.Drawing.Size(136, 21)
        Me.cmbAutoIncrementSizeInPurchase.TabIndex = 200
        '
        'DividerPanel3
        '
        Me.DividerPanel3.AllowDrop = True
        Me.DividerPanel3.BackColor = System.Drawing.SystemColors.Window
        Me.DividerPanel3.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.DividerPanel3.Controls.Add(Me.Label46)
        Me.DividerPanel3.Controls.Add(Me.Label47)
        Me.DividerPanel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.DividerPanel3.Location = New System.Drawing.Point(0, 0)
        Me.DividerPanel3.Name = "DividerPanel1"
        Me.DividerPanel3.Size = New System.Drawing.Size(362, 30)
        Me.DividerPanel3.TabIndex = 1
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label46.ForeColor = System.Drawing.Color.Black
        Me.Label46.Location = New System.Drawing.Point(136, 9)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(0, 13)
        Me.Label46.TabIndex = 2
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label47.Location = New System.Drawing.Point(3, 7)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(147, 13)
        Me.Label47.TabIndex = 1
        Me.Label47.Text = "Purchase Parameters"
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label34)
        Me.Panel4.Controls.Add(Me.cmbItemwiseTaxInWholeSales)
        Me.Panel4.Controls.Add(Me.Label32)
        Me.Panel4.Controls.Add(Me.cmbCashDiscountOnWholeSale)
        Me.Panel4.Controls.Add(Me.Label26)
        Me.Panel4.Controls.Add(Me.cmbTaxInRate)
        Me.Panel4.Controls.Add(Me.Label25)
        Me.Panel4.Controls.Add(Me.cmbItemSearchBy)
        Me.Panel4.Controls.Add(Me.DividerPanel2)
        Me.Panel4.Location = New System.Drawing.Point(370, 276)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(349, 146)
        Me.Panel4.TabIndex = 203
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(4, 120)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(181, 13)
        Me.Label34.TabIndex = 207
        Me.Label34.Text = "4. Item Wise Tax Calculate"
        '
        'cmbItemwiseTaxInWholeSales
        '
        Me.cmbItemwiseTaxInWholeSales.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbItemwiseTaxInWholeSales.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbItemwiseTaxInWholeSales.FormattingEnabled = True
        Me.cmbItemwiseTaxInWholeSales.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbItemwiseTaxInWholeSales.Location = New System.Drawing.Point(219, 116)
        Me.cmbItemwiseTaxInWholeSales.Name = "cmbItemwiseTaxInWholeSales"
        Me.cmbItemwiseTaxInWholeSales.Size = New System.Drawing.Size(123, 21)
        Me.cmbItemwiseTaxInWholeSales.TabIndex = 206
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.Location = New System.Drawing.Point(5, 93)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(207, 13)
        Me.Label32.TabIndex = 205
        Me.Label32.Text = "3. Cash Discount On WholeSale"
        '
        'cmbCashDiscountOnWholeSale
        '
        Me.cmbCashDiscountOnWholeSale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCashDiscountOnWholeSale.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCashDiscountOnWholeSale.FormattingEnabled = True
        Me.cmbCashDiscountOnWholeSale.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbCashDiscountOnWholeSale.Location = New System.Drawing.Point(219, 89)
        Me.cmbCashDiscountOnWholeSale.Name = "cmbCashDiscountOnWholeSale"
        Me.cmbCashDiscountOnWholeSale.Size = New System.Drawing.Size(123, 21)
        Me.cmbCashDiscountOnWholeSale.TabIndex = 204
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(4, 65)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(212, 13)
        Me.Label26.TabIndex = 203
        Me.Label26.Text = "2. WholeSales Tax In Item Rate"
        '
        'cmbTaxInRate
        '
        Me.cmbTaxInRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTaxInRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbTaxInRate.FormattingEnabled = True
        Me.cmbTaxInRate.Items.AddRange(New Object() {"Include", "Exclude"})
        Me.cmbTaxInRate.Location = New System.Drawing.Point(219, 61)
        Me.cmbTaxInRate.Name = "cmbTaxInRate"
        Me.cmbTaxInRate.Size = New System.Drawing.Size(123, 21)
        Me.cmbTaxInRate.TabIndex = 202
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(4, 38)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(202, 13)
        Me.Label25.TabIndex = 201
        Me.Label25.Text = "1. WholeSales Item Search By"
        '
        'cmbItemSearchBy
        '
        Me.cmbItemSearchBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbItemSearchBy.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbItemSearchBy.FormattingEnabled = True
        Me.cmbItemSearchBy.Items.AddRange(New Object() {"None", "Barcode", "Item Name", "Design No", "Lot No"})
        Me.cmbItemSearchBy.Location = New System.Drawing.Point(219, 34)
        Me.cmbItemSearchBy.Name = "cmbItemSearchBy"
        Me.cmbItemSearchBy.Size = New System.Drawing.Size(123, 21)
        Me.cmbItemSearchBy.TabIndex = 200
        '
        'DividerPanel2
        '
        Me.DividerPanel2.AllowDrop = True
        Me.DividerPanel2.BackColor = System.Drawing.SystemColors.Window
        Me.DividerPanel2.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.DividerPanel2.Controls.Add(Me.Label35)
        Me.DividerPanel2.Controls.Add(Me.Label36)
        Me.DividerPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.DividerPanel2.Location = New System.Drawing.Point(0, 0)
        Me.DividerPanel2.Name = "DividerPanel1"
        Me.DividerPanel2.Size = New System.Drawing.Size(347, 30)
        Me.DividerPanel2.TabIndex = 1
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.ForeColor = System.Drawing.Color.Black
        Me.Label35.Location = New System.Drawing.Point(136, 9)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(0, 13)
        Me.Label35.TabIndex = 2
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.Location = New System.Drawing.Point(3, 7)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(122, 13)
        Me.Label36.TabIndex = 1
        Me.Label36.Text = "Sales Parameters"
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.txtRetailSalesNotes)
        Me.Panel3.Controls.Add(Me.Label42)
        Me.Panel3.Controls.Add(Me.cmbShowItemWiseSalesMan)
        Me.Panel3.Controls.Add(Me.Label38)
        Me.Panel3.Controls.Add(Me.cmbManualConfigureSalesBill)
        Me.Panel3.Controls.Add(Me.Label37)
        Me.Panel3.Controls.Add(Me.cmbShowRetailSalesLastBill)
        Me.Panel3.Controls.Add(Me.Label33)
        Me.Panel3.Controls.Add(Me.cmbCompanyWiseItemSell)
        Me.Panel3.Controls.Add(Me.Label10)
        Me.Panel3.Controls.Add(Me.cmbShowCostRateInRetail)
        Me.Panel3.Controls.Add(Me.Label29)
        Me.Panel3.Controls.Add(Me.cmbCheckReturnItemIsSold)
        Me.Panel3.Controls.Add(Me.Label19)
        Me.Panel3.Controls.Add(Me.cmbShowExchangeAmountPanel)
        Me.Panel3.Controls.Add(Me.Label31)
        Me.Panel3.Controls.Add(Me.DividerPanel1)
        Me.Panel3.Location = New System.Drawing.Point(371, 3)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(348, 270)
        Me.Panel3.TabIndex = 202
        '
        'txtRetailSalesNotes
        '
        Me.txtRetailSalesNotes.BackColor = System.Drawing.Color.White
        Me.txtRetailSalesNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRetailSalesNotes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRetailSalesNotes.Location = New System.Drawing.Point(129, 213)
        Me.txtRetailSalesNotes.MaxLength = 255
        Me.txtRetailSalesNotes.Multiline = True
        Me.txtRetailSalesNotes.Name = "txtRetailSalesNotes"
        Me.txtRetailSalesNotes.Required = False
        Me.txtRetailSalesNotes.ShowErrorIcon = True
        Me.txtRetailSalesNotes.Size = New System.Drawing.Size(212, 50)
        Me.txtRetailSalesNotes.TabIndex = 217
        Me.txtRetailSalesNotes.TextBox = ""
        Me.txtRetailSalesNotes.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.Location = New System.Drawing.Point(7, 213)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(111, 13)
        Me.Label42.TabIndex = 216
        Me.Label42.Text = "8. Default Notes"
        '
        'cmbShowItemWiseSalesMan
        '
        Me.cmbShowItemWiseSalesMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowItemWiseSalesMan.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowItemWiseSalesMan.FormattingEnabled = True
        Me.cmbShowItemWiseSalesMan.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowItemWiseSalesMan.Location = New System.Drawing.Point(236, 186)
        Me.cmbShowItemWiseSalesMan.Name = "cmbShowItemWiseSalesMan"
        Me.cmbShowItemWiseSalesMan.Size = New System.Drawing.Size(102, 21)
        Me.cmbShowItemWiseSalesMan.TabIndex = 215
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.Location = New System.Drawing.Point(7, 190)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(188, 13)
        Me.Label38.TabIndex = 214
        Me.Label38.Text = "7. Show ItemWise SalesMan"
        '
        'cmbManualConfigureSalesBill
        '
        Me.cmbManualConfigureSalesBill.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbManualConfigureSalesBill.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbManualConfigureSalesBill.FormattingEnabled = True
        Me.cmbManualConfigureSalesBill.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbManualConfigureSalesBill.Location = New System.Drawing.Point(236, 161)
        Me.cmbManualConfigureSalesBill.Name = "cmbManualConfigureSalesBill"
        Me.cmbManualConfigureSalesBill.Size = New System.Drawing.Size(102, 21)
        Me.cmbManualConfigureSalesBill.TabIndex = 213
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.Location = New System.Drawing.Point(7, 165)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(216, 13)
        Me.Label37.TabIndex = 212
        Me.Label37.Text = "6. Manual Configure Retail Sales"
        '
        'cmbShowRetailSalesLastBill
        '
        Me.cmbShowRetailSalesLastBill.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowRetailSalesLastBill.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowRetailSalesLastBill.FormattingEnabled = True
        Me.cmbShowRetailSalesLastBill.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowRetailSalesLastBill.Location = New System.Drawing.Point(236, 136)
        Me.cmbShowRetailSalesLastBill.Name = "cmbShowRetailSalesLastBill"
        Me.cmbShowRetailSalesLastBill.Size = New System.Drawing.Size(102, 21)
        Me.cmbShowRetailSalesLastBill.TabIndex = 211
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.Location = New System.Drawing.Point(7, 140)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(151, 13)
        Me.Label33.TabIndex = 210
        Me.Label33.Text = "5. Show Sales Last Bill"
        '
        'cmbCompanyWiseItemSell
        '
        Me.cmbCompanyWiseItemSell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCompanyWiseItemSell.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompanyWiseItemSell.FormattingEnabled = True
        Me.cmbCompanyWiseItemSell.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbCompanyWiseItemSell.Location = New System.Drawing.Point(236, 111)
        Me.cmbCompanyWiseItemSell.Name = "cmbCompanyWiseItemSell"
        Me.cmbCompanyWiseItemSell.Size = New System.Drawing.Size(102, 21)
        Me.cmbCompanyWiseItemSell.TabIndex = 209
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(7, 115)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(181, 13)
        Me.Label10.TabIndex = 208
        Me.Label10.Text = "4. Company Wise Item Sell"
        '
        'cmbShowCostRateInRetail
        '
        Me.cmbShowCostRateInRetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowCostRateInRetail.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowCostRateInRetail.FormattingEnabled = True
        Me.cmbShowCostRateInRetail.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowCostRateInRetail.Location = New System.Drawing.Point(236, 86)
        Me.cmbShowCostRateInRetail.Name = "cmbShowCostRateInRetail"
        Me.cmbShowCostRateInRetail.Size = New System.Drawing.Size(102, 21)
        Me.cmbShowCostRateInRetail.TabIndex = 207
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(7, 90)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(220, 13)
        Me.Label29.TabIndex = 206
        Me.Label29.Text = "3. Show Cost Rate In Retail Sales"
        '
        'cmbCheckReturnItemIsSold
        '
        Me.cmbCheckReturnItemIsSold.AutoCompleteCustomSource.AddRange(New String() {"No", "Yes"})
        Me.cmbCheckReturnItemIsSold.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCheckReturnItemIsSold.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCheckReturnItemIsSold.FormattingEnabled = True
        Me.cmbCheckReturnItemIsSold.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbCheckReturnItemIsSold.Location = New System.Drawing.Point(236, 61)
        Me.cmbCheckReturnItemIsSold.Name = "cmbCheckReturnItemIsSold"
        Me.cmbCheckReturnItemIsSold.Size = New System.Drawing.Size(102, 21)
        Me.cmbCheckReturnItemIsSold.TabIndex = 205
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(7, 65)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(193, 13)
        Me.Label19.TabIndex = 204
        Me.Label19.Text = "2. Check Return Item Is Sold"
        '
        'cmbShowExchangeAmountPanel
        '
        Me.cmbShowExchangeAmountPanel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowExchangeAmountPanel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowExchangeAmountPanel.FormattingEnabled = True
        Me.cmbShowExchangeAmountPanel.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowExchangeAmountPanel.Location = New System.Drawing.Point(236, 36)
        Me.cmbShowExchangeAmountPanel.Name = "cmbShowExchangeAmountPanel"
        Me.cmbShowExchangeAmountPanel.Size = New System.Drawing.Size(102, 21)
        Me.cmbShowExchangeAmountPanel.TabIndex = 203
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(7, 40)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(218, 13)
        Me.Label31.TabIndex = 202
        Me.Label31.Text = "1. Show Exchange Amount Panel"
        '
        'DividerPanel1
        '
        Me.DividerPanel1.AllowDrop = True
        Me.DividerPanel1.BackColor = System.Drawing.SystemColors.Window
        Me.DividerPanel1.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.DividerPanel1.Controls.Add(Me.lblLedgerName)
        Me.DividerPanel1.Controls.Add(Me.Label30)
        Me.DividerPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.DividerPanel1.Location = New System.Drawing.Point(0, 0)
        Me.DividerPanel1.Name = "DividerPanel1"
        Me.DividerPanel1.Size = New System.Drawing.Size(346, 30)
        Me.DividerPanel1.TabIndex = 1
        '
        'lblLedgerName
        '
        Me.lblLedgerName.AutoSize = True
        Me.lblLedgerName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLedgerName.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerName.Location = New System.Drawing.Point(136, 9)
        Me.lblLedgerName.Name = "lblLedgerName"
        Me.lblLedgerName.Size = New System.Drawing.Size(0, 13)
        Me.lblLedgerName.TabIndex = 2
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(3, 7)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(83, 13)
        Me.Label30.TabIndex = 1
        Me.Label30.Text = "Parameters"
        '
        'cmbBillPrintMode
        '
        Me.cmbBillPrintMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBillPrintMode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbBillPrintMode.FormattingEnabled = True
        Me.cmbBillPrintMode.Items.AddRange(New Object() {"DOS", "Windows"})
        Me.cmbBillPrintMode.Location = New System.Drawing.Point(179, 165)
        Me.cmbBillPrintMode.Name = "cmbBillPrintMode"
        Me.cmbBillPrintMode.Size = New System.Drawing.Size(142, 21)
        Me.cmbBillPrintMode.TabIndex = 71
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(11, 169)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(100, 13)
        Me.Label12.TabIndex = 70
        Me.Label12.Text = "Bill Print Mode"
        '
        'cmbShowPrintPreview
        '
        Me.cmbShowPrintPreview.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowPrintPreview.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowPrintPreview.FormattingEnabled = True
        Me.cmbShowPrintPreview.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowPrintPreview.Location = New System.Drawing.Point(179, 192)
        Me.cmbShowPrintPreview.Name = "cmbShowPrintPreview"
        Me.cmbShowPrintPreview.Size = New System.Drawing.Size(142, 21)
        Me.cmbShowPrintPreview.TabIndex = 69
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(11, 196)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(132, 13)
        Me.Label11.TabIndex = 68
        Me.Label11.Text = "Show Print Preview"
        '
        'cmbShowZeroStock
        '
        Me.cmbShowZeroStock.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbShowZeroStock.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbShowZeroStock.FormattingEnabled = True
        Me.cmbShowZeroStock.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbShowZeroStock.Location = New System.Drawing.Point(179, 130)
        Me.cmbShowZeroStock.Name = "cmbShowZeroStock"
        Me.cmbShowZeroStock.Size = New System.Drawing.Size(142, 21)
        Me.cmbShowZeroStock.TabIndex = 65
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(11, 134)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(115, 13)
        Me.Label9.TabIndex = 64
        Me.Label9.Text = "Show Zero Stock"
        '
        'WebSysTextBox1
        '
        Me.WebSysTextBox1.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox1.Location = New System.Drawing.Point(179, 92)
        Me.WebSysTextBox1.MaxLength = 4
        Me.WebSysTextBox1.Name = "WebSysTextBox1"
        Me.WebSysTextBox1.Required = False
        Me.WebSysTextBox1.ShowErrorIcon = True
        Me.WebSysTextBox1.Size = New System.Drawing.Size(39, 21)
        Me.WebSysTextBox1.TabIndex = 55
        Me.WebSysTextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.WebSysTextBox1.TextBox = ""
        Me.WebSysTextBox1.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(11, 94)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(119, 13)
        Me.Label1.TabIndex = 54
        Me.Label1.Text = "Default Due Days"
        '
        'cmbInvoiceType
        '
        Me.cmbInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInvoiceType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbInvoiceType.FormattingEnabled = True
        Me.cmbInvoiceType.Items.AddRange(New Object() {"Retail", "Tax"})
        Me.cmbInvoiceType.Location = New System.Drawing.Point(179, 38)
        Me.cmbInvoiceType.Name = "cmbInvoiceType"
        Me.cmbInvoiceType.Size = New System.Drawing.Size(112, 21)
        Me.cmbInvoiceType.TabIndex = 51
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label43.Location = New System.Drawing.Point(11, 41)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(92, 13)
        Me.Label43.TabIndex = 50
        Me.Label43.Text = "Invoice Type"
        '
        'cmbSalesType
        '
        Me.cmbSalesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSalesType.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSalesType.FormattingEnabled = True
        Me.cmbSalesType.Items.AddRange(New Object() {"Cash", "Credit"})
        Me.cmbSalesType.Location = New System.Drawing.Point(179, 65)
        Me.cmbSalesType.Name = "cmbSalesType"
        Me.cmbSalesType.Size = New System.Drawing.Size(112, 21)
        Me.cmbSalesType.TabIndex = 53
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label22.Location = New System.Drawing.Point(11, 68)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(78, 13)
        Me.Label22.TabIndex = 52
        Me.Label22.Text = "Sales Type"
        '
        'tabAdmin
        '
        Me.tabAdmin.Controls.Add(Me.pnlAdmin)
        Me.tabAdmin.Controls.Add(Me.pnlNormalUser)
        Me.tabAdmin.Location = New System.Drawing.Point(4, 22)
        Me.tabAdmin.Name = "tabAdmin"
        Me.tabAdmin.Size = New System.Drawing.Size(725, 428)
        Me.tabAdmin.TabIndex = 3
        Me.tabAdmin.Text = "Admin"
        Me.tabAdmin.UseVisualStyleBackColor = True
        '
        'pnlAdmin
        '
        Me.pnlAdmin.BackColor = System.Drawing.Color.LightGray
        Me.pnlAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAdmin.Controls.Add(Me.GroupBox5)
        Me.pnlAdmin.Controls.Add(Me.btnGenerateLicence)
        Me.pnlAdmin.Controls.Add(Me.GroupBox9)
        Me.pnlAdmin.Controls.Add(Me.GroupBox8)
        Me.pnlAdmin.Controls.Add(Me.GroupBox7)
        Me.pnlAdmin.Controls.Add(Me.GroupBox4)
        Me.pnlAdmin.Controls.Add(Me.cmbDefaultEntryType)
        Me.pnlAdmin.Controls.Add(Me.lblEntryType)
        Me.pnlAdmin.Controls.Add(Me.GroupBox3)
        Me.pnlAdmin.Controls.Add(Me.GroupBox2)
        Me.pnlAdmin.Controls.Add(Me.GroupBox1)
        Me.pnlAdmin.Controls.Add(Me.GroupBox6)
        Me.pnlAdmin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAdmin.Location = New System.Drawing.Point(0, 0)
        Me.pnlAdmin.Name = "pnlAdmin"
        Me.pnlAdmin.Size = New System.Drawing.Size(725, 428)
        Me.pnlAdmin.TabIndex = 0
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.cmbCRMEnable)
        Me.GroupBox5.Controls.Add(Me.Label40)
        Me.GroupBox5.Location = New System.Drawing.Point(9, 323)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(272, 49)
        Me.GroupBox5.TabIndex = 78
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "CRM"
        '
        'cmbCRMEnable
        '
        Me.cmbCRMEnable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCRMEnable.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCRMEnable.FormattingEnabled = True
        Me.cmbCRMEnable.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbCRMEnable.Location = New System.Drawing.Point(167, 19)
        Me.cmbCRMEnable.Name = "cmbCRMEnable"
        Me.cmbCRMEnable.Size = New System.Drawing.Size(96, 21)
        Me.cmbCRMEnable.TabIndex = 67
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label40.Location = New System.Drawing.Point(10, 22)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(81, 13)
        Me.Label40.TabIndex = 66
        Me.Label40.Text = "CRM Enable"
        '
        'btnGenerateLicence
        '
        Me.btnGenerateLicence.AutoSize = True
        Me.btnGenerateLicence.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnGenerateLicence.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnGenerateLicence.Location = New System.Drawing.Point(560, 398)
        Me.btnGenerateLicence.Name = "btnGenerateLicence"
        Me.btnGenerateLicence.Size = New System.Drawing.Size(157, 23)
        Me.btnGenerateLicence.TabIndex = 77
        Me.btnGenerateLicence.Text = "Generate Licence No"
        Me.btnGenerateLicence.UseVisualStyleBackColor = True
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.cmbSensorDetection)
        Me.GroupBox9.Controls.Add(Me.Label28)
        Me.GroupBox9.Location = New System.Drawing.Point(8, 377)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(272, 44)
        Me.GroupBox9.TabIndex = 72
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "Sensor Detection"
        '
        'cmbSensorDetection
        '
        Me.cmbSensorDetection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSensorDetection.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSensorDetection.FormattingEnabled = True
        Me.cmbSensorDetection.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbSensorDetection.Location = New System.Drawing.Point(167, 18)
        Me.cmbSensorDetection.Name = "cmbSensorDetection"
        Me.cmbSensorDetection.Size = New System.Drawing.Size(96, 21)
        Me.cmbSensorDetection.TabIndex = 67
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(10, 21)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(118, 13)
        Me.Label28.TabIndex = 66
        Me.Label28.Text = "Sensor Detection"
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.cmbPayrollEnable)
        Me.GroupBox8.Controls.Add(Me.Label27)
        Me.GroupBox8.Location = New System.Drawing.Point(8, 268)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(272, 49)
        Me.GroupBox8.TabIndex = 70
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Payroll"
        '
        'cmbPayrollEnable
        '
        Me.cmbPayrollEnable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPayrollEnable.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPayrollEnable.FormattingEnabled = True
        Me.cmbPayrollEnable.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbPayrollEnable.Location = New System.Drawing.Point(167, 19)
        Me.cmbPayrollEnable.Name = "cmbPayrollEnable"
        Me.cmbPayrollEnable.Size = New System.Drawing.Size(96, 21)
        Me.cmbPayrollEnable.TabIndex = 67
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(10, 22)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(101, 13)
        Me.Label27.TabIndex = 66
        Me.Label27.Text = "Payroll Enable"
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.txtAMCAmount)
        Me.GroupBox7.Controls.Add(Me.btnAMCDetailAdd)
        Me.GroupBox7.Controls.Add(Me.txtAMCPercentage)
        Me.GroupBox7.Controls.Add(Me.txtSoftwareCost)
        Me.GroupBox7.Controls.Add(Me.dtpSetupDate)
        Me.GroupBox7.Controls.Add(Me.dgSetUpInfo)
        Me.GroupBox7.Location = New System.Drawing.Point(291, 7)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(429, 195)
        Me.GroupBox7.TabIndex = 69
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Setup Detail"
        '
        'txtAMCAmount
        '
        Me.txtAMCAmount.BackColor = System.Drawing.Color.White
        Me.txtAMCAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAMCAmount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAMCAmount.Location = New System.Drawing.Point(209, 29)
        Me.txtAMCAmount.MaxLength = 50
        Me.txtAMCAmount.Name = "txtAMCAmount"
        Me.txtAMCAmount.Required = False
        Me.txtAMCAmount.ShowErrorIcon = True
        Me.txtAMCAmount.Size = New System.Drawing.Size(70, 21)
        Me.txtAMCAmount.TabIndex = 77
        Me.txtAMCAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAMCAmount.TextBox = ""
        Me.txtAMCAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnAMCDetailAdd
        '
        Me.btnAMCDetailAdd.AutoSize = True
        Me.btnAMCDetailAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAMCDetailAdd.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnAMCDetailAdd.Location = New System.Drawing.Point(373, 27)
        Me.btnAMCDetailAdd.Name = "btnAMCDetailAdd"
        Me.btnAMCDetailAdd.Size = New System.Drawing.Size(49, 23)
        Me.btnAMCDetailAdd.TabIndex = 76
        Me.btnAMCDetailAdd.Text = "&Add"
        Me.btnAMCDetailAdd.UseVisualStyleBackColor = True
        '
        'txtAMCPercentage
        '
        Me.txtAMCPercentage.BackColor = System.Drawing.Color.White
        Me.txtAMCPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAMCPercentage.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAMCPercentage.Location = New System.Drawing.Point(178, 29)
        Me.txtAMCPercentage.MaxLength = 50
        Me.txtAMCPercentage.Name = "txtAMCPercentage"
        Me.txtAMCPercentage.Required = False
        Me.txtAMCPercentage.ShowErrorIcon = True
        Me.txtAMCPercentage.Size = New System.Drawing.Size(30, 21)
        Me.txtAMCPercentage.TabIndex = 75
        Me.txtAMCPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtAMCPercentage.TextBox = ""
        Me.txtAMCPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSoftwareCost
        '
        Me.txtSoftwareCost.BackColor = System.Drawing.Color.White
        Me.txtSoftwareCost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSoftwareCost.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSoftwareCost.Location = New System.Drawing.Point(106, 29)
        Me.txtSoftwareCost.MaxLength = 50
        Me.txtSoftwareCost.Name = "txtSoftwareCost"
        Me.txtSoftwareCost.Required = False
        Me.txtSoftwareCost.ShowErrorIcon = True
        Me.txtSoftwareCost.Size = New System.Drawing.Size(71, 21)
        Me.txtSoftwareCost.TabIndex = 74
        Me.txtSoftwareCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtSoftwareCost.TextBox = ""
        Me.txtSoftwareCost.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dtpSetupDate
        '
        Me.dtpSetupDate.Checked = False
        Me.dtpSetupDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpSetupDate.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        Me.dtpSetupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSetupDate.Location = New System.Drawing.Point(7, 29)
        Me.dtpSetupDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpSetupDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpSetupDate.Name = "dtpSetupDate"
        Me.dtpSetupDate.Size = New System.Drawing.Size(97, 19)
        Me.dtpSetupDate.TabIndex = 16
        '
        'dgSetUpInfo
        '
        Me.dgSetUpInfo.AllowUserToAddRows = False
        Me.dgSetUpInfo.AllowUserToDeleteRows = False
        Me.dgSetUpInfo.AllowUserToResizeRows = False
        Me.dgSetUpInfo.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSetUpInfo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSetUpInfo.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSetUpInfo.ColumnHeadersHeight = 25
        Me.dgSetUpInfo.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.SetupDate, Me.SetUpCost, Me.AMCPercentage, Me.AMCAmount, Me.AMDDueDate, Me.AMDReceived})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSetUpInfo.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgSetUpInfo.EnableHeadersVisualStyles = False
        Me.dgSetUpInfo.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSetUpInfo.Location = New System.Drawing.Point(6, 51)
        Me.dgSetUpInfo.MultiSelect = False
        Me.dgSetUpInfo.Name = "dgSetUpInfo"
        Me.dgSetUpInfo.RowHeadersVisible = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgSetUpInfo.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgSetUpInfo.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSetUpInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSetUpInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgSetUpInfo.Size = New System.Drawing.Size(416, 139)
        Me.dgSetUpInfo.TabIndex = 3
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.Visible = False
        '
        'SetupDate
        '
        DataGridViewCellStyle2.Format = "dd-MM-yyyy"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.SetupDate.DefaultCellStyle = DataGridViewCellStyle2
        Me.SetupDate.HeaderText = "Setup Date"
        Me.SetupDate.Name = "SetupDate"
        Me.SetupDate.ReadOnly = True
        '
        'SetUpCost
        '
        Me.SetUpCost.HeaderText = "Cost"
        Me.SetUpCost.Name = "SetUpCost"
        Me.SetUpCost.ReadOnly = True
        Me.SetUpCost.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SetUpCost.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.SetUpCost.Width = 70
        '
        'AMCPercentage
        '
        Me.AMCPercentage.HeaderText = "%"
        Me.AMCPercentage.Name = "AMCPercentage"
        Me.AMCPercentage.ReadOnly = True
        Me.AMCPercentage.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AMCPercentage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.AMCPercentage.Width = 30
        '
        'AMCAmount
        '
        Me.AMCAmount.HeaderText = "AMC"
        Me.AMCAmount.Name = "AMCAmount"
        Me.AMCAmount.ReadOnly = True
        Me.AMCAmount.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AMCAmount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.AMCAmount.Width = 70
        '
        'AMDDueDate
        '
        DataGridViewCellStyle3.Format = "dd-MM-yyyy"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.AMDDueDate.DefaultCellStyle = DataGridViewCellStyle3
        Me.AMDDueDate.HeaderText = "AMC Date"
        Me.AMDDueDate.Name = "AMDDueDate"
        Me.AMDDueDate.ReadOnly = True
        Me.AMDDueDate.Width = 80
        '
        'AMDReceived
        '
        Me.AMDReceived.HeaderText = "Recived"
        Me.AMDReceived.Name = "AMDReceived"
        Me.AMDReceived.Width = 60
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cmbDashBoardActivated)
        Me.GroupBox4.Controls.Add(Me.Label16)
        Me.GroupBox4.Location = New System.Drawing.Point(8, 162)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(272, 50)
        Me.GroupBox4.TabIndex = 66
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Dashboard"
        '
        'cmbDashBoardActivated
        '
        Me.cmbDashBoardActivated.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDashBoardActivated.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDashBoardActivated.FormattingEnabled = True
        Me.cmbDashBoardActivated.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbDashBoardActivated.Location = New System.Drawing.Point(167, 19)
        Me.cmbDashBoardActivated.Name = "cmbDashBoardActivated"
        Me.cmbDashBoardActivated.Size = New System.Drawing.Size(96, 21)
        Me.cmbDashBoardActivated.TabIndex = 67
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(10, 22)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(69, 13)
        Me.Label16.TabIndex = 66
        Me.Label16.Text = "Activated"
        '
        'cmbDefaultEntryType
        '
        Me.cmbDefaultEntryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDefaultEntryType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDefaultEntryType.FormattingEnabled = True
        Me.cmbDefaultEntryType.Items.AddRange(New Object() {"Legal", "Illegal"})
        Me.cmbDefaultEntryType.Location = New System.Drawing.Point(437, 399)
        Me.cmbDefaultEntryType.Name = "cmbDefaultEntryType"
        Me.cmbDefaultEntryType.Size = New System.Drawing.Size(117, 21)
        Me.cmbDefaultEntryType.TabIndex = 65
        '
        'lblEntryType
        '
        Me.lblEntryType.AutoSize = True
        Me.lblEntryType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEntryType.Location = New System.Drawing.Point(291, 403)
        Me.lblEntryType.Name = "lblEntryType"
        Me.lblEntryType.Size = New System.Drawing.Size(129, 13)
        Me.lblEntryType.TabIndex = 64
        Me.lblEntryType.Text = "Default Entry Type"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtPortName)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.cmbSMSEnabled)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 87)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(272, 72)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "SMS"
        '
        'txtPortName
        '
        Me.txtPortName.BackColor = System.Drawing.Color.White
        Me.txtPortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPortName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPortName.Location = New System.Drawing.Point(167, 43)
        Me.txtPortName.MaxLength = 50
        Me.txtPortName.Name = "txtPortName"
        Me.txtPortName.Required = False
        Me.txtPortName.ShowErrorIcon = True
        Me.txtPortName.Size = New System.Drawing.Size(99, 21)
        Me.txtPortName.TabIndex = 73
        Me.txtPortName.TextBox = ""
        Me.txtPortName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(9, 47)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(75, 13)
        Me.Label13.TabIndex = 72
        Me.Label13.Text = "Port Name"
        '
        'cmbSMSEnabled
        '
        Me.cmbSMSEnabled.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSMSEnabled.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSMSEnabled.FormattingEnabled = True
        Me.cmbSMSEnabled.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbSMSEnabled.Location = New System.Drawing.Point(167, 17)
        Me.cmbSMSEnabled.Name = "cmbSMSEnabled"
        Me.cmbSMSEnabled.Size = New System.Drawing.Size(96, 21)
        Me.cmbSMSEnabled.TabIndex = 67
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(10, 20)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(89, 13)
        Me.Label14.TabIndex = 66
        Me.Label14.Text = "SMS Enabled"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmbBusinessType)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.txtNoOfCompaniesLicence)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.txtStockImagePath)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Controls.Add(Me.txtReportPath)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.txtLicenceTo)
        Me.GroupBox2.Location = New System.Drawing.Point(291, 208)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(429, 177)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Licence To"
        '
        'cmbBusinessType
        '
        Me.cmbBusinessType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBusinessType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbBusinessType.FormattingEnabled = True
        Me.cmbBusinessType.Items.AddRange(New Object() {"Retail", "Wholesales", "Production"})
        Me.cmbBusinessType.Location = New System.Drawing.Point(140, 131)
        Me.cmbBusinessType.Name = "cmbBusinessType"
        Me.cmbBusinessType.Size = New System.Drawing.Size(96, 21)
        Me.cmbBusinessType.TabIndex = 77
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(6, 134)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(100, 13)
        Me.Label17.TabIndex = 76
        Me.Label17.Text = "Business Type"
        '
        'txtNoOfCompaniesLicence
        '
        Me.txtNoOfCompaniesLicence.BackColor = System.Drawing.Color.White
        Me.txtNoOfCompaniesLicence.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNoOfCompaniesLicence.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNoOfCompaniesLicence.Location = New System.Drawing.Point(140, 51)
        Me.txtNoOfCompaniesLicence.MaxLength = 4
        Me.txtNoOfCompaniesLicence.Name = "txtNoOfCompaniesLicence"
        Me.txtNoOfCompaniesLicence.Required = False
        Me.txtNoOfCompaniesLicence.ShowErrorIcon = True
        Me.txtNoOfCompaniesLicence.Size = New System.Drawing.Size(39, 21)
        Me.txtNoOfCompaniesLicence.TabIndex = 75
        Me.txtNoOfCompaniesLicence.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtNoOfCompaniesLicence.TextBox = ""
        Me.txtNoOfCompaniesLicence.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 13)
        Me.Label2.TabIndex = 74
        Me.Label2.Text = "No Of Companies"
        '
        'txtStockImagePath
        '
        Me.txtStockImagePath.BackColor = System.Drawing.Color.White
        Me.txtStockImagePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStockImagePath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStockImagePath.Location = New System.Drawing.Point(140, 103)
        Me.txtStockImagePath.MaxLength = 50
        Me.txtStockImagePath.Name = "txtStockImagePath"
        Me.txtStockImagePath.Required = False
        Me.txtStockImagePath.ShowErrorIcon = True
        Me.txtStockImagePath.Size = New System.Drawing.Size(282, 21)
        Me.txtStockImagePath.TabIndex = 73
        Me.txtStockImagePath.TextBox = ""
        Me.txtStockImagePath.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(6, 107)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(122, 13)
        Me.Label15.TabIndex = 72
        Me.Label15.Text = "Stock Image Path"
        '
        'txtReportPath
        '
        Me.txtReportPath.BackColor = System.Drawing.Color.White
        Me.txtReportPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReportPath.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReportPath.Location = New System.Drawing.Point(140, 76)
        Me.txtReportPath.MaxLength = 50
        Me.txtReportPath.Name = "txtReportPath"
        Me.txtReportPath.Required = False
        Me.txtReportPath.ShowErrorIcon = True
        Me.txtReportPath.Size = New System.Drawing.Size(282, 21)
        Me.txtReportPath.TabIndex = 71
        Me.txtReportPath.TextBox = ""
        Me.txtReportPath.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 80)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 13)
        Me.Label4.TabIndex = 70
        Me.Label4.Text = "Report Path"
        '
        'txtLicenceTo
        '
        Me.txtLicenceTo.BackColor = System.Drawing.Color.White
        Me.txtLicenceTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLicenceTo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLicenceTo.Location = New System.Drawing.Point(6, 24)
        Me.txtLicenceTo.MaxLength = 50
        Me.txtLicenceTo.Name = "txtLicenceTo"
        Me.txtLicenceTo.Required = False
        Me.txtLicenceTo.ShowErrorIcon = True
        Me.txtLicenceTo.Size = New System.Drawing.Size(416, 21)
        Me.txtLicenceTo.TabIndex = 69
        Me.txtLicenceTo.TextBox = ""
        Me.txtLicenceTo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtUsageTime)
        Me.GroupBox1.Controls.Add(Me.lblUsa)
        Me.GroupBox1.Controls.Add(Me.cmbLicenceType)
        Me.GroupBox1.Controls.Add(Me.lblLicence)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 7)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(272, 77)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Version Type"
        '
        'txtUsageTime
        '
        Me.txtUsageTime.BackColor = System.Drawing.Color.White
        Me.txtUsageTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsageTime.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsageTime.Location = New System.Drawing.Point(167, 47)
        Me.txtUsageTime.MaxLength = 5
        Me.txtUsageTime.Name = "txtUsageTime"
        Me.txtUsageTime.Required = False
        Me.txtUsageTime.ShowErrorIcon = True
        Me.txtUsageTime.Size = New System.Drawing.Size(96, 21)
        Me.txtUsageTime.TabIndex = 69
        Me.txtUsageTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtUsageTime.TextBox = ""
        Me.txtUsageTime.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'lblUsa
        '
        Me.lblUsa.AutoSize = True
        Me.lblUsa.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsa.Location = New System.Drawing.Point(10, 51)
        Me.lblUsa.Name = "lblUsa"
        Me.lblUsa.Size = New System.Drawing.Size(153, 13)
        Me.lblUsa.TabIndex = 68
        Me.lblUsa.Text = "Usage Time (Seconds)"
        '
        'cmbLicenceType
        '
        Me.cmbLicenceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLicenceType.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbLicenceType.FormattingEnabled = True
        Me.cmbLicenceType.Items.AddRange(New Object() {"Demo", "Full"})
        Me.cmbLicenceType.Location = New System.Drawing.Point(167, 21)
        Me.cmbLicenceType.Name = "cmbLicenceType"
        Me.cmbLicenceType.Size = New System.Drawing.Size(96, 21)
        Me.cmbLicenceType.TabIndex = 67
        '
        'lblLicence
        '
        Me.lblLicence.AutoSize = True
        Me.lblLicence.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLicence.Location = New System.Drawing.Point(10, 24)
        Me.lblLicence.Name = "lblLicence"
        Me.lblLicence.Size = New System.Drawing.Size(92, 13)
        Me.lblLicence.TabIndex = 66
        Me.lblLicence.Text = "Version Type"
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.cmbProductionEnable)
        Me.GroupBox6.Controls.Add(Me.Label20)
        Me.GroupBox6.Location = New System.Drawing.Point(8, 215)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(272, 51)
        Me.GroupBox6.TabIndex = 68
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Production Enable"
        '
        'cmbProductionEnable
        '
        Me.cmbProductionEnable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProductionEnable.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProductionEnable.FormattingEnabled = True
        Me.cmbProductionEnable.Items.AddRange(New Object() {"No", "Yes"})
        Me.cmbProductionEnable.Location = New System.Drawing.Point(167, 20)
        Me.cmbProductionEnable.Name = "cmbProductionEnable"
        Me.cmbProductionEnable.Size = New System.Drawing.Size(96, 21)
        Me.cmbProductionEnable.TabIndex = 67
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(10, 23)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(77, 13)
        Me.Label20.TabIndex = 66
        Me.Label20.Text = "Production"
        '
        'pnlNormalUser
        '
        Me.pnlNormalUser.BackColor = System.Drawing.Color.LightGray
        Me.pnlNormalUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlNormalUser.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlNormalUser.Location = New System.Drawing.Point(0, 0)
        Me.pnlNormalUser.Name = "pnlNormalUser"
        Me.pnlNormalUser.Size = New System.Drawing.Size(725, 428)
        Me.pnlNormalUser.TabIndex = 1
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(735, 42)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 18
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(43, 39)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 42)
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(36, 39)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'frmParameterSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(735, 500)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmParameterSetup"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Parameter Setup"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.tabSales.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.DividerPanel3.ResumeLayout(False)
        Me.DividerPanel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.DividerPanel2.ResumeLayout(False)
        Me.DividerPanel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.DividerPanel1.ResumeLayout(False)
        Me.DividerPanel1.PerformLayout()
        Me.tabAdmin.ResumeLayout(False)
        Me.pnlAdmin.ResumeLayout(False)
        Me.pnlAdmin.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        CType(Me.dgSetUpInfo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmbCompany As System.Windows.Forms.ComboBox
    Friend WithEvents tabSales As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents cmbInvoiceType As System.Windows.Forms.ComboBox
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents cmbSalesType As System.Windows.Forms.ComboBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents WebSysTextBox1 As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbDefaultLanguage As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnColorDialog As System.Windows.Forms.Button
    Friend WithEvents txtPanelColor As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ColorDialog1 As System.Windows.Forms.ColorDialog
    Friend WithEvents btnSetDefault As System.Windows.Forms.Button
    Friend WithEvents btnBackupPath As System.Windows.Forms.Button
    Friend WithEvents txtBackupPath As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents dlgBackupPath As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents cmbShowZeroStock As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents cmbDefaultBarCodeSize As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cmbShowPrintPreview As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents cmbBillPrintMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents tabAdmin As System.Windows.Forms.TabPage
    Friend WithEvents pnlAdmin As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtUsageTime As platinumTextbox.platinumTextBox
    Friend WithEvents lblUsa As System.Windows.Forms.Label
    Friend WithEvents cmbLicenceType As System.Windows.Forms.ComboBox
    Friend WithEvents lblLicence As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents txtLicenceTo As platinumTextbox.platinumTextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbSMSEnabled As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtReportPath As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents pnlNormalUser As System.Windows.Forms.Panel
    Friend WithEvents txtPortName As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents cmbDefaultEntryType As System.Windows.Forms.ComboBox
    Friend WithEvents lblEntryType As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbDashBoardActivated As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtStockImagePath As platinumTextbox.platinumTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents cmbAskBackupOnExit As System.Windows.Forms.ComboBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbProductionEnable As System.Windows.Forms.ComboBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtNoOfCompaniesLicence As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbCreditorsPaymentMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents cmbDebtorsReceiptMode As System.Windows.Forms.ComboBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents cmbShowCompanyWiseMasters As System.Windows.Forms.ComboBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPayrollEnable As System.Windows.Forms.ComboBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents dgSetUpInfo As System.Windows.Forms.DataGridView
    Friend WithEvents dtpSetupDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtAMCPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents txtSoftwareCost As platinumTextbox.platinumTextBox
    Friend WithEvents btnAMCDetailAdd As System.Windows.Forms.Button
    Friend WithEvents txtAMCAmount As platinumTextbox.platinumTextBox
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SetupDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SetUpCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AMCPercentage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AMCAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AMDDueDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AMDReceived As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbSensorDetection As System.Windows.Forms.ComboBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents btnGenerateLicence As System.Windows.Forms.Button
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents DividerPanel1 As DividerPanel.DividerPanel
    Private WithEvents lblLedgerName As System.Windows.Forms.Label
    Private WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents cmbShowExchangeAmountPanel As System.Windows.Forms.ComboBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents cmbCheckReturnItemIsSold As System.Windows.Forms.ComboBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents cmbShowCostRateInRetail As System.Windows.Forms.ComboBox
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents DividerPanel2 As DividerPanel.DividerPanel
    Private WithEvents Label35 As System.Windows.Forms.Label
    Private WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents cmbCompanyWiseItemSell As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents cmbTaxInRate As System.Windows.Forms.ComboBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents cmbItemSearchBy As System.Windows.Forms.ComboBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents cmbCashDiscountOnWholeSale As System.Windows.Forms.ComboBox
    Friend WithEvents cmbShowRetailSalesLastBill As System.Windows.Forms.ComboBox
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents cmbManualConfigureSalesBill As System.Windows.Forms.ComboBox
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents cmbShowItemWiseSalesMan As System.Windows.Forms.ComboBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents cmbActivateCompanyBarcode As System.Windows.Forms.ComboBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents cmbItemwiseTaxInWholeSales As System.Windows.Forms.ComboBox
    Friend WithEvents cmbBusinessType As System.Windows.Forms.ComboBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbCRMEnable As System.Windows.Forms.ComboBox
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents cmbAutoIncrementSizeInPurchase As System.Windows.Forms.ComboBox
    Friend WithEvents DividerPanel3 As DividerPanel.DividerPanel
    Private WithEvents Label46 As System.Windows.Forms.Label
    Private WithEvents Label47 As System.Windows.Forms.Label
    Friend WithEvents cmbRecordSearchType As System.Windows.Forms.ComboBox
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents txtRetailSalesNotes As platinumTextbox.platinumTextBox
End Class
