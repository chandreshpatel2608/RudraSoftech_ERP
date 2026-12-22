<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStockUpdate
    Inherits System.Windows.Forms.Form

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
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStockUpdate))
        Me.pnlDBAccountBalance = New System.Windows.Forms.Panel
        Me.txtCommission = New platinumTextbox.platinumTextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtSellRate = New platinumTextbox.platinumTextBox
        Me.txtCostRate = New platinumTextbox.platinumTextBox
        Me.txtStock = New platinumTextbox.platinumTextBox
        Me.txtColor = New platinumTextbox.platinumTextBox
        Me.txtSize = New platinumTextbox.platinumTextBox
        Me.txtPattern = New platinumTextbox.platinumTextBox
        Me.txtReferenceNo = New platinumTextbox.platinumTextBox
        Me.txtBrand = New platinumTextbox.platinumTextBox
        Me.txtItemName = New platinumTextbox.platinumTextBox
        Me.txtStockDate = New platinumTextbox.platinumTextBox
        Me.txtBarCode = New platinumTextbox.platinumTextBox
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.ToolStrip3 = New System.Windows.Forms.ToolStrip
        Me.tsLblAccountBalance = New System.Windows.Forms.ToolStripLabel
        Me.btnUpdate = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtChangeMRP = New platinumTextbox.platinumTextBox
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.dtpFromdate = New System.Windows.Forms.DateTimePicker
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.txtMRPTo = New platinumTextbox.platinumTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtMRPFrom = New platinumTextbox.platinumTextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtChangeCommission = New platinumTextbox.platinumTextBox
        Me.lblSelectedItem = New System.Windows.Forms.Label
        Me.chkCheckAll = New System.Windows.Forms.CheckBox
        Me.txtChangeSaleRate = New platinumTextbox.platinumTextBox
        Me.txtChangeDiscountPercentage = New platinumTextbox.platinumTextBox
        Me.dgStock = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BarCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCategory = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Brand = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DesignNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ColorName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Stock = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CostRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.MRP = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SellRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DiscountPercentage = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesManCommission = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.chkSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.pnlDBAccountBalance.SuspendLayout()
        Me.ToolStrip3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgStock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlDBAccountBalance
        '
        Me.pnlDBAccountBalance.BackColor = System.Drawing.Color.Transparent
        Me.pnlDBAccountBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlDBAccountBalance.Controls.Add(Me.txtCommission)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label13)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtSellRate)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtCostRate)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtStock)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtColor)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtSize)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtPattern)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtReferenceNo)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtBrand)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtItemName)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtStockDate)
        Me.pnlDBAccountBalance.Controls.Add(Me.txtBarCode)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label11)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label10)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label9)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label5)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label6)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label7)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label8)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label3)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label4)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label1)
        Me.pnlDBAccountBalance.Controls.Add(Me.Label2)
        Me.pnlDBAccountBalance.Controls.Add(Me.ToolStrip3)
        Me.pnlDBAccountBalance.Location = New System.Drawing.Point(0, 0)
        Me.pnlDBAccountBalance.Name = "pnlDBAccountBalance"
        Me.pnlDBAccountBalance.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.pnlDBAccountBalance.Size = New System.Drawing.Size(1018, 73)
        Me.pnlDBAccountBalance.TabIndex = 17
        '
        'txtCommission
        '
        Me.txtCommission.BackColor = System.Drawing.Color.White
        Me.txtCommission.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCommission.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCommission.Location = New System.Drawing.Point(847, 48)
        Me.txtCommission.MaxLength = 50
        Me.txtCommission.Name = "txtCommission"
        Me.txtCommission.Required = False
        Me.txtCommission.ShowErrorIcon = True
        Me.txtCommission.Size = New System.Drawing.Size(78, 20)
        Me.txtCommission.TabIndex = 79
        Me.txtCommission.TextBox = ""
        Me.txtCommission.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(847, 30)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(85, 13)
        Me.Label13.TabIndex = 78
        Me.Label13.Text = "Commission"
        '
        'txtSellRate
        '
        Me.txtSellRate.BackColor = System.Drawing.Color.White
        Me.txtSellRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSellRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSellRate.Location = New System.Drawing.Point(729, 48)
        Me.txtSellRate.MaxLength = 50
        Me.txtSellRate.Name = "txtSellRate"
        Me.txtSellRate.Required = False
        Me.txtSellRate.ShowErrorIcon = True
        Me.txtSellRate.Size = New System.Drawing.Size(68, 20)
        Me.txtSellRate.TabIndex = 77
        Me.txtSellRate.TextBox = ""
        Me.txtSellRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtCostRate
        '
        Me.txtCostRate.BackColor = System.Drawing.Color.White
        Me.txtCostRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCostRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCostRate.Location = New System.Drawing.Point(660, 48)
        Me.txtCostRate.MaxLength = 50
        Me.txtCostRate.Name = "txtCostRate"
        Me.txtCostRate.Required = False
        Me.txtCostRate.ShowErrorIcon = True
        Me.txtCostRate.Size = New System.Drawing.Size(68, 20)
        Me.txtCostRate.TabIndex = 76
        Me.txtCostRate.TextBox = ""
        Me.txtCostRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStock
        '
        Me.txtStock.BackColor = System.Drawing.Color.White
        Me.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStock.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStock.Location = New System.Drawing.Point(610, 48)
        Me.txtStock.MaxLength = 50
        Me.txtStock.Name = "txtStock"
        Me.txtStock.Required = False
        Me.txtStock.ShowErrorIcon = True
        Me.txtStock.Size = New System.Drawing.Size(49, 20)
        Me.txtStock.TabIndex = 75
        Me.txtStock.TextBox = ""
        Me.txtStock.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtColor
        '
        Me.txtColor.BackColor = System.Drawing.Color.White
        Me.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtColor.Location = New System.Drawing.Point(560, 48)
        Me.txtColor.MaxLength = 50
        Me.txtColor.Name = "txtColor"
        Me.txtColor.Required = False
        Me.txtColor.ShowErrorIcon = True
        Me.txtColor.Size = New System.Drawing.Size(49, 20)
        Me.txtColor.TabIndex = 74
        Me.txtColor.TextBox = ""
        Me.txtColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.Color.White
        Me.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSize.Location = New System.Drawing.Point(508, 48)
        Me.txtSize.MaxLength = 50
        Me.txtSize.Name = "txtSize"
        Me.txtSize.Required = False
        Me.txtSize.ShowErrorIcon = True
        Me.txtSize.Size = New System.Drawing.Size(51, 20)
        Me.txtSize.TabIndex = 73
        Me.txtSize.TextBox = ""
        Me.txtSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtPattern
        '
        Me.txtPattern.BackColor = System.Drawing.Color.White
        Me.txtPattern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPattern.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPattern.Location = New System.Drawing.Point(798, 48)
        Me.txtPattern.MaxLength = 50
        Me.txtPattern.Name = "txtPattern"
        Me.txtPattern.Required = False
        Me.txtPattern.ShowErrorIcon = True
        Me.txtPattern.Size = New System.Drawing.Size(48, 20)
        Me.txtPattern.TabIndex = 72
        Me.txtPattern.TextBox = ""
        Me.txtPattern.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtReferenceNo
        '
        Me.txtReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReferenceNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReferenceNo.Location = New System.Drawing.Point(420, 48)
        Me.txtReferenceNo.MaxLength = 50
        Me.txtReferenceNo.Name = "txtReferenceNo"
        Me.txtReferenceNo.Required = False
        Me.txtReferenceNo.ShowErrorIcon = True
        Me.txtReferenceNo.Size = New System.Drawing.Size(87, 20)
        Me.txtReferenceNo.TabIndex = 71
        Me.txtReferenceNo.TextBox = ""
        Me.txtReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBrand
        '
        Me.txtBrand.BackColor = System.Drawing.Color.White
        Me.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrand.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrand.Location = New System.Drawing.Point(329, 48)
        Me.txtBrand.MaxLength = 50
        Me.txtBrand.Name = "txtBrand"
        Me.txtBrand.Required = False
        Me.txtBrand.ShowErrorIcon = True
        Me.txtBrand.Size = New System.Drawing.Size(90, 20)
        Me.txtBrand.TabIndex = 70
        Me.txtBrand.TextBox = ""
        Me.txtBrand.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtItemName
        '
        Me.txtItemName.BackColor = System.Drawing.Color.White
        Me.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemName.Location = New System.Drawing.Point(188, 48)
        Me.txtItemName.MaxLength = 50
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.Required = False
        Me.txtItemName.ShowErrorIcon = True
        Me.txtItemName.Size = New System.Drawing.Size(140, 20)
        Me.txtItemName.TabIndex = 69
        Me.txtItemName.TextBox = ""
        Me.txtItemName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStockDate
        '
        Me.txtStockDate.BackColor = System.Drawing.Color.White
        Me.txtStockDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStockDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStockDate.Location = New System.Drawing.Point(85, 48)
        Me.txtStockDate.MaxLength = 50
        Me.txtStockDate.Name = "txtStockDate"
        Me.txtStockDate.Required = False
        Me.txtStockDate.ShowErrorIcon = True
        Me.txtStockDate.Size = New System.Drawing.Size(102, 20)
        Me.txtStockDate.TabIndex = 68
        Me.txtStockDate.TextBox = ""
        Me.txtStockDate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBarCode
        '
        Me.txtBarCode.BackColor = System.Drawing.Color.White
        Me.txtBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarCode.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarCode.Location = New System.Drawing.Point(2, 48)
        Me.txtBarCode.MaxLength = 50
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.Required = False
        Me.txtBarCode.ShowErrorIcon = True
        Me.txtBarCode.Size = New System.Drawing.Size(82, 20)
        Me.txtBarCode.TabIndex = 67
        Me.txtBarCode.TextBox = ""
        Me.txtBarCode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(729, 30)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(68, 13)
        Me.Label11.TabIndex = 39
        Me.Label11.Text = "Sale Rate"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(660, 30)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(68, 13)
        Me.Label10.TabIndex = 38
        Me.Label10.Text = "Cost Rate"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(610, 30)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(43, 13)
        Me.Label9.TabIndex = 37
        Me.Label9.Text = "Stock"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(562, 30)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(41, 13)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Color"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(508, 30)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(34, 13)
        Me.Label6.TabIndex = 29
        Me.Label6.Text = "Size"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(798, 30)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 13)
        Me.Label7.TabIndex = 27
        Me.Label7.Text = "Dis. %"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(420, 30)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(72, 13)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = "Design No"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(329, 30)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 13)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "Brand"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(188, 30)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 13)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Item Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(84, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Date"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(2, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Barcode"
        '
        'ToolStrip3
        '
        Me.ToolStrip3.AutoSize = False
        Me.ToolStrip3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip3.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip3.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsLblAccountBalance, Me.btnUpdate, Me.ToolStripSeparator1})
        Me.ToolStrip3.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip3.Name = "ToolStrip3"
        Me.ToolStrip3.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ToolStrip3.Size = New System.Drawing.Size(1016, 25)
        Me.ToolStrip3.TabIndex = 1
        Me.ToolStrip3.Text = "ToolStrip3"
        '
        'tsLblAccountBalance
        '
        Me.tsLblAccountBalance.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.tsLblAccountBalance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.tsLblAccountBalance.Name = "tsLblAccountBalance"
        Me.tsLblAccountBalance.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.tsLblAccountBalance.Size = New System.Drawing.Size(117, 22)
        Me.tsLblAccountBalance.Text = "Stock Updation..."
        '
        'btnUpdate
        '
        Me.btnUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnUpdate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnUpdate.Image = Global.GUI.My.Resources.Resources.Save
        Me.btnUpdate.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(74, 22)
        Me.btnUpdate.Text = "&Update"
        Me.btnUpdate.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtChangeMRP)
        Me.Panel1.Controls.Add(Me.dtpToDate)
        Me.Panel1.Controls.Add(Me.dtpFromdate)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.txtMRPTo)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.txtMRPFrom)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.txtChangeCommission)
        Me.Panel1.Controls.Add(Me.lblSelectedItem)
        Me.Panel1.Controls.Add(Me.chkCheckAll)
        Me.Panel1.Controls.Add(Me.txtChangeSaleRate)
        Me.Panel1.Controls.Add(Me.txtChangeDiscountPercentage)
        Me.Panel1.Controls.Add(Me.dgStock)
        Me.Panel1.Location = New System.Drawing.Point(1, 74)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Panel1.Size = New System.Drawing.Size(1017, 496)
        Me.Panel1.TabIndex = 18
        '
        'txtChangeMRP
        '
        Me.txtChangeMRP.BackColor = System.Drawing.Color.White
        Me.txtChangeMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChangeMRP.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChangeMRP.Location = New System.Drawing.Point(682, 3)
        Me.txtChangeMRP.MaxLength = 50
        Me.txtChangeMRP.Name = "txtChangeMRP"
        Me.txtChangeMRP.Required = False
        Me.txtChangeMRP.ShowErrorIcon = True
        Me.txtChangeMRP.Size = New System.Drawing.Size(65, 20)
        Me.txtChangeMRP.TabIndex = 95
        Me.txtChangeMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtChangeMRP.TextBox = ""
        Me.txtChangeMRP.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dtpToDate
        '
        Me.dtpToDate.Checked = False
        Me.dtpToDate.CustomFormat = "dd/MM/yy"
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(246, 3)
        Me.dtpToDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpToDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.ShowCheckBox = True
        Me.dtpToDate.ShowUpDown = True
        Me.dtpToDate.Size = New System.Drawing.Size(116, 20)
        Me.dtpToDate.TabIndex = 94
        Me.dtpToDate.TabStop = False
        '
        'dtpFromdate
        '
        Me.dtpFromdate.Checked = False
        Me.dtpFromdate.CustomFormat = "dd/MM/yy"
        Me.dtpFromdate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dtpFromdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromdate.Location = New System.Drawing.Point(103, 3)
        Me.dtpFromdate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpFromdate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpFromdate.Name = "dtpFromdate"
        Me.dtpFromdate.ShowCheckBox = True
        Me.dtpFromdate.ShowUpDown = True
        Me.dtpFromdate.Size = New System.Drawing.Size(115, 20)
        Me.dtpFromdate.TabIndex = 93
        Me.dtpFromdate.TabStop = False
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(223, 7)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(17, 13)
        Me.Label16.TabIndex = 92
        Me.Label16.Text = "&&"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(6, 7)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(96, 13)
        Me.Label17.TabIndex = 90
        Me.Label17.Text = "Date Between"
        '
        'txtMRPTo
        '
        Me.txtMRPTo.BackColor = System.Drawing.Color.White
        Me.txtMRPTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMRPTo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMRPTo.Location = New System.Drawing.Point(583, 3)
        Me.txtMRPTo.MaxLength = 50
        Me.txtMRPTo.Name = "txtMRPTo"
        Me.txtMRPTo.Required = False
        Me.txtMRPTo.ShowErrorIcon = True
        Me.txtMRPTo.Size = New System.Drawing.Size(68, 20)
        Me.txtMRPTo.TabIndex = 89
        Me.txtMRPTo.TextBox = ""
        Me.txtMRPTo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(546, 7)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(32, 13)
        Me.Label15.TabIndex = 88
        Me.Label15.Text = "And"
        '
        'txtMRPFrom
        '
        Me.txtMRPFrom.BackColor = System.Drawing.Color.White
        Me.txtMRPFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMRPFrom.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMRPFrom.Location = New System.Drawing.Point(474, 3)
        Me.txtMRPFrom.MaxLength = 50
        Me.txtMRPFrom.Name = "txtMRPFrom"
        Me.txtMRPFrom.Required = False
        Me.txtMRPFrom.ShowErrorIcon = True
        Me.txtMRPFrom.Size = New System.Drawing.Size(68, 20)
        Me.txtMRPFrom.TabIndex = 87
        Me.txtMRPFrom.TextBox = ""
        Me.txtMRPFrom.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(369, 7)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(100, 13)
        Me.Label14.TabIndex = 86
        Me.Label14.Text = "M.R.P Between"
        '
        'txtChangeCommission
        '
        Me.txtChangeCommission.BackColor = System.Drawing.Color.White
        Me.txtChangeCommission.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChangeCommission.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChangeCommission.Location = New System.Drawing.Point(866, 3)
        Me.txtChangeCommission.MaxLength = 50
        Me.txtChangeCommission.Name = "txtChangeCommission"
        Me.txtChangeCommission.Required = False
        Me.txtChangeCommission.ShowErrorIcon = True
        Me.txtChangeCommission.Size = New System.Drawing.Size(78, 20)
        Me.txtChangeCommission.TabIndex = 85
        Me.txtChangeCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtChangeCommission.TextBox = ""
        Me.txtChangeCommission.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'lblSelectedItem
        '
        Me.lblSelectedItem.AutoSize = True
        Me.lblSelectedItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSelectedItem.ForeColor = System.Drawing.Color.Red
        Me.lblSelectedItem.Location = New System.Drawing.Point(3, 6)
        Me.lblSelectedItem.Name = "lblSelectedItem"
        Me.lblSelectedItem.Size = New System.Drawing.Size(0, 13)
        Me.lblSelectedItem.TabIndex = 84
        '
        'chkCheckAll
        '
        Me.chkCheckAll.AutoSize = True
        Me.chkCheckAll.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkCheckAll.Location = New System.Drawing.Point(970, 6)
        Me.chkCheckAll.Name = "chkCheckAll"
        Me.chkCheckAll.Size = New System.Drawing.Size(43, 17)
        Me.chkCheckAll.TabIndex = 83
        Me.chkCheckAll.Text = "All"
        Me.chkCheckAll.UseVisualStyleBackColor = True
        '
        'txtChangeSaleRate
        '
        Me.txtChangeSaleRate.BackColor = System.Drawing.Color.White
        Me.txtChangeSaleRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChangeSaleRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChangeSaleRate.Location = New System.Drawing.Point(748, 3)
        Me.txtChangeSaleRate.MaxLength = 50
        Me.txtChangeSaleRate.Name = "txtChangeSaleRate"
        Me.txtChangeSaleRate.Required = False
        Me.txtChangeSaleRate.ShowErrorIcon = True
        Me.txtChangeSaleRate.Size = New System.Drawing.Size(68, 20)
        Me.txtChangeSaleRate.TabIndex = 81
        Me.txtChangeSaleRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtChangeSaleRate.TextBox = ""
        Me.txtChangeSaleRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtChangeDiscountPercentage
        '
        Me.txtChangeDiscountPercentage.BackColor = System.Drawing.Color.White
        Me.txtChangeDiscountPercentage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtChangeDiscountPercentage.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChangeDiscountPercentage.Location = New System.Drawing.Point(817, 3)
        Me.txtChangeDiscountPercentage.MaxLength = 50
        Me.txtChangeDiscountPercentage.Name = "txtChangeDiscountPercentage"
        Me.txtChangeDiscountPercentage.Required = False
        Me.txtChangeDiscountPercentage.ShowErrorIcon = True
        Me.txtChangeDiscountPercentage.Size = New System.Drawing.Size(48, 20)
        Me.txtChangeDiscountPercentage.TabIndex = 80
        Me.txtChangeDiscountPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtChangeDiscountPercentage.TextBox = ""
        Me.txtChangeDiscountPercentage.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgStock
        '
        Me.dgStock.AllowUserToAddRows = False
        Me.dgStock.AllowUserToDeleteRows = False
        Me.dgStock.AllowUserToResizeRows = False
        Me.dgStock.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgStock.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgStock.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgStock.ColumnHeadersHeight = 25
        Me.dgStock.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BarCode, Me.ItemCategory, Me.ItemName, Me.Brand, Me.DesignNo, Me.SizeName, Me.ColorName, Me.Stock, Me.CostRate, Me.MRP, Me.SellRate, Me.DiscountPercentage, Me.SalesManCommission, Me.chkSelect})
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgStock.DefaultCellStyle = DataGridViewCellStyle11
        Me.dgStock.EnableHeadersVisualStyles = False
        Me.dgStock.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgStock.Location = New System.Drawing.Point(1, 28)
        Me.dgStock.Name = "dgStock"
        Me.dgStock.RowHeadersVisible = False
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White
        Me.dgStock.RowsDefaultCellStyle = DataGridViewCellStyle12
        Me.dgStock.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgStock.Size = New System.Drawing.Size(1013, 464)
        Me.dgStock.TabIndex = 2
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.Visible = False
        '
        'BarCode
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BarCode.DefaultCellStyle = DataGridViewCellStyle2
        Me.BarCode.HeaderText = "BarCode"
        Me.BarCode.Name = "BarCode"
        Me.BarCode.Width = 80
        '
        'ItemCategory
        '
        DataGridViewCellStyle3.Format = "dd-MM-yyyy"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.ItemCategory.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemCategory.HeaderText = "Date"
        Me.ItemCategory.Name = "ItemCategory"
        Me.ItemCategory.ReadOnly = True
        Me.ItemCategory.Width = 80
        '
        'ItemName
        '
        Me.ItemName.HeaderText = "Item Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 141
        '
        'Brand
        '
        Me.Brand.HeaderText = "Brand"
        Me.Brand.Name = "Brand"
        Me.Brand.ReadOnly = True
        Me.Brand.Width = 80
        '
        'DesignNo
        '
        Me.DesignNo.HeaderText = "Design No"
        Me.DesignNo.Name = "DesignNo"
        Me.DesignNo.Width = 80
        '
        'SizeName
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        Me.SizeName.DefaultCellStyle = DataGridViewCellStyle4
        Me.SizeName.HeaderText = "Size"
        Me.SizeName.Name = "SizeName"
        Me.SizeName.ReadOnly = True
        Me.SizeName.Width = 50
        '
        'ColorName
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        Me.ColorName.DefaultCellStyle = DataGridViewCellStyle5
        Me.ColorName.HeaderText = "Color"
        Me.ColorName.Name = "ColorName"
        Me.ColorName.ReadOnly = True
        Me.ColorName.Width = 50
        '
        'Stock
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N0"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.Stock.DefaultCellStyle = DataGridViewCellStyle6
        Me.Stock.HeaderText = "Stock"
        Me.Stock.Name = "Stock"
        Me.Stock.ReadOnly = True
        Me.Stock.Width = 50
        '
        'CostRate
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.CostRate.DefaultCellStyle = DataGridViewCellStyle7
        Me.CostRate.HeaderText = "Cost Rate"
        Me.CostRate.Name = "CostRate"
        Me.CostRate.ReadOnly = True
        Me.CostRate.Width = 70
        '
        'MRP
        '
        Me.MRP.HeaderText = "MRP"
        Me.MRP.Name = "MRP"
        Me.MRP.Width = 65
        '
        'SellRate
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = Nothing
        Me.SellRate.DefaultCellStyle = DataGridViewCellStyle8
        Me.SellRate.HeaderText = "Sale Rate"
        Me.SellRate.Name = "SellRate"
        Me.SellRate.Width = 70
        '
        'DiscountPercentage
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle9.Format = "N2"
        DataGridViewCellStyle9.NullValue = Nothing
        Me.DiscountPercentage.DefaultCellStyle = DataGridViewCellStyle9
        Me.DiscountPercentage.HeaderText = "Dis%"
        Me.DiscountPercentage.Name = "DiscountPercentage"
        Me.DiscountPercentage.Width = 50
        '
        'SalesManCommission
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = Nothing
        Me.SalesManCommission.DefaultCellStyle = DataGridViewCellStyle10
        Me.SalesManCommission.HeaderText = "Commission"
        Me.SalesManCommission.Name = "SalesManCommission"
        Me.SalesManCommission.Width = 80
        '
        'chkSelect
        '
        Me.chkSelect.HeaderText = ""
        Me.chkSelect.Name = "chkSelect"
        Me.chkSelect.Width = 40
        '
        'frmStockUpdate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1018, 570)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlDBAccountBalance)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MinimizeBox = False
        Me.Name = "frmStockUpdate"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stock Updates"
        Me.pnlDBAccountBalance.ResumeLayout(False)
        Me.pnlDBAccountBalance.PerformLayout()
        Me.ToolStrip3.ResumeLayout(False)
        Me.ToolStrip3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgStock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlDBAccountBalance As System.Windows.Forms.Panel
    Friend WithEvents txtSellRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtCostRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtStock As platinumTextbox.platinumTextBox
    Friend WithEvents txtColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtPattern As platinumTextbox.platinumTextBox
    Friend WithEvents txtReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtBrand As platinumTextbox.platinumTextBox
    Friend WithEvents txtItemName As platinumTextbox.platinumTextBox
    Friend WithEvents txtStockDate As platinumTextbox.platinumTextBox
    Friend WithEvents txtBarCode As platinumTextbox.platinumTextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ToolStrip3 As System.Windows.Forms.ToolStrip
    Friend WithEvents tsLblAccountBalance As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnUpdate As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents txtChangeSaleRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtChangeDiscountPercentage As platinumTextbox.platinumTextBox
    Friend WithEvents chkCheckAll As System.Windows.Forms.CheckBox
    Friend WithEvents lblSelectedItem As System.Windows.Forms.Label
    Friend WithEvents dgStock As System.Windows.Forms.DataGridView
    Friend WithEvents txtCommission As platinumTextbox.platinumTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtChangeCommission As platinumTextbox.platinumTextBox
    Friend WithEvents txtMRPTo As platinumTextbox.platinumTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtMRPFrom As platinumTextbox.platinumTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpFromdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtChangeMRP As platinumTextbox.platinumTextBox
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BarCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCategory As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Brand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DesignNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColorName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Stock As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CostRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MRP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SellRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DiscountPercentage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesManCommission As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chkSelect As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
