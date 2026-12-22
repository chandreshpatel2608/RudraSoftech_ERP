<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAccountSetup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAccountSetup))
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtLoanAccount = New platinumTextbox.platinumTextBox
        Me.btnLoanAcHelp = New System.Windows.Forms.Button
        Me.Label24 = New System.Windows.Forms.Label
        Me.txtServiceTaxAccount = New platinumTextbox.platinumTextBox
        Me.btnServiceHelpAcHelp = New System.Windows.Forms.Button
        Me.Label23 = New System.Windows.Forms.Label
        Me.txtCouponExpenseAccount = New platinumTextbox.platinumTextBox
        Me.btnCouponExpenseAcHelp = New System.Windows.Forms.Button
        Me.Label21 = New System.Windows.Forms.Label
        Me.txtCouponIssueAccount = New platinumTextbox.platinumTextBox
        Me.btnCouponIssueAcHelp = New System.Windows.Forms.Button
        Me.Label22 = New System.Windows.Forms.Label
        Me.txtSalesCSTAccount = New platinumTextbox.platinumTextBox
        Me.btnSalesCSTAc = New System.Windows.Forms.Button
        Me.Label18 = New System.Windows.Forms.Label
        Me.txtSalesAddVATAccount = New platinumTextbox.platinumTextBox
        Me.btnSalesAddVATAc = New System.Windows.Forms.Button
        Me.Label19 = New System.Windows.Forms.Label
        Me.txtSalesVATAccount = New platinumTextbox.platinumTextBox
        Me.btnSalesVATAc = New System.Windows.Forms.Button
        Me.Label20 = New System.Windows.Forms.Label
        Me.txtProductionAccount = New platinumTextbox.platinumTextBox
        Me.btnProductionAcHelp = New System.Windows.Forms.Button
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtSalaryAccount = New platinumTextbox.platinumTextBox
        Me.btnSalaryAcHelp = New System.Windows.Forms.Button
        Me.Label16 = New System.Windows.Forms.Label
        Me.txtPurchaseCSTAc = New platinumTextbox.platinumTextBox
        Me.btnPurchaseCSTAcHelp = New System.Windows.Forms.Button
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtFreightAc = New platinumTextbox.platinumTextBox
        Me.btnFreightAcHelp = New System.Windows.Forms.Button
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtHigherCessAc = New platinumTextbox.platinumTextBox
        Me.btnHigherCessAcHelp = New System.Windows.Forms.Button
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtCessAc = New platinumTextbox.platinumTextBox
        Me.btnCessAcHelp = New System.Windows.Forms.Button
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtExciseAc = New platinumTextbox.platinumTextBox
        Me.btnExciseAcHelp = New System.Windows.Forms.Button
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtDiscountAccount = New platinumTextbox.platinumTextBox
        Me.btnDiscountAcHelp = New System.Windows.Forms.Button
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtPurchaseAddVatAccount = New platinumTextbox.platinumTextBox
        Me.btnPurchaseAddVATAccountHelp = New System.Windows.Forms.Button
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtCardChargesAc = New platinumTextbox.platinumTextBox
        Me.btnCardChargesAcHelp = New System.Windows.Forms.Button
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtCardSalesAccount = New platinumTextbox.platinumTextBox
        Me.btnCardSalesAc = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtBadDebtsAccount = New platinumTextbox.platinumTextBox
        Me.btnBadDebtsAcHelp = New System.Windows.Forms.Button
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtCashPurchaseAccount = New platinumTextbox.platinumTextBox
        Me.btnCashPurchaseAcHelp = New System.Windows.Forms.Button
        Me.txtCashSalesAccount = New platinumTextbox.platinumTextBox
        Me.btnCashSalesAcHelp = New System.Windows.Forms.Button
        Me.txtPurchaseVATAccount = New platinumTextbox.platinumTextBox
        Me.btnPurchaseVATAcHelp = New System.Windows.Forms.Button
        Me.txtSalesAccount = New platinumTextbox.platinumTextBox
        Me.btnSalesAcHelp = New System.Windows.Forms.Button
        Me.txtPurchaseAccount = New platinumTextbox.platinumTextBox
        Me.btnPurchaseAcHelp = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(1, 4)
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(862, 471)
        Me.TabControlMain.TabIndex = 19
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Controls.Add(Me.pnlHelpGrid)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEntry.Size = New System.Drawing.Size(854, 445)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtLoanAccount)
        Me.Panel1.Controls.Add(Me.btnLoanAcHelp)
        Me.Panel1.Controls.Add(Me.Label24)
        Me.Panel1.Controls.Add(Me.txtServiceTaxAccount)
        Me.Panel1.Controls.Add(Me.btnServiceHelpAcHelp)
        Me.Panel1.Controls.Add(Me.Label23)
        Me.Panel1.Controls.Add(Me.txtCouponExpenseAccount)
        Me.Panel1.Controls.Add(Me.btnCouponExpenseAcHelp)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.txtCouponIssueAccount)
        Me.Panel1.Controls.Add(Me.btnCouponIssueAcHelp)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.txtSalesCSTAccount)
        Me.Panel1.Controls.Add(Me.btnSalesCSTAc)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.txtSalesAddVATAccount)
        Me.Panel1.Controls.Add(Me.btnSalesAddVATAc)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.txtSalesVATAccount)
        Me.Panel1.Controls.Add(Me.btnSalesVATAc)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.txtProductionAccount)
        Me.Panel1.Controls.Add(Me.btnProductionAcHelp)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.txtSalaryAccount)
        Me.Panel1.Controls.Add(Me.btnSalaryAcHelp)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.txtPurchaseCSTAc)
        Me.Panel1.Controls.Add(Me.btnPurchaseCSTAcHelp)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.txtFreightAc)
        Me.Panel1.Controls.Add(Me.btnFreightAcHelp)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.txtHigherCessAc)
        Me.Panel1.Controls.Add(Me.btnHigherCessAcHelp)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.txtCessAc)
        Me.Panel1.Controls.Add(Me.btnCessAcHelp)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.txtExciseAc)
        Me.Panel1.Controls.Add(Me.btnExciseAcHelp)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.txtDiscountAccount)
        Me.Panel1.Controls.Add(Me.btnDiscountAcHelp)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.txtPurchaseAddVatAccount)
        Me.Panel1.Controls.Add(Me.btnPurchaseAddVATAccountHelp)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.txtCardChargesAc)
        Me.Panel1.Controls.Add(Me.btnCardChargesAcHelp)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtCardSalesAccount)
        Me.Panel1.Controls.Add(Me.btnCardSalesAc)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.txtBadDebtsAccount)
        Me.Panel1.Controls.Add(Me.btnBadDebtsAcHelp)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.txtCashPurchaseAccount)
        Me.Panel1.Controls.Add(Me.btnCashPurchaseAcHelp)
        Me.Panel1.Controls.Add(Me.txtCashSalesAccount)
        Me.Panel1.Controls.Add(Me.btnCashSalesAcHelp)
        Me.Panel1.Controls.Add(Me.txtPurchaseVATAccount)
        Me.Panel1.Controls.Add(Me.btnPurchaseVATAcHelp)
        Me.Panel1.Controls.Add(Me.txtSalesAccount)
        Me.Panel1.Controls.Add(Me.btnSalesAcHelp)
        Me.Panel1.Controls.Add(Me.txtPurchaseAccount)
        Me.Panel1.Controls.Add(Me.btnPurchaseAcHelp)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(848, 439)
        Me.Panel1.TabIndex = 0
        '
        'txtLoanAccount
        '
        Me.txtLoanAccount.BackColor = System.Drawing.Color.White
        Me.txtLoanAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLoanAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoanAccount.Location = New System.Drawing.Point(595, 331)
        Me.txtLoanAccount.MaxLength = 50
        Me.txtLoanAccount.Name = "txtLoanAccount"
        Me.txtLoanAccount.ReadOnly = True
        Me.txtLoanAccount.Required = False
        Me.txtLoanAccount.ShowErrorIcon = True
        Me.txtLoanAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtLoanAccount.TabIndex = 118
        Me.txtLoanAccount.TabStop = False
        Me.txtLoanAccount.TextBox = ""
        Me.txtLoanAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnLoanAcHelp
        '
        Me.btnLoanAcHelp.AutoSize = True
        Me.btnLoanAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnLoanAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnLoanAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoanAcHelp.Location = New System.Drawing.Point(809, 329)
        Me.btnLoanAcHelp.Name = "btnLoanAcHelp"
        Me.btnLoanAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnLoanAcHelp.TabIndex = 117
        Me.btnLoanAcHelp.UseVisualStyleBackColor = True
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(458, 335)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(70, 13)
        Me.Label24.TabIndex = 116
        Me.Label24.Text = "LOAN A/C"
        '
        'txtServiceTaxAccount
        '
        Me.txtServiceTaxAccount.BackColor = System.Drawing.Color.White
        Me.txtServiceTaxAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtServiceTaxAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtServiceTaxAccount.Location = New System.Drawing.Point(173, 298)
        Me.txtServiceTaxAccount.MaxLength = 50
        Me.txtServiceTaxAccount.Name = "txtServiceTaxAccount"
        Me.txtServiceTaxAccount.ReadOnly = True
        Me.txtServiceTaxAccount.Required = False
        Me.txtServiceTaxAccount.ShowErrorIcon = True
        Me.txtServiceTaxAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtServiceTaxAccount.TabIndex = 115
        Me.txtServiceTaxAccount.TabStop = False
        Me.txtServiceTaxAccount.TextBox = ""
        Me.txtServiceTaxAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnServiceHelpAcHelp
        '
        Me.btnServiceHelpAcHelp.AutoSize = True
        Me.btnServiceHelpAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnServiceHelpAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnServiceHelpAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnServiceHelpAcHelp.Location = New System.Drawing.Point(395, 296)
        Me.btnServiceHelpAcHelp.Name = "btnServiceHelpAcHelp"
        Me.btnServiceHelpAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnServiceHelpAcHelp.TabIndex = 114
        Me.btnServiceHelpAcHelp.UseVisualStyleBackColor = True
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(4, 302)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(119, 13)
        Me.Label23.TabIndex = 113
        Me.Label23.Text = "SERVICE TAX A/C"
        '
        'txtCouponExpenseAccount
        '
        Me.txtCouponExpenseAccount.BackColor = System.Drawing.Color.White
        Me.txtCouponExpenseAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponExpenseAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCouponExpenseAccount.Location = New System.Drawing.Point(595, 304)
        Me.txtCouponExpenseAccount.MaxLength = 50
        Me.txtCouponExpenseAccount.Name = "txtCouponExpenseAccount"
        Me.txtCouponExpenseAccount.ReadOnly = True
        Me.txtCouponExpenseAccount.Required = False
        Me.txtCouponExpenseAccount.ShowErrorIcon = True
        Me.txtCouponExpenseAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtCouponExpenseAccount.TabIndex = 112
        Me.txtCouponExpenseAccount.TabStop = False
        Me.txtCouponExpenseAccount.TextBox = ""
        Me.txtCouponExpenseAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(455, 308)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(116, 13)
        Me.Label21.TabIndex = 110
        Me.Label21.Text = "COUPON EXP A/C"
        '
        'txtCouponIssueAccount
        '
        Me.txtCouponIssueAccount.BackColor = System.Drawing.Color.White
        Me.txtCouponIssueAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCouponIssueAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCouponIssueAccount.Location = New System.Drawing.Point(595, 279)
        Me.txtCouponIssueAccount.MaxLength = 50
        Me.txtCouponIssueAccount.Name = "txtCouponIssueAccount"
        Me.txtCouponIssueAccount.ReadOnly = True
        Me.txtCouponIssueAccount.Required = False
        Me.txtCouponIssueAccount.ShowErrorIcon = True
        Me.txtCouponIssueAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtCouponIssueAccount.TabIndex = 109
        Me.txtCouponIssueAccount.TabStop = False
        Me.txtCouponIssueAccount.TextBox = ""
        Me.txtCouponIssueAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(455, 283)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(131, 13)
        Me.Label22.TabIndex = 107
        Me.Label22.Text = "COUPON ISSUE A/C"
        '
        'txtSalesCSTAccount
        '
        Me.txtSalesCSTAccount.BackColor = System.Drawing.Color.White
        Me.txtSalesCSTAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesCSTAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalesCSTAccount.Location = New System.Drawing.Point(595, 108)
        Me.txtSalesCSTAccount.MaxLength = 50
        Me.txtSalesCSTAccount.Name = "txtSalesCSTAccount"
        Me.txtSalesCSTAccount.ReadOnly = True
        Me.txtSalesCSTAccount.Required = False
        Me.txtSalesCSTAccount.ShowErrorIcon = True
        Me.txtSalesCSTAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtSalesCSTAccount.TabIndex = 106
        Me.txtSalesCSTAccount.TabStop = False
        Me.txtSalesCSTAccount.TextBox = ""
        Me.txtSalesCSTAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(455, 112)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(104, 13)
        Me.Label18.TabIndex = 104
        Me.Label18.Text = "SALES CST A/C"
        '
        'txtSalesAddVATAccount
        '
        Me.txtSalesAddVATAccount.BackColor = System.Drawing.Color.White
        Me.txtSalesAddVATAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesAddVATAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalesAddVATAccount.Location = New System.Drawing.Point(595, 83)
        Me.txtSalesAddVATAccount.MaxLength = 50
        Me.txtSalesAddVATAccount.Name = "txtSalesAddVATAccount"
        Me.txtSalesAddVATAccount.ReadOnly = True
        Me.txtSalesAddVATAccount.Required = False
        Me.txtSalesAddVATAccount.ShowErrorIcon = True
        Me.txtSalesAddVATAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtSalesAddVATAccount.TabIndex = 103
        Me.txtSalesAddVATAccount.TabStop = False
        Me.txtSalesAddVATAccount.TextBox = ""
        Me.txtSalesAddVATAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(455, 87)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(136, 13)
        Me.Label19.TabIndex = 101
        Me.Label19.Text = "SALES ADD VAT A/C"
        '
        'txtSalesVATAccount
        '
        Me.txtSalesVATAccount.BackColor = System.Drawing.Color.White
        Me.txtSalesVATAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesVATAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalesVATAccount.Location = New System.Drawing.Point(595, 58)
        Me.txtSalesVATAccount.MaxLength = 50
        Me.txtSalesVATAccount.Name = "txtSalesVATAccount"
        Me.txtSalesVATAccount.ReadOnly = True
        Me.txtSalesVATAccount.Required = False
        Me.txtSalesVATAccount.ShowErrorIcon = True
        Me.txtSalesVATAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtSalesVATAccount.TabIndex = 100
        Me.txtSalesVATAccount.TabStop = False
        Me.txtSalesVATAccount.TextBox = ""
        Me.txtSalesVATAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(455, 62)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(105, 13)
        Me.Label20.TabIndex = 98
        Me.Label20.Text = "SALES VAT A/C"
        '
        'txtProductionAccount
        '
        Me.txtProductionAccount.BackColor = System.Drawing.Color.White
        Me.txtProductionAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductionAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductionAccount.Location = New System.Drawing.Point(595, 231)
        Me.txtProductionAccount.MaxLength = 50
        Me.txtProductionAccount.Name = "txtProductionAccount"
        Me.txtProductionAccount.ReadOnly = True
        Me.txtProductionAccount.Required = False
        Me.txtProductionAccount.ShowErrorIcon = True
        Me.txtProductionAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtProductionAccount.TabIndex = 97
        Me.txtProductionAccount.TabStop = False
        Me.txtProductionAccount.TextBox = ""
        Me.txtProductionAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(455, 235)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(119, 13)
        Me.Label17.TabIndex = 95
        Me.Label17.Text = "PRODUCTION A/C"
        '
        'txtSalaryAccount
        '
        Me.txtSalaryAccount.BackColor = System.Drawing.Color.White
        Me.txtSalaryAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalaryAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalaryAccount.Location = New System.Drawing.Point(595, 206)
        Me.txtSalaryAccount.MaxLength = 50
        Me.txtSalaryAccount.Name = "txtSalaryAccount"
        Me.txtSalaryAccount.ReadOnly = True
        Me.txtSalaryAccount.Required = False
        Me.txtSalaryAccount.ShowErrorIcon = True
        Me.txtSalaryAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtSalaryAccount.TabIndex = 94
        Me.txtSalaryAccount.TabStop = False
        Me.txtSalaryAccount.TextBox = ""
        Me.txtSalaryAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(455, 210)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(85, 13)
        Me.Label16.TabIndex = 92
        Me.Label16.Text = "SALARY A/C"
        '
        'txtPurchaseCSTAc
        '
        Me.txtPurchaseCSTAc.BackColor = System.Drawing.Color.White
        Me.txtPurchaseCSTAc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseCSTAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurchaseCSTAc.Location = New System.Drawing.Point(173, 108)
        Me.txtPurchaseCSTAc.MaxLength = 50
        Me.txtPurchaseCSTAc.Name = "txtPurchaseCSTAc"
        Me.txtPurchaseCSTAc.ReadOnly = True
        Me.txtPurchaseCSTAc.Required = False
        Me.txtPurchaseCSTAc.ShowErrorIcon = True
        Me.txtPurchaseCSTAc.Size = New System.Drawing.Size(221, 21)
        Me.txtPurchaseCSTAc.TabIndex = 91
        Me.txtPurchaseCSTAc.TabStop = False
        Me.txtPurchaseCSTAc.TextBox = ""
        Me.txtPurchaseCSTAc.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnPurchaseCSTAcHelp
        '
        Me.btnPurchaseCSTAcHelp.AutoSize = True
        Me.btnPurchaseCSTAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPurchaseCSTAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchaseCSTAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchaseCSTAcHelp.Location = New System.Drawing.Point(395, 106)
        Me.btnPurchaseCSTAcHelp.Name = "btnPurchaseCSTAcHelp"
        Me.btnPurchaseCSTAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnPurchaseCSTAcHelp.TabIndex = 90
        Me.btnPurchaseCSTAcHelp.UseVisualStyleBackColor = True
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(4, 112)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(131, 13)
        Me.Label13.TabIndex = 89
        Me.Label13.Text = "PURCHASE CST A/C"
        '
        'txtFreightAc
        '
        Me.txtFreightAc.BackColor = System.Drawing.Color.White
        Me.txtFreightAc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFreightAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFreightAc.Location = New System.Drawing.Point(595, 181)
        Me.txtFreightAc.MaxLength = 50
        Me.txtFreightAc.Name = "txtFreightAc"
        Me.txtFreightAc.ReadOnly = True
        Me.txtFreightAc.Required = False
        Me.txtFreightAc.ShowErrorIcon = True
        Me.txtFreightAc.Size = New System.Drawing.Size(213, 21)
        Me.txtFreightAc.TabIndex = 88
        Me.txtFreightAc.TabStop = False
        Me.txtFreightAc.TextBox = ""
        Me.txtFreightAc.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(455, 185)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(92, 13)
        Me.Label15.TabIndex = 86
        Me.Label15.Text = "FREIGHT A/C"
        '
        'txtHigherCessAc
        '
        Me.txtHigherCessAc.BackColor = System.Drawing.Color.White
        Me.txtHigherCessAc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHigherCessAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHigherCessAc.Location = New System.Drawing.Point(173, 348)
        Me.txtHigherCessAc.MaxLength = 50
        Me.txtHigherCessAc.Name = "txtHigherCessAc"
        Me.txtHigherCessAc.ReadOnly = True
        Me.txtHigherCessAc.Required = False
        Me.txtHigherCessAc.ShowErrorIcon = True
        Me.txtHigherCessAc.Size = New System.Drawing.Size(221, 21)
        Me.txtHigherCessAc.TabIndex = 85
        Me.txtHigherCessAc.TabStop = False
        Me.txtHigherCessAc.TextBox = ""
        Me.txtHigherCessAc.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnHigherCessAcHelp
        '
        Me.btnHigherCessAcHelp.AutoSize = True
        Me.btnHigherCessAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnHigherCessAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHigherCessAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHigherCessAcHelp.Location = New System.Drawing.Point(395, 346)
        Me.btnHigherCessAcHelp.Name = "btnHigherCessAcHelp"
        Me.btnHigherCessAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnHigherCessAcHelp.TabIndex = 84
        Me.btnHigherCessAcHelp.UseVisualStyleBackColor = True
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(4, 352)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(121, 13)
        Me.Label12.TabIndex = 83
        Me.Label12.Text = "HIGHER CESS A/C"
        '
        'txtCessAc
        '
        Me.txtCessAc.BackColor = System.Drawing.Color.White
        Me.txtCessAc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCessAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCessAc.Location = New System.Drawing.Point(173, 323)
        Me.txtCessAc.MaxLength = 50
        Me.txtCessAc.Name = "txtCessAc"
        Me.txtCessAc.ReadOnly = True
        Me.txtCessAc.Required = False
        Me.txtCessAc.ShowErrorIcon = True
        Me.txtCessAc.Size = New System.Drawing.Size(221, 21)
        Me.txtCessAc.TabIndex = 82
        Me.txtCessAc.TabStop = False
        Me.txtCessAc.TextBox = ""
        Me.txtCessAc.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnCessAcHelp
        '
        Me.btnCessAcHelp.AutoSize = True
        Me.btnCessAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCessAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCessAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCessAcHelp.Location = New System.Drawing.Point(395, 321)
        Me.btnCessAcHelp.Name = "btnCessAcHelp"
        Me.btnCessAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCessAcHelp.TabIndex = 81
        Me.btnCessAcHelp.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(4, 327)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(68, 13)
        Me.Label11.TabIndex = 80
        Me.Label11.Text = "CESS A/C"
        '
        'txtExciseAc
        '
        Me.txtExciseAc.BackColor = System.Drawing.Color.White
        Me.txtExciseAc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtExciseAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExciseAc.Location = New System.Drawing.Point(173, 233)
        Me.txtExciseAc.MaxLength = 50
        Me.txtExciseAc.Name = "txtExciseAc"
        Me.txtExciseAc.ReadOnly = True
        Me.txtExciseAc.Required = False
        Me.txtExciseAc.ShowErrorIcon = True
        Me.txtExciseAc.Size = New System.Drawing.Size(221, 21)
        Me.txtExciseAc.TabIndex = 79
        Me.txtExciseAc.TabStop = False
        Me.txtExciseAc.TextBox = ""
        Me.txtExciseAc.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnExciseAcHelp
        '
        Me.btnExciseAcHelp.AutoSize = True
        Me.btnExciseAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnExciseAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExciseAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExciseAcHelp.Location = New System.Drawing.Point(395, 231)
        Me.btnExciseAcHelp.Name = "btnExciseAcHelp"
        Me.btnExciseAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnExciseAcHelp.TabIndex = 78
        Me.btnExciseAcHelp.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(4, 237)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(82, 13)
        Me.Label10.TabIndex = 77
        Me.Label10.Text = "EXCISE A/C"
        '
        'txtDiscountAccount
        '
        Me.txtDiscountAccount.BackColor = System.Drawing.Color.White
        Me.txtDiscountAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiscountAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscountAccount.Location = New System.Drawing.Point(173, 208)
        Me.txtDiscountAccount.MaxLength = 50
        Me.txtDiscountAccount.Name = "txtDiscountAccount"
        Me.txtDiscountAccount.ReadOnly = True
        Me.txtDiscountAccount.Required = False
        Me.txtDiscountAccount.ShowErrorIcon = True
        Me.txtDiscountAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtDiscountAccount.TabIndex = 76
        Me.txtDiscountAccount.TabStop = False
        Me.txtDiscountAccount.TextBox = ""
        Me.txtDiscountAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnDiscountAcHelp
        '
        Me.btnDiscountAcHelp.AutoSize = True
        Me.btnDiscountAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnDiscountAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDiscountAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDiscountAcHelp.Location = New System.Drawing.Point(395, 206)
        Me.btnDiscountAcHelp.Name = "btnDiscountAcHelp"
        Me.btnDiscountAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnDiscountAcHelp.TabIndex = 75
        Me.btnDiscountAcHelp.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(4, 212)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(102, 13)
        Me.Label9.TabIndex = 74
        Me.Label9.Text = "DISCOUNT A/C"
        '
        'txtPurchaseAddVatAccount
        '
        Me.txtPurchaseAddVatAccount.BackColor = System.Drawing.Color.White
        Me.txtPurchaseAddVatAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseAddVatAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurchaseAddVatAccount.Location = New System.Drawing.Point(173, 83)
        Me.txtPurchaseAddVatAccount.MaxLength = 50
        Me.txtPurchaseAddVatAccount.Name = "txtPurchaseAddVatAccount"
        Me.txtPurchaseAddVatAccount.ReadOnly = True
        Me.txtPurchaseAddVatAccount.Required = False
        Me.txtPurchaseAddVatAccount.ShowErrorIcon = True
        Me.txtPurchaseAddVatAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtPurchaseAddVatAccount.TabIndex = 73
        Me.txtPurchaseAddVatAccount.TabStop = False
        Me.txtPurchaseAddVatAccount.TextBox = ""
        Me.txtPurchaseAddVatAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnPurchaseAddVATAccountHelp
        '
        Me.btnPurchaseAddVATAccountHelp.AutoSize = True
        Me.btnPurchaseAddVATAccountHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPurchaseAddVATAccountHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchaseAddVATAccountHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchaseAddVATAccountHelp.Location = New System.Drawing.Point(395, 81)
        Me.btnPurchaseAddVATAccountHelp.Name = "btnPurchaseAddVATAccountHelp"
        Me.btnPurchaseAddVATAccountHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnPurchaseAddVATAccountHelp.TabIndex = 72
        Me.btnPurchaseAddVATAccountHelp.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(4, 87)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(163, 13)
        Me.Label8.TabIndex = 71
        Me.Label8.Text = "PURCHASE ADD VAT A/C"
        '
        'txtCardChargesAc
        '
        Me.txtCardChargesAc.BackColor = System.Drawing.Color.White
        Me.txtCardChargesAc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCardChargesAc.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCardChargesAc.Location = New System.Drawing.Point(173, 396)
        Me.txtCardChargesAc.MaxLength = 50
        Me.txtCardChargesAc.Name = "txtCardChargesAc"
        Me.txtCardChargesAc.ReadOnly = True
        Me.txtCardChargesAc.Required = False
        Me.txtCardChargesAc.ShowErrorIcon = True
        Me.txtCardChargesAc.Size = New System.Drawing.Size(221, 21)
        Me.txtCardChargesAc.TabIndex = 70
        Me.txtCardChargesAc.TabStop = False
        Me.txtCardChargesAc.TextBox = ""
        Me.txtCardChargesAc.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnCardChargesAcHelp
        '
        Me.btnCardChargesAcHelp.AutoSize = True
        Me.btnCardChargesAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCardChargesAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCardChargesAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCardChargesAcHelp.Location = New System.Drawing.Point(395, 394)
        Me.btnCardChargesAcHelp.Name = "btnCardChargesAcHelp"
        Me.btnCardChargesAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCardChargesAcHelp.TabIndex = 69
        Me.btnCardChargesAcHelp.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(4, 400)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(133, 13)
        Me.Label7.TabIndex = 68
        Me.Label7.Text = "CARD CHARGES A/C"
        '
        'txtCardSalesAccount
        '
        Me.txtCardSalesAccount.BackColor = System.Drawing.Color.White
        Me.txtCardSalesAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCardSalesAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCardSalesAccount.Location = New System.Drawing.Point(595, 134)
        Me.txtCardSalesAccount.MaxLength = 50
        Me.txtCardSalesAccount.Name = "txtCardSalesAccount"
        Me.txtCardSalesAccount.ReadOnly = True
        Me.txtCardSalesAccount.Required = False
        Me.txtCardSalesAccount.ShowErrorIcon = True
        Me.txtCardSalesAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtCardSalesAccount.TabIndex = 67
        Me.txtCardSalesAccount.TabStop = False
        Me.txtCardSalesAccount.TextBox = ""
        Me.txtCardSalesAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(455, 138)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(114, 13)
        Me.Label6.TabIndex = 65
        Me.Label6.Text = "CARD SALES A/C"
        '
        'txtBadDebtsAccount
        '
        Me.txtBadDebtsAccount.BackColor = System.Drawing.Color.White
        Me.txtBadDebtsAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBadDebtsAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBadDebtsAccount.Location = New System.Drawing.Point(173, 183)
        Me.txtBadDebtsAccount.MaxLength = 50
        Me.txtBadDebtsAccount.Name = "txtBadDebtsAccount"
        Me.txtBadDebtsAccount.ReadOnly = True
        Me.txtBadDebtsAccount.Required = False
        Me.txtBadDebtsAccount.ShowErrorIcon = True
        Me.txtBadDebtsAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtBadDebtsAccount.TabIndex = 64
        Me.txtBadDebtsAccount.TabStop = False
        Me.txtBadDebtsAccount.TextBox = ""
        Me.txtBadDebtsAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnBadDebtsAcHelp
        '
        Me.btnBadDebtsAcHelp.AutoSize = True
        Me.btnBadDebtsAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnBadDebtsAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBadDebtsAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBadDebtsAcHelp.Location = New System.Drawing.Point(395, 181)
        Me.btnBadDebtsAcHelp.Name = "btnBadDebtsAcHelp"
        Me.btnBadDebtsAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnBadDebtsAcHelp.TabIndex = 63
        Me.btnBadDebtsAcHelp.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(4, 187)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(165, 13)
        Me.Label4.TabIndex = 62
        Me.Label4.Text = "BAD DEBTS (KASAR) A/C"
        '
        'txtCashPurchaseAccount
        '
        Me.txtCashPurchaseAccount.BackColor = System.Drawing.Color.White
        Me.txtCashPurchaseAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashPurchaseAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCashPurchaseAccount.Location = New System.Drawing.Point(173, 33)
        Me.txtCashPurchaseAccount.MaxLength = 50
        Me.txtCashPurchaseAccount.Name = "txtCashPurchaseAccount"
        Me.txtCashPurchaseAccount.ReadOnly = True
        Me.txtCashPurchaseAccount.Required = False
        Me.txtCashPurchaseAccount.ShowErrorIcon = True
        Me.txtCashPurchaseAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtCashPurchaseAccount.TabIndex = 61
        Me.txtCashPurchaseAccount.TabStop = False
        Me.txtCashPurchaseAccount.TextBox = ""
        Me.txtCashPurchaseAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnCashPurchaseAcHelp
        '
        Me.btnCashPurchaseAcHelp.AutoSize = True
        Me.btnCashPurchaseAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnCashPurchaseAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCashPurchaseAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCashPurchaseAcHelp.Location = New System.Drawing.Point(395, 31)
        Me.btnCashPurchaseAcHelp.Name = "btnCashPurchaseAcHelp"
        Me.btnCashPurchaseAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnCashPurchaseAcHelp.TabIndex = 60
        Me.btnCashPurchaseAcHelp.UseVisualStyleBackColor = True
        '
        'txtCashSalesAccount
        '
        Me.txtCashSalesAccount.BackColor = System.Drawing.Color.White
        Me.txtCashSalesAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCashSalesAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCashSalesAccount.Location = New System.Drawing.Point(595, 33)
        Me.txtCashSalesAccount.MaxLength = 50
        Me.txtCashSalesAccount.Name = "txtCashSalesAccount"
        Me.txtCashSalesAccount.ReadOnly = True
        Me.txtCashSalesAccount.Required = False
        Me.txtCashSalesAccount.ShowErrorIcon = True
        Me.txtCashSalesAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtCashSalesAccount.TabIndex = 59
        Me.txtCashSalesAccount.TabStop = False
        Me.txtCashSalesAccount.TextBox = ""
        Me.txtCashSalesAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'txtPurchaseVATAccount
        '
        Me.txtPurchaseVATAccount.BackColor = System.Drawing.Color.White
        Me.txtPurchaseVATAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseVATAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurchaseVATAccount.Location = New System.Drawing.Point(173, 58)
        Me.txtPurchaseVATAccount.MaxLength = 50
        Me.txtPurchaseVATAccount.Name = "txtPurchaseVATAccount"
        Me.txtPurchaseVATAccount.ReadOnly = True
        Me.txtPurchaseVATAccount.Required = False
        Me.txtPurchaseVATAccount.ShowErrorIcon = True
        Me.txtPurchaseVATAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtPurchaseVATAccount.TabIndex = 57
        Me.txtPurchaseVATAccount.TabStop = False
        Me.txtPurchaseVATAccount.TextBox = ""
        Me.txtPurchaseVATAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnPurchaseVATAcHelp
        '
        Me.btnPurchaseVATAcHelp.AutoSize = True
        Me.btnPurchaseVATAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPurchaseVATAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchaseVATAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchaseVATAcHelp.Location = New System.Drawing.Point(395, 56)
        Me.btnPurchaseVATAcHelp.Name = "btnPurchaseVATAcHelp"
        Me.btnPurchaseVATAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnPurchaseVATAcHelp.TabIndex = 56
        Me.btnPurchaseVATAcHelp.UseVisualStyleBackColor = True
        '
        'txtSalesAccount
        '
        Me.txtSalesAccount.BackColor = System.Drawing.Color.White
        Me.txtSalesAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSalesAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSalesAccount.Location = New System.Drawing.Point(595, 8)
        Me.txtSalesAccount.MaxLength = 50
        Me.txtSalesAccount.Name = "txtSalesAccount"
        Me.txtSalesAccount.ReadOnly = True
        Me.txtSalesAccount.Required = False
        Me.txtSalesAccount.ShowErrorIcon = True
        Me.txtSalesAccount.Size = New System.Drawing.Size(213, 21)
        Me.txtSalesAccount.TabIndex = 55
        Me.txtSalesAccount.TabStop = False
        Me.txtSalesAccount.TextBox = ""
        Me.txtSalesAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'txtPurchaseAccount
        '
        Me.txtPurchaseAccount.BackColor = System.Drawing.Color.White
        Me.txtPurchaseAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurchaseAccount.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurchaseAccount.Location = New System.Drawing.Point(173, 8)
        Me.txtPurchaseAccount.MaxLength = 50
        Me.txtPurchaseAccount.Name = "txtPurchaseAccount"
        Me.txtPurchaseAccount.ReadOnly = True
        Me.txtPurchaseAccount.Required = False
        Me.txtPurchaseAccount.ShowErrorIcon = True
        Me.txtPurchaseAccount.Size = New System.Drawing.Size(221, 21)
        Me.txtPurchaseAccount.TabIndex = 53
        Me.txtPurchaseAccount.TabStop = False
        Me.txtPurchaseAccount.TextBox = ""
        Me.txtPurchaseAccount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnPurchaseAcHelp
        '
        Me.btnPurchaseAcHelp.AutoSize = True
        Me.btnPurchaseAcHelp.BackgroundImage = Global.GUI.My.Resources.Resources.search
        Me.btnPurchaseAcHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPurchaseAcHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPurchaseAcHelp.Location = New System.Drawing.Point(395, 6)
        Me.btnPurchaseAcHelp.Name = "btnPurchaseAcHelp"
        Me.btnPurchaseAcHelp.Size = New System.Drawing.Size(30, 24)
        Me.btnPurchaseAcHelp.TabIndex = 52
        Me.btnPurchaseAcHelp.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(4, 37)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(141, 13)
        Me.Label3.TabIndex = 51
        Me.Label3.Text = "CASH PURCHASE A/C"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(455, 37)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(114, 13)
        Me.Label2.TabIndex = 50
        Me.Label2.Text = "CASH SALES A/C"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 13)
        Me.Label1.TabIndex = 49
        Me.Label1.Text = "PURCHASE VAT A/C"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(455, 12)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(76, 13)
        Me.Label14.TabIndex = 48
        Me.Label14.Text = "SALES A/C"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(4, 12)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "PURCHASE A/C"
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(3, 3)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(848, 440)
        Me.pnlHelpGrid.TabIndex = 39
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(776, 5)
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
        Me.btnHelpClose.Location = New System.Drawing.Point(809, 5)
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
        Me.SearchControl.Size = New System.Drawing.Size(843, 404)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'frmAccountSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(863, 477)
        Me.Controls.Add(Me.TabControlMain)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmAccountSetup"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Account Setup"
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCashPurchaseAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnCashPurchaseAcHelp As System.Windows.Forms.Button
    Friend WithEvents txtCashSalesAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnCashSalesAcHelp As System.Windows.Forms.Button
    Friend WithEvents txtPurchaseVATAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnPurchaseVATAcHelp As System.Windows.Forms.Button
    Friend WithEvents txtSalesAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnSalesAcHelp As System.Windows.Forms.Button
    Friend WithEvents txtPurchaseAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnPurchaseAcHelp As System.Windows.Forms.Button
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents txtBadDebtsAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnBadDebtsAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtCardSalesAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnCardSalesAc As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtCardChargesAc As platinumTextbox.platinumTextBox
    Friend WithEvents btnCardChargesAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseAddVatAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnPurchaseAddVATAccountHelp As System.Windows.Forms.Button
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnDiscountAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtHigherCessAc As platinumTextbox.platinumTextBox
    Friend WithEvents btnHigherCessAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtCessAc As platinumTextbox.platinumTextBox
    Friend WithEvents btnCessAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtExciseAc As platinumTextbox.platinumTextBox
    Friend WithEvents btnExciseAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtPurchaseCSTAc As platinumTextbox.platinumTextBox
    Friend WithEvents btnPurchaseCSTAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtFreightAc As platinumTextbox.platinumTextBox
    Friend WithEvents btnFreightAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtSalaryAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnSalaryAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtProductionAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnProductionAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtSalesCSTAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnSalesCSTAc As System.Windows.Forms.Button
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtSalesAddVATAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnSalesAddVATAc As System.Windows.Forms.Button
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtSalesVATAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnSalesVATAc As System.Windows.Forms.Button
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtCouponExpenseAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnCouponExpenseAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtCouponIssueAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnCouponIssueAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtServiceTaxAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnServiceHelpAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtLoanAccount As platinumTextbox.platinumTextBox
    Friend WithEvents btnLoanAcHelp As System.Windows.Forms.Button
    Friend WithEvents Label24 As System.Windows.Forms.Label
End Class
