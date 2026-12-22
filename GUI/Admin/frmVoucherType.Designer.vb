<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVoucherType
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVoucherType))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabMasters = New System.Windows.Forms.TabPage
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.Label39 = New System.Windows.Forms.Label
        Me.Label38 = New System.Windows.Forms.Label
        Me.txtCustomerStartNo = New platinumTextbox.platinumTextBox
        Me.txtWorkerStartNo = New platinumTextbox.platinumTextBox
        Me.txtSalesManStartNo = New platinumTextbox.platinumTextBox
        Me.txtSupplierStartNo = New platinumTextbox.platinumTextBox
        Me.chkWorkerShowYear = New System.Windows.Forms.CheckBox
        Me.chkSalesManShowYear = New System.Windows.Forms.CheckBox
        Me.chkSupplierShowYear = New System.Windows.Forms.CheckBox
        Me.chkCustomerShowYear = New System.Windows.Forms.CheckBox
        Me.Label35 = New System.Windows.Forms.Label
        Me.txtCustomerDigit = New platinumTextbox.platinumTextBox
        Me.txtCustomerSufix = New platinumTextbox.platinumTextBox
        Me.txtCustomerPrefix = New platinumTextbox.platinumTextBox
        Me.Label30 = New System.Windows.Forms.Label
        Me.txtWorkerDigit = New platinumTextbox.platinumTextBox
        Me.txtWorkerSufix = New platinumTextbox.platinumTextBox
        Me.txtWorkerPrefix = New platinumTextbox.platinumTextBox
        Me.Label28 = New System.Windows.Forms.Label
        Me.txtSalesManDigit = New platinumTextbox.platinumTextBox
        Me.txtSalesManSufix = New platinumTextbox.platinumTextBox
        Me.txtSalesManPrefix = New platinumTextbox.platinumTextBox
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label27 = New System.Windows.Forms.Label
        Me.Label31 = New System.Windows.Forms.Label
        Me.txtSupplierDigit = New platinumTextbox.platinumTextBox
        Me.txtSupplierSufix = New platinumTextbox.platinumTextBox
        Me.txtSupplierPrefix = New platinumTextbox.platinumTextBox
        Me.tanBusinessManagement = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.txtStartNoWholeSaleServiceInvoice = New platinumTextbox.platinumTextBox
        Me.chkWholeSaleServiceInvoiceShowYear = New System.Windows.Forms.CheckBox
        Me.Label59 = New System.Windows.Forms.Label
        Me.txtWholeSaleServiceInvoiceDigit = New platinumTextbox.platinumTextBox
        Me.txtWholeSaleServiceInvoiceSufix = New platinumTextbox.platinumTextBox
        Me.txtWholeSaleServiceInvoicePrefix = New platinumTextbox.platinumTextBox
        Me.txtStartNoQuotation = New platinumTextbox.platinumTextBox
        Me.txtStartNoSalesReturnCredit = New platinumTextbox.platinumTextBox
        Me.chkShowYearQuotation = New System.Windows.Forms.CheckBox
        Me.chkShowYearSalesReturnCredit = New System.Windows.Forms.CheckBox
        Me.txtStartNoSalesReturnCash = New platinumTextbox.platinumTextBox
        Me.txtStartNoEstimate = New platinumTextbox.platinumTextBox
        Me.chkShowYearSalesReturn = New System.Windows.Forms.CheckBox
        Me.chkShowYearEstimate = New System.Windows.Forms.CheckBox
        Me.txtStartNoWholeSalesTax = New platinumTextbox.platinumTextBox
        Me.txtStartNoWholeSalesRetail = New platinumTextbox.platinumTextBox
        Me.chkShowYearWholeSalesTax = New System.Windows.Forms.CheckBox
        Me.chkShowYearWholeSalesRetail = New System.Windows.Forms.CheckBox
        Me.Label40 = New System.Windows.Forms.Label
        Me.Label41 = New System.Windows.Forms.Label
        Me.txtStartNoPurchase = New platinumTextbox.platinumTextBox
        Me.txtStartNoSalesTax = New platinumTextbox.platinumTextBox
        Me.txtStartNoSalesRetail = New platinumTextbox.platinumTextBox
        Me.txtStartNoPurchaseReturn = New platinumTextbox.platinumTextBox
        Me.chkShowYearSalesTax = New System.Windows.Forms.CheckBox
        Me.chkShowYearSalesRetail = New System.Windows.Forms.CheckBox
        Me.chkShowYearPurchaseReturn = New System.Windows.Forms.CheckBox
        Me.chkShowYearPurchase = New System.Windows.Forms.CheckBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtPurchaseReturnDigit = New platinumTextbox.platinumTextBox
        Me.txtPurchaseReturnSuffix = New platinumTextbox.platinumTextBox
        Me.txtPurchaseReturnPrefix = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtPurchaseDigit = New platinumTextbox.platinumTextBox
        Me.txtPurchaseSuffix = New platinumTextbox.platinumTextBox
        Me.txtPurchasePrefix = New platinumTextbox.platinumTextBox
        Me.Label23 = New System.Windows.Forms.Label
        Me.txtChallanDigit = New platinumTextbox.platinumTextBox
        Me.txtChallanSufix = New platinumTextbox.platinumTextBox
        Me.txtChallanPrefix = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtWholeSalesTaxDigit = New platinumTextbox.platinumTextBox
        Me.txtWholeSalesTaxSufix = New platinumTextbox.platinumTextBox
        Me.txtWholeSalesTaxPrefix = New platinumTextbox.platinumTextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtWholeSalesRetailDigit = New platinumTextbox.platinumTextBox
        Me.txtWholeSalesRetailSufix = New platinumTextbox.platinumTextBox
        Me.txtWholeSalesRetailPrefix = New platinumTextbox.platinumTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtEstimateDigit = New platinumTextbox.platinumTextBox
        Me.txtEstimateSufix = New platinumTextbox.platinumTextBox
        Me.txtEstimatePrefix = New platinumTextbox.platinumTextBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtSalesReturnChallanDigit = New platinumTextbox.platinumTextBox
        Me.txtSalesReturnChallanSufix = New platinumTextbox.platinumTextBox
        Me.txtSalesReturnChallanPrefix = New platinumTextbox.platinumTextBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtSalesReturnDigit = New platinumTextbox.platinumTextBox
        Me.txtSalesReturnSufix = New platinumTextbox.platinumTextBox
        Me.txtSalesReturnPrefix = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtSalesTaxCashDigit = New platinumTextbox.platinumTextBox
        Me.txtSalesTaxCashSufix = New platinumTextbox.platinumTextBox
        Me.txtSalesTaxCashPrefix = New platinumTextbox.platinumTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtSalesRetailCashDigit = New platinumTextbox.platinumTextBox
        Me.txtSalesRetailCashSuffix = New platinumTextbox.platinumTextBox
        Me.txtSalesRetailCashPrefix = New platinumTextbox.platinumTextBox
        Me.tabCashAndBank = New System.Windows.Forms.TabPage
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.txtStartNoJV = New platinumTextbox.platinumTextBox
        Me.chkShowYearJournalVoucher = New System.Windows.Forms.CheckBox
        Me.txtStartNoDebitNote = New platinumTextbox.platinumTextBox
        Me.txtStartNoCreditNote = New platinumTextbox.platinumTextBox
        Me.chkShowYearDebitNote = New System.Windows.Forms.CheckBox
        Me.chkShowYearCreditNote = New System.Windows.Forms.CheckBox
        Me.txtStartNoIncomeEntry = New platinumTextbox.platinumTextBox
        Me.txtStartNoExpenceEntry = New platinumTextbox.platinumTextBox
        Me.chkShowYearIncomeEntry = New System.Windows.Forms.CheckBox
        Me.chkShowYearExpenceEntry = New System.Windows.Forms.CheckBox
        Me.Label42 = New System.Windows.Forms.Label
        Me.Label43 = New System.Windows.Forms.Label
        Me.txtStartNoBankReceipt = New platinumTextbox.platinumTextBox
        Me.txtStartNoCashPayment = New platinumTextbox.platinumTextBox
        Me.txtStartNoCashReceipt = New platinumTextbox.platinumTextBox
        Me.txtStartNoBankPayment = New platinumTextbox.platinumTextBox
        Me.chkShowYearCashPayment = New System.Windows.Forms.CheckBox
        Me.chkShowYearCashReceipt = New System.Windows.Forms.CheckBox
        Me.chkShowYearBankPayment = New System.Windows.Forms.CheckBox
        Me.chkShowYearBankReceipt = New System.Windows.Forms.CheckBox
        Me.Label34 = New System.Windows.Forms.Label
        Me.txtJVDigit = New platinumTextbox.platinumTextBox
        Me.txtJVSufix = New platinumTextbox.platinumTextBox
        Me.txtJVPrefix = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtIncomeEntryDigit = New platinumTextbox.platinumTextBox
        Me.txtIncomeEntrySufix = New platinumTextbox.platinumTextBox
        Me.txtIncomeEntryPrefix = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtGeneralExpenceDigit = New platinumTextbox.platinumTextBox
        Me.txtGeneralExpenceSufix = New platinumTextbox.platinumTextBox
        Me.txtGeneralExpencePrefix = New platinumTextbox.platinumTextBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.txtDebitNoteDigit = New platinumTextbox.platinumTextBox
        Me.txtDebitNoteSufix = New platinumTextbox.platinumTextBox
        Me.txtDebitNotePrefix = New platinumTextbox.platinumTextBox
        Me.Label29 = New System.Windows.Forms.Label
        Me.txtCreditNoteDigit = New platinumTextbox.platinumTextBox
        Me.txtCreditNoteSufix = New platinumTextbox.platinumTextBox
        Me.txtCreditNotePrefix = New platinumTextbox.platinumTextBox
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtCashPaymentDigit = New platinumTextbox.platinumTextBox
        Me.txtCashPaymentSuffix = New platinumTextbox.platinumTextBox
        Me.txtCashPaymentPrefix = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtCashReceiptDigit = New platinumTextbox.platinumTextBox
        Me.txtCashReceiptSuffix = New platinumTextbox.platinumTextBox
        Me.txtCashReceiptPrefix = New platinumTextbox.platinumTextBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtBankPaymentDigit = New platinumTextbox.platinumTextBox
        Me.txtBankPaymentSuffix = New platinumTextbox.platinumTextBox
        Me.txtBankPaymentPrefix = New platinumTextbox.platinumTextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtBankReceiptDigit = New platinumTextbox.platinumTextBox
        Me.txtBankReceiptSuffix = New platinumTextbox.platinumTextBox
        Me.txtBankReceiptPrefix = New platinumTextbox.platinumTextBox
        Me.tabProduction = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtStartNoJobOrder = New platinumTextbox.platinumTextBox
        Me.chkShowYearJobOrder = New System.Windows.Forms.CheckBox
        Me.Label52 = New System.Windows.Forms.Label
        Me.txtJobOrderDigit = New platinumTextbox.platinumTextBox
        Me.txtJobOrderSufix = New platinumTextbox.platinumTextBox
        Me.txtJobOrderPrefix = New platinumTextbox.platinumTextBox
        Me.Label44 = New System.Windows.Forms.Label
        Me.Label45 = New System.Windows.Forms.Label
        Me.txtStartNoJobOut = New platinumTextbox.platinumTextBox
        Me.txtStartNoJobIn = New platinumTextbox.platinumTextBox
        Me.chkShowYearJobIn = New System.Windows.Forms.CheckBox
        Me.chkShowYearJobOut = New System.Windows.Forms.CheckBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label32 = New System.Windows.Forms.Label
        Me.Label33 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.txtJobWorkInDigit = New platinumTextbox.platinumTextBox
        Me.txtJobWorkInSufix = New platinumTextbox.platinumTextBox
        Me.txtJobWorkInPrefix = New platinumTextbox.platinumTextBox
        Me.Label37 = New System.Windows.Forms.Label
        Me.txtJobWorkOutDigit = New platinumTextbox.platinumTextBox
        Me.txtJobWorkOutSufix = New platinumTextbox.platinumTextBox
        Me.txtJobWorkOutPrefix = New platinumTextbox.platinumTextBox
        Me.tabPayroll = New System.Windows.Forms.TabPage
        Me.txtStartNoEmploye = New platinumTextbox.platinumTextBox
        Me.chkShowEmp = New System.Windows.Forms.CheckBox
        Me.Label62 = New System.Windows.Forms.Label
        Me.txtEmployeeDigit = New platinumTextbox.platinumTextBox
        Me.txtEmployeeSuffix = New platinumTextbox.platinumTextBox
        Me.txtEmployeePrefix = New platinumTextbox.platinumTextBox
        Me.txtStartNoAdvance = New platinumTextbox.platinumTextBox
        Me.chkShowAdvance = New System.Windows.Forms.CheckBox
        Me.Label61 = New System.Windows.Forms.Label
        Me.txtAdvanceDigit = New platinumTextbox.platinumTextBox
        Me.txtAdvanceSuffix = New platinumTextbox.platinumTextBox
        Me.txtAdvancePrefix = New platinumTextbox.platinumTextBox
        Me.txtStartNoLoan = New platinumTextbox.platinumTextBox
        Me.chkShowYearLoan = New System.Windows.Forms.CheckBox
        Me.Label60 = New System.Windows.Forms.Label
        Me.txtLoanDigit = New platinumTextbox.platinumTextBox
        Me.txtLoanSufix = New platinumTextbox.platinumTextBox
        Me.txtLoanPrefix = New platinumTextbox.platinumTextBox
        Me.Label46 = New System.Windows.Forms.Label
        Me.Label47 = New System.Windows.Forms.Label
        Me.txtStartNoSalary = New platinumTextbox.platinumTextBox
        Me.chkShowYearSalary = New System.Windows.Forms.CheckBox
        Me.Label48 = New System.Windows.Forms.Label
        Me.Label49 = New System.Windows.Forms.Label
        Me.Label50 = New System.Windows.Forms.Label
        Me.Label51 = New System.Windows.Forms.Label
        Me.txtSalaryDigit = New platinumTextbox.platinumTextBox
        Me.txtSalarySufix = New platinumTextbox.platinumTextBox
        Me.txtSalaryPrefix = New platinumTextbox.platinumTextBox
        Me.tabCRM = New System.Windows.Forms.TabPage
        Me.Label53 = New System.Windows.Forms.Label
        Me.Label54 = New System.Windows.Forms.Label
        Me.txtCouponIssueStartNo = New platinumTextbox.platinumTextBox
        Me.chkCouponIssueShowYear = New System.Windows.Forms.CheckBox
        Me.Label55 = New System.Windows.Forms.Label
        Me.Label56 = New System.Windows.Forms.Label
        Me.Label57 = New System.Windows.Forms.Label
        Me.Label58 = New System.Windows.Forms.Label
        Me.txtCouponIssueDigit = New platinumTextbox.platinumTextBox
        Me.txtCouponIssueSufix = New platinumTextbox.platinumTextBox
        Me.txtCouponIssuePrefix = New platinumTextbox.platinumTextBox
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.TabControlMain.SuspendLayout()
        Me.tabMasters.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.tanBusinessManagement.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.tabCashAndBank.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.tabProduction.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.tabPayroll.SuspendLayout()
        Me.tabCRM.SuspendLayout()
        Me.HeaderToolBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabMasters)
        Me.TabControlMain.Controls.Add(Me.tanBusinessManagement)
        Me.TabControlMain.Controls.Add(Me.tabCashAndBank)
        Me.TabControlMain.Controls.Add(Me.tabProduction)
        Me.TabControlMain.Controls.Add(Me.tabPayroll)
        Me.TabControlMain.Controls.Add(Me.tabCRM)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 56)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(589, 443)
        Me.TabControlMain.TabIndex = 17
        '
        'tabMasters
        '
        Me.tabMasters.Controls.Add(Me.Panel4)
        Me.tabMasters.Location = New System.Drawing.Point(4, 22)
        Me.tabMasters.Name = "tabMasters"
        Me.tabMasters.Padding = New System.Windows.Forms.Padding(3)
        Me.tabMasters.Size = New System.Drawing.Size(581, 417)
        Me.tabMasters.TabIndex = 3
        Me.tabMasters.Text = "Masters"
        Me.tabMasters.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.LightGray
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label39)
        Me.Panel4.Controls.Add(Me.Label38)
        Me.Panel4.Controls.Add(Me.txtCustomerStartNo)
        Me.Panel4.Controls.Add(Me.txtWorkerStartNo)
        Me.Panel4.Controls.Add(Me.txtSalesManStartNo)
        Me.Panel4.Controls.Add(Me.txtSupplierStartNo)
        Me.Panel4.Controls.Add(Me.chkWorkerShowYear)
        Me.Panel4.Controls.Add(Me.chkSalesManShowYear)
        Me.Panel4.Controls.Add(Me.chkSupplierShowYear)
        Me.Panel4.Controls.Add(Me.chkCustomerShowYear)
        Me.Panel4.Controls.Add(Me.Label35)
        Me.Panel4.Controls.Add(Me.txtCustomerDigit)
        Me.Panel4.Controls.Add(Me.txtCustomerSufix)
        Me.Panel4.Controls.Add(Me.txtCustomerPrefix)
        Me.Panel4.Controls.Add(Me.Label30)
        Me.Panel4.Controls.Add(Me.txtWorkerDigit)
        Me.Panel4.Controls.Add(Me.txtWorkerSufix)
        Me.Panel4.Controls.Add(Me.txtWorkerPrefix)
        Me.Panel4.Controls.Add(Me.Label28)
        Me.Panel4.Controls.Add(Me.txtSalesManDigit)
        Me.Panel4.Controls.Add(Me.txtSalesManSufix)
        Me.Panel4.Controls.Add(Me.txtSalesManPrefix)
        Me.Panel4.Controls.Add(Me.Label25)
        Me.Panel4.Controls.Add(Me.Label26)
        Me.Panel4.Controls.Add(Me.Label27)
        Me.Panel4.Controls.Add(Me.Label31)
        Me.Panel4.Controls.Add(Me.txtSupplierDigit)
        Me.Panel4.Controls.Add(Me.txtSupplierSufix)
        Me.Panel4.Controls.Add(Me.txtSupplierPrefix)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(3, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(575, 411)
        Me.Panel4.TabIndex = 3
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label39.ForeColor = System.Drawing.Color.Black
        Me.Label39.Location = New System.Drawing.Point(503, 16)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(60, 13)
        Me.Label39.TabIndex = 112
        Me.Label39.Text = "Start No"
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label38.ForeColor = System.Drawing.Color.Black
        Me.Label38.Location = New System.Drawing.Point(424, 16)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(75, 13)
        Me.Label38.TabIndex = 111
        Me.Label38.Text = "Show Year"
        '
        'txtCustomerStartNo
        '
        Me.txtCustomerStartNo.BackColor = System.Drawing.Color.White
        Me.txtCustomerStartNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerStartNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCustomerStartNo.Location = New System.Drawing.Point(503, 40)
        Me.txtCustomerStartNo.MaxLength = 1
        Me.txtCustomerStartNo.Name = "txtCustomerStartNo"
        Me.txtCustomerStartNo.Required = False
        Me.txtCustomerStartNo.ShowErrorIcon = True
        Me.txtCustomerStartNo.Size = New System.Drawing.Size(61, 20)
        Me.txtCustomerStartNo.TabIndex = 110
        Me.txtCustomerStartNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCustomerStartNo.TextBox = ""
        Me.txtCustomerStartNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtWorkerStartNo
        '
        Me.txtWorkerStartNo.BackColor = System.Drawing.Color.White
        Me.txtWorkerStartNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWorkerStartNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWorkerStartNo.Location = New System.Drawing.Point(503, 106)
        Me.txtWorkerStartNo.MaxLength = 1
        Me.txtWorkerStartNo.Name = "txtWorkerStartNo"
        Me.txtWorkerStartNo.Required = False
        Me.txtWorkerStartNo.ShowErrorIcon = True
        Me.txtWorkerStartNo.Size = New System.Drawing.Size(61, 20)
        Me.txtWorkerStartNo.TabIndex = 109
        Me.txtWorkerStartNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWorkerStartNo.TextBox = ""
        Me.txtWorkerStartNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalesManStartNo
        '
        Me.txtSalesManStartNo.BackColor = System.Drawing.Color.White
        Me.txtSalesManStartNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesManStartNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesManStartNo.Location = New System.Drawing.Point(503, 84)
        Me.txtSalesManStartNo.MaxLength = 1
        Me.txtSalesManStartNo.Name = "txtSalesManStartNo"
        Me.txtSalesManStartNo.Required = False
        Me.txtSalesManStartNo.ShowErrorIcon = True
        Me.txtSalesManStartNo.Size = New System.Drawing.Size(61, 20)
        Me.txtSalesManStartNo.TabIndex = 108
        Me.txtSalesManStartNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesManStartNo.TextBox = ""
        Me.txtSalesManStartNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSupplierStartNo
        '
        Me.txtSupplierStartNo.BackColor = System.Drawing.Color.White
        Me.txtSupplierStartNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplierStartNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSupplierStartNo.Location = New System.Drawing.Point(503, 62)
        Me.txtSupplierStartNo.MaxLength = 1
        Me.txtSupplierStartNo.Name = "txtSupplierStartNo"
        Me.txtSupplierStartNo.Required = False
        Me.txtSupplierStartNo.ShowErrorIcon = True
        Me.txtSupplierStartNo.Size = New System.Drawing.Size(61, 20)
        Me.txtSupplierStartNo.TabIndex = 107
        Me.txtSupplierStartNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSupplierStartNo.TextBox = ""
        Me.txtSupplierStartNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkWorkerShowYear
        '
        Me.chkWorkerShowYear.AutoSize = True
        Me.chkWorkerShowYear.Location = New System.Drawing.Point(454, 110)
        Me.chkWorkerShowYear.Name = "chkWorkerShowYear"
        Me.chkWorkerShowYear.Size = New System.Drawing.Size(15, 14)
        Me.chkWorkerShowYear.TabIndex = 106
        Me.chkWorkerShowYear.UseVisualStyleBackColor = True
        '
        'chkSalesManShowYear
        '
        Me.chkSalesManShowYear.AutoSize = True
        Me.chkSalesManShowYear.Location = New System.Drawing.Point(454, 87)
        Me.chkSalesManShowYear.Name = "chkSalesManShowYear"
        Me.chkSalesManShowYear.Size = New System.Drawing.Size(15, 14)
        Me.chkSalesManShowYear.TabIndex = 105
        Me.chkSalesManShowYear.UseVisualStyleBackColor = True
        '
        'chkSupplierShowYear
        '
        Me.chkSupplierShowYear.AutoSize = True
        Me.chkSupplierShowYear.Location = New System.Drawing.Point(454, 64)
        Me.chkSupplierShowYear.Name = "chkSupplierShowYear"
        Me.chkSupplierShowYear.Size = New System.Drawing.Size(15, 14)
        Me.chkSupplierShowYear.TabIndex = 104
        Me.chkSupplierShowYear.UseVisualStyleBackColor = True
        '
        'chkCustomerShowYear
        '
        Me.chkCustomerShowYear.AutoSize = True
        Me.chkCustomerShowYear.Location = New System.Drawing.Point(454, 43)
        Me.chkCustomerShowYear.Name = "chkCustomerShowYear"
        Me.chkCustomerShowYear.Size = New System.Drawing.Size(15, 14)
        Me.chkCustomerShowYear.TabIndex = 103
        Me.chkCustomerShowYear.UseVisualStyleBackColor = True
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label35.Location = New System.Drawing.Point(10, 44)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(75, 13)
        Me.Label35.TabIndex = 102
        Me.Label35.Text = "CUSTOMER"
        '
        'txtCustomerDigit
        '
        Me.txtCustomerDigit.BackColor = System.Drawing.Color.White
        Me.txtCustomerDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCustomerDigit.Location = New System.Drawing.Point(362, 40)
        Me.txtCustomerDigit.MaxLength = 1
        Me.txtCustomerDigit.Name = "txtCustomerDigit"
        Me.txtCustomerDigit.Required = False
        Me.txtCustomerDigit.ShowErrorIcon = True
        Me.txtCustomerDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtCustomerDigit.TabIndex = 101
        Me.txtCustomerDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCustomerDigit.TextBox = ""
        Me.txtCustomerDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCustomerSufix
        '
        Me.txtCustomerSufix.BackColor = System.Drawing.Color.White
        Me.txtCustomerSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCustomerSufix.Location = New System.Drawing.Point(228, 40)
        Me.txtCustomerSufix.MaxLength = 10
        Me.txtCustomerSufix.Name = "txtCustomerSufix"
        Me.txtCustomerSufix.Required = False
        Me.txtCustomerSufix.ShowErrorIcon = True
        Me.txtCustomerSufix.Size = New System.Drawing.Size(132, 20)
        Me.txtCustomerSufix.TabIndex = 100
        Me.txtCustomerSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCustomerSufix.TextBox = ""
        Me.txtCustomerSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCustomerPrefix
        '
        Me.txtCustomerPrefix.BackColor = System.Drawing.Color.White
        Me.txtCustomerPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCustomerPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCustomerPrefix.Location = New System.Drawing.Point(94, 40)
        Me.txtCustomerPrefix.MaxLength = 10
        Me.txtCustomerPrefix.Name = "txtCustomerPrefix"
        Me.txtCustomerPrefix.Required = False
        Me.txtCustomerPrefix.ShowErrorIcon = True
        Me.txtCustomerPrefix.Size = New System.Drawing.Size(132, 20)
        Me.txtCustomerPrefix.TabIndex = 99
        Me.txtCustomerPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCustomerPrefix.TextBox = ""
        Me.txtCustomerPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label30.Location = New System.Drawing.Point(10, 110)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(60, 13)
        Me.Label30.TabIndex = 98
        Me.Label30.Text = "WORKER"
        '
        'txtWorkerDigit
        '
        Me.txtWorkerDigit.BackColor = System.Drawing.Color.White
        Me.txtWorkerDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWorkerDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWorkerDigit.Location = New System.Drawing.Point(362, 106)
        Me.txtWorkerDigit.MaxLength = 1
        Me.txtWorkerDigit.Name = "txtWorkerDigit"
        Me.txtWorkerDigit.Required = False
        Me.txtWorkerDigit.ShowErrorIcon = True
        Me.txtWorkerDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtWorkerDigit.TabIndex = 97
        Me.txtWorkerDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWorkerDigit.TextBox = ""
        Me.txtWorkerDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtWorkerSufix
        '
        Me.txtWorkerSufix.BackColor = System.Drawing.Color.White
        Me.txtWorkerSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWorkerSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWorkerSufix.Location = New System.Drawing.Point(228, 106)
        Me.txtWorkerSufix.MaxLength = 10
        Me.txtWorkerSufix.Name = "txtWorkerSufix"
        Me.txtWorkerSufix.Required = False
        Me.txtWorkerSufix.ShowErrorIcon = True
        Me.txtWorkerSufix.Size = New System.Drawing.Size(132, 20)
        Me.txtWorkerSufix.TabIndex = 96
        Me.txtWorkerSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWorkerSufix.TextBox = ""
        Me.txtWorkerSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtWorkerPrefix
        '
        Me.txtWorkerPrefix.BackColor = System.Drawing.Color.White
        Me.txtWorkerPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWorkerPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWorkerPrefix.Location = New System.Drawing.Point(94, 106)
        Me.txtWorkerPrefix.MaxLength = 10
        Me.txtWorkerPrefix.Name = "txtWorkerPrefix"
        Me.txtWorkerPrefix.Required = False
        Me.txtWorkerPrefix.ShowErrorIcon = True
        Me.txtWorkerPrefix.Size = New System.Drawing.Size(132, 20)
        Me.txtWorkerPrefix.TabIndex = 95
        Me.txtWorkerPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWorkerPrefix.TextBox = ""
        Me.txtWorkerPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label28.Location = New System.Drawing.Point(10, 88)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(79, 13)
        Me.Label28.TabIndex = 94
        Me.Label28.Text = "SALES MAN"
        '
        'txtSalesManDigit
        '
        Me.txtSalesManDigit.BackColor = System.Drawing.Color.White
        Me.txtSalesManDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesManDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesManDigit.Location = New System.Drawing.Point(362, 84)
        Me.txtSalesManDigit.MaxLength = 1
        Me.txtSalesManDigit.Name = "txtSalesManDigit"
        Me.txtSalesManDigit.Required = False
        Me.txtSalesManDigit.ShowErrorIcon = True
        Me.txtSalesManDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSalesManDigit.TabIndex = 93
        Me.txtSalesManDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesManDigit.TextBox = ""
        Me.txtSalesManDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalesManSufix
        '
        Me.txtSalesManSufix.BackColor = System.Drawing.Color.White
        Me.txtSalesManSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesManSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesManSufix.Location = New System.Drawing.Point(228, 84)
        Me.txtSalesManSufix.MaxLength = 10
        Me.txtSalesManSufix.Name = "txtSalesManSufix"
        Me.txtSalesManSufix.Required = False
        Me.txtSalesManSufix.ShowErrorIcon = True
        Me.txtSalesManSufix.Size = New System.Drawing.Size(132, 20)
        Me.txtSalesManSufix.TabIndex = 92
        Me.txtSalesManSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesManSufix.TextBox = ""
        Me.txtSalesManSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSalesManPrefix
        '
        Me.txtSalesManPrefix.BackColor = System.Drawing.Color.White
        Me.txtSalesManPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesManPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesManPrefix.Location = New System.Drawing.Point(94, 84)
        Me.txtSalesManPrefix.MaxLength = 10
        Me.txtSalesManPrefix.Name = "txtSalesManPrefix"
        Me.txtSalesManPrefix.Required = False
        Me.txtSalesManPrefix.ShowErrorIcon = True
        Me.txtSalesManPrefix.Size = New System.Drawing.Size(132, 20)
        Me.txtSalesManPrefix.TabIndex = 91
        Me.txtSalesManPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesManPrefix.TextBox = ""
        Me.txtSalesManPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label25.ForeColor = System.Drawing.Color.Black
        Me.Label25.Location = New System.Drawing.Point(374, 16)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(37, 13)
        Me.Label25.TabIndex = 90
        Me.Label25.Text = "Digit"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(272, 16)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(45, 13)
        Me.Label26.TabIndex = 89
        Me.Label26.Text = "Suffix"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label27.ForeColor = System.Drawing.Color.Black
        Me.Label27.Location = New System.Drawing.Point(137, 16)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(46, 13)
        Me.Label27.TabIndex = 88
        Me.Label27.Text = "Prefix"
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label31.Location = New System.Drawing.Point(10, 66)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(69, 13)
        Me.Label31.TabIndex = 40
        Me.Label31.Text = "SUPPLIER"
        '
        'txtSupplierDigit
        '
        Me.txtSupplierDigit.BackColor = System.Drawing.Color.White
        Me.txtSupplierDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplierDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSupplierDigit.Location = New System.Drawing.Point(362, 62)
        Me.txtSupplierDigit.MaxLength = 1
        Me.txtSupplierDigit.Name = "txtSupplierDigit"
        Me.txtSupplierDigit.Required = False
        Me.txtSupplierDigit.ShowErrorIcon = True
        Me.txtSupplierDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSupplierDigit.TabIndex = 39
        Me.txtSupplierDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSupplierDigit.TextBox = ""
        Me.txtSupplierDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSupplierSufix
        '
        Me.txtSupplierSufix.BackColor = System.Drawing.Color.White
        Me.txtSupplierSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplierSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSupplierSufix.Location = New System.Drawing.Point(228, 62)
        Me.txtSupplierSufix.MaxLength = 10
        Me.txtSupplierSufix.Name = "txtSupplierSufix"
        Me.txtSupplierSufix.Required = False
        Me.txtSupplierSufix.ShowErrorIcon = True
        Me.txtSupplierSufix.Size = New System.Drawing.Size(132, 20)
        Me.txtSupplierSufix.TabIndex = 38
        Me.txtSupplierSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSupplierSufix.TextBox = ""
        Me.txtSupplierSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSupplierPrefix
        '
        Me.txtSupplierPrefix.BackColor = System.Drawing.Color.White
        Me.txtSupplierPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSupplierPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSupplierPrefix.Location = New System.Drawing.Point(94, 62)
        Me.txtSupplierPrefix.MaxLength = 10
        Me.txtSupplierPrefix.Name = "txtSupplierPrefix"
        Me.txtSupplierPrefix.Required = False
        Me.txtSupplierPrefix.ShowErrorIcon = True
        Me.txtSupplierPrefix.Size = New System.Drawing.Size(132, 20)
        Me.txtSupplierPrefix.TabIndex = 37
        Me.txtSupplierPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSupplierPrefix.TextBox = ""
        Me.txtSupplierPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'tanBusinessManagement
        '
        Me.tanBusinessManagement.Controls.Add(Me.Panel2)
        Me.tanBusinessManagement.Location = New System.Drawing.Point(4, 22)
        Me.tanBusinessManagement.Name = "tanBusinessManagement"
        Me.tanBusinessManagement.Size = New System.Drawing.Size(581, 417)
        Me.tanBusinessManagement.TabIndex = 1
        Me.tanBusinessManagement.Text = "Business Management"
        Me.tanBusinessManagement.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtStartNoWholeSaleServiceInvoice)
        Me.Panel2.Controls.Add(Me.chkWholeSaleServiceInvoiceShowYear)
        Me.Panel2.Controls.Add(Me.Label59)
        Me.Panel2.Controls.Add(Me.txtWholeSaleServiceInvoiceDigit)
        Me.Panel2.Controls.Add(Me.txtWholeSaleServiceInvoiceSufix)
        Me.Panel2.Controls.Add(Me.txtWholeSaleServiceInvoicePrefix)
        Me.Panel2.Controls.Add(Me.txtStartNoQuotation)
        Me.Panel2.Controls.Add(Me.txtStartNoSalesReturnCredit)
        Me.Panel2.Controls.Add(Me.chkShowYearQuotation)
        Me.Panel2.Controls.Add(Me.chkShowYearSalesReturnCredit)
        Me.Panel2.Controls.Add(Me.txtStartNoSalesReturnCash)
        Me.Panel2.Controls.Add(Me.txtStartNoEstimate)
        Me.Panel2.Controls.Add(Me.chkShowYearSalesReturn)
        Me.Panel2.Controls.Add(Me.chkShowYearEstimate)
        Me.Panel2.Controls.Add(Me.txtStartNoWholeSalesTax)
        Me.Panel2.Controls.Add(Me.txtStartNoWholeSalesRetail)
        Me.Panel2.Controls.Add(Me.chkShowYearWholeSalesTax)
        Me.Panel2.Controls.Add(Me.chkShowYearWholeSalesRetail)
        Me.Panel2.Controls.Add(Me.Label40)
        Me.Panel2.Controls.Add(Me.Label41)
        Me.Panel2.Controls.Add(Me.txtStartNoPurchase)
        Me.Panel2.Controls.Add(Me.txtStartNoSalesTax)
        Me.Panel2.Controls.Add(Me.txtStartNoSalesRetail)
        Me.Panel2.Controls.Add(Me.txtStartNoPurchaseReturn)
        Me.Panel2.Controls.Add(Me.chkShowYearSalesTax)
        Me.Panel2.Controls.Add(Me.chkShowYearSalesRetail)
        Me.Panel2.Controls.Add(Me.chkShowYearPurchaseReturn)
        Me.Panel2.Controls.Add(Me.chkShowYearPurchase)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtPurchaseReturnDigit)
        Me.Panel2.Controls.Add(Me.txtPurchaseReturnSuffix)
        Me.Panel2.Controls.Add(Me.txtPurchaseReturnPrefix)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.txtPurchaseDigit)
        Me.Panel2.Controls.Add(Me.txtPurchaseSuffix)
        Me.Panel2.Controls.Add(Me.txtPurchasePrefix)
        Me.Panel2.Controls.Add(Me.Label23)
        Me.Panel2.Controls.Add(Me.txtChallanDigit)
        Me.Panel2.Controls.Add(Me.txtChallanSufix)
        Me.Panel2.Controls.Add(Me.txtChallanPrefix)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.txtWholeSalesTaxDigit)
        Me.Panel2.Controls.Add(Me.txtWholeSalesTaxSufix)
        Me.Panel2.Controls.Add(Me.txtWholeSalesTaxPrefix)
        Me.Panel2.Controls.Add(Me.Label14)
        Me.Panel2.Controls.Add(Me.txtWholeSalesRetailDigit)
        Me.Panel2.Controls.Add(Me.txtWholeSalesRetailSufix)
        Me.Panel2.Controls.Add(Me.txtWholeSalesRetailPrefix)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.txtEstimateDigit)
        Me.Panel2.Controls.Add(Me.txtEstimateSufix)
        Me.Panel2.Controls.Add(Me.txtEstimatePrefix)
        Me.Panel2.Controls.Add(Me.Label17)
        Me.Panel2.Controls.Add(Me.Label18)
        Me.Panel2.Controls.Add(Me.Label19)
        Me.Panel2.Controls.Add(Me.Label15)
        Me.Panel2.Controls.Add(Me.txtSalesReturnChallanDigit)
        Me.Panel2.Controls.Add(Me.txtSalesReturnChallanSufix)
        Me.Panel2.Controls.Add(Me.txtSalesReturnChallanPrefix)
        Me.Panel2.Controls.Add(Me.Label16)
        Me.Panel2.Controls.Add(Me.txtSalesReturnDigit)
        Me.Panel2.Controls.Add(Me.txtSalesReturnSufix)
        Me.Panel2.Controls.Add(Me.txtSalesReturnPrefix)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.txtSalesTaxCashDigit)
        Me.Panel2.Controls.Add(Me.txtSalesTaxCashSufix)
        Me.Panel2.Controls.Add(Me.txtSalesTaxCashPrefix)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.txtSalesRetailCashDigit)
        Me.Panel2.Controls.Add(Me.txtSalesRetailCashSuffix)
        Me.Panel2.Controls.Add(Me.txtSalesRetailCashPrefix)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(581, 417)
        Me.Panel2.TabIndex = 1
        '
        'txtStartNoWholeSaleServiceInvoice
        '
        Me.txtStartNoWholeSaleServiceInvoice.BackColor = System.Drawing.Color.White
        Me.txtStartNoWholeSaleServiceInvoice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoWholeSaleServiceInvoice.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoWholeSaleServiceInvoice.Location = New System.Drawing.Point(514, 189)
        Me.txtStartNoWholeSaleServiceInvoice.MaxLength = 1
        Me.txtStartNoWholeSaleServiceInvoice.Name = "txtStartNoWholeSaleServiceInvoice"
        Me.txtStartNoWholeSaleServiceInvoice.Required = False
        Me.txtStartNoWholeSaleServiceInvoice.ShowErrorIcon = True
        Me.txtStartNoWholeSaleServiceInvoice.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoWholeSaleServiceInvoice.TabIndex = 140
        Me.txtStartNoWholeSaleServiceInvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoWholeSaleServiceInvoice.TextBox = ""
        Me.txtStartNoWholeSaleServiceInvoice.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkWholeSaleServiceInvoiceShowYear
        '
        Me.chkWholeSaleServiceInvoiceShowYear.AutoSize = True
        Me.chkWholeSaleServiceInvoiceShowYear.Location = New System.Drawing.Point(464, 192)
        Me.chkWholeSaleServiceInvoiceShowYear.Name = "chkWholeSaleServiceInvoiceShowYear"
        Me.chkWholeSaleServiceInvoiceShowYear.Size = New System.Drawing.Size(15, 14)
        Me.chkWholeSaleServiceInvoiceShowYear.TabIndex = 139
        Me.chkWholeSaleServiceInvoiceShowYear.UseVisualStyleBackColor = True
        '
        'Label59
        '
        Me.Label59.AutoSize = True
        Me.Label59.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label59.Location = New System.Drawing.Point(4, 193)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(170, 13)
        Me.Label59.TabIndex = 138
        Me.Label59.Text = "WHOLE SALES (SERVICE) "
        '
        'txtWholeSaleServiceInvoiceDigit
        '
        Me.txtWholeSaleServiceInvoiceDigit.BackColor = System.Drawing.Color.White
        Me.txtWholeSaleServiceInvoiceDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSaleServiceInvoiceDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSaleServiceInvoiceDigit.Location = New System.Drawing.Point(376, 189)
        Me.txtWholeSaleServiceInvoiceDigit.MaxLength = 1
        Me.txtWholeSaleServiceInvoiceDigit.Name = "txtWholeSaleServiceInvoiceDigit"
        Me.txtWholeSaleServiceInvoiceDigit.Required = False
        Me.txtWholeSaleServiceInvoiceDigit.ShowErrorIcon = True
        Me.txtWholeSaleServiceInvoiceDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtWholeSaleServiceInvoiceDigit.TabIndex = 137
        Me.txtWholeSaleServiceInvoiceDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSaleServiceInvoiceDigit.TextBox = ""
        Me.txtWholeSaleServiceInvoiceDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtWholeSaleServiceInvoiceSufix
        '
        Me.txtWholeSaleServiceInvoiceSufix.BackColor = System.Drawing.Color.White
        Me.txtWholeSaleServiceInvoiceSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSaleServiceInvoiceSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSaleServiceInvoiceSufix.Location = New System.Drawing.Point(275, 189)
        Me.txtWholeSaleServiceInvoiceSufix.MaxLength = 10
        Me.txtWholeSaleServiceInvoiceSufix.Name = "txtWholeSaleServiceInvoiceSufix"
        Me.txtWholeSaleServiceInvoiceSufix.Required = False
        Me.txtWholeSaleServiceInvoiceSufix.ShowErrorIcon = True
        Me.txtWholeSaleServiceInvoiceSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtWholeSaleServiceInvoiceSufix.TabIndex = 136
        Me.txtWholeSaleServiceInvoiceSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSaleServiceInvoiceSufix.TextBox = ""
        Me.txtWholeSaleServiceInvoiceSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtWholeSaleServiceInvoicePrefix
        '
        Me.txtWholeSaleServiceInvoicePrefix.BackColor = System.Drawing.Color.White
        Me.txtWholeSaleServiceInvoicePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSaleServiceInvoicePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSaleServiceInvoicePrefix.Location = New System.Drawing.Point(187, 189)
        Me.txtWholeSaleServiceInvoicePrefix.MaxLength = 10
        Me.txtWholeSaleServiceInvoicePrefix.Name = "txtWholeSaleServiceInvoicePrefix"
        Me.txtWholeSaleServiceInvoicePrefix.Required = False
        Me.txtWholeSaleServiceInvoicePrefix.ShowErrorIcon = True
        Me.txtWholeSaleServiceInvoicePrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtWholeSaleServiceInvoicePrefix.TabIndex = 135
        Me.txtWholeSaleServiceInvoicePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSaleServiceInvoicePrefix.TextBox = ""
        Me.txtWholeSaleServiceInvoicePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStartNoQuotation
        '
        Me.txtStartNoQuotation.BackColor = System.Drawing.Color.White
        Me.txtStartNoQuotation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoQuotation.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoQuotation.Location = New System.Drawing.Point(513, 328)
        Me.txtStartNoQuotation.MaxLength = 1
        Me.txtStartNoQuotation.Name = "txtStartNoQuotation"
        Me.txtStartNoQuotation.Required = False
        Me.txtStartNoQuotation.ShowErrorIcon = True
        Me.txtStartNoQuotation.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoQuotation.TabIndex = 134
        Me.txtStartNoQuotation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoQuotation.TextBox = ""
        Me.txtStartNoQuotation.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoSalesReturnCredit
        '
        Me.txtStartNoSalesReturnCredit.BackColor = System.Drawing.Color.White
        Me.txtStartNoSalesReturnCredit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoSalesReturnCredit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoSalesReturnCredit.Location = New System.Drawing.Point(513, 294)
        Me.txtStartNoSalesReturnCredit.MaxLength = 1
        Me.txtStartNoSalesReturnCredit.Name = "txtStartNoSalesReturnCredit"
        Me.txtStartNoSalesReturnCredit.Required = False
        Me.txtStartNoSalesReturnCredit.ShowErrorIcon = True
        Me.txtStartNoSalesReturnCredit.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoSalesReturnCredit.TabIndex = 133
        Me.txtStartNoSalesReturnCredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoSalesReturnCredit.TextBox = ""
        Me.txtStartNoSalesReturnCredit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearQuotation
        '
        Me.chkShowYearQuotation.AutoSize = True
        Me.chkShowYearQuotation.Location = New System.Drawing.Point(464, 331)
        Me.chkShowYearQuotation.Name = "chkShowYearQuotation"
        Me.chkShowYearQuotation.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearQuotation.TabIndex = 132
        Me.chkShowYearQuotation.UseVisualStyleBackColor = True
        '
        'chkShowYearSalesReturnCredit
        '
        Me.chkShowYearSalesReturnCredit.AutoSize = True
        Me.chkShowYearSalesReturnCredit.Location = New System.Drawing.Point(464, 297)
        Me.chkShowYearSalesReturnCredit.Name = "chkShowYearSalesReturnCredit"
        Me.chkShowYearSalesReturnCredit.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearSalesReturnCredit.TabIndex = 131
        Me.chkShowYearSalesReturnCredit.UseVisualStyleBackColor = True
        '
        'txtStartNoSalesReturnCash
        '
        Me.txtStartNoSalesReturnCash.BackColor = System.Drawing.Color.White
        Me.txtStartNoSalesReturnCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoSalesReturnCash.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoSalesReturnCash.Location = New System.Drawing.Point(513, 272)
        Me.txtStartNoSalesReturnCash.MaxLength = 1
        Me.txtStartNoSalesReturnCash.Name = "txtStartNoSalesReturnCash"
        Me.txtStartNoSalesReturnCash.Required = False
        Me.txtStartNoSalesReturnCash.ShowErrorIcon = True
        Me.txtStartNoSalesReturnCash.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoSalesReturnCash.TabIndex = 130
        Me.txtStartNoSalesReturnCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoSalesReturnCash.TextBox = ""
        Me.txtStartNoSalesReturnCash.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoEstimate
        '
        Me.txtStartNoEstimate.BackColor = System.Drawing.Color.White
        Me.txtStartNoEstimate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoEstimate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoEstimate.Location = New System.Drawing.Point(513, 238)
        Me.txtStartNoEstimate.MaxLength = 1
        Me.txtStartNoEstimate.Name = "txtStartNoEstimate"
        Me.txtStartNoEstimate.Required = False
        Me.txtStartNoEstimate.ShowErrorIcon = True
        Me.txtStartNoEstimate.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoEstimate.TabIndex = 129
        Me.txtStartNoEstimate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoEstimate.TextBox = ""
        Me.txtStartNoEstimate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearSalesReturn
        '
        Me.chkShowYearSalesReturn.AutoSize = True
        Me.chkShowYearSalesReturn.Location = New System.Drawing.Point(464, 275)
        Me.chkShowYearSalesReturn.Name = "chkShowYearSalesReturn"
        Me.chkShowYearSalesReturn.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearSalesReturn.TabIndex = 128
        Me.chkShowYearSalesReturn.UseVisualStyleBackColor = True
        '
        'chkShowYearEstimate
        '
        Me.chkShowYearEstimate.AutoSize = True
        Me.chkShowYearEstimate.Location = New System.Drawing.Point(464, 241)
        Me.chkShowYearEstimate.Name = "chkShowYearEstimate"
        Me.chkShowYearEstimate.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearEstimate.TabIndex = 127
        Me.chkShowYearEstimate.UseVisualStyleBackColor = True
        '
        'txtStartNoWholeSalesTax
        '
        Me.txtStartNoWholeSalesTax.BackColor = System.Drawing.Color.White
        Me.txtStartNoWholeSalesTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoWholeSalesTax.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoWholeSalesTax.Location = New System.Drawing.Point(514, 167)
        Me.txtStartNoWholeSalesTax.MaxLength = 1
        Me.txtStartNoWholeSalesTax.Name = "txtStartNoWholeSalesTax"
        Me.txtStartNoWholeSalesTax.Required = False
        Me.txtStartNoWholeSalesTax.ShowErrorIcon = True
        Me.txtStartNoWholeSalesTax.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoWholeSalesTax.TabIndex = 126
        Me.txtStartNoWholeSalesTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoWholeSalesTax.TextBox = ""
        Me.txtStartNoWholeSalesTax.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoWholeSalesRetail
        '
        Me.txtStartNoWholeSalesRetail.BackColor = System.Drawing.Color.White
        Me.txtStartNoWholeSalesRetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoWholeSalesRetail.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoWholeSalesRetail.Location = New System.Drawing.Point(514, 145)
        Me.txtStartNoWholeSalesRetail.MaxLength = 1
        Me.txtStartNoWholeSalesRetail.Name = "txtStartNoWholeSalesRetail"
        Me.txtStartNoWholeSalesRetail.Required = False
        Me.txtStartNoWholeSalesRetail.ShowErrorIcon = True
        Me.txtStartNoWholeSalesRetail.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoWholeSalesRetail.TabIndex = 125
        Me.txtStartNoWholeSalesRetail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoWholeSalesRetail.TextBox = ""
        Me.txtStartNoWholeSalesRetail.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearWholeSalesTax
        '
        Me.chkShowYearWholeSalesTax.AutoSize = True
        Me.chkShowYearWholeSalesTax.Location = New System.Drawing.Point(465, 170)
        Me.chkShowYearWholeSalesTax.Name = "chkShowYearWholeSalesTax"
        Me.chkShowYearWholeSalesTax.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearWholeSalesTax.TabIndex = 124
        Me.chkShowYearWholeSalesTax.UseVisualStyleBackColor = True
        '
        'chkShowYearWholeSalesRetail
        '
        Me.chkShowYearWholeSalesRetail.AutoSize = True
        Me.chkShowYearWholeSalesRetail.Location = New System.Drawing.Point(465, 148)
        Me.chkShowYearWholeSalesRetail.Name = "chkShowYearWholeSalesRetail"
        Me.chkShowYearWholeSalesRetail.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearWholeSalesRetail.TabIndex = 123
        Me.chkShowYearWholeSalesRetail.UseVisualStyleBackColor = True
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label40.ForeColor = System.Drawing.Color.Black
        Me.Label40.Location = New System.Drawing.Point(515, 5)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(60, 13)
        Me.Label40.TabIndex = 122
        Me.Label40.Text = "Start No"
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label41.ForeColor = System.Drawing.Color.Black
        Me.Label41.Location = New System.Drawing.Point(436, 5)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(75, 13)
        Me.Label41.TabIndex = 121
        Me.Label41.Text = "Show Year"
        '
        'txtStartNoPurchase
        '
        Me.txtStartNoPurchase.BackColor = System.Drawing.Color.White
        Me.txtStartNoPurchase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoPurchase.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoPurchase.Location = New System.Drawing.Point(515, 26)
        Me.txtStartNoPurchase.MaxLength = 1
        Me.txtStartNoPurchase.Name = "txtStartNoPurchase"
        Me.txtStartNoPurchase.Required = False
        Me.txtStartNoPurchase.ShowErrorIcon = True
        Me.txtStartNoPurchase.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoPurchase.TabIndex = 120
        Me.txtStartNoPurchase.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoPurchase.TextBox = ""
        Me.txtStartNoPurchase.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoSalesTax
        '
        Me.txtStartNoSalesTax.BackColor = System.Drawing.Color.White
        Me.txtStartNoSalesTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoSalesTax.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoSalesTax.Location = New System.Drawing.Point(515, 106)
        Me.txtStartNoSalesTax.MaxLength = 1
        Me.txtStartNoSalesTax.Name = "txtStartNoSalesTax"
        Me.txtStartNoSalesTax.Required = False
        Me.txtStartNoSalesTax.ShowErrorIcon = True
        Me.txtStartNoSalesTax.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoSalesTax.TabIndex = 119
        Me.txtStartNoSalesTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoSalesTax.TextBox = ""
        Me.txtStartNoSalesTax.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoSalesRetail
        '
        Me.txtStartNoSalesRetail.BackColor = System.Drawing.Color.White
        Me.txtStartNoSalesRetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoSalesRetail.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoSalesRetail.Location = New System.Drawing.Point(515, 84)
        Me.txtStartNoSalesRetail.MaxLength = 1
        Me.txtStartNoSalesRetail.Name = "txtStartNoSalesRetail"
        Me.txtStartNoSalesRetail.Required = False
        Me.txtStartNoSalesRetail.ShowErrorIcon = True
        Me.txtStartNoSalesRetail.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoSalesRetail.TabIndex = 118
        Me.txtStartNoSalesRetail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoSalesRetail.TextBox = ""
        Me.txtStartNoSalesRetail.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoPurchaseReturn
        '
        Me.txtStartNoPurchaseReturn.BackColor = System.Drawing.Color.White
        Me.txtStartNoPurchaseReturn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoPurchaseReturn.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoPurchaseReturn.Location = New System.Drawing.Point(515, 48)
        Me.txtStartNoPurchaseReturn.MaxLength = 1
        Me.txtStartNoPurchaseReturn.Name = "txtStartNoPurchaseReturn"
        Me.txtStartNoPurchaseReturn.Required = False
        Me.txtStartNoPurchaseReturn.ShowErrorIcon = True
        Me.txtStartNoPurchaseReturn.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoPurchaseReturn.TabIndex = 117
        Me.txtStartNoPurchaseReturn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoPurchaseReturn.TextBox = ""
        Me.txtStartNoPurchaseReturn.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearSalesTax
        '
        Me.chkShowYearSalesTax.AutoSize = True
        Me.chkShowYearSalesTax.Location = New System.Drawing.Point(466, 109)
        Me.chkShowYearSalesTax.Name = "chkShowYearSalesTax"
        Me.chkShowYearSalesTax.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearSalesTax.TabIndex = 116
        Me.chkShowYearSalesTax.UseVisualStyleBackColor = True
        '
        'chkShowYearSalesRetail
        '
        Me.chkShowYearSalesRetail.AutoSize = True
        Me.chkShowYearSalesRetail.Location = New System.Drawing.Point(466, 87)
        Me.chkShowYearSalesRetail.Name = "chkShowYearSalesRetail"
        Me.chkShowYearSalesRetail.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearSalesRetail.TabIndex = 115
        Me.chkShowYearSalesRetail.UseVisualStyleBackColor = True
        '
        'chkShowYearPurchaseReturn
        '
        Me.chkShowYearPurchaseReturn.AutoSize = True
        Me.chkShowYearPurchaseReturn.Location = New System.Drawing.Point(466, 51)
        Me.chkShowYearPurchaseReturn.Name = "chkShowYearPurchaseReturn"
        Me.chkShowYearPurchaseReturn.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearPurchaseReturn.TabIndex = 114
        Me.chkShowYearPurchaseReturn.UseVisualStyleBackColor = True
        '
        'chkShowYearPurchase
        '
        Me.chkShowYearPurchase.AutoSize = True
        Me.chkShowYearPurchase.Location = New System.Drawing.Point(466, 29)
        Me.chkShowYearPurchase.Name = "chkShowYearPurchase"
        Me.chkShowYearPurchase.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearPurchase.TabIndex = 113
        Me.chkShowYearPurchase.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.Location = New System.Drawing.Point(6, 52)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(128, 13)
        Me.Label6.TabIndex = 111
        Me.Label6.Text = "PURCHASE RETURN"
        '
        'txtPurchaseReturnDigit
        '
        Me.txtPurchaseReturnDigit.BackColor = System.Drawing.Color.White
        Me.txtPurchaseReturnDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseReturnDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchaseReturnDigit.Location = New System.Drawing.Point(376, 48)
        Me.txtPurchaseReturnDigit.MaxLength = 1
        Me.txtPurchaseReturnDigit.Name = "txtPurchaseReturnDigit"
        Me.txtPurchaseReturnDigit.Required = False
        Me.txtPurchaseReturnDigit.ShowErrorIcon = True
        Me.txtPurchaseReturnDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtPurchaseReturnDigit.TabIndex = 110
        Me.txtPurchaseReturnDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPurchaseReturnDigit.TextBox = ""
        Me.txtPurchaseReturnDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtPurchaseReturnSuffix
        '
        Me.txtPurchaseReturnSuffix.BackColor = System.Drawing.Color.White
        Me.txtPurchaseReturnSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseReturnSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchaseReturnSuffix.Location = New System.Drawing.Point(275, 48)
        Me.txtPurchaseReturnSuffix.MaxLength = 10
        Me.txtPurchaseReturnSuffix.Name = "txtPurchaseReturnSuffix"
        Me.txtPurchaseReturnSuffix.Required = False
        Me.txtPurchaseReturnSuffix.ShowErrorIcon = True
        Me.txtPurchaseReturnSuffix.Size = New System.Drawing.Size(86, 20)
        Me.txtPurchaseReturnSuffix.TabIndex = 109
        Me.txtPurchaseReturnSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPurchaseReturnSuffix.TextBox = ""
        Me.txtPurchaseReturnSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtPurchaseReturnPrefix
        '
        Me.txtPurchaseReturnPrefix.BackColor = System.Drawing.Color.White
        Me.txtPurchaseReturnPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseReturnPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchaseReturnPrefix.Location = New System.Drawing.Point(187, 48)
        Me.txtPurchaseReturnPrefix.MaxLength = 10
        Me.txtPurchaseReturnPrefix.Name = "txtPurchaseReturnPrefix"
        Me.txtPurchaseReturnPrefix.Required = False
        Me.txtPurchaseReturnPrefix.ShowErrorIcon = True
        Me.txtPurchaseReturnPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtPurchaseReturnPrefix.TabIndex = 108
        Me.txtPurchaseReturnPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPurchaseReturnPrefix.TextBox = ""
        Me.txtPurchaseReturnPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.Location = New System.Drawing.Point(6, 30)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(74, 13)
        Me.Label5.TabIndex = 107
        Me.Label5.Text = "PURCHASE"
        '
        'txtPurchaseDigit
        '
        Me.txtPurchaseDigit.BackColor = System.Drawing.Color.White
        Me.txtPurchaseDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchaseDigit.Location = New System.Drawing.Point(376, 26)
        Me.txtPurchaseDigit.MaxLength = 1
        Me.txtPurchaseDigit.Name = "txtPurchaseDigit"
        Me.txtPurchaseDigit.Required = False
        Me.txtPurchaseDigit.ShowErrorIcon = True
        Me.txtPurchaseDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtPurchaseDigit.TabIndex = 106
        Me.txtPurchaseDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPurchaseDigit.TextBox = ""
        Me.txtPurchaseDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtPurchaseSuffix
        '
        Me.txtPurchaseSuffix.BackColor = System.Drawing.Color.White
        Me.txtPurchaseSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchaseSuffix.Location = New System.Drawing.Point(275, 26)
        Me.txtPurchaseSuffix.MaxLength = 10
        Me.txtPurchaseSuffix.Name = "txtPurchaseSuffix"
        Me.txtPurchaseSuffix.Required = False
        Me.txtPurchaseSuffix.ShowErrorIcon = True
        Me.txtPurchaseSuffix.Size = New System.Drawing.Size(86, 20)
        Me.txtPurchaseSuffix.TabIndex = 105
        Me.txtPurchaseSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPurchaseSuffix.TextBox = ""
        Me.txtPurchaseSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtPurchasePrefix
        '
        Me.txtPurchasePrefix.BackColor = System.Drawing.Color.White
        Me.txtPurchasePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchasePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtPurchasePrefix.Location = New System.Drawing.Point(187, 26)
        Me.txtPurchasePrefix.MaxLength = 10
        Me.txtPurchasePrefix.Name = "txtPurchasePrefix"
        Me.txtPurchasePrefix.Required = False
        Me.txtPurchasePrefix.ShowErrorIcon = True
        Me.txtPurchasePrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtPurchasePrefix.TabIndex = 104
        Me.txtPurchasePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPurchasePrefix.TextBox = ""
        Me.txtPurchasePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label23.Location = New System.Drawing.Point(6, 332)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(157, 13)
        Me.Label23.TabIndex = 103
        Me.Label23.Text = "QUOTATION / CHALLAN"
        '
        'txtChallanDigit
        '
        Me.txtChallanDigit.BackColor = System.Drawing.Color.White
        Me.txtChallanDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChallanDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtChallanDigit.Location = New System.Drawing.Point(376, 328)
        Me.txtChallanDigit.MaxLength = 1
        Me.txtChallanDigit.Name = "txtChallanDigit"
        Me.txtChallanDigit.Required = False
        Me.txtChallanDigit.ShowErrorIcon = True
        Me.txtChallanDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtChallanDigit.TabIndex = 102
        Me.txtChallanDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtChallanDigit.TextBox = ""
        Me.txtChallanDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtChallanSufix
        '
        Me.txtChallanSufix.BackColor = System.Drawing.Color.White
        Me.txtChallanSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChallanSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtChallanSufix.Location = New System.Drawing.Point(275, 328)
        Me.txtChallanSufix.MaxLength = 10
        Me.txtChallanSufix.Name = "txtChallanSufix"
        Me.txtChallanSufix.Required = False
        Me.txtChallanSufix.ShowErrorIcon = True
        Me.txtChallanSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtChallanSufix.TabIndex = 101
        Me.txtChallanSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtChallanSufix.TextBox = ""
        Me.txtChallanSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtChallanPrefix
        '
        Me.txtChallanPrefix.BackColor = System.Drawing.Color.White
        Me.txtChallanPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChallanPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtChallanPrefix.Location = New System.Drawing.Point(187, 328)
        Me.txtChallanPrefix.MaxLength = 10
        Me.txtChallanPrefix.Name = "txtChallanPrefix"
        Me.txtChallanPrefix.Required = False
        Me.txtChallanPrefix.ShowErrorIcon = True
        Me.txtChallanPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtChallanPrefix.TabIndex = 100
        Me.txtChallanPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtChallanPrefix.TextBox = ""
        Me.txtChallanPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label13.Location = New System.Drawing.Point(5, 171)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(141, 13)
        Me.Label13.TabIndex = 99
        Me.Label13.Text = "WHOLE SALES (TAX) "
        '
        'txtWholeSalesTaxDigit
        '
        Me.txtWholeSalesTaxDigit.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesTaxDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesTaxDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSalesTaxDigit.Location = New System.Drawing.Point(376, 167)
        Me.txtWholeSalesTaxDigit.MaxLength = 1
        Me.txtWholeSalesTaxDigit.Name = "txtWholeSalesTaxDigit"
        Me.txtWholeSalesTaxDigit.Required = False
        Me.txtWholeSalesTaxDigit.ShowErrorIcon = True
        Me.txtWholeSalesTaxDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtWholeSalesTaxDigit.TabIndex = 98
        Me.txtWholeSalesTaxDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSalesTaxDigit.TextBox = ""
        Me.txtWholeSalesTaxDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtWholeSalesTaxSufix
        '
        Me.txtWholeSalesTaxSufix.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesTaxSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesTaxSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSalesTaxSufix.Location = New System.Drawing.Point(275, 167)
        Me.txtWholeSalesTaxSufix.MaxLength = 10
        Me.txtWholeSalesTaxSufix.Name = "txtWholeSalesTaxSufix"
        Me.txtWholeSalesTaxSufix.Required = False
        Me.txtWholeSalesTaxSufix.ShowErrorIcon = True
        Me.txtWholeSalesTaxSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtWholeSalesTaxSufix.TabIndex = 97
        Me.txtWholeSalesTaxSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSalesTaxSufix.TextBox = ""
        Me.txtWholeSalesTaxSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtWholeSalesTaxPrefix
        '
        Me.txtWholeSalesTaxPrefix.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesTaxPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesTaxPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSalesTaxPrefix.Location = New System.Drawing.Point(187, 167)
        Me.txtWholeSalesTaxPrefix.MaxLength = 10
        Me.txtWholeSalesTaxPrefix.Name = "txtWholeSalesTaxPrefix"
        Me.txtWholeSalesTaxPrefix.Required = False
        Me.txtWholeSalesTaxPrefix.ShowErrorIcon = True
        Me.txtWholeSalesTaxPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtWholeSalesTaxPrefix.TabIndex = 96
        Me.txtWholeSalesTaxPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSalesTaxPrefix.TextBox = ""
        Me.txtWholeSalesTaxPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label14.Location = New System.Drawing.Point(5, 149)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(158, 13)
        Me.Label14.TabIndex = 95
        Me.Label14.Text = "WHOLE SALES (RETAIL)"
        '
        'txtWholeSalesRetailDigit
        '
        Me.txtWholeSalesRetailDigit.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesRetailDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesRetailDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSalesRetailDigit.Location = New System.Drawing.Point(376, 145)
        Me.txtWholeSalesRetailDigit.MaxLength = 1
        Me.txtWholeSalesRetailDigit.Name = "txtWholeSalesRetailDigit"
        Me.txtWholeSalesRetailDigit.Required = False
        Me.txtWholeSalesRetailDigit.ShowErrorIcon = True
        Me.txtWholeSalesRetailDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtWholeSalesRetailDigit.TabIndex = 94
        Me.txtWholeSalesRetailDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSalesRetailDigit.TextBox = ""
        Me.txtWholeSalesRetailDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtWholeSalesRetailSufix
        '
        Me.txtWholeSalesRetailSufix.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesRetailSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesRetailSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSalesRetailSufix.Location = New System.Drawing.Point(275, 145)
        Me.txtWholeSalesRetailSufix.MaxLength = 10
        Me.txtWholeSalesRetailSufix.Name = "txtWholeSalesRetailSufix"
        Me.txtWholeSalesRetailSufix.Required = False
        Me.txtWholeSalesRetailSufix.ShowErrorIcon = True
        Me.txtWholeSalesRetailSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtWholeSalesRetailSufix.TabIndex = 93
        Me.txtWholeSalesRetailSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSalesRetailSufix.TextBox = ""
        Me.txtWholeSalesRetailSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtWholeSalesRetailPrefix
        '
        Me.txtWholeSalesRetailPrefix.BackColor = System.Drawing.Color.White
        Me.txtWholeSalesRetailPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWholeSalesRetailPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtWholeSalesRetailPrefix.Location = New System.Drawing.Point(187, 145)
        Me.txtWholeSalesRetailPrefix.MaxLength = 10
        Me.txtWholeSalesRetailPrefix.Name = "txtWholeSalesRetailPrefix"
        Me.txtWholeSalesRetailPrefix.Required = False
        Me.txtWholeSalesRetailPrefix.ShowErrorIcon = True
        Me.txtWholeSalesRetailPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtWholeSalesRetailPrefix.TabIndex = 92
        Me.txtWholeSalesRetailPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtWholeSalesRetailPrefix.TextBox = ""
        Me.txtWholeSalesRetailPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.Location = New System.Drawing.Point(6, 242)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 13)
        Me.Label7.TabIndex = 91
        Me.Label7.Text = "ESTIMATE"
        '
        'txtEstimateDigit
        '
        Me.txtEstimateDigit.BackColor = System.Drawing.Color.White
        Me.txtEstimateDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEstimateDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtEstimateDigit.Location = New System.Drawing.Point(376, 238)
        Me.txtEstimateDigit.MaxLength = 1
        Me.txtEstimateDigit.Name = "txtEstimateDigit"
        Me.txtEstimateDigit.Required = False
        Me.txtEstimateDigit.ShowErrorIcon = True
        Me.txtEstimateDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtEstimateDigit.TabIndex = 90
        Me.txtEstimateDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEstimateDigit.TextBox = ""
        Me.txtEstimateDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtEstimateSufix
        '
        Me.txtEstimateSufix.BackColor = System.Drawing.Color.White
        Me.txtEstimateSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEstimateSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtEstimateSufix.Location = New System.Drawing.Point(275, 238)
        Me.txtEstimateSufix.MaxLength = 10
        Me.txtEstimateSufix.Name = "txtEstimateSufix"
        Me.txtEstimateSufix.Required = False
        Me.txtEstimateSufix.ShowErrorIcon = True
        Me.txtEstimateSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtEstimateSufix.TabIndex = 89
        Me.txtEstimateSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEstimateSufix.TextBox = ""
        Me.txtEstimateSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtEstimatePrefix
        '
        Me.txtEstimatePrefix.BackColor = System.Drawing.Color.White
        Me.txtEstimatePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEstimatePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtEstimatePrefix.Location = New System.Drawing.Point(187, 238)
        Me.txtEstimatePrefix.MaxLength = 10
        Me.txtEstimatePrefix.Name = "txtEstimatePrefix"
        Me.txtEstimatePrefix.Required = False
        Me.txtEstimatePrefix.ShowErrorIcon = True
        Me.txtEstimatePrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtEstimatePrefix.TabIndex = 88
        Me.txtEstimatePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEstimatePrefix.TextBox = ""
        Me.txtEstimatePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(387, 6)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(37, 13)
        Me.Label17.TabIndex = 87
        Me.Label17.Text = "Digit"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(302, 6)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(45, 13)
        Me.Label18.TabIndex = 86
        Me.Label18.Text = "Suffix"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(199, 6)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(46, 13)
        Me.Label19.TabIndex = 85
        Me.Label19.Text = "Prefix"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label15.Location = New System.Drawing.Point(6, 298)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(164, 13)
        Me.Label15.TabIndex = 84
        Me.Label15.Text = "SALES RETURN (CREDIT)"
        '
        'txtSalesReturnChallanDigit
        '
        Me.txtSalesReturnChallanDigit.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnChallanDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnChallanDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnChallanDigit.Location = New System.Drawing.Point(376, 294)
        Me.txtSalesReturnChallanDigit.MaxLength = 1
        Me.txtSalesReturnChallanDigit.Name = "txtSalesReturnChallanDigit"
        Me.txtSalesReturnChallanDigit.Required = False
        Me.txtSalesReturnChallanDigit.ShowErrorIcon = True
        Me.txtSalesReturnChallanDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSalesReturnChallanDigit.TabIndex = 83
        Me.txtSalesReturnChallanDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesReturnChallanDigit.TextBox = ""
        Me.txtSalesReturnChallanDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalesReturnChallanSufix
        '
        Me.txtSalesReturnChallanSufix.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnChallanSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnChallanSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnChallanSufix.Location = New System.Drawing.Point(275, 294)
        Me.txtSalesReturnChallanSufix.MaxLength = 10
        Me.txtSalesReturnChallanSufix.Name = "txtSalesReturnChallanSufix"
        Me.txtSalesReturnChallanSufix.Required = False
        Me.txtSalesReturnChallanSufix.ShowErrorIcon = True
        Me.txtSalesReturnChallanSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesReturnChallanSufix.TabIndex = 82
        Me.txtSalesReturnChallanSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesReturnChallanSufix.TextBox = ""
        Me.txtSalesReturnChallanSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSalesReturnChallanPrefix
        '
        Me.txtSalesReturnChallanPrefix.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnChallanPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnChallanPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnChallanPrefix.Location = New System.Drawing.Point(187, 294)
        Me.txtSalesReturnChallanPrefix.MaxLength = 10
        Me.txtSalesReturnChallanPrefix.Name = "txtSalesReturnChallanPrefix"
        Me.txtSalesReturnChallanPrefix.Required = False
        Me.txtSalesReturnChallanPrefix.ShowErrorIcon = True
        Me.txtSalesReturnChallanPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesReturnChallanPrefix.TabIndex = 81
        Me.txtSalesReturnChallanPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesReturnChallanPrefix.TextBox = ""
        Me.txtSalesReturnChallanPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label16.Location = New System.Drawing.Point(6, 276)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(151, 13)
        Me.Label16.TabIndex = 80
        Me.Label16.Text = "SALES RETURN (CASH)"
        '
        'txtSalesReturnDigit
        '
        Me.txtSalesReturnDigit.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnDigit.Location = New System.Drawing.Point(376, 272)
        Me.txtSalesReturnDigit.MaxLength = 1
        Me.txtSalesReturnDigit.Name = "txtSalesReturnDigit"
        Me.txtSalesReturnDigit.Required = False
        Me.txtSalesReturnDigit.ShowErrorIcon = True
        Me.txtSalesReturnDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSalesReturnDigit.TabIndex = 79
        Me.txtSalesReturnDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesReturnDigit.TextBox = ""
        Me.txtSalesReturnDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalesReturnSufix
        '
        Me.txtSalesReturnSufix.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnSufix.Location = New System.Drawing.Point(275, 272)
        Me.txtSalesReturnSufix.MaxLength = 10
        Me.txtSalesReturnSufix.Name = "txtSalesReturnSufix"
        Me.txtSalesReturnSufix.Required = False
        Me.txtSalesReturnSufix.ShowErrorIcon = True
        Me.txtSalesReturnSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesReturnSufix.TabIndex = 78
        Me.txtSalesReturnSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesReturnSufix.TextBox = ""
        Me.txtSalesReturnSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSalesReturnPrefix
        '
        Me.txtSalesReturnPrefix.BackColor = System.Drawing.Color.White
        Me.txtSalesReturnPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesReturnPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesReturnPrefix.Location = New System.Drawing.Point(187, 272)
        Me.txtSalesReturnPrefix.MaxLength = 10
        Me.txtSalesReturnPrefix.Name = "txtSalesReturnPrefix"
        Me.txtSalesReturnPrefix.Required = False
        Me.txtSalesReturnPrefix.ShowErrorIcon = True
        Me.txtSalesReturnPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesReturnPrefix.TabIndex = 77
        Me.txtSalesReturnPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesReturnPrefix.TextBox = ""
        Me.txtSalesReturnPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(6, 110)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(92, 13)
        Me.Label2.TabIndex = 72
        Me.Label2.Text = "SALES (TAX) "
        '
        'txtSalesTaxCashDigit
        '
        Me.txtSalesTaxCashDigit.BackColor = System.Drawing.Color.White
        Me.txtSalesTaxCashDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesTaxCashDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesTaxCashDigit.Location = New System.Drawing.Point(376, 106)
        Me.txtSalesTaxCashDigit.MaxLength = 1
        Me.txtSalesTaxCashDigit.Name = "txtSalesTaxCashDigit"
        Me.txtSalesTaxCashDigit.Required = False
        Me.txtSalesTaxCashDigit.ShowErrorIcon = True
        Me.txtSalesTaxCashDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSalesTaxCashDigit.TabIndex = 71
        Me.txtSalesTaxCashDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesTaxCashDigit.TextBox = ""
        Me.txtSalesTaxCashDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalesTaxCashSufix
        '
        Me.txtSalesTaxCashSufix.BackColor = System.Drawing.Color.White
        Me.txtSalesTaxCashSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesTaxCashSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesTaxCashSufix.Location = New System.Drawing.Point(275, 106)
        Me.txtSalesTaxCashSufix.MaxLength = 10
        Me.txtSalesTaxCashSufix.Name = "txtSalesTaxCashSufix"
        Me.txtSalesTaxCashSufix.Required = False
        Me.txtSalesTaxCashSufix.ShowErrorIcon = True
        Me.txtSalesTaxCashSufix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesTaxCashSufix.TabIndex = 70
        Me.txtSalesTaxCashSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesTaxCashSufix.TextBox = ""
        Me.txtSalesTaxCashSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSalesTaxCashPrefix
        '
        Me.txtSalesTaxCashPrefix.BackColor = System.Drawing.Color.White
        Me.txtSalesTaxCashPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesTaxCashPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesTaxCashPrefix.Location = New System.Drawing.Point(187, 106)
        Me.txtSalesTaxCashPrefix.MaxLength = 10
        Me.txtSalesTaxCashPrefix.Name = "txtSalesTaxCashPrefix"
        Me.txtSalesTaxCashPrefix.Required = False
        Me.txtSalesTaxCashPrefix.ShowErrorIcon = True
        Me.txtSalesTaxCashPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesTaxCashPrefix.TabIndex = 69
        Me.txtSalesTaxCashPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesTaxCashPrefix.TextBox = ""
        Me.txtSalesTaxCashPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.Location = New System.Drawing.Point(6, 88)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(109, 13)
        Me.Label8.TabIndex = 64
        Me.Label8.Text = "SALES (RETAIL)"
        '
        'txtSalesRetailCashDigit
        '
        Me.txtSalesRetailCashDigit.BackColor = System.Drawing.Color.White
        Me.txtSalesRetailCashDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesRetailCashDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesRetailCashDigit.Location = New System.Drawing.Point(376, 84)
        Me.txtSalesRetailCashDigit.MaxLength = 1
        Me.txtSalesRetailCashDigit.Name = "txtSalesRetailCashDigit"
        Me.txtSalesRetailCashDigit.Required = False
        Me.txtSalesRetailCashDigit.ShowErrorIcon = True
        Me.txtSalesRetailCashDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSalesRetailCashDigit.TabIndex = 63
        Me.txtSalesRetailCashDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesRetailCashDigit.TextBox = ""
        Me.txtSalesRetailCashDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalesRetailCashSuffix
        '
        Me.txtSalesRetailCashSuffix.BackColor = System.Drawing.Color.White
        Me.txtSalesRetailCashSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesRetailCashSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesRetailCashSuffix.Location = New System.Drawing.Point(275, 84)
        Me.txtSalesRetailCashSuffix.MaxLength = 10
        Me.txtSalesRetailCashSuffix.Name = "txtSalesRetailCashSuffix"
        Me.txtSalesRetailCashSuffix.Required = False
        Me.txtSalesRetailCashSuffix.ShowErrorIcon = True
        Me.txtSalesRetailCashSuffix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesRetailCashSuffix.TabIndex = 62
        Me.txtSalesRetailCashSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesRetailCashSuffix.TextBox = ""
        Me.txtSalesRetailCashSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSalesRetailCashPrefix
        '
        Me.txtSalesRetailCashPrefix.BackColor = System.Drawing.Color.White
        Me.txtSalesRetailCashPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesRetailCashPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalesRetailCashPrefix.Location = New System.Drawing.Point(187, 84)
        Me.txtSalesRetailCashPrefix.MaxLength = 10
        Me.txtSalesRetailCashPrefix.Name = "txtSalesRetailCashPrefix"
        Me.txtSalesRetailCashPrefix.Required = False
        Me.txtSalesRetailCashPrefix.ShowErrorIcon = True
        Me.txtSalesRetailCashPrefix.Size = New System.Drawing.Size(86, 20)
        Me.txtSalesRetailCashPrefix.TabIndex = 61
        Me.txtSalesRetailCashPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalesRetailCashPrefix.TextBox = ""
        Me.txtSalesRetailCashPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'tabCashAndBank
        '
        Me.tabCashAndBank.Controls.Add(Me.Panel3)
        Me.tabCashAndBank.Location = New System.Drawing.Point(4, 22)
        Me.tabCashAndBank.Name = "tabCashAndBank"
        Me.tabCashAndBank.Size = New System.Drawing.Size(581, 417)
        Me.tabCashAndBank.TabIndex = 2
        Me.tabCashAndBank.Text = "Accounts"
        Me.tabCashAndBank.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightGray
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.txtStartNoJV)
        Me.Panel3.Controls.Add(Me.chkShowYearJournalVoucher)
        Me.Panel3.Controls.Add(Me.txtStartNoDebitNote)
        Me.Panel3.Controls.Add(Me.txtStartNoCreditNote)
        Me.Panel3.Controls.Add(Me.chkShowYearDebitNote)
        Me.Panel3.Controls.Add(Me.chkShowYearCreditNote)
        Me.Panel3.Controls.Add(Me.txtStartNoIncomeEntry)
        Me.Panel3.Controls.Add(Me.txtStartNoExpenceEntry)
        Me.Panel3.Controls.Add(Me.chkShowYearIncomeEntry)
        Me.Panel3.Controls.Add(Me.chkShowYearExpenceEntry)
        Me.Panel3.Controls.Add(Me.Label42)
        Me.Panel3.Controls.Add(Me.Label43)
        Me.Panel3.Controls.Add(Me.txtStartNoBankReceipt)
        Me.Panel3.Controls.Add(Me.txtStartNoCashPayment)
        Me.Panel3.Controls.Add(Me.txtStartNoCashReceipt)
        Me.Panel3.Controls.Add(Me.txtStartNoBankPayment)
        Me.Panel3.Controls.Add(Me.chkShowYearCashPayment)
        Me.Panel3.Controls.Add(Me.chkShowYearCashReceipt)
        Me.Panel3.Controls.Add(Me.chkShowYearBankPayment)
        Me.Panel3.Controls.Add(Me.chkShowYearBankReceipt)
        Me.Panel3.Controls.Add(Me.Label34)
        Me.Panel3.Controls.Add(Me.txtJVDigit)
        Me.Panel3.Controls.Add(Me.txtJVSufix)
        Me.Panel3.Controls.Add(Me.txtJVPrefix)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.txtIncomeEntryDigit)
        Me.Panel3.Controls.Add(Me.txtIncomeEntrySufix)
        Me.Panel3.Controls.Add(Me.txtIncomeEntryPrefix)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Controls.Add(Me.txtGeneralExpenceDigit)
        Me.Panel3.Controls.Add(Me.txtGeneralExpenceSufix)
        Me.Panel3.Controls.Add(Me.txtGeneralExpencePrefix)
        Me.Panel3.Controls.Add(Me.Label24)
        Me.Panel3.Controls.Add(Me.txtDebitNoteDigit)
        Me.Panel3.Controls.Add(Me.txtDebitNoteSufix)
        Me.Panel3.Controls.Add(Me.txtDebitNotePrefix)
        Me.Panel3.Controls.Add(Me.Label29)
        Me.Panel3.Controls.Add(Me.txtCreditNoteDigit)
        Me.Panel3.Controls.Add(Me.txtCreditNoteSufix)
        Me.Panel3.Controls.Add(Me.txtCreditNotePrefix)
        Me.Panel3.Controls.Add(Me.Label20)
        Me.Panel3.Controls.Add(Me.Label21)
        Me.Panel3.Controls.Add(Me.Label22)
        Me.Panel3.Controls.Add(Me.Label12)
        Me.Panel3.Controls.Add(Me.txtCashPaymentDigit)
        Me.Panel3.Controls.Add(Me.txtCashPaymentSuffix)
        Me.Panel3.Controls.Add(Me.txtCashPaymentPrefix)
        Me.Panel3.Controls.Add(Me.Label11)
        Me.Panel3.Controls.Add(Me.txtCashReceiptDigit)
        Me.Panel3.Controls.Add(Me.txtCashReceiptSuffix)
        Me.Panel3.Controls.Add(Me.txtCashReceiptPrefix)
        Me.Panel3.Controls.Add(Me.Label10)
        Me.Panel3.Controls.Add(Me.txtBankPaymentDigit)
        Me.Panel3.Controls.Add(Me.txtBankPaymentSuffix)
        Me.Panel3.Controls.Add(Me.txtBankPaymentPrefix)
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Controls.Add(Me.txtBankReceiptDigit)
        Me.Panel3.Controls.Add(Me.txtBankReceiptSuffix)
        Me.Panel3.Controls.Add(Me.txtBankReceiptPrefix)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(581, 417)
        Me.Panel3.TabIndex = 2
        '
        'txtStartNoJV
        '
        Me.txtStartNoJV.BackColor = System.Drawing.Color.White
        Me.txtStartNoJV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoJV.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoJV.Location = New System.Drawing.Point(497, 262)
        Me.txtStartNoJV.MaxLength = 1
        Me.txtStartNoJV.Name = "txtStartNoJV"
        Me.txtStartNoJV.Required = False
        Me.txtStartNoJV.ShowErrorIcon = True
        Me.txtStartNoJV.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoJV.TabIndex = 132
        Me.txtStartNoJV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoJV.TextBox = ""
        Me.txtStartNoJV.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearJournalVoucher
        '
        Me.chkShowYearJournalVoucher.AutoSize = True
        Me.chkShowYearJournalVoucher.Location = New System.Drawing.Point(441, 265)
        Me.chkShowYearJournalVoucher.Name = "chkShowYearJournalVoucher"
        Me.chkShowYearJournalVoucher.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearJournalVoucher.TabIndex = 131
        Me.chkShowYearJournalVoucher.UseVisualStyleBackColor = True
        '
        'txtStartNoDebitNote
        '
        Me.txtStartNoDebitNote.BackColor = System.Drawing.Color.White
        Me.txtStartNoDebitNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoDebitNote.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoDebitNote.Location = New System.Drawing.Point(497, 228)
        Me.txtStartNoDebitNote.MaxLength = 1
        Me.txtStartNoDebitNote.Name = "txtStartNoDebitNote"
        Me.txtStartNoDebitNote.Required = False
        Me.txtStartNoDebitNote.ShowErrorIcon = True
        Me.txtStartNoDebitNote.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoDebitNote.TabIndex = 130
        Me.txtStartNoDebitNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoDebitNote.TextBox = ""
        Me.txtStartNoDebitNote.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoCreditNote
        '
        Me.txtStartNoCreditNote.BackColor = System.Drawing.Color.White
        Me.txtStartNoCreditNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoCreditNote.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoCreditNote.Location = New System.Drawing.Point(497, 205)
        Me.txtStartNoCreditNote.MaxLength = 1
        Me.txtStartNoCreditNote.Name = "txtStartNoCreditNote"
        Me.txtStartNoCreditNote.Required = False
        Me.txtStartNoCreditNote.ShowErrorIcon = True
        Me.txtStartNoCreditNote.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoCreditNote.TabIndex = 129
        Me.txtStartNoCreditNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoCreditNote.TextBox = ""
        Me.txtStartNoCreditNote.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearDebitNote
        '
        Me.chkShowYearDebitNote.AutoSize = True
        Me.chkShowYearDebitNote.Location = New System.Drawing.Point(441, 231)
        Me.chkShowYearDebitNote.Name = "chkShowYearDebitNote"
        Me.chkShowYearDebitNote.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearDebitNote.TabIndex = 128
        Me.chkShowYearDebitNote.UseVisualStyleBackColor = True
        '
        'chkShowYearCreditNote
        '
        Me.chkShowYearCreditNote.AutoSize = True
        Me.chkShowYearCreditNote.Location = New System.Drawing.Point(441, 208)
        Me.chkShowYearCreditNote.Name = "chkShowYearCreditNote"
        Me.chkShowYearCreditNote.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearCreditNote.TabIndex = 127
        Me.chkShowYearCreditNote.UseVisualStyleBackColor = True
        '
        'txtStartNoIncomeEntry
        '
        Me.txtStartNoIncomeEntry.BackColor = System.Drawing.Color.White
        Me.txtStartNoIncomeEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoIncomeEntry.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoIncomeEntry.Location = New System.Drawing.Point(498, 169)
        Me.txtStartNoIncomeEntry.MaxLength = 1
        Me.txtStartNoIncomeEntry.Name = "txtStartNoIncomeEntry"
        Me.txtStartNoIncomeEntry.Required = False
        Me.txtStartNoIncomeEntry.ShowErrorIcon = True
        Me.txtStartNoIncomeEntry.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoIncomeEntry.TabIndex = 126
        Me.txtStartNoIncomeEntry.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoIncomeEntry.TextBox = ""
        Me.txtStartNoIncomeEntry.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoExpenceEntry
        '
        Me.txtStartNoExpenceEntry.BackColor = System.Drawing.Color.White
        Me.txtStartNoExpenceEntry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoExpenceEntry.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoExpenceEntry.Location = New System.Drawing.Point(498, 146)
        Me.txtStartNoExpenceEntry.MaxLength = 1
        Me.txtStartNoExpenceEntry.Name = "txtStartNoExpenceEntry"
        Me.txtStartNoExpenceEntry.Required = False
        Me.txtStartNoExpenceEntry.ShowErrorIcon = True
        Me.txtStartNoExpenceEntry.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoExpenceEntry.TabIndex = 125
        Me.txtStartNoExpenceEntry.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoExpenceEntry.TextBox = ""
        Me.txtStartNoExpenceEntry.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearIncomeEntry
        '
        Me.chkShowYearIncomeEntry.AutoSize = True
        Me.chkShowYearIncomeEntry.Location = New System.Drawing.Point(442, 172)
        Me.chkShowYearIncomeEntry.Name = "chkShowYearIncomeEntry"
        Me.chkShowYearIncomeEntry.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearIncomeEntry.TabIndex = 124
        Me.chkShowYearIncomeEntry.UseVisualStyleBackColor = True
        '
        'chkShowYearExpenceEntry
        '
        Me.chkShowYearExpenceEntry.AutoSize = True
        Me.chkShowYearExpenceEntry.Location = New System.Drawing.Point(442, 149)
        Me.chkShowYearExpenceEntry.Name = "chkShowYearExpenceEntry"
        Me.chkShowYearExpenceEntry.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearExpenceEntry.TabIndex = 123
        Me.chkShowYearExpenceEntry.UseVisualStyleBackColor = True
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label42.ForeColor = System.Drawing.Color.Black
        Me.Label42.Location = New System.Drawing.Point(498, 15)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(60, 13)
        Me.Label42.TabIndex = 122
        Me.Label42.Text = "Start No"
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label43.ForeColor = System.Drawing.Color.Black
        Me.Label43.Location = New System.Drawing.Point(412, 15)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(75, 13)
        Me.Label43.TabIndex = 121
        Me.Label43.Text = "Show Year"
        '
        'txtStartNoBankReceipt
        '
        Me.txtStartNoBankReceipt.BackColor = System.Drawing.Color.White
        Me.txtStartNoBankReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoBankReceipt.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoBankReceipt.Location = New System.Drawing.Point(498, 41)
        Me.txtStartNoBankReceipt.MaxLength = 1
        Me.txtStartNoBankReceipt.Name = "txtStartNoBankReceipt"
        Me.txtStartNoBankReceipt.Required = False
        Me.txtStartNoBankReceipt.ShowErrorIcon = True
        Me.txtStartNoBankReceipt.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoBankReceipt.TabIndex = 120
        Me.txtStartNoBankReceipt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoBankReceipt.TextBox = ""
        Me.txtStartNoBankReceipt.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoCashPayment
        '
        Me.txtStartNoCashPayment.BackColor = System.Drawing.Color.White
        Me.txtStartNoCashPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoCashPayment.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoCashPayment.Location = New System.Drawing.Point(498, 110)
        Me.txtStartNoCashPayment.MaxLength = 1
        Me.txtStartNoCashPayment.Name = "txtStartNoCashPayment"
        Me.txtStartNoCashPayment.Required = False
        Me.txtStartNoCashPayment.ShowErrorIcon = True
        Me.txtStartNoCashPayment.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoCashPayment.TabIndex = 119
        Me.txtStartNoCashPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoCashPayment.TextBox = ""
        Me.txtStartNoCashPayment.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoCashReceipt
        '
        Me.txtStartNoCashReceipt.BackColor = System.Drawing.Color.White
        Me.txtStartNoCashReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoCashReceipt.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoCashReceipt.Location = New System.Drawing.Point(498, 87)
        Me.txtStartNoCashReceipt.MaxLength = 1
        Me.txtStartNoCashReceipt.Name = "txtStartNoCashReceipt"
        Me.txtStartNoCashReceipt.Required = False
        Me.txtStartNoCashReceipt.ShowErrorIcon = True
        Me.txtStartNoCashReceipt.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoCashReceipt.TabIndex = 118
        Me.txtStartNoCashReceipt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoCashReceipt.TextBox = ""
        Me.txtStartNoCashReceipt.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoBankPayment
        '
        Me.txtStartNoBankPayment.BackColor = System.Drawing.Color.White
        Me.txtStartNoBankPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoBankPayment.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoBankPayment.Location = New System.Drawing.Point(498, 64)
        Me.txtStartNoBankPayment.MaxLength = 1
        Me.txtStartNoBankPayment.Name = "txtStartNoBankPayment"
        Me.txtStartNoBankPayment.Required = False
        Me.txtStartNoBankPayment.ShowErrorIcon = True
        Me.txtStartNoBankPayment.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoBankPayment.TabIndex = 117
        Me.txtStartNoBankPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoBankPayment.TextBox = ""
        Me.txtStartNoBankPayment.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearCashPayment
        '
        Me.chkShowYearCashPayment.AutoSize = True
        Me.chkShowYearCashPayment.Location = New System.Drawing.Point(442, 113)
        Me.chkShowYearCashPayment.Name = "chkShowYearCashPayment"
        Me.chkShowYearCashPayment.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearCashPayment.TabIndex = 116
        Me.chkShowYearCashPayment.UseVisualStyleBackColor = True
        '
        'chkShowYearCashReceipt
        '
        Me.chkShowYearCashReceipt.AutoSize = True
        Me.chkShowYearCashReceipt.Location = New System.Drawing.Point(442, 90)
        Me.chkShowYearCashReceipt.Name = "chkShowYearCashReceipt"
        Me.chkShowYearCashReceipt.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearCashReceipt.TabIndex = 115
        Me.chkShowYearCashReceipt.UseVisualStyleBackColor = True
        '
        'chkShowYearBankPayment
        '
        Me.chkShowYearBankPayment.AutoSize = True
        Me.chkShowYearBankPayment.Location = New System.Drawing.Point(442, 67)
        Me.chkShowYearBankPayment.Name = "chkShowYearBankPayment"
        Me.chkShowYearBankPayment.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearBankPayment.TabIndex = 114
        Me.chkShowYearBankPayment.UseVisualStyleBackColor = True
        '
        'chkShowYearBankReceipt
        '
        Me.chkShowYearBankReceipt.AutoSize = True
        Me.chkShowYearBankReceipt.Location = New System.Drawing.Point(442, 44)
        Me.chkShowYearBankReceipt.Name = "chkShowYearBankReceipt"
        Me.chkShowYearBankReceipt.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearBankReceipt.TabIndex = 113
        Me.chkShowYearBankReceipt.UseVisualStyleBackColor = True
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label34.Location = New System.Drawing.Point(6, 269)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(127, 13)
        Me.Label34.TabIndex = 110
        Me.Label34.Text = "JOURNAL VOUCHER"
        '
        'txtJVDigit
        '
        Me.txtJVDigit.BackColor = System.Drawing.Color.White
        Me.txtJVDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJVDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJVDigit.Location = New System.Drawing.Point(344, 265)
        Me.txtJVDigit.MaxLength = 1
        Me.txtJVDigit.Name = "txtJVDigit"
        Me.txtJVDigit.Required = False
        Me.txtJVDigit.ShowErrorIcon = True
        Me.txtJVDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtJVDigit.TabIndex = 109
        Me.txtJVDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJVDigit.TextBox = ""
        Me.txtJVDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtJVSufix
        '
        Me.txtJVSufix.BackColor = System.Drawing.Color.White
        Me.txtJVSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJVSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJVSufix.Location = New System.Drawing.Point(242, 265)
        Me.txtJVSufix.MaxLength = 10
        Me.txtJVSufix.Name = "txtJVSufix"
        Me.txtJVSufix.Required = False
        Me.txtJVSufix.ShowErrorIcon = True
        Me.txtJVSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtJVSufix.TabIndex = 108
        Me.txtJVSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJVSufix.TextBox = ""
        Me.txtJVSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtJVPrefix
        '
        Me.txtJVPrefix.BackColor = System.Drawing.Color.White
        Me.txtJVPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJVPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJVPrefix.Location = New System.Drawing.Point(140, 265)
        Me.txtJVPrefix.MaxLength = 10
        Me.txtJVPrefix.Name = "txtJVPrefix"
        Me.txtJVPrefix.Required = False
        Me.txtJVPrefix.ShowErrorIcon = True
        Me.txtJVPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtJVPrefix.TabIndex = 107
        Me.txtJVPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJVPrefix.TextBox = ""
        Me.txtJVPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.Location = New System.Drawing.Point(6, 173)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(102, 13)
        Me.Label3.TabIndex = 106
        Me.Label3.Text = "INCOME ENTRY"
        '
        'txtIncomeEntryDigit
        '
        Me.txtIncomeEntryDigit.BackColor = System.Drawing.Color.White
        Me.txtIncomeEntryDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIncomeEntryDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIncomeEntryDigit.Location = New System.Drawing.Point(344, 169)
        Me.txtIncomeEntryDigit.MaxLength = 1
        Me.txtIncomeEntryDigit.Name = "txtIncomeEntryDigit"
        Me.txtIncomeEntryDigit.Required = False
        Me.txtIncomeEntryDigit.ShowErrorIcon = True
        Me.txtIncomeEntryDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtIncomeEntryDigit.TabIndex = 105
        Me.txtIncomeEntryDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtIncomeEntryDigit.TextBox = ""
        Me.txtIncomeEntryDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtIncomeEntrySufix
        '
        Me.txtIncomeEntrySufix.BackColor = System.Drawing.Color.White
        Me.txtIncomeEntrySufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIncomeEntrySufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIncomeEntrySufix.Location = New System.Drawing.Point(242, 169)
        Me.txtIncomeEntrySufix.MaxLength = 10
        Me.txtIncomeEntrySufix.Name = "txtIncomeEntrySufix"
        Me.txtIncomeEntrySufix.Required = False
        Me.txtIncomeEntrySufix.ShowErrorIcon = True
        Me.txtIncomeEntrySufix.Size = New System.Drawing.Size(100, 20)
        Me.txtIncomeEntrySufix.TabIndex = 104
        Me.txtIncomeEntrySufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtIncomeEntrySufix.TextBox = ""
        Me.txtIncomeEntrySufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtIncomeEntryPrefix
        '
        Me.txtIncomeEntryPrefix.BackColor = System.Drawing.Color.White
        Me.txtIncomeEntryPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIncomeEntryPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtIncomeEntryPrefix.Location = New System.Drawing.Point(140, 169)
        Me.txtIncomeEntryPrefix.MaxLength = 10
        Me.txtIncomeEntryPrefix.Name = "txtIncomeEntryPrefix"
        Me.txtIncomeEntryPrefix.Required = False
        Me.txtIncomeEntryPrefix.ShowErrorIcon = True
        Me.txtIncomeEntryPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtIncomeEntryPrefix.TabIndex = 103
        Me.txtIncomeEntryPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtIncomeEntryPrefix.TextBox = ""
        Me.txtIncomeEntryPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(6, 150)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(109, 13)
        Me.Label1.TabIndex = 102
        Me.Label1.Text = "EXPENCE ENTRY"
        '
        'txtGeneralExpenceDigit
        '
        Me.txtGeneralExpenceDigit.BackColor = System.Drawing.Color.White
        Me.txtGeneralExpenceDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGeneralExpenceDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtGeneralExpenceDigit.Location = New System.Drawing.Point(344, 146)
        Me.txtGeneralExpenceDigit.MaxLength = 1
        Me.txtGeneralExpenceDigit.Name = "txtGeneralExpenceDigit"
        Me.txtGeneralExpenceDigit.Required = False
        Me.txtGeneralExpenceDigit.ShowErrorIcon = True
        Me.txtGeneralExpenceDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtGeneralExpenceDigit.TabIndex = 101
        Me.txtGeneralExpenceDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtGeneralExpenceDigit.TextBox = ""
        Me.txtGeneralExpenceDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtGeneralExpenceSufix
        '
        Me.txtGeneralExpenceSufix.BackColor = System.Drawing.Color.White
        Me.txtGeneralExpenceSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGeneralExpenceSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtGeneralExpenceSufix.Location = New System.Drawing.Point(242, 146)
        Me.txtGeneralExpenceSufix.MaxLength = 10
        Me.txtGeneralExpenceSufix.Name = "txtGeneralExpenceSufix"
        Me.txtGeneralExpenceSufix.Required = False
        Me.txtGeneralExpenceSufix.ShowErrorIcon = True
        Me.txtGeneralExpenceSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtGeneralExpenceSufix.TabIndex = 100
        Me.txtGeneralExpenceSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtGeneralExpenceSufix.TextBox = ""
        Me.txtGeneralExpenceSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtGeneralExpencePrefix
        '
        Me.txtGeneralExpencePrefix.BackColor = System.Drawing.Color.White
        Me.txtGeneralExpencePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtGeneralExpencePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtGeneralExpencePrefix.Location = New System.Drawing.Point(140, 146)
        Me.txtGeneralExpencePrefix.MaxLength = 10
        Me.txtGeneralExpencePrefix.Name = "txtGeneralExpencePrefix"
        Me.txtGeneralExpencePrefix.Required = False
        Me.txtGeneralExpencePrefix.ShowErrorIcon = True
        Me.txtGeneralExpencePrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtGeneralExpencePrefix.TabIndex = 99
        Me.txtGeneralExpencePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtGeneralExpencePrefix.TextBox = ""
        Me.txtGeneralExpencePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label24.Location = New System.Drawing.Point(6, 232)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(84, 13)
        Me.Label24.TabIndex = 98
        Me.Label24.Text = "DEBIT NOTE"
        '
        'txtDebitNoteDigit
        '
        Me.txtDebitNoteDigit.BackColor = System.Drawing.Color.White
        Me.txtDebitNoteDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitNoteDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtDebitNoteDigit.Location = New System.Drawing.Point(344, 228)
        Me.txtDebitNoteDigit.MaxLength = 1
        Me.txtDebitNoteDigit.Name = "txtDebitNoteDigit"
        Me.txtDebitNoteDigit.Required = False
        Me.txtDebitNoteDigit.ShowErrorIcon = True
        Me.txtDebitNoteDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtDebitNoteDigit.TabIndex = 97
        Me.txtDebitNoteDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtDebitNoteDigit.TextBox = ""
        Me.txtDebitNoteDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtDebitNoteSufix
        '
        Me.txtDebitNoteSufix.BackColor = System.Drawing.Color.White
        Me.txtDebitNoteSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitNoteSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtDebitNoteSufix.Location = New System.Drawing.Point(242, 228)
        Me.txtDebitNoteSufix.MaxLength = 10
        Me.txtDebitNoteSufix.Name = "txtDebitNoteSufix"
        Me.txtDebitNoteSufix.Required = False
        Me.txtDebitNoteSufix.ShowErrorIcon = True
        Me.txtDebitNoteSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtDebitNoteSufix.TabIndex = 96
        Me.txtDebitNoteSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtDebitNoteSufix.TextBox = ""
        Me.txtDebitNoteSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtDebitNotePrefix
        '
        Me.txtDebitNotePrefix.BackColor = System.Drawing.Color.White
        Me.txtDebitNotePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDebitNotePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtDebitNotePrefix.Location = New System.Drawing.Point(140, 228)
        Me.txtDebitNotePrefix.MaxLength = 10
        Me.txtDebitNotePrefix.Name = "txtDebitNotePrefix"
        Me.txtDebitNotePrefix.Required = False
        Me.txtDebitNotePrefix.ShowErrorIcon = True
        Me.txtDebitNotePrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtDebitNotePrefix.TabIndex = 95
        Me.txtDebitNotePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtDebitNotePrefix.TextBox = ""
        Me.txtDebitNotePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label29.Location = New System.Drawing.Point(6, 209)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(92, 13)
        Me.Label29.TabIndex = 94
        Me.Label29.Text = "CREDIT NOTE"
        '
        'txtCreditNoteDigit
        '
        Me.txtCreditNoteDigit.BackColor = System.Drawing.Color.White
        Me.txtCreditNoteDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditNoteDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCreditNoteDigit.Location = New System.Drawing.Point(344, 205)
        Me.txtCreditNoteDigit.MaxLength = 1
        Me.txtCreditNoteDigit.Name = "txtCreditNoteDigit"
        Me.txtCreditNoteDigit.Required = False
        Me.txtCreditNoteDigit.ShowErrorIcon = True
        Me.txtCreditNoteDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtCreditNoteDigit.TabIndex = 93
        Me.txtCreditNoteDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCreditNoteDigit.TextBox = ""
        Me.txtCreditNoteDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCreditNoteSufix
        '
        Me.txtCreditNoteSufix.BackColor = System.Drawing.Color.White
        Me.txtCreditNoteSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditNoteSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCreditNoteSufix.Location = New System.Drawing.Point(242, 205)
        Me.txtCreditNoteSufix.MaxLength = 10
        Me.txtCreditNoteSufix.Name = "txtCreditNoteSufix"
        Me.txtCreditNoteSufix.Required = False
        Me.txtCreditNoteSufix.ShowErrorIcon = True
        Me.txtCreditNoteSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtCreditNoteSufix.TabIndex = 92
        Me.txtCreditNoteSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCreditNoteSufix.TextBox = ""
        Me.txtCreditNoteSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCreditNotePrefix
        '
        Me.txtCreditNotePrefix.BackColor = System.Drawing.Color.White
        Me.txtCreditNotePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCreditNotePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCreditNotePrefix.Location = New System.Drawing.Point(140, 205)
        Me.txtCreditNotePrefix.MaxLength = 10
        Me.txtCreditNotePrefix.Name = "txtCreditNotePrefix"
        Me.txtCreditNotePrefix.Required = False
        Me.txtCreditNotePrefix.ShowErrorIcon = True
        Me.txtCreditNotePrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtCreditNotePrefix.TabIndex = 91
        Me.txtCreditNotePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCreditNotePrefix.TextBox = ""
        Me.txtCreditNotePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(355, 15)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(37, 13)
        Me.Label20.TabIndex = 90
        Me.Label20.Text = "Digit"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(269, 15)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(45, 13)
        Me.Label21.TabIndex = 89
        Me.Label21.Text = "Suffix"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label22.ForeColor = System.Drawing.Color.Black
        Me.Label22.Location = New System.Drawing.Point(167, 15)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(46, 13)
        Me.Label22.TabIndex = 88
        Me.Label22.Text = "Prefix"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.Location = New System.Drawing.Point(6, 114)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(105, 13)
        Me.Label12.TabIndex = 52
        Me.Label12.Text = "CASH PAYMENT"
        '
        'txtCashPaymentDigit
        '
        Me.txtCashPaymentDigit.BackColor = System.Drawing.Color.White
        Me.txtCashPaymentDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashPaymentDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCashPaymentDigit.Location = New System.Drawing.Point(344, 110)
        Me.txtCashPaymentDigit.MaxLength = 1
        Me.txtCashPaymentDigit.Name = "txtCashPaymentDigit"
        Me.txtCashPaymentDigit.Required = False
        Me.txtCashPaymentDigit.ShowErrorIcon = True
        Me.txtCashPaymentDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtCashPaymentDigit.TabIndex = 51
        Me.txtCashPaymentDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCashPaymentDigit.TextBox = ""
        Me.txtCashPaymentDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCashPaymentSuffix
        '
        Me.txtCashPaymentSuffix.BackColor = System.Drawing.Color.White
        Me.txtCashPaymentSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashPaymentSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCashPaymentSuffix.Location = New System.Drawing.Point(242, 110)
        Me.txtCashPaymentSuffix.MaxLength = 10
        Me.txtCashPaymentSuffix.Name = "txtCashPaymentSuffix"
        Me.txtCashPaymentSuffix.Required = False
        Me.txtCashPaymentSuffix.ShowErrorIcon = True
        Me.txtCashPaymentSuffix.Size = New System.Drawing.Size(100, 20)
        Me.txtCashPaymentSuffix.TabIndex = 50
        Me.txtCashPaymentSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCashPaymentSuffix.TextBox = ""
        Me.txtCashPaymentSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCashPaymentPrefix
        '
        Me.txtCashPaymentPrefix.BackColor = System.Drawing.Color.White
        Me.txtCashPaymentPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashPaymentPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCashPaymentPrefix.Location = New System.Drawing.Point(140, 110)
        Me.txtCashPaymentPrefix.MaxLength = 10
        Me.txtCashPaymentPrefix.Name = "txtCashPaymentPrefix"
        Me.txtCashPaymentPrefix.Required = False
        Me.txtCashPaymentPrefix.ShowErrorIcon = True
        Me.txtCashPaymentPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtCashPaymentPrefix.TabIndex = 49
        Me.txtCashPaymentPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCashPaymentPrefix.TextBox = ""
        Me.txtCashPaymentPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(6, 91)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(99, 13)
        Me.Label11.TabIndex = 48
        Me.Label11.Text = "CASH RECEIPT"
        '
        'txtCashReceiptDigit
        '
        Me.txtCashReceiptDigit.BackColor = System.Drawing.Color.White
        Me.txtCashReceiptDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashReceiptDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCashReceiptDigit.Location = New System.Drawing.Point(344, 87)
        Me.txtCashReceiptDigit.MaxLength = 1
        Me.txtCashReceiptDigit.Name = "txtCashReceiptDigit"
        Me.txtCashReceiptDigit.Required = False
        Me.txtCashReceiptDigit.ShowErrorIcon = True
        Me.txtCashReceiptDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtCashReceiptDigit.TabIndex = 47
        Me.txtCashReceiptDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCashReceiptDigit.TextBox = ""
        Me.txtCashReceiptDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCashReceiptSuffix
        '
        Me.txtCashReceiptSuffix.BackColor = System.Drawing.Color.White
        Me.txtCashReceiptSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashReceiptSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCashReceiptSuffix.Location = New System.Drawing.Point(242, 87)
        Me.txtCashReceiptSuffix.MaxLength = 10
        Me.txtCashReceiptSuffix.Name = "txtCashReceiptSuffix"
        Me.txtCashReceiptSuffix.Required = False
        Me.txtCashReceiptSuffix.ShowErrorIcon = True
        Me.txtCashReceiptSuffix.Size = New System.Drawing.Size(100, 20)
        Me.txtCashReceiptSuffix.TabIndex = 46
        Me.txtCashReceiptSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCashReceiptSuffix.TextBox = ""
        Me.txtCashReceiptSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCashReceiptPrefix
        '
        Me.txtCashReceiptPrefix.BackColor = System.Drawing.Color.White
        Me.txtCashReceiptPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashReceiptPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCashReceiptPrefix.Location = New System.Drawing.Point(140, 87)
        Me.txtCashReceiptPrefix.MaxLength = 10
        Me.txtCashReceiptPrefix.Name = "txtCashReceiptPrefix"
        Me.txtCashReceiptPrefix.Required = False
        Me.txtCashReceiptPrefix.ShowErrorIcon = True
        Me.txtCashReceiptPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtCashReceiptPrefix.TabIndex = 45
        Me.txtCashReceiptPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCashReceiptPrefix.TextBox = ""
        Me.txtCashReceiptPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.Location = New System.Drawing.Point(6, 68)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(105, 13)
        Me.Label10.TabIndex = 44
        Me.Label10.Text = "BANK PAYMENT"
        '
        'txtBankPaymentDigit
        '
        Me.txtBankPaymentDigit.BackColor = System.Drawing.Color.White
        Me.txtBankPaymentDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankPaymentDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtBankPaymentDigit.Location = New System.Drawing.Point(344, 64)
        Me.txtBankPaymentDigit.MaxLength = 1
        Me.txtBankPaymentDigit.Name = "txtBankPaymentDigit"
        Me.txtBankPaymentDigit.Required = False
        Me.txtBankPaymentDigit.ShowErrorIcon = True
        Me.txtBankPaymentDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtBankPaymentDigit.TabIndex = 43
        Me.txtBankPaymentDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtBankPaymentDigit.TextBox = ""
        Me.txtBankPaymentDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtBankPaymentSuffix
        '
        Me.txtBankPaymentSuffix.BackColor = System.Drawing.Color.White
        Me.txtBankPaymentSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankPaymentSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtBankPaymentSuffix.Location = New System.Drawing.Point(242, 64)
        Me.txtBankPaymentSuffix.MaxLength = 10
        Me.txtBankPaymentSuffix.Name = "txtBankPaymentSuffix"
        Me.txtBankPaymentSuffix.Required = False
        Me.txtBankPaymentSuffix.ShowErrorIcon = True
        Me.txtBankPaymentSuffix.Size = New System.Drawing.Size(100, 20)
        Me.txtBankPaymentSuffix.TabIndex = 42
        Me.txtBankPaymentSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtBankPaymentSuffix.TextBox = ""
        Me.txtBankPaymentSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBankPaymentPrefix
        '
        Me.txtBankPaymentPrefix.BackColor = System.Drawing.Color.White
        Me.txtBankPaymentPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankPaymentPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtBankPaymentPrefix.Location = New System.Drawing.Point(140, 64)
        Me.txtBankPaymentPrefix.MaxLength = 10
        Me.txtBankPaymentPrefix.Name = "txtBankPaymentPrefix"
        Me.txtBankPaymentPrefix.Required = False
        Me.txtBankPaymentPrefix.ShowErrorIcon = True
        Me.txtBankPaymentPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtBankPaymentPrefix.TabIndex = 41
        Me.txtBankPaymentPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtBankPaymentPrefix.TextBox = ""
        Me.txtBankPaymentPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.Location = New System.Drawing.Point(6, 45)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(99, 13)
        Me.Label9.TabIndex = 40
        Me.Label9.Text = "BANK RECEIPT"
        '
        'txtBankReceiptDigit
        '
        Me.txtBankReceiptDigit.BackColor = System.Drawing.Color.White
        Me.txtBankReceiptDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankReceiptDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtBankReceiptDigit.Location = New System.Drawing.Point(344, 41)
        Me.txtBankReceiptDigit.MaxLength = 1
        Me.txtBankReceiptDigit.Name = "txtBankReceiptDigit"
        Me.txtBankReceiptDigit.Required = False
        Me.txtBankReceiptDigit.ShowErrorIcon = True
        Me.txtBankReceiptDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtBankReceiptDigit.TabIndex = 39
        Me.txtBankReceiptDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtBankReceiptDigit.TextBox = ""
        Me.txtBankReceiptDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtBankReceiptSuffix
        '
        Me.txtBankReceiptSuffix.BackColor = System.Drawing.Color.White
        Me.txtBankReceiptSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankReceiptSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtBankReceiptSuffix.Location = New System.Drawing.Point(242, 41)
        Me.txtBankReceiptSuffix.MaxLength = 10
        Me.txtBankReceiptSuffix.Name = "txtBankReceiptSuffix"
        Me.txtBankReceiptSuffix.Required = False
        Me.txtBankReceiptSuffix.ShowErrorIcon = True
        Me.txtBankReceiptSuffix.Size = New System.Drawing.Size(100, 20)
        Me.txtBankReceiptSuffix.TabIndex = 38
        Me.txtBankReceiptSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtBankReceiptSuffix.TextBox = ""
        Me.txtBankReceiptSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBankReceiptPrefix
        '
        Me.txtBankReceiptPrefix.BackColor = System.Drawing.Color.White
        Me.txtBankReceiptPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBankReceiptPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtBankReceiptPrefix.Location = New System.Drawing.Point(140, 41)
        Me.txtBankReceiptPrefix.MaxLength = 10
        Me.txtBankReceiptPrefix.Name = "txtBankReceiptPrefix"
        Me.txtBankReceiptPrefix.Required = False
        Me.txtBankReceiptPrefix.ShowErrorIcon = True
        Me.txtBankReceiptPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtBankReceiptPrefix.TabIndex = 37
        Me.txtBankReceiptPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtBankReceiptPrefix.TextBox = ""
        Me.txtBankReceiptPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'tabProduction
        '
        Me.tabProduction.Controls.Add(Me.Panel1)
        Me.tabProduction.Location = New System.Drawing.Point(4, 22)
        Me.tabProduction.Name = "tabProduction"
        Me.tabProduction.Size = New System.Drawing.Size(581, 417)
        Me.tabProduction.TabIndex = 4
        Me.tabProduction.Text = "Production"
        Me.tabProduction.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtStartNoJobOrder)
        Me.Panel1.Controls.Add(Me.chkShowYearJobOrder)
        Me.Panel1.Controls.Add(Me.Label52)
        Me.Panel1.Controls.Add(Me.txtJobOrderDigit)
        Me.Panel1.Controls.Add(Me.txtJobOrderSufix)
        Me.Panel1.Controls.Add(Me.txtJobOrderPrefix)
        Me.Panel1.Controls.Add(Me.Label44)
        Me.Panel1.Controls.Add(Me.Label45)
        Me.Panel1.Controls.Add(Me.txtStartNoJobOut)
        Me.Panel1.Controls.Add(Me.txtStartNoJobIn)
        Me.Panel1.Controls.Add(Me.chkShowYearJobIn)
        Me.Panel1.Controls.Add(Me.chkShowYearJobOut)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label32)
        Me.Panel1.Controls.Add(Me.Label33)
        Me.Panel1.Controls.Add(Me.Label36)
        Me.Panel1.Controls.Add(Me.txtJobWorkInDigit)
        Me.Panel1.Controls.Add(Me.txtJobWorkInSufix)
        Me.Panel1.Controls.Add(Me.txtJobWorkInPrefix)
        Me.Panel1.Controls.Add(Me.Label37)
        Me.Panel1.Controls.Add(Me.txtJobWorkOutDigit)
        Me.Panel1.Controls.Add(Me.txtJobWorkOutSufix)
        Me.Panel1.Controls.Add(Me.txtJobWorkOutPrefix)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(581, 417)
        Me.Panel1.TabIndex = 3
        '
        'txtStartNoJobOrder
        '
        Me.txtStartNoJobOrder.BackColor = System.Drawing.Color.White
        Me.txtStartNoJobOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoJobOrder.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoJobOrder.Location = New System.Drawing.Point(467, 103)
        Me.txtStartNoJobOrder.MaxLength = 1
        Me.txtStartNoJobOrder.Name = "txtStartNoJobOrder"
        Me.txtStartNoJobOrder.Required = False
        Me.txtStartNoJobOrder.ShowErrorIcon = True
        Me.txtStartNoJobOrder.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoJobOrder.TabIndex = 124
        Me.txtStartNoJobOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoJobOrder.TextBox = ""
        Me.txtStartNoJobOrder.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearJobOrder
        '
        Me.chkShowYearJobOrder.AutoSize = True
        Me.chkShowYearJobOrder.Location = New System.Drawing.Point(418, 106)
        Me.chkShowYearJobOrder.Name = "chkShowYearJobOrder"
        Me.chkShowYearJobOrder.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearJobOrder.TabIndex = 123
        Me.chkShowYearJobOrder.UseVisualStyleBackColor = True
        '
        'Label52
        '
        Me.Label52.AutoSize = True
        Me.Label52.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label52.Location = New System.Drawing.Point(8, 107)
        Me.Label52.Name = "Label52"
        Me.Label52.Size = New System.Drawing.Size(76, 13)
        Me.Label52.TabIndex = 122
        Me.Label52.Text = "JOB ORDER"
        '
        'txtJobOrderDigit
        '
        Me.txtJobOrderDigit.BackColor = System.Drawing.Color.White
        Me.txtJobOrderDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobOrderDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobOrderDigit.Location = New System.Drawing.Point(322, 103)
        Me.txtJobOrderDigit.MaxLength = 1
        Me.txtJobOrderDigit.Name = "txtJobOrderDigit"
        Me.txtJobOrderDigit.Required = False
        Me.txtJobOrderDigit.ShowErrorIcon = True
        Me.txtJobOrderDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtJobOrderDigit.TabIndex = 121
        Me.txtJobOrderDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobOrderDigit.TextBox = ""
        Me.txtJobOrderDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtJobOrderSufix
        '
        Me.txtJobOrderSufix.BackColor = System.Drawing.Color.White
        Me.txtJobOrderSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobOrderSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobOrderSufix.Location = New System.Drawing.Point(220, 103)
        Me.txtJobOrderSufix.MaxLength = 10
        Me.txtJobOrderSufix.Name = "txtJobOrderSufix"
        Me.txtJobOrderSufix.Required = False
        Me.txtJobOrderSufix.ShowErrorIcon = True
        Me.txtJobOrderSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtJobOrderSufix.TabIndex = 120
        Me.txtJobOrderSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobOrderSufix.TextBox = ""
        Me.txtJobOrderSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtJobOrderPrefix
        '
        Me.txtJobOrderPrefix.BackColor = System.Drawing.Color.White
        Me.txtJobOrderPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobOrderPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobOrderPrefix.Location = New System.Drawing.Point(118, 103)
        Me.txtJobOrderPrefix.MaxLength = 10
        Me.txtJobOrderPrefix.Name = "txtJobOrderPrefix"
        Me.txtJobOrderPrefix.Required = False
        Me.txtJobOrderPrefix.ShowErrorIcon = True
        Me.txtJobOrderPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtJobOrderPrefix.TabIndex = 119
        Me.txtJobOrderPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobOrderPrefix.TextBox = ""
        Me.txtJobOrderPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label44.ForeColor = System.Drawing.Color.Black
        Me.Label44.Location = New System.Drawing.Point(467, 10)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(60, 13)
        Me.Label44.TabIndex = 118
        Me.Label44.Text = "Start No"
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label45.ForeColor = System.Drawing.Color.Black
        Me.Label45.Location = New System.Drawing.Point(388, 10)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(75, 13)
        Me.Label45.TabIndex = 117
        Me.Label45.Text = "Show Year"
        '
        'txtStartNoJobOut
        '
        Me.txtStartNoJobOut.BackColor = System.Drawing.Color.White
        Me.txtStartNoJobOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoJobOut.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoJobOut.Location = New System.Drawing.Point(467, 36)
        Me.txtStartNoJobOut.MaxLength = 1
        Me.txtStartNoJobOut.Name = "txtStartNoJobOut"
        Me.txtStartNoJobOut.Required = False
        Me.txtStartNoJobOut.ShowErrorIcon = True
        Me.txtStartNoJobOut.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoJobOut.TabIndex = 116
        Me.txtStartNoJobOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoJobOut.TextBox = ""
        Me.txtStartNoJobOut.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtStartNoJobIn
        '
        Me.txtStartNoJobIn.BackColor = System.Drawing.Color.White
        Me.txtStartNoJobIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoJobIn.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoJobIn.Location = New System.Drawing.Point(467, 59)
        Me.txtStartNoJobIn.MaxLength = 1
        Me.txtStartNoJobIn.Name = "txtStartNoJobIn"
        Me.txtStartNoJobIn.Required = False
        Me.txtStartNoJobIn.ShowErrorIcon = True
        Me.txtStartNoJobIn.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoJobIn.TabIndex = 115
        Me.txtStartNoJobIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoJobIn.TextBox = ""
        Me.txtStartNoJobIn.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearJobIn
        '
        Me.chkShowYearJobIn.AutoSize = True
        Me.chkShowYearJobIn.Location = New System.Drawing.Point(418, 62)
        Me.chkShowYearJobIn.Name = "chkShowYearJobIn"
        Me.chkShowYearJobIn.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearJobIn.TabIndex = 114
        Me.chkShowYearJobIn.UseVisualStyleBackColor = True
        '
        'chkShowYearJobOut
        '
        Me.chkShowYearJobOut.AutoSize = True
        Me.chkShowYearJobOut.Location = New System.Drawing.Point(418, 39)
        Me.chkShowYearJobOut.Name = "chkShowYearJobOut"
        Me.chkShowYearJobOut.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearJobOut.TabIndex = 113
        Me.chkShowYearJobOut.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(334, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(37, 13)
        Me.Label4.TabIndex = 90
        Me.Label4.Text = "Digit"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label32.ForeColor = System.Drawing.Color.Black
        Me.Label32.Location = New System.Drawing.Point(248, 10)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(45, 13)
        Me.Label32.TabIndex = 89
        Me.Label32.Text = "Suffix"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label33.ForeColor = System.Drawing.Color.Black
        Me.Label33.Location = New System.Drawing.Point(145, 10)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(46, 13)
        Me.Label33.TabIndex = 88
        Me.Label33.Text = "Prefix"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label36.Location = New System.Drawing.Point(8, 63)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(90, 13)
        Me.Label36.TabIndex = 44
        Me.Label36.Text = "JOB WORK IN"
        '
        'txtJobWorkInDigit
        '
        Me.txtJobWorkInDigit.BackColor = System.Drawing.Color.White
        Me.txtJobWorkInDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobWorkInDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobWorkInDigit.Location = New System.Drawing.Point(322, 59)
        Me.txtJobWorkInDigit.MaxLength = 1
        Me.txtJobWorkInDigit.Name = "txtJobWorkInDigit"
        Me.txtJobWorkInDigit.Required = False
        Me.txtJobWorkInDigit.ShowErrorIcon = True
        Me.txtJobWorkInDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtJobWorkInDigit.TabIndex = 43
        Me.txtJobWorkInDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobWorkInDigit.TextBox = ""
        Me.txtJobWorkInDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtJobWorkInSufix
        '
        Me.txtJobWorkInSufix.BackColor = System.Drawing.Color.White
        Me.txtJobWorkInSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobWorkInSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobWorkInSufix.Location = New System.Drawing.Point(220, 59)
        Me.txtJobWorkInSufix.MaxLength = 10
        Me.txtJobWorkInSufix.Name = "txtJobWorkInSufix"
        Me.txtJobWorkInSufix.Required = False
        Me.txtJobWorkInSufix.ShowErrorIcon = True
        Me.txtJobWorkInSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtJobWorkInSufix.TabIndex = 42
        Me.txtJobWorkInSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobWorkInSufix.TextBox = ""
        Me.txtJobWorkInSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtJobWorkInPrefix
        '
        Me.txtJobWorkInPrefix.BackColor = System.Drawing.Color.White
        Me.txtJobWorkInPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobWorkInPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobWorkInPrefix.Location = New System.Drawing.Point(118, 59)
        Me.txtJobWorkInPrefix.MaxLength = 10
        Me.txtJobWorkInPrefix.Name = "txtJobWorkInPrefix"
        Me.txtJobWorkInPrefix.Required = False
        Me.txtJobWorkInPrefix.ShowErrorIcon = True
        Me.txtJobWorkInPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtJobWorkInPrefix.TabIndex = 41
        Me.txtJobWorkInPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobWorkInPrefix.TextBox = ""
        Me.txtJobWorkInPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label37.Location = New System.Drawing.Point(8, 40)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(101, 13)
        Me.Label37.TabIndex = 40
        Me.Label37.Text = "JOB WORK OUT"
        '
        'txtJobWorkOutDigit
        '
        Me.txtJobWorkOutDigit.BackColor = System.Drawing.Color.White
        Me.txtJobWorkOutDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobWorkOutDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobWorkOutDigit.Location = New System.Drawing.Point(322, 36)
        Me.txtJobWorkOutDigit.MaxLength = 1
        Me.txtJobWorkOutDigit.Name = "txtJobWorkOutDigit"
        Me.txtJobWorkOutDigit.Required = False
        Me.txtJobWorkOutDigit.ShowErrorIcon = True
        Me.txtJobWorkOutDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtJobWorkOutDigit.TabIndex = 39
        Me.txtJobWorkOutDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobWorkOutDigit.TextBox = ""
        Me.txtJobWorkOutDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtJobWorkOutSufix
        '
        Me.txtJobWorkOutSufix.BackColor = System.Drawing.Color.White
        Me.txtJobWorkOutSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobWorkOutSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobWorkOutSufix.Location = New System.Drawing.Point(220, 36)
        Me.txtJobWorkOutSufix.MaxLength = 10
        Me.txtJobWorkOutSufix.Name = "txtJobWorkOutSufix"
        Me.txtJobWorkOutSufix.Required = False
        Me.txtJobWorkOutSufix.ShowErrorIcon = True
        Me.txtJobWorkOutSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtJobWorkOutSufix.TabIndex = 38
        Me.txtJobWorkOutSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobWorkOutSufix.TextBox = ""
        Me.txtJobWorkOutSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtJobWorkOutPrefix
        '
        Me.txtJobWorkOutPrefix.BackColor = System.Drawing.Color.White
        Me.txtJobWorkOutPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJobWorkOutPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtJobWorkOutPrefix.Location = New System.Drawing.Point(118, 36)
        Me.txtJobWorkOutPrefix.MaxLength = 10
        Me.txtJobWorkOutPrefix.Name = "txtJobWorkOutPrefix"
        Me.txtJobWorkOutPrefix.Required = False
        Me.txtJobWorkOutPrefix.ShowErrorIcon = True
        Me.txtJobWorkOutPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtJobWorkOutPrefix.TabIndex = 37
        Me.txtJobWorkOutPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtJobWorkOutPrefix.TextBox = ""
        Me.txtJobWorkOutPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'tabPayroll
        '
        Me.tabPayroll.BackColor = System.Drawing.Color.LightGray
        Me.tabPayroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tabPayroll.Controls.Add(Me.txtStartNoEmploye)
        Me.tabPayroll.Controls.Add(Me.chkShowEmp)
        Me.tabPayroll.Controls.Add(Me.Label62)
        Me.tabPayroll.Controls.Add(Me.txtEmployeeDigit)
        Me.tabPayroll.Controls.Add(Me.txtEmployeeSuffix)
        Me.tabPayroll.Controls.Add(Me.txtEmployeePrefix)
        Me.tabPayroll.Controls.Add(Me.txtStartNoAdvance)
        Me.tabPayroll.Controls.Add(Me.chkShowAdvance)
        Me.tabPayroll.Controls.Add(Me.Label61)
        Me.tabPayroll.Controls.Add(Me.txtAdvanceDigit)
        Me.tabPayroll.Controls.Add(Me.txtAdvanceSuffix)
        Me.tabPayroll.Controls.Add(Me.txtAdvancePrefix)
        Me.tabPayroll.Controls.Add(Me.txtStartNoLoan)
        Me.tabPayroll.Controls.Add(Me.chkShowYearLoan)
        Me.tabPayroll.Controls.Add(Me.Label60)
        Me.tabPayroll.Controls.Add(Me.txtLoanDigit)
        Me.tabPayroll.Controls.Add(Me.txtLoanSufix)
        Me.tabPayroll.Controls.Add(Me.txtLoanPrefix)
        Me.tabPayroll.Controls.Add(Me.Label46)
        Me.tabPayroll.Controls.Add(Me.Label47)
        Me.tabPayroll.Controls.Add(Me.txtStartNoSalary)
        Me.tabPayroll.Controls.Add(Me.chkShowYearSalary)
        Me.tabPayroll.Controls.Add(Me.Label48)
        Me.tabPayroll.Controls.Add(Me.Label49)
        Me.tabPayroll.Controls.Add(Me.Label50)
        Me.tabPayroll.Controls.Add(Me.Label51)
        Me.tabPayroll.Controls.Add(Me.txtSalaryDigit)
        Me.tabPayroll.Controls.Add(Me.txtSalarySufix)
        Me.tabPayroll.Controls.Add(Me.txtSalaryPrefix)
        Me.tabPayroll.Location = New System.Drawing.Point(4, 22)
        Me.tabPayroll.Name = "tabPayroll"
        Me.tabPayroll.Size = New System.Drawing.Size(581, 417)
        Me.tabPayroll.TabIndex = 5
        Me.tabPayroll.Text = "Payroll"
        '
        'txtStartNoEmploye
        '
        Me.txtStartNoEmploye.BackColor = System.Drawing.Color.White
        Me.txtStartNoEmploye.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoEmploye.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoEmploye.Location = New System.Drawing.Point(494, 121)
        Me.txtStartNoEmploye.MaxLength = 1
        Me.txtStartNoEmploye.Name = "txtStartNoEmploye"
        Me.txtStartNoEmploye.Required = False
        Me.txtStartNoEmploye.ShowErrorIcon = True
        Me.txtStartNoEmploye.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoEmploye.TabIndex = 147
        Me.txtStartNoEmploye.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoEmploye.TextBox = ""
        Me.txtStartNoEmploye.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowEmp
        '
        Me.chkShowEmp.AutoSize = True
        Me.chkShowEmp.Location = New System.Drawing.Point(445, 124)
        Me.chkShowEmp.Name = "chkShowEmp"
        Me.chkShowEmp.Size = New System.Drawing.Size(15, 14)
        Me.chkShowEmp.TabIndex = 146
        Me.chkShowEmp.UseVisualStyleBackColor = True
        '
        'Label62
        '
        Me.Label62.AutoSize = True
        Me.Label62.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label62.Location = New System.Drawing.Point(7, 125)
        Me.Label62.Name = "Label62"
        Me.Label62.Size = New System.Drawing.Size(73, 13)
        Me.Label62.TabIndex = 145
        Me.Label62.Text = "EMPLOYEE"
        '
        'txtEmployeeDigit
        '
        Me.txtEmployeeDigit.BackColor = System.Drawing.Color.White
        Me.txtEmployeeDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmployeeDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtEmployeeDigit.Location = New System.Drawing.Point(349, 121)
        Me.txtEmployeeDigit.MaxLength = 1
        Me.txtEmployeeDigit.Name = "txtEmployeeDigit"
        Me.txtEmployeeDigit.Required = False
        Me.txtEmployeeDigit.ShowErrorIcon = True
        Me.txtEmployeeDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtEmployeeDigit.TabIndex = 144
        Me.txtEmployeeDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEmployeeDigit.TextBox = ""
        Me.txtEmployeeDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtEmployeeSuffix
        '
        Me.txtEmployeeSuffix.BackColor = System.Drawing.Color.White
        Me.txtEmployeeSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmployeeSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtEmployeeSuffix.Location = New System.Drawing.Point(247, 121)
        Me.txtEmployeeSuffix.MaxLength = 10
        Me.txtEmployeeSuffix.Name = "txtEmployeeSuffix"
        Me.txtEmployeeSuffix.Required = False
        Me.txtEmployeeSuffix.ShowErrorIcon = True
        Me.txtEmployeeSuffix.Size = New System.Drawing.Size(100, 20)
        Me.txtEmployeeSuffix.TabIndex = 143
        Me.txtEmployeeSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEmployeeSuffix.TextBox = ""
        Me.txtEmployeeSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtEmployeePrefix
        '
        Me.txtEmployeePrefix.BackColor = System.Drawing.Color.White
        Me.txtEmployeePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmployeePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtEmployeePrefix.Location = New System.Drawing.Point(145, 121)
        Me.txtEmployeePrefix.MaxLength = 10
        Me.txtEmployeePrefix.Name = "txtEmployeePrefix"
        Me.txtEmployeePrefix.Required = False
        Me.txtEmployeePrefix.ShowErrorIcon = True
        Me.txtEmployeePrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtEmployeePrefix.TabIndex = 142
        Me.txtEmployeePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtEmployeePrefix.TextBox = ""
        Me.txtEmployeePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStartNoAdvance
        '
        Me.txtStartNoAdvance.BackColor = System.Drawing.Color.White
        Me.txtStartNoAdvance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoAdvance.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoAdvance.Location = New System.Drawing.Point(494, 95)
        Me.txtStartNoAdvance.MaxLength = 1
        Me.txtStartNoAdvance.Name = "txtStartNoAdvance"
        Me.txtStartNoAdvance.Required = False
        Me.txtStartNoAdvance.ShowErrorIcon = True
        Me.txtStartNoAdvance.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoAdvance.TabIndex = 141
        Me.txtStartNoAdvance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoAdvance.TextBox = ""
        Me.txtStartNoAdvance.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowAdvance
        '
        Me.chkShowAdvance.AutoSize = True
        Me.chkShowAdvance.Location = New System.Drawing.Point(445, 98)
        Me.chkShowAdvance.Name = "chkShowAdvance"
        Me.chkShowAdvance.Size = New System.Drawing.Size(15, 14)
        Me.chkShowAdvance.TabIndex = 140
        Me.chkShowAdvance.UseVisualStyleBackColor = True
        '
        'Label61
        '
        Me.Label61.AutoSize = True
        Me.Label61.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label61.Location = New System.Drawing.Point(7, 99)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(131, 13)
        Me.Label61.TabIndex = 139
        Me.Label61.Text = "ADVANCE PAYMENT"
        '
        'txtAdvanceDigit
        '
        Me.txtAdvanceDigit.BackColor = System.Drawing.Color.White
        Me.txtAdvanceDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdvanceDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtAdvanceDigit.Location = New System.Drawing.Point(349, 95)
        Me.txtAdvanceDigit.MaxLength = 1
        Me.txtAdvanceDigit.Name = "txtAdvanceDigit"
        Me.txtAdvanceDigit.Required = False
        Me.txtAdvanceDigit.ShowErrorIcon = True
        Me.txtAdvanceDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtAdvanceDigit.TabIndex = 138
        Me.txtAdvanceDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAdvanceDigit.TextBox = ""
        Me.txtAdvanceDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtAdvanceSuffix
        '
        Me.txtAdvanceSuffix.BackColor = System.Drawing.Color.White
        Me.txtAdvanceSuffix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdvanceSuffix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtAdvanceSuffix.Location = New System.Drawing.Point(247, 95)
        Me.txtAdvanceSuffix.MaxLength = 10
        Me.txtAdvanceSuffix.Name = "txtAdvanceSuffix"
        Me.txtAdvanceSuffix.Required = False
        Me.txtAdvanceSuffix.ShowErrorIcon = True
        Me.txtAdvanceSuffix.Size = New System.Drawing.Size(100, 20)
        Me.txtAdvanceSuffix.TabIndex = 137
        Me.txtAdvanceSuffix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAdvanceSuffix.TextBox = ""
        Me.txtAdvanceSuffix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAdvancePrefix
        '
        Me.txtAdvancePrefix.BackColor = System.Drawing.Color.White
        Me.txtAdvancePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdvancePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtAdvancePrefix.Location = New System.Drawing.Point(145, 95)
        Me.txtAdvancePrefix.MaxLength = 10
        Me.txtAdvancePrefix.Name = "txtAdvancePrefix"
        Me.txtAdvancePrefix.Required = False
        Me.txtAdvancePrefix.ShowErrorIcon = True
        Me.txtAdvancePrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtAdvancePrefix.TabIndex = 136
        Me.txtAdvancePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtAdvancePrefix.TextBox = ""
        Me.txtAdvancePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStartNoLoan
        '
        Me.txtStartNoLoan.BackColor = System.Drawing.Color.White
        Me.txtStartNoLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoLoan.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoLoan.Location = New System.Drawing.Point(494, 69)
        Me.txtStartNoLoan.MaxLength = 1
        Me.txtStartNoLoan.Name = "txtStartNoLoan"
        Me.txtStartNoLoan.Required = False
        Me.txtStartNoLoan.ShowErrorIcon = True
        Me.txtStartNoLoan.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoLoan.TabIndex = 135
        Me.txtStartNoLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoLoan.TextBox = ""
        Me.txtStartNoLoan.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearLoan
        '
        Me.chkShowYearLoan.AutoSize = True
        Me.chkShowYearLoan.Location = New System.Drawing.Point(445, 72)
        Me.chkShowYearLoan.Name = "chkShowYearLoan"
        Me.chkShowYearLoan.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearLoan.TabIndex = 134
        Me.chkShowYearLoan.UseVisualStyleBackColor = True
        '
        'Label60
        '
        Me.Label60.AutoSize = True
        Me.Label60.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label60.Location = New System.Drawing.Point(7, 73)
        Me.Label60.Name = "Label60"
        Me.Label60.Size = New System.Drawing.Size(41, 13)
        Me.Label60.TabIndex = 133
        Me.Label60.Text = "LOAN"
        '
        'txtLoanDigit
        '
        Me.txtLoanDigit.BackColor = System.Drawing.Color.White
        Me.txtLoanDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLoanDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtLoanDigit.Location = New System.Drawing.Point(349, 69)
        Me.txtLoanDigit.MaxLength = 1
        Me.txtLoanDigit.Name = "txtLoanDigit"
        Me.txtLoanDigit.Required = False
        Me.txtLoanDigit.ShowErrorIcon = True
        Me.txtLoanDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtLoanDigit.TabIndex = 132
        Me.txtLoanDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtLoanDigit.TextBox = ""
        Me.txtLoanDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtLoanSufix
        '
        Me.txtLoanSufix.BackColor = System.Drawing.Color.White
        Me.txtLoanSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLoanSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtLoanSufix.Location = New System.Drawing.Point(247, 69)
        Me.txtLoanSufix.MaxLength = 10
        Me.txtLoanSufix.Name = "txtLoanSufix"
        Me.txtLoanSufix.Required = False
        Me.txtLoanSufix.ShowErrorIcon = True
        Me.txtLoanSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtLoanSufix.TabIndex = 131
        Me.txtLoanSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtLoanSufix.TextBox = ""
        Me.txtLoanSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtLoanPrefix
        '
        Me.txtLoanPrefix.BackColor = System.Drawing.Color.White
        Me.txtLoanPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLoanPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtLoanPrefix.Location = New System.Drawing.Point(145, 69)
        Me.txtLoanPrefix.MaxLength = 10
        Me.txtLoanPrefix.Name = "txtLoanPrefix"
        Me.txtLoanPrefix.Required = False
        Me.txtLoanPrefix.ShowErrorIcon = True
        Me.txtLoanPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtLoanPrefix.TabIndex = 130
        Me.txtLoanPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtLoanPrefix.TextBox = ""
        Me.txtLoanPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label46.ForeColor = System.Drawing.Color.Black
        Me.Label46.Location = New System.Drawing.Point(495, 15)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(60, 13)
        Me.Label46.TabIndex = 129
        Me.Label46.Text = "Start No"
        '
        'Label47
        '
        Me.Label47.AutoSize = True
        Me.Label47.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label47.ForeColor = System.Drawing.Color.Black
        Me.Label47.Location = New System.Drawing.Point(414, 15)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(75, 13)
        Me.Label47.TabIndex = 128
        Me.Label47.Text = "Show Year"
        '
        'txtStartNoSalary
        '
        Me.txtStartNoSalary.BackColor = System.Drawing.Color.White
        Me.txtStartNoSalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStartNoSalary.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtStartNoSalary.Location = New System.Drawing.Point(494, 43)
        Me.txtStartNoSalary.MaxLength = 1
        Me.txtStartNoSalary.Name = "txtStartNoSalary"
        Me.txtStartNoSalary.Required = False
        Me.txtStartNoSalary.ShowErrorIcon = True
        Me.txtStartNoSalary.Size = New System.Drawing.Size(61, 20)
        Me.txtStartNoSalary.TabIndex = 127
        Me.txtStartNoSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtStartNoSalary.TextBox = ""
        Me.txtStartNoSalary.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkShowYearSalary
        '
        Me.chkShowYearSalary.AutoSize = True
        Me.chkShowYearSalary.Location = New System.Drawing.Point(445, 46)
        Me.chkShowYearSalary.Name = "chkShowYearSalary"
        Me.chkShowYearSalary.Size = New System.Drawing.Size(15, 14)
        Me.chkShowYearSalary.TabIndex = 126
        Me.chkShowYearSalary.UseVisualStyleBackColor = True
        '
        'Label48
        '
        Me.Label48.AutoSize = True
        Me.Label48.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label48.ForeColor = System.Drawing.Color.Black
        Me.Label48.Location = New System.Drawing.Point(358, 15)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(37, 13)
        Me.Label48.TabIndex = 125
        Me.Label48.Text = "Digit"
        '
        'Label49
        '
        Me.Label49.AutoSize = True
        Me.Label49.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label49.ForeColor = System.Drawing.Color.Black
        Me.Label49.Location = New System.Drawing.Point(274, 15)
        Me.Label49.Name = "Label49"
        Me.Label49.Size = New System.Drawing.Size(45, 13)
        Me.Label49.TabIndex = 124
        Me.Label49.Text = "Suffix"
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label50.ForeColor = System.Drawing.Color.Black
        Me.Label50.Location = New System.Drawing.Point(171, 15)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(46, 13)
        Me.Label50.TabIndex = 123
        Me.Label50.Text = "Prefix"
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label51.Location = New System.Drawing.Point(7, 47)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(56, 13)
        Me.Label51.TabIndex = 122
        Me.Label51.Text = "SALARY"
        '
        'txtSalaryDigit
        '
        Me.txtSalaryDigit.BackColor = System.Drawing.Color.White
        Me.txtSalaryDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalaryDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalaryDigit.Location = New System.Drawing.Point(349, 43)
        Me.txtSalaryDigit.MaxLength = 1
        Me.txtSalaryDigit.Name = "txtSalaryDigit"
        Me.txtSalaryDigit.Required = False
        Me.txtSalaryDigit.ShowErrorIcon = True
        Me.txtSalaryDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtSalaryDigit.TabIndex = 121
        Me.txtSalaryDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalaryDigit.TextBox = ""
        Me.txtSalaryDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtSalarySufix
        '
        Me.txtSalarySufix.BackColor = System.Drawing.Color.White
        Me.txtSalarySufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalarySufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalarySufix.Location = New System.Drawing.Point(247, 43)
        Me.txtSalarySufix.MaxLength = 10
        Me.txtSalarySufix.Name = "txtSalarySufix"
        Me.txtSalarySufix.Required = False
        Me.txtSalarySufix.ShowErrorIcon = True
        Me.txtSalarySufix.Size = New System.Drawing.Size(100, 20)
        Me.txtSalarySufix.TabIndex = 120
        Me.txtSalarySufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalarySufix.TextBox = ""
        Me.txtSalarySufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSalaryPrefix
        '
        Me.txtSalaryPrefix.BackColor = System.Drawing.Color.White
        Me.txtSalaryPrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalaryPrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtSalaryPrefix.Location = New System.Drawing.Point(145, 43)
        Me.txtSalaryPrefix.MaxLength = 10
        Me.txtSalaryPrefix.Name = "txtSalaryPrefix"
        Me.txtSalaryPrefix.Required = False
        Me.txtSalaryPrefix.ShowErrorIcon = True
        Me.txtSalaryPrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtSalaryPrefix.TabIndex = 119
        Me.txtSalaryPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtSalaryPrefix.TextBox = ""
        Me.txtSalaryPrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'tabCRM
        '
        Me.tabCRM.BackColor = System.Drawing.Color.LightGray
        Me.tabCRM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tabCRM.Controls.Add(Me.Label53)
        Me.tabCRM.Controls.Add(Me.Label54)
        Me.tabCRM.Controls.Add(Me.txtCouponIssueStartNo)
        Me.tabCRM.Controls.Add(Me.chkCouponIssueShowYear)
        Me.tabCRM.Controls.Add(Me.Label55)
        Me.tabCRM.Controls.Add(Me.Label56)
        Me.tabCRM.Controls.Add(Me.Label57)
        Me.tabCRM.Controls.Add(Me.Label58)
        Me.tabCRM.Controls.Add(Me.txtCouponIssueDigit)
        Me.tabCRM.Controls.Add(Me.txtCouponIssueSufix)
        Me.tabCRM.Controls.Add(Me.txtCouponIssuePrefix)
        Me.tabCRM.Location = New System.Drawing.Point(4, 22)
        Me.tabCRM.Name = "tabCRM"
        Me.tabCRM.Size = New System.Drawing.Size(581, 417)
        Me.tabCRM.TabIndex = 6
        Me.tabCRM.Text = "CRM"
        '
        'Label53
        '
        Me.Label53.AutoSize = True
        Me.Label53.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label53.ForeColor = System.Drawing.Color.Black
        Me.Label53.Location = New System.Drawing.Point(489, 19)
        Me.Label53.Name = "Label53"
        Me.Label53.Size = New System.Drawing.Size(60, 13)
        Me.Label53.TabIndex = 140
        Me.Label53.Text = "Start No"
        '
        'Label54
        '
        Me.Label54.AutoSize = True
        Me.Label54.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label54.ForeColor = System.Drawing.Color.Black
        Me.Label54.Location = New System.Drawing.Point(410, 19)
        Me.Label54.Name = "Label54"
        Me.Label54.Size = New System.Drawing.Size(75, 13)
        Me.Label54.TabIndex = 139
        Me.Label54.Text = "Show Year"
        '
        'txtCouponIssueStartNo
        '
        Me.txtCouponIssueStartNo.BackColor = System.Drawing.Color.White
        Me.txtCouponIssueStartNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponIssueStartNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCouponIssueStartNo.Location = New System.Drawing.Point(489, 45)
        Me.txtCouponIssueStartNo.MaxLength = 1
        Me.txtCouponIssueStartNo.Name = "txtCouponIssueStartNo"
        Me.txtCouponIssueStartNo.Required = False
        Me.txtCouponIssueStartNo.ShowErrorIcon = True
        Me.txtCouponIssueStartNo.Size = New System.Drawing.Size(61, 20)
        Me.txtCouponIssueStartNo.TabIndex = 138
        Me.txtCouponIssueStartNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCouponIssueStartNo.TextBox = ""
        Me.txtCouponIssueStartNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'chkCouponIssueShowYear
        '
        Me.chkCouponIssueShowYear.AutoSize = True
        Me.chkCouponIssueShowYear.Location = New System.Drawing.Point(440, 48)
        Me.chkCouponIssueShowYear.Name = "chkCouponIssueShowYear"
        Me.chkCouponIssueShowYear.Size = New System.Drawing.Size(15, 14)
        Me.chkCouponIssueShowYear.TabIndex = 137
        Me.chkCouponIssueShowYear.UseVisualStyleBackColor = True
        '
        'Label55
        '
        Me.Label55.AutoSize = True
        Me.Label55.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label55.ForeColor = System.Drawing.Color.Black
        Me.Label55.Location = New System.Drawing.Point(356, 19)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(37, 13)
        Me.Label55.TabIndex = 136
        Me.Label55.Text = "Digit"
        '
        'Label56
        '
        Me.Label56.AutoSize = True
        Me.Label56.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label56.ForeColor = System.Drawing.Color.Black
        Me.Label56.Location = New System.Drawing.Point(270, 19)
        Me.Label56.Name = "Label56"
        Me.Label56.Size = New System.Drawing.Size(45, 13)
        Me.Label56.TabIndex = 135
        Me.Label56.Text = "Suffix"
        '
        'Label57
        '
        Me.Label57.AutoSize = True
        Me.Label57.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label57.ForeColor = System.Drawing.Color.Black
        Me.Label57.Location = New System.Drawing.Point(167, 19)
        Me.Label57.Name = "Label57"
        Me.Label57.Size = New System.Drawing.Size(46, 13)
        Me.Label57.TabIndex = 134
        Me.Label57.Text = "Prefix"
        '
        'Label58
        '
        Me.Label58.AutoSize = True
        Me.Label58.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label58.Location = New System.Drawing.Point(30, 49)
        Me.Label58.Name = "Label58"
        Me.Label58.Size = New System.Drawing.Size(102, 13)
        Me.Label58.TabIndex = 133
        Me.Label58.Text = "COUPON ISSUE"
        '
        'txtCouponIssueDigit
        '
        Me.txtCouponIssueDigit.BackColor = System.Drawing.Color.White
        Me.txtCouponIssueDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponIssueDigit.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCouponIssueDigit.Location = New System.Drawing.Point(344, 45)
        Me.txtCouponIssueDigit.MaxLength = 1
        Me.txtCouponIssueDigit.Name = "txtCouponIssueDigit"
        Me.txtCouponIssueDigit.Required = False
        Me.txtCouponIssueDigit.ShowErrorIcon = True
        Me.txtCouponIssueDigit.Size = New System.Drawing.Size(61, 20)
        Me.txtCouponIssueDigit.TabIndex = 132
        Me.txtCouponIssueDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCouponIssueDigit.TextBox = ""
        Me.txtCouponIssueDigit.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtCouponIssueSufix
        '
        Me.txtCouponIssueSufix.BackColor = System.Drawing.Color.White
        Me.txtCouponIssueSufix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponIssueSufix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCouponIssueSufix.Location = New System.Drawing.Point(242, 45)
        Me.txtCouponIssueSufix.MaxLength = 10
        Me.txtCouponIssueSufix.Name = "txtCouponIssueSufix"
        Me.txtCouponIssueSufix.Required = False
        Me.txtCouponIssueSufix.ShowErrorIcon = True
        Me.txtCouponIssueSufix.Size = New System.Drawing.Size(100, 20)
        Me.txtCouponIssueSufix.TabIndex = 131
        Me.txtCouponIssueSufix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCouponIssueSufix.TextBox = ""
        Me.txtCouponIssueSufix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCouponIssuePrefix
        '
        Me.txtCouponIssuePrefix.BackColor = System.Drawing.Color.White
        Me.txtCouponIssuePrefix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponIssuePrefix.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtCouponIssuePrefix.Location = New System.Drawing.Point(140, 45)
        Me.txtCouponIssuePrefix.MaxLength = 10
        Me.txtCouponIssuePrefix.Name = "txtCouponIssuePrefix"
        Me.txtCouponIssuePrefix.Required = False
        Me.txtCouponIssuePrefix.ShowErrorIcon = True
        Me.txtCouponIssuePrefix.Size = New System.Drawing.Size(100, 20)
        Me.txtCouponIssuePrefix.TabIndex = 130
        Me.txtCouponIssuePrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCouponIssuePrefix.TextBox = ""
        Me.txtCouponIssuePrefix.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, -1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(589, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 16
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(55, 50)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'btnSaveSeparator
        '
        Me.btnSaveSeparator.Name = "btnSaveSeparator"
        Me.btnSaveSeparator.Size = New System.Drawing.Size(6, 55)
        '
        'btnExit
        '
        Me.btnExit.AutoSize = False
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = Global.GUI.My.Resources.Resources._exit
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(55, 50)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'frmVoucherType
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(591, 499)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmVoucherType"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Voucher Type"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabMasters.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.tanBusinessManagement.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.tabCashAndBank.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.tabProduction.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.tabPayroll.ResumeLayout(False)
        Me.tabPayroll.PerformLayout()
        Me.tabCRM.ResumeLayout(False)
        Me.tabCRM.PerformLayout()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents tanBusinessManagement As System.Windows.Forms.TabPage
    Friend WithEvents tabCashAndBank As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtSalesReturnChallanDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesReturnChallanSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesReturnChallanPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtSalesReturnDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesReturnSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesReturnPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtSalesTaxCashDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesTaxCashSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesTaxCashPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtSalesRetailCashDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesRetailCashSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesRetailCashPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtCashPaymentDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtCashPaymentSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtCashPaymentPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtCashReceiptDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtCashReceiptSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtCashReceiptPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtBankPaymentDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtBankPaymentSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtBankPaymentPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtBankReceiptDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtBankReceiptSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtBankReceiptPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents tabMasters As System.Windows.Forms.TabPage
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents txtSupplierDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSupplierSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSupplierPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents txtSalesManDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesManSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesManPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtEstimateDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtEstimateSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtEstimatePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtWholeSalesTaxDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtWholeSalesTaxSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtWholeSalesTaxPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtWholeSalesRetailDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtWholeSalesRetailSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtWholeSalesRetailPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtChallanDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtChallanSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtChallanPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtDebitNoteDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtDebitNoteSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtDebitNotePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents txtCreditNoteDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtCreditNoteSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtCreditNotePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents txtWorkerDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtWorkerSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtWorkerPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseReturnDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtPurchaseReturnSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtPurchaseReturnPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtPurchaseSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtPurchasePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents tabProduction As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents txtJobWorkInDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtJobWorkInSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtJobWorkInPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents txtJobWorkOutDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtJobWorkOutSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtJobWorkOutPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtGeneralExpenceDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtGeneralExpenceSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtGeneralExpencePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtIncomeEntryDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtIncomeEntrySufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtIncomeEntryPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents txtJVDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtJVSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtJVPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents txtCustomerDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtCustomerSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtCustomerPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents chkCustomerShowYear As System.Windows.Forms.CheckBox
    Friend WithEvents chkWorkerShowYear As System.Windows.Forms.CheckBox
    Friend WithEvents chkSalesManShowYear As System.Windows.Forms.CheckBox
    Friend WithEvents chkSupplierShowYear As System.Windows.Forms.CheckBox
    Friend WithEvents txtCustomerStartNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtWorkerStartNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalesManStartNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtSupplierStartNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents txtStartNoPurchase As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoSalesTax As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoSalesRetail As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoPurchaseReturn As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearSalesTax As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearSalesRetail As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearPurchaseReturn As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearPurchase As System.Windows.Forms.CheckBox
    Friend WithEvents txtStartNoQuotation As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoSalesReturnCredit As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearQuotation As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearSalesReturnCredit As System.Windows.Forms.CheckBox
    Friend WithEvents txtStartNoSalesReturnCash As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoEstimate As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearSalesReturn As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearEstimate As System.Windows.Forms.CheckBox
    Friend WithEvents txtStartNoWholeSalesTax As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoWholeSalesRetail As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearWholeSalesTax As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearWholeSalesRetail As System.Windows.Forms.CheckBox
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents txtStartNoBankReceipt As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoCashPayment As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoCashReceipt As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoBankPayment As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearCashPayment As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearCashReceipt As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearBankPayment As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearBankReceipt As System.Windows.Forms.CheckBox
    Friend WithEvents txtStartNoJV As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearJournalVoucher As System.Windows.Forms.CheckBox
    Friend WithEvents txtStartNoDebitNote As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoCreditNote As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearDebitNote As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearCreditNote As System.Windows.Forms.CheckBox
    Friend WithEvents txtStartNoIncomeEntry As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoExpenceEntry As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearIncomeEntry As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearExpenceEntry As System.Windows.Forms.CheckBox
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents txtStartNoJobOut As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoJobIn As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearJobIn As System.Windows.Forms.CheckBox
    Friend WithEvents chkShowYearJobOut As System.Windows.Forms.CheckBox
    Friend WithEvents tabPayroll As System.Windows.Forms.TabPage
    Friend WithEvents Label46 As System.Windows.Forms.Label
    Friend WithEvents Label47 As System.Windows.Forms.Label
    Friend WithEvents txtStartNoSalary As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearSalary As System.Windows.Forms.CheckBox
    Friend WithEvents Label48 As System.Windows.Forms.Label
    Friend WithEvents Label49 As System.Windows.Forms.Label
    Friend WithEvents Label50 As System.Windows.Forms.Label
    Friend WithEvents Label51 As System.Windows.Forms.Label
    Friend WithEvents txtSalaryDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalarySufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtSalaryPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoJobOrder As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearJobOrder As System.Windows.Forms.CheckBox
    Friend WithEvents Label52 As System.Windows.Forms.Label
    Friend WithEvents txtJobOrderDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtJobOrderSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtJobOrderPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents tabCRM As System.Windows.Forms.TabPage
    Friend WithEvents Label53 As System.Windows.Forms.Label
    Friend WithEvents Label54 As System.Windows.Forms.Label
    Friend WithEvents txtCouponIssueStartNo As platinumTextbox.platinumTextBox
    Friend WithEvents chkCouponIssueShowYear As System.Windows.Forms.CheckBox
    Friend WithEvents Label55 As System.Windows.Forms.Label
    Friend WithEvents Label56 As System.Windows.Forms.Label
    Friend WithEvents Label57 As System.Windows.Forms.Label
    Friend WithEvents Label58 As System.Windows.Forms.Label
    Friend WithEvents txtCouponIssueDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtCouponIssueSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtCouponIssuePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoWholeSaleServiceInvoice As platinumTextbox.platinumTextBox
    Friend WithEvents chkWholeSaleServiceInvoiceShowYear As System.Windows.Forms.CheckBox
    Friend WithEvents Label59 As System.Windows.Forms.Label
    Friend WithEvents txtWholeSaleServiceInvoiceDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtWholeSaleServiceInvoiceSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtWholeSaleServiceInvoicePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoLoan As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowYearLoan As System.Windows.Forms.CheckBox
    Friend WithEvents Label60 As System.Windows.Forms.Label
    Friend WithEvents txtLoanDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtLoanSufix As platinumTextbox.platinumTextBox
    Friend WithEvents txtLoanPrefix As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoAdvance As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowAdvance As System.Windows.Forms.CheckBox
    Friend WithEvents Label61 As System.Windows.Forms.Label
    Friend WithEvents txtAdvanceDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtAdvanceSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtAdvancePrefix As platinumTextbox.platinumTextBox
    Friend WithEvents txtStartNoEmploye As platinumTextbox.platinumTextBox
    Friend WithEvents chkShowEmp As System.Windows.Forms.CheckBox
    Friend WithEvents Label62 As System.Windows.Forms.Label
    Friend WithEvents txtEmployeeDigit As platinumTextbox.platinumTextBox
    Friend WithEvents txtEmployeeSuffix As platinumTextbox.platinumTextBox
    Friend WithEvents txtEmployeePrefix As platinumTextbox.platinumTextBox
End Class
