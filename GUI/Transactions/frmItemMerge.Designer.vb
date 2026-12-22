<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmItemMerge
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmItemMerge))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.grpOldItem = New System.Windows.Forms.GroupBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtFilterLotNo = New platinumTextbox.platinumTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtFilterColor = New platinumTextbox.platinumTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtFilterDesignNo = New platinumTextbox.platinumTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtFilterSize = New platinumTextbox.platinumTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtFilterItem = New platinumTextbox.platinumTextBox
        Me.txtOldBarcode = New platinumTextbox.platinumTextBox
        Me.lblStockQuantity = New System.Windows.Forms.Label
        Me.txtOldLotNo = New platinumTextbox.platinumTextBox
        Me.txtOldColor = New platinumTextbox.platinumTextBox
        Me.txtOldSize = New platinumTextbox.platinumTextBox
        Me.txtOldDesignNo = New platinumTextbox.platinumTextBox
        Me.txtOldPcs = New platinumTextbox.platinumTextBox
        Me.btnInchCalculator = New System.Windows.Forms.Button
        Me.txtOldAmount = New platinumTextbox.platinumTextBox
        Me.txtOldRate = New platinumTextbox.platinumTextBox
        Me.txtOldQuantity = New platinumTextbox.platinumTextBox
        Me.btnOldAdd = New System.Windows.Forms.Button
        Me.dgOldItemDetail = New System.Windows.Forms.DataGridView
        Me.TagItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BarCodeSales = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DesignNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ColorName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LotNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UOM = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Pcs = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesDelete = New System.Windows.Forms.DataGridViewButtonColumn
        Me.txtOldItemName = New platinumTextbox.platinumTextBox
        Me.grpNewItem = New System.Windows.Forms.GroupBox
        Me.txtNewMRP = New platinumTextbox.platinumTextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtNewLotNo = New platinumTextbox.platinumTextBox
        Me.txtNewColor = New platinumTextbox.platinumTextBox
        Me.txtNewSize = New platinumTextbox.platinumTextBox
        Me.txtNewDesignNo = New platinumTextbox.platinumTextBox
        Me.txtNewPcs = New platinumTextbox.platinumTextBox
        Me.Button1 = New System.Windows.Forms.Button
        Me.txtNewAmount = New platinumTextbox.platinumTextBox
        Me.txtNewCostRate = New platinumTextbox.platinumTextBox
        Me.txtNewQuantity = New platinumTextbox.platinumTextBox
        Me.btnNewAdd = New System.Windows.Forms.Button
        Me.dgNewItemDetail = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DesignCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ColorCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LotNoCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.NewItemMRP = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewButtonColumn1 = New System.Windows.Forms.DataGridViewButtonColumn
        Me.txtNewItemName = New platinumTextbox.platinumTextBox
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnRefreshHelp = New System.Windows.Forms.Button
        Me.SearchControl = New GUI.SearchControl
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.HeaderToolBar.SuspendLayout()
        Me.grpOldItem.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgOldItemDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpNewItem.SuspendLayout()
        CType(Me.dgNewItemDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.ToolStripSeparator4, Me.btnExit, Me.ToolStripLabel1})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(948, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 25
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnSave
        '
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.GUI.My.Resources.Resources.Save
        Me.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(43, 40)
        Me.btnSave.Text = "&Save"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 43)
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Image = CType(resources.GetObject("btnExit.Image"), System.Drawing.Image)
        Me.btnExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(36, 40)
        Me.btnExit.Text = "E&xit"
        Me.btnExit.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.AutoSize = False
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(130, 40)
        '
        'grpOldItem
        '
        Me.grpOldItem.Controls.Add(Me.Panel1)
        Me.grpOldItem.Controls.Add(Me.txtOldBarcode)
        Me.grpOldItem.Controls.Add(Me.lblStockQuantity)
        Me.grpOldItem.Controls.Add(Me.txtOldLotNo)
        Me.grpOldItem.Controls.Add(Me.txtOldColor)
        Me.grpOldItem.Controls.Add(Me.txtOldSize)
        Me.grpOldItem.Controls.Add(Me.txtOldDesignNo)
        Me.grpOldItem.Controls.Add(Me.txtOldPcs)
        Me.grpOldItem.Controls.Add(Me.btnInchCalculator)
        Me.grpOldItem.Controls.Add(Me.txtOldAmount)
        Me.grpOldItem.Controls.Add(Me.txtOldRate)
        Me.grpOldItem.Controls.Add(Me.txtOldQuantity)
        Me.grpOldItem.Controls.Add(Me.btnOldAdd)
        Me.grpOldItem.Controls.Add(Me.dgOldItemDetail)
        Me.grpOldItem.Controls.Add(Me.txtOldItemName)
        Me.grpOldItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpOldItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpOldItem.Location = New System.Drawing.Point(3, 47)
        Me.grpOldItem.Margin = New System.Windows.Forms.Padding(0)
        Me.grpOldItem.Name = "grpOldItem"
        Me.grpOldItem.Size = New System.Drawing.Size(944, 243)
        Me.grpOldItem.TabIndex = 0
        Me.grpOldItem.TabStop = False
        Me.grpOldItem.Text = "Item To Be Converted"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.txtFilterLotNo)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtFilterColor)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.txtFilterDesignNo)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtFilterSize)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtFilterItem)
        Me.Panel1.Location = New System.Drawing.Point(5, 18)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(934, 29)
        Me.Panel1.TabIndex = 197
        Me.Panel1.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(761, 7)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Lot No"
        '
        'txtFilterLotNo
        '
        Me.txtFilterLotNo.BackColor = System.Drawing.Color.White
        Me.txtFilterLotNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilterLotNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtFilterLotNo.ForeColor = System.Drawing.Color.Blue
        Me.txtFilterLotNo.Location = New System.Drawing.Point(814, 3)
        Me.txtFilterLotNo.MaxLength = 50
        Me.txtFilterLotNo.Name = "txtFilterLotNo"
        Me.txtFilterLotNo.Required = False
        Me.txtFilterLotNo.ShowErrorIcon = True
        Me.txtFilterLotNo.Size = New System.Drawing.Size(84, 20)
        Me.txtFilterLotNo.TabIndex = 11
        Me.txtFilterLotNo.TextBox = ""
        Me.txtFilterLotNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(625, 7)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(41, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Color"
        '
        'txtFilterColor
        '
        Me.txtFilterColor.BackColor = System.Drawing.Color.White
        Me.txtFilterColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilterColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtFilterColor.ForeColor = System.Drawing.Color.Blue
        Me.txtFilterColor.Location = New System.Drawing.Point(673, 3)
        Me.txtFilterColor.MaxLength = 50
        Me.txtFilterColor.Name = "txtFilterColor"
        Me.txtFilterColor.Required = False
        Me.txtFilterColor.ShowErrorIcon = True
        Me.txtFilterColor.Size = New System.Drawing.Size(84, 20)
        Me.txtFilterColor.TabIndex = 9
        Me.txtFilterColor.TextBox = ""
        Me.txtFilterColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(458, 7)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Design No"
        '
        'txtFilterDesignNo
        '
        Me.txtFilterDesignNo.BackColor = System.Drawing.Color.White
        Me.txtFilterDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilterDesignNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtFilterDesignNo.ForeColor = System.Drawing.Color.Blue
        Me.txtFilterDesignNo.Location = New System.Drawing.Point(536, 3)
        Me.txtFilterDesignNo.MaxLength = 50
        Me.txtFilterDesignNo.Name = "txtFilterDesignNo"
        Me.txtFilterDesignNo.Required = False
        Me.txtFilterDesignNo.ShowErrorIcon = True
        Me.txtFilterDesignNo.Size = New System.Drawing.Size(84, 20)
        Me.txtFilterDesignNo.TabIndex = 7
        Me.txtFilterDesignNo.TextBox = ""
        Me.txtFilterDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(331, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(34, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Size"
        '
        'txtFilterSize
        '
        Me.txtFilterSize.BackColor = System.Drawing.Color.White
        Me.txtFilterSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilterSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtFilterSize.ForeColor = System.Drawing.Color.Blue
        Me.txtFilterSize.Location = New System.Drawing.Point(369, 3)
        Me.txtFilterSize.MaxLength = 50
        Me.txtFilterSize.Name = "txtFilterSize"
        Me.txtFilterSize.Required = False
        Me.txtFilterSize.ShowErrorIcon = True
        Me.txtFilterSize.Size = New System.Drawing.Size(84, 20)
        Me.txtFilterSize.TabIndex = 5
        Me.txtFilterSize.TextBox = ""
        Me.txtFilterSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(10, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Item"
        '
        'txtFilterItem
        '
        Me.txtFilterItem.BackColor = System.Drawing.Color.White
        Me.txtFilterItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFilterItem.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtFilterItem.ForeColor = System.Drawing.Color.Blue
        Me.txtFilterItem.Location = New System.Drawing.Point(58, 3)
        Me.txtFilterItem.MaxLength = 50
        Me.txtFilterItem.Name = "txtFilterItem"
        Me.txtFilterItem.Required = False
        Me.txtFilterItem.ShowErrorIcon = True
        Me.txtFilterItem.Size = New System.Drawing.Size(262, 20)
        Me.txtFilterItem.TabIndex = 3
        Me.txtFilterItem.TextBox = ""
        Me.txtFilterItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtOldBarcode
        '
        Me.txtOldBarcode.BackColor = System.Drawing.Color.White
        Me.txtOldBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldBarcode.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldBarcode.ForeColor = System.Drawing.Color.Blue
        Me.txtOldBarcode.Location = New System.Drawing.Point(4, 53)
        Me.txtOldBarcode.MaxLength = 50
        Me.txtOldBarcode.Name = "txtOldBarcode"
        Me.txtOldBarcode.Required = False
        Me.txtOldBarcode.ShowErrorIcon = True
        Me.txtOldBarcode.Size = New System.Drawing.Size(121, 20)
        Me.txtOldBarcode.TabIndex = 1
        Me.txtOldBarcode.TextBox = ""
        Me.txtOldBarcode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'lblStockQuantity
        '
        Me.lblStockQuantity.AutoSize = True
        Me.lblStockQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStockQuantity.ForeColor = System.Drawing.Color.Red
        Me.lblStockQuantity.Location = New System.Drawing.Point(462, 32)
        Me.lblStockQuantity.Name = "lblStockQuantity"
        Me.lblStockQuantity.Size = New System.Drawing.Size(0, 13)
        Me.lblStockQuantity.TabIndex = 196
        '
        'txtOldLotNo
        '
        Me.txtOldLotNo.BackColor = System.Drawing.Color.White
        Me.txtOldLotNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldLotNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldLotNo.ForeColor = System.Drawing.Color.Blue
        Me.txtOldLotNo.Location = New System.Drawing.Point(517, 53)
        Me.txtOldLotNo.MaxLength = 50
        Me.txtOldLotNo.Name = "txtOldLotNo"
        Me.txtOldLotNo.ReadOnly = True
        Me.txtOldLotNo.Required = False
        Me.txtOldLotNo.ShowErrorIcon = True
        Me.txtOldLotNo.Size = New System.Drawing.Size(58, 20)
        Me.txtOldLotNo.TabIndex = 6
        Me.txtOldLotNo.TextBox = ""
        Me.txtOldLotNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtOldColor
        '
        Me.txtOldColor.BackColor = System.Drawing.Color.White
        Me.txtOldColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldColor.ForeColor = System.Drawing.Color.Blue
        Me.txtOldColor.Location = New System.Drawing.Point(457, 53)
        Me.txtOldColor.MaxLength = 50
        Me.txtOldColor.Name = "txtOldColor"
        Me.txtOldColor.ReadOnly = True
        Me.txtOldColor.Required = False
        Me.txtOldColor.ShowErrorIcon = True
        Me.txtOldColor.Size = New System.Drawing.Size(59, 20)
        Me.txtOldColor.TabIndex = 5
        Me.txtOldColor.TextBox = ""
        Me.txtOldColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtOldSize
        '
        Me.txtOldSize.BackColor = System.Drawing.Color.White
        Me.txtOldSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldSize.ForeColor = System.Drawing.Color.Blue
        Me.txtOldSize.Location = New System.Drawing.Point(397, 53)
        Me.txtOldSize.MaxLength = 50
        Me.txtOldSize.Name = "txtOldSize"
        Me.txtOldSize.ReadOnly = True
        Me.txtOldSize.Required = False
        Me.txtOldSize.ShowErrorIcon = True
        Me.txtOldSize.Size = New System.Drawing.Size(59, 20)
        Me.txtOldSize.TabIndex = 4
        Me.txtOldSize.TextBox = ""
        Me.txtOldSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtOldDesignNo
        '
        Me.txtOldDesignNo.BackColor = System.Drawing.Color.White
        Me.txtOldDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldDesignNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldDesignNo.ForeColor = System.Drawing.Color.Blue
        Me.txtOldDesignNo.Location = New System.Drawing.Point(325, 53)
        Me.txtOldDesignNo.MaxLength = 50
        Me.txtOldDesignNo.Name = "txtOldDesignNo"
        Me.txtOldDesignNo.ReadOnly = True
        Me.txtOldDesignNo.Required = False
        Me.txtOldDesignNo.ShowErrorIcon = True
        Me.txtOldDesignNo.Size = New System.Drawing.Size(71, 20)
        Me.txtOldDesignNo.TabIndex = 3
        Me.txtOldDesignNo.TextBox = ""
        Me.txtOldDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtOldPcs
        '
        Me.txtOldPcs.BackColor = System.Drawing.Color.White
        Me.txtOldPcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldPcs.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldPcs.ForeColor = System.Drawing.Color.Blue
        Me.txtOldPcs.Location = New System.Drawing.Point(662, 53)
        Me.txtOldPcs.MaxLength = 50
        Me.txtOldPcs.Name = "txtOldPcs"
        Me.txtOldPcs.Required = False
        Me.txtOldPcs.ShowErrorIcon = True
        Me.txtOldPcs.Size = New System.Drawing.Size(39, 20)
        Me.txtOldPcs.TabIndex = 8
        Me.txtOldPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOldPcs.TextBox = ""
        Me.txtOldPcs.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'btnInchCalculator
        '
        Me.btnInchCalculator.BackgroundImage = Global.GUI.My.Resources.Resources.Calculator
        Me.btnInchCalculator.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnInchCalculator.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInchCalculator.Location = New System.Drawing.Point(626, 51)
        Me.btnInchCalculator.Name = "btnInchCalculator"
        Me.btnInchCalculator.Size = New System.Drawing.Size(36, 24)
        Me.btnInchCalculator.TabIndex = 152
        Me.btnInchCalculator.TabStop = False
        Me.btnInchCalculator.UseVisualStyleBackColor = True
        '
        'txtOldAmount
        '
        Me.txtOldAmount.BackColor = System.Drawing.Color.White
        Me.txtOldAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldAmount.ForeColor = System.Drawing.Color.Blue
        Me.txtOldAmount.Location = New System.Drawing.Point(804, 53)
        Me.txtOldAmount.MaxLength = 50
        Me.txtOldAmount.Name = "txtOldAmount"
        Me.txtOldAmount.ReadOnly = True
        Me.txtOldAmount.Required = False
        Me.txtOldAmount.ShowErrorIcon = True
        Me.txtOldAmount.Size = New System.Drawing.Size(100, 20)
        Me.txtOldAmount.TabIndex = 10
        Me.txtOldAmount.TabStop = False
        Me.txtOldAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOldAmount.TextBox = ""
        Me.txtOldAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtOldRate
        '
        Me.txtOldRate.BackColor = System.Drawing.Color.White
        Me.txtOldRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldRate.ForeColor = System.Drawing.Color.Blue
        Me.txtOldRate.Location = New System.Drawing.Point(702, 53)
        Me.txtOldRate.MaxLength = 50
        Me.txtOldRate.Name = "txtOldRate"
        Me.txtOldRate.ReadOnly = True
        Me.txtOldRate.Required = False
        Me.txtOldRate.ShowErrorIcon = True
        Me.txtOldRate.Size = New System.Drawing.Size(101, 20)
        Me.txtOldRate.TabIndex = 9
        Me.txtOldRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOldRate.TextBox = ""
        Me.txtOldRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtOldQuantity
        '
        Me.txtOldQuantity.BackColor = System.Drawing.Color.White
        Me.txtOldQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldQuantity.ForeColor = System.Drawing.Color.Blue
        Me.txtOldQuantity.Location = New System.Drawing.Point(576, 53)
        Me.txtOldQuantity.MaxLength = 50
        Me.txtOldQuantity.Name = "txtOldQuantity"
        Me.txtOldQuantity.Required = False
        Me.txtOldQuantity.ShowErrorIcon = True
        Me.txtOldQuantity.Size = New System.Drawing.Size(50, 20)
        Me.txtOldQuantity.TabIndex = 7
        Me.txtOldQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtOldQuantity.TextBox = ""
        Me.txtOldQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'btnOldAdd
        '
        Me.btnOldAdd.AutoSize = True
        Me.btnOldAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnOldAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnOldAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOldAdd.Location = New System.Drawing.Point(906, 51)
        Me.btnOldAdd.Name = "btnOldAdd"
        Me.btnOldAdd.Size = New System.Drawing.Size(34, 23)
        Me.btnOldAdd.TabIndex = 11
        Me.btnOldAdd.UseVisualStyleBackColor = True
        '
        'dgOldItemDetail
        '
        Me.dgOldItemDetail.AllowUserToAddRows = False
        Me.dgOldItemDetail.AllowUserToDeleteRows = False
        Me.dgOldItemDetail.AllowUserToResizeRows = False
        Me.dgOldItemDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgOldItemDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgOldItemDetail.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgOldItemDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgOldItemDetail.ColumnHeadersHeight = 22
        Me.dgOldItemDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.TagItemCode, Me.BarCodeSales, Me.ItemName, Me.DesignNo, Me.SizeName, Me.ColorName, Me.LotNo, Me.Quantity, Me.UOM, Me.Pcs, Me.Rate, Me.TotalAmount, Me.SalesDelete})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgOldItemDetail.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgOldItemDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgOldItemDetail.Location = New System.Drawing.Point(4, 75)
        Me.dgOldItemDetail.MultiSelect = False
        Me.dgOldItemDetail.Name = "dgOldItemDetail"
        Me.dgOldItemDetail.RowHeadersVisible = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White
        Me.dgOldItemDetail.RowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgOldItemDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgOldItemDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgOldItemDetail.Size = New System.Drawing.Size(935, 165)
        Me.dgOldItemDetail.TabIndex = 149
        Me.dgOldItemDetail.TabStop = False
        '
        'TagItemCode
        '
        Me.TagItemCode.HeaderText = "TagItemCode"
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
        Me.BarCodeSales.Width = 120
        '
        'ItemName
        '
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemName.HeaderText = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 200
        '
        'DesignNo
        '
        Me.DesignNo.HeaderText = "DesignNo"
        Me.DesignNo.Name = "DesignNo"
        Me.DesignNo.ReadOnly = True
        Me.DesignNo.Width = 70
        '
        'SizeName
        '
        Me.SizeName.HeaderText = "Size"
        Me.SizeName.Name = "SizeName"
        Me.SizeName.ReadOnly = True
        Me.SizeName.Width = 60
        '
        'ColorName
        '
        Me.ColorName.HeaderText = "Color"
        Me.ColorName.Name = "ColorName"
        Me.ColorName.ReadOnly = True
        Me.ColorName.Width = 60
        '
        'LotNo
        '
        Me.LotNo.HeaderText = "LotNo"
        Me.LotNo.Name = "LotNo"
        Me.LotNo.ReadOnly = True
        Me.LotNo.Width = 60
        '
        'Quantity
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = Nothing
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle4
        Me.Quantity.HeaderText = "Qty"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.ReadOnly = True
        Me.Quantity.Width = 50
        '
        'UOM
        '
        Me.UOM.HeaderText = ""
        Me.UOM.Name = "UOM"
        Me.UOM.ReadOnly = True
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
        Me.Pcs.Width = 40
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
        Me.Rate.ReadOnly = True
        '
        'TotalAmount
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.TotalAmount.DefaultCellStyle = DataGridViewCellStyle7
        Me.TotalAmount.HeaderText = "Amount"
        Me.TotalAmount.Name = "TotalAmount"
        Me.TotalAmount.ReadOnly = True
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
        'txtOldItemName
        '
        Me.txtOldItemName.BackColor = System.Drawing.Color.White
        Me.txtOldItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOldItemName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtOldItemName.ForeColor = System.Drawing.Color.Blue
        Me.txtOldItemName.Location = New System.Drawing.Point(126, 53)
        Me.txtOldItemName.MaxLength = 50
        Me.txtOldItemName.Name = "txtOldItemName"
        Me.txtOldItemName.Required = False
        Me.txtOldItemName.ShowErrorIcon = True
        Me.txtOldItemName.Size = New System.Drawing.Size(198, 20)
        Me.txtOldItemName.TabIndex = 2
        Me.txtOldItemName.TextBox = ""
        Me.txtOldItemName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'grpNewItem
        '
        Me.grpNewItem.Controls.Add(Me.txtNewMRP)
        Me.grpNewItem.Controls.Add(Me.Label1)
        Me.grpNewItem.Controls.Add(Me.txtNewLotNo)
        Me.grpNewItem.Controls.Add(Me.txtNewColor)
        Me.grpNewItem.Controls.Add(Me.txtNewSize)
        Me.grpNewItem.Controls.Add(Me.txtNewDesignNo)
        Me.grpNewItem.Controls.Add(Me.txtNewPcs)
        Me.grpNewItem.Controls.Add(Me.Button1)
        Me.grpNewItem.Controls.Add(Me.txtNewAmount)
        Me.grpNewItem.Controls.Add(Me.txtNewCostRate)
        Me.grpNewItem.Controls.Add(Me.txtNewQuantity)
        Me.grpNewItem.Controls.Add(Me.btnNewAdd)
        Me.grpNewItem.Controls.Add(Me.dgNewItemDetail)
        Me.grpNewItem.Controls.Add(Me.txtNewItemName)
        Me.grpNewItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpNewItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.grpNewItem.Location = New System.Drawing.Point(2, 294)
        Me.grpNewItem.Margin = New System.Windows.Forms.Padding(0)
        Me.grpNewItem.Name = "grpNewItem"
        Me.grpNewItem.Size = New System.Drawing.Size(944, 244)
        Me.grpNewItem.TabIndex = 12
        Me.grpNewItem.TabStop = False
        Me.grpNewItem.Text = "New Item Detail"
        '
        'txtNewMRP
        '
        Me.txtNewMRP.BackColor = System.Drawing.Color.White
        Me.txtNewMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewMRP.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewMRP.ForeColor = System.Drawing.Color.Blue
        Me.txtNewMRP.Location = New System.Drawing.Point(735, 31)
        Me.txtNewMRP.MaxLength = 50
        Me.txtNewMRP.Name = "txtNewMRP"
        Me.txtNewMRP.Required = False
        Me.txtNewMRP.ShowErrorIcon = True
        Me.txtNewMRP.Size = New System.Drawing.Size(79, 20)
        Me.txtNewMRP.TabIndex = 21
        Me.txtNewMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNewMRP.TextBox = ""
        Me.txtNewMRP.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(413, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 13)
        Me.Label1.TabIndex = 196
        '
        'txtNewLotNo
        '
        Me.txtNewLotNo.BackColor = System.Drawing.Color.White
        Me.txtNewLotNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewLotNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewLotNo.ForeColor = System.Drawing.Color.Blue
        Me.txtNewLotNo.Location = New System.Drawing.Point(468, 31)
        Me.txtNewLotNo.MaxLength = 50
        Me.txtNewLotNo.Name = "txtNewLotNo"
        Me.txtNewLotNo.Required = False
        Me.txtNewLotNo.ShowErrorIcon = True
        Me.txtNewLotNo.Size = New System.Drawing.Size(58, 20)
        Me.txtNewLotNo.TabIndex = 17
        Me.txtNewLotNo.TextBox = ""
        Me.txtNewLotNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNewColor
        '
        Me.txtNewColor.BackColor = System.Drawing.Color.White
        Me.txtNewColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewColor.ForeColor = System.Drawing.Color.Blue
        Me.txtNewColor.Location = New System.Drawing.Point(408, 31)
        Me.txtNewColor.MaxLength = 50
        Me.txtNewColor.Name = "txtNewColor"
        Me.txtNewColor.Required = False
        Me.txtNewColor.ShowErrorIcon = True
        Me.txtNewColor.Size = New System.Drawing.Size(59, 20)
        Me.txtNewColor.TabIndex = 16
        Me.txtNewColor.TextBox = ""
        Me.txtNewColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNewSize
        '
        Me.txtNewSize.BackColor = System.Drawing.Color.White
        Me.txtNewSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewSize.ForeColor = System.Drawing.Color.Blue
        Me.txtNewSize.Location = New System.Drawing.Point(348, 31)
        Me.txtNewSize.MaxLength = 50
        Me.txtNewSize.Name = "txtNewSize"
        Me.txtNewSize.Required = False
        Me.txtNewSize.ShowErrorIcon = True
        Me.txtNewSize.Size = New System.Drawing.Size(59, 20)
        Me.txtNewSize.TabIndex = 15
        Me.txtNewSize.TextBox = ""
        Me.txtNewSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNewDesignNo
        '
        Me.txtNewDesignNo.BackColor = System.Drawing.Color.White
        Me.txtNewDesignNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewDesignNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewDesignNo.ForeColor = System.Drawing.Color.Blue
        Me.txtNewDesignNo.Location = New System.Drawing.Point(276, 31)
        Me.txtNewDesignNo.MaxLength = 50
        Me.txtNewDesignNo.Name = "txtNewDesignNo"
        Me.txtNewDesignNo.Required = False
        Me.txtNewDesignNo.ShowErrorIcon = True
        Me.txtNewDesignNo.Size = New System.Drawing.Size(71, 20)
        Me.txtNewDesignNo.TabIndex = 14
        Me.txtNewDesignNo.TextBox = ""
        Me.txtNewDesignNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtNewPcs
        '
        Me.txtNewPcs.BackColor = System.Drawing.Color.White
        Me.txtNewPcs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewPcs.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewPcs.ForeColor = System.Drawing.Color.Blue
        Me.txtNewPcs.Location = New System.Drawing.Point(613, 31)
        Me.txtNewPcs.MaxLength = 50
        Me.txtNewPcs.Name = "txtNewPcs"
        Me.txtNewPcs.Required = False
        Me.txtNewPcs.ShowErrorIcon = True
        Me.txtNewPcs.Size = New System.Drawing.Size(39, 20)
        Me.txtNewPcs.TabIndex = 19
        Me.txtNewPcs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNewPcs.TextBox = ""
        Me.txtNewPcs.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        Me.txtNewPcs.Visible = False
        '
        'Button1
        '
        Me.Button1.BackgroundImage = Global.GUI.My.Resources.Resources.Calculator
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(577, 29)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(36, 24)
        Me.Button1.TabIndex = 152
        Me.Button1.TabStop = False
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtNewAmount
        '
        Me.txtNewAmount.BackColor = System.Drawing.Color.White
        Me.txtNewAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewAmount.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewAmount.ForeColor = System.Drawing.Color.Blue
        Me.txtNewAmount.Location = New System.Drawing.Point(815, 31)
        Me.txtNewAmount.MaxLength = 50
        Me.txtNewAmount.Name = "txtNewAmount"
        Me.txtNewAmount.ReadOnly = True
        Me.txtNewAmount.Required = False
        Me.txtNewAmount.ShowErrorIcon = True
        Me.txtNewAmount.Size = New System.Drawing.Size(85, 20)
        Me.txtNewAmount.TabIndex = 22
        Me.txtNewAmount.TabStop = False
        Me.txtNewAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNewAmount.TextBox = ""
        Me.txtNewAmount.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        Me.txtNewAmount.Visible = False
        '
        'txtNewCostRate
        '
        Me.txtNewCostRate.BackColor = System.Drawing.Color.White
        Me.txtNewCostRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewCostRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewCostRate.ForeColor = System.Drawing.Color.Blue
        Me.txtNewCostRate.Location = New System.Drawing.Point(653, 31)
        Me.txtNewCostRate.MaxLength = 50
        Me.txtNewCostRate.Name = "txtNewCostRate"
        Me.txtNewCostRate.Required = False
        Me.txtNewCostRate.ShowErrorIcon = True
        Me.txtNewCostRate.Size = New System.Drawing.Size(81, 20)
        Me.txtNewCostRate.TabIndex = 20
        Me.txtNewCostRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNewCostRate.TextBox = ""
        Me.txtNewCostRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'txtNewQuantity
        '
        Me.txtNewQuantity.BackColor = System.Drawing.Color.White
        Me.txtNewQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewQuantity.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewQuantity.ForeColor = System.Drawing.Color.Blue
        Me.txtNewQuantity.Location = New System.Drawing.Point(527, 31)
        Me.txtNewQuantity.MaxLength = 50
        Me.txtNewQuantity.Name = "txtNewQuantity"
        Me.txtNewQuantity.Required = False
        Me.txtNewQuantity.ShowErrorIcon = True
        Me.txtNewQuantity.Size = New System.Drawing.Size(50, 20)
        Me.txtNewQuantity.TabIndex = 18
        Me.txtNewQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtNewQuantity.TextBox = ""
        Me.txtNewQuantity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.Numbers
        '
        'btnNewAdd
        '
        Me.btnNewAdd.AutoSize = True
        Me.btnNewAdd.BackgroundImage = Global.GUI.My.Resources.Resources.Add
        Me.btnNewAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnNewAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewAdd.Location = New System.Drawing.Point(905, 29)
        Me.btnNewAdd.Name = "btnNewAdd"
        Me.btnNewAdd.Size = New System.Drawing.Size(34, 23)
        Me.btnNewAdd.TabIndex = 23
        Me.btnNewAdd.UseVisualStyleBackColor = True
        '
        'dgNewItemDetail
        '
        Me.dgNewItemDetail.AllowUserToAddRows = False
        Me.dgNewItemDetail.AllowUserToDeleteRows = False
        Me.dgNewItemDetail.AllowUserToResizeRows = False
        Me.dgNewItemDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgNewItemDetail.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgNewItemDetail.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgNewItemDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.dgNewItemDetail.ColumnHeadersHeight = 22
        Me.dgNewItemDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn3, Me.DesignCode, Me.DataGridViewTextBoxColumn4, Me.SizeCode, Me.DataGridViewTextBoxColumn5, Me.ColorCode, Me.DataGridViewTextBoxColumn6, Me.LotNoCode, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.NewItemMRP, Me.DataGridViewTextBoxColumn12, Me.DataGridViewButtonColumn1})
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgNewItemDetail.DefaultCellStyle = DataGridViewCellStyle17
        Me.dgNewItemDetail.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgNewItemDetail.Location = New System.Drawing.Point(4, 53)
        Me.dgNewItemDetail.MultiSelect = False
        Me.dgNewItemDetail.Name = "dgNewItemDetail"
        Me.dgNewItemDetail.RowHeadersVisible = False
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Verdana", 7.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White
        Me.dgNewItemDetail.RowsDefaultCellStyle = DataGridViewCellStyle18
        Me.dgNewItemDetail.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgNewItemDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgNewItemDetail.Size = New System.Drawing.Size(935, 187)
        Me.dgNewItemDetail.TabIndex = 149
        Me.dgNewItemDetail.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "ItemCode"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle11
        Me.DataGridViewTextBoxColumn3.HeaderText = "ItemName"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 270
        '
        'DesignCode
        '
        Me.DesignCode.HeaderText = "DesignCode"
        Me.DesignCode.Name = "DesignCode"
        Me.DesignCode.Visible = False
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "DesignNo"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 70
        '
        'SizeCode
        '
        Me.SizeCode.HeaderText = "SizeCode"
        Me.SizeCode.Name = "SizeCode"
        Me.SizeCode.Visible = False
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.HeaderText = "Size"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 60
        '
        'ColorCode
        '
        Me.ColorCode.HeaderText = "ColorCode"
        Me.ColorCode.Name = "ColorCode"
        Me.ColorCode.Visible = False
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.HeaderText = "Color"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Width = 60
        '
        'LotNoCode
        '
        Me.LotNoCode.HeaderText = "LotNoCode"
        Me.LotNoCode.Name = "LotNoCode"
        Me.LotNoCode.Visible = False
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.HeaderText = "LotNo"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 60
        '
        'DataGridViewTextBoxColumn8
        '
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.Format = "N2"
        DataGridViewCellStyle12.NullValue = Nothing
        Me.DataGridViewTextBoxColumn8.DefaultCellStyle = DataGridViewCellStyle12
        Me.DataGridViewTextBoxColumn8.HeaderText = "Qty"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 50
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.HeaderText = ""
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Width = 40
        '
        'DataGridViewTextBoxColumn10
        '
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle13.Format = "N2"
        DataGridViewCellStyle13.NullValue = Nothing
        Me.DataGridViewTextBoxColumn10.DefaultCellStyle = DataGridViewCellStyle13
        Me.DataGridViewTextBoxColumn10.HeaderText = "Pcs"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Width = 40
        '
        'DataGridViewTextBoxColumn11
        '
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.Format = "N2"
        DataGridViewCellStyle14.NullValue = Nothing
        Me.DataGridViewTextBoxColumn11.DefaultCellStyle = DataGridViewCellStyle14
        Me.DataGridViewTextBoxColumn11.HeaderText = "Cost Rate"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 80
        '
        'NewItemMRP
        '
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle15.Format = "N2"
        DataGridViewCellStyle15.NullValue = Nothing
        Me.NewItemMRP.DefaultCellStyle = DataGridViewCellStyle15
        Me.NewItemMRP.HeaderText = "M.R.P"
        Me.NewItemMRP.Name = "NewItemMRP"
        Me.NewItemMRP.Width = 80
        '
        'DataGridViewTextBoxColumn12
        '
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle16.Format = "N2"
        DataGridViewCellStyle16.NullValue = Nothing
        Me.DataGridViewTextBoxColumn12.DefaultCellStyle = DataGridViewCellStyle16
        Me.DataGridViewTextBoxColumn12.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.Width = 80
        '
        'DataGridViewButtonColumn1
        '
        Me.DataGridViewButtonColumn1.HeaderText = ""
        Me.DataGridViewButtonColumn1.Name = "DataGridViewButtonColumn1"
        Me.DataGridViewButtonColumn1.Text = "D"
        Me.DataGridViewButtonColumn1.ToolTipText = "Press To Delete Record"
        Me.DataGridViewButtonColumn1.UseColumnTextForButtonValue = True
        Me.DataGridViewButtonColumn1.Width = 20
        '
        'txtNewItemName
        '
        Me.txtNewItemName.BackColor = System.Drawing.Color.White
        Me.txtNewItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNewItemName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.txtNewItemName.ForeColor = System.Drawing.Color.Blue
        Me.txtNewItemName.Location = New System.Drawing.Point(5, 31)
        Me.txtNewItemName.MaxLength = 50
        Me.txtNewItemName.Name = "txtNewItemName"
        Me.txtNewItemName.Required = False
        Me.txtNewItemName.ShowErrorIcon = True
        Me.txtNewItemName.Size = New System.Drawing.Size(270, 20)
        Me.txtNewItemName.TabIndex = 13
        Me.txtNewItemName.TextBox = ""
        Me.txtNewItemName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightGray
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnRefreshHelp)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(-2, 0)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(951, 540)
        Me.pnlHelpGrid.TabIndex = 507
        Me.pnlHelpGrid.Visible = False
        '
        'btnRefreshHelp
        '
        Me.btnRefreshHelp.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefreshHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefreshHelp.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefreshHelp.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnRefreshHelp.Location = New System.Drawing.Point(875, 2)
        Me.btnRefreshHelp.Name = "btnRefreshHelp"
        Me.btnRefreshHelp.Size = New System.Drawing.Size(32, 23)
        Me.btnRefreshHelp.TabIndex = 27
        Me.btnRefreshHelp.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefreshHelp.UseVisualStyleBackColor = True
        '
        'SearchControl
        '
        Me.SearchControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SearchControl.dtTable = Nothing
        Me.SearchControl.HelpField = Nothing
        Me.SearchControl.LoadData = False
        Me.SearchControl.LoadDataTableData = False
        Me.SearchControl.Location = New System.Drawing.Point(1, 29)
        Me.SearchControl.Name = "SearchControl"
        Me.SearchControl.Size = New System.Drawing.Size(948, 509)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(908, 2)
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
        Me.lblHelpName.Location = New System.Drawing.Point(8, 7)
        Me.lblHelpName.Name = "lblHelpName"
        Me.lblHelpName.Size = New System.Drawing.Size(77, 13)
        Me.lblHelpName.TabIndex = 25
        Me.lblHelpName.Text = "Help Name"
        '
        'frmItemMerge
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(948, 540)
        Me.Controls.Add(Me.grpNewItem)
        Me.Controls.Add(Me.grpOldItem)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmItemMerge"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Item Merge"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.grpOldItem.ResumeLayout(False)
        Me.grpOldItem.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgOldItemDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpNewItem.ResumeLayout(False)
        Me.grpNewItem.PerformLayout()
        CType(Me.dgNewItemDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents grpOldItem As System.Windows.Forms.GroupBox
    Friend WithEvents lblStockQuantity As System.Windows.Forms.Label
    Friend WithEvents txtOldLotNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtOldColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtOldSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtOldDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtOldPcs As platinumTextbox.platinumTextBox
    Friend WithEvents btnInchCalculator As System.Windows.Forms.Button
    Friend WithEvents txtOldAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtOldRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtOldQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents btnOldAdd As System.Windows.Forms.Button
    Friend WithEvents dgOldItemDetail As System.Windows.Forms.DataGridView
    Friend WithEvents txtOldItemName As platinumTextbox.platinumTextBox
    Friend WithEvents TagItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BarCodeSales As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DesignNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColorName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UOM As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Pcs As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDelete As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents txtOldBarcode As platinumTextbox.platinumTextBox
    Friend WithEvents grpNewItem As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtNewLotNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewPcs As platinumTextbox.platinumTextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents txtNewAmount As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewCostRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewQuantity As platinumTextbox.platinumTextBox
    Friend WithEvents btnNewAdd As System.Windows.Forms.Button
    Friend WithEvents dgNewItemDetail As System.Windows.Forms.DataGridView
    Friend WithEvents txtNewItemName As platinumTextbox.platinumTextBox
    Friend WithEvents txtNewMRP As platinumTextbox.platinumTextBox
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DesignCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColorCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LotNoCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NewItemMRP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewButtonColumn1 As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtFilterItem As platinumTextbox.platinumTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtFilterSize As platinumTextbox.platinumTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtFilterColor As platinumTextbox.platinumTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtFilterDesignNo As platinumTextbox.platinumTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtFilterLotNo As platinumTextbox.platinumTextBox
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnRefreshHelp As System.Windows.Forms.Button
    Friend WithEvents SearchControl As GUI.SearchControl
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
End Class
