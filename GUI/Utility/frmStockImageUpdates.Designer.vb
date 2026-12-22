<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStockImageUpdates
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmStockImageUpdates))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.dgStock = New System.Windows.Forms.DataGridView
        Me.btnPhoto = New System.Windows.Forms.Button
        Me.txtSellRate = New platinumTextbox.platinumTextBox
        Me.txtStock = New platinumTextbox.platinumTextBox
        Me.txtColor = New platinumTextbox.platinumTextBox
        Me.txtSize = New platinumTextbox.platinumTextBox
        Me.txtReferenceNo = New platinumTextbox.platinumTextBox
        Me.txtBrand = New platinumTextbox.platinumTextBox
        Me.txtItemName = New platinumTextbox.platinumTextBox
        Me.txtItemCategory = New platinumTextbox.platinumTextBox
        Me.txtBarCode = New platinumTextbox.platinumTextBox
        Me.lblSelectedItem = New System.Windows.Forms.Label
        Me.grpCamera = New System.Windows.Forms.GroupBox
        Me.picImage = New System.Windows.Forms.PictureBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.cmbDevice = New System.Windows.Forms.ComboBox
        Me.btnExitCamera = New System.Windows.Forms.Button
        Me.btnSavePhoto = New System.Windows.Forms.Button
        Me.btnTakePhoto = New System.Windows.Forms.Button
        Me.sfdImage = New System.Windows.Forms.SaveFileDialog
        Me.dlgOpenFile = New System.Windows.Forms.OpenFileDialog
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BarCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCategory = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Brand = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ReferenceNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Color = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Stock = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SellRate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TakePhoto = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Panel1.SuspendLayout()
        CType(Me.dgStock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpCamera.SuspendLayout()
        CType(Me.picImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dgStock)
        Me.Panel1.Controls.Add(Me.btnPhoto)
        Me.Panel1.Controls.Add(Me.txtSellRate)
        Me.Panel1.Controls.Add(Me.txtStock)
        Me.Panel1.Controls.Add(Me.txtColor)
        Me.Panel1.Controls.Add(Me.txtSize)
        Me.Panel1.Controls.Add(Me.txtReferenceNo)
        Me.Panel1.Controls.Add(Me.txtBrand)
        Me.Panel1.Controls.Add(Me.txtItemName)
        Me.Panel1.Controls.Add(Me.txtItemCategory)
        Me.Panel1.Controls.Add(Me.txtBarCode)
        Me.Panel1.Controls.Add(Me.lblSelectedItem)
        Me.Panel1.Location = New System.Drawing.Point(1, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Panel1.Size = New System.Drawing.Size(1017, 496)
        Me.Panel1.TabIndex = 19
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
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgStock.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgStock.ColumnHeadersHeight = 25
        Me.dgStock.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.BarCode, Me.ItemCategory, Me.ItemName, Me.Brand, Me.ReferenceNo, Me.SizeName, Me.Color, Me.Stock, Me.SellRate, Me.TakePhoto})
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgStock.DefaultCellStyle = DataGridViewCellStyle11
        Me.dgStock.EnableHeadersVisualStyles = False
        Me.dgStock.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgStock.Location = New System.Drawing.Point(2, 75)
        Me.dgStock.MultiSelect = False
        Me.dgStock.Name = "dgStock"
        Me.dgStock.RowHeadersVisible = False
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White
        Me.dgStock.RowsDefaultCellStyle = DataGridViewCellStyle12
        Me.dgStock.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgStock.Size = New System.Drawing.Size(1013, 417)
        Me.dgStock.TabIndex = 2
        '
        'btnPhoto
        '
        Me.btnPhoto.AutoSize = True
        Me.btnPhoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnPhoto.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPhoto.Image = Global.GUI.My.Resources.Resources.Camera
        Me.btnPhoto.Location = New System.Drawing.Point(924, 1)
        Me.btnPhoto.Name = "btnPhoto"
        Me.btnPhoto.Size = New System.Drawing.Size(90, 71)
        Me.btnPhoto.TabIndex = 94
        Me.btnPhoto.Text = "Take Photo"
        Me.btnPhoto.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        Me.btnPhoto.UseVisualStyleBackColor = True
        '
        'txtSellRate
        '
        Me.txtSellRate.BackColor = System.Drawing.Color.White
        Me.txtSellRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSellRate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSellRate.Location = New System.Drawing.Point(785, 4)
        Me.txtSellRate.MaxLength = 50
        Me.txtSellRate.Name = "txtSellRate"
        Me.txtSellRate.Required = False
        Me.txtSellRate.ShowErrorIcon = True
        Me.txtSellRate.Size = New System.Drawing.Size(68, 20)
        Me.txtSellRate.TabIndex = 93
        Me.txtSellRate.TextBox = ""
        Me.txtSellRate.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtStock
        '
        Me.txtStock.BackColor = System.Drawing.Color.White
        Me.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStock.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStock.Location = New System.Drawing.Point(734, 4)
        Me.txtStock.MaxLength = 50
        Me.txtStock.Name = "txtStock"
        Me.txtStock.Required = False
        Me.txtStock.ShowErrorIcon = True
        Me.txtStock.Size = New System.Drawing.Size(50, 20)
        Me.txtStock.TabIndex = 92
        Me.txtStock.TextBox = ""
        Me.txtStock.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtColor
        '
        Me.txtColor.BackColor = System.Drawing.Color.White
        Me.txtColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtColor.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtColor.Location = New System.Drawing.Point(686, 4)
        Me.txtColor.MaxLength = 50
        Me.txtColor.Name = "txtColor"
        Me.txtColor.Required = False
        Me.txtColor.ShowErrorIcon = True
        Me.txtColor.Size = New System.Drawing.Size(47, 20)
        Me.txtColor.TabIndex = 91
        Me.txtColor.TextBox = ""
        Me.txtColor.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.Color.White
        Me.txtSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSize.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSize.Location = New System.Drawing.Point(632, 4)
        Me.txtSize.MaxLength = 50
        Me.txtSize.Name = "txtSize"
        Me.txtSize.Required = False
        Me.txtSize.ShowErrorIcon = True
        Me.txtSize.Size = New System.Drawing.Size(53, 20)
        Me.txtSize.TabIndex = 90
        Me.txtSize.TextBox = ""
        Me.txtSize.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtReferenceNo
        '
        Me.txtReferenceNo.BackColor = System.Drawing.Color.White
        Me.txtReferenceNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReferenceNo.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReferenceNo.Location = New System.Drawing.Point(544, 4)
        Me.txtReferenceNo.MaxLength = 50
        Me.txtReferenceNo.Name = "txtReferenceNo"
        Me.txtReferenceNo.Required = False
        Me.txtReferenceNo.ShowErrorIcon = True
        Me.txtReferenceNo.Size = New System.Drawing.Size(87, 20)
        Me.txtReferenceNo.TabIndex = 89
        Me.txtReferenceNo.TextBox = ""
        Me.txtReferenceNo.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBrand
        '
        Me.txtBrand.BackColor = System.Drawing.Color.White
        Me.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrand.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrand.Location = New System.Drawing.Point(453, 4)
        Me.txtBrand.MaxLength = 50
        Me.txtBrand.Name = "txtBrand"
        Me.txtBrand.Required = False
        Me.txtBrand.ShowErrorIcon = True
        Me.txtBrand.Size = New System.Drawing.Size(90, 20)
        Me.txtBrand.TabIndex = 88
        Me.txtBrand.TextBox = ""
        Me.txtBrand.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtItemName
        '
        Me.txtItemName.BackColor = System.Drawing.Color.White
        Me.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemName.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemName.Location = New System.Drawing.Point(254, 4)
        Me.txtItemName.MaxLength = 50
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.Required = False
        Me.txtItemName.ShowErrorIcon = True
        Me.txtItemName.Size = New System.Drawing.Size(198, 20)
        Me.txtItemName.TabIndex = 87
        Me.txtItemName.TextBox = ""
        Me.txtItemName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtItemCategory
        '
        Me.txtItemCategory.BackColor = System.Drawing.Color.White
        Me.txtItemCategory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtItemCategory.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemCategory.Location = New System.Drawing.Point(102, 4)
        Me.txtItemCategory.MaxLength = 50
        Me.txtItemCategory.Name = "txtItemCategory"
        Me.txtItemCategory.Required = False
        Me.txtItemCategory.ShowErrorIcon = True
        Me.txtItemCategory.Size = New System.Drawing.Size(151, 20)
        Me.txtItemCategory.TabIndex = 86
        Me.txtItemCategory.TextBox = ""
        Me.txtItemCategory.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtBarCode
        '
        Me.txtBarCode.BackColor = System.Drawing.Color.White
        Me.txtBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarCode.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarCode.Location = New System.Drawing.Point(3, 4)
        Me.txtBarCode.MaxLength = 50
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.Required = False
        Me.txtBarCode.ShowErrorIcon = True
        Me.txtBarCode.Size = New System.Drawing.Size(98, 20)
        Me.txtBarCode.TabIndex = 85
        Me.txtBarCode.TextBox = ""
        Me.txtBarCode.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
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
        'grpCamera
        '
        Me.grpCamera.Controls.Add(Me.picImage)
        Me.grpCamera.Controls.Add(Me.Label1)
        Me.grpCamera.Controls.Add(Me.cmbDevice)
        Me.grpCamera.Controls.Add(Me.btnExitCamera)
        Me.grpCamera.Controls.Add(Me.btnSavePhoto)
        Me.grpCamera.Controls.Add(Me.btnTakePhoto)
        Me.grpCamera.Location = New System.Drawing.Point(4, 29)
        Me.grpCamera.Name = "grpCamera"
        Me.grpCamera.Size = New System.Drawing.Size(1013, 466)
        Me.grpCamera.TabIndex = 21
        Me.grpCamera.TabStop = False
        Me.grpCamera.Visible = False
        '
        'picImage
        '
        Me.picImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picImage.Location = New System.Drawing.Point(4, 69)
        Me.picImage.Name = "picImage"
        Me.picImage.Size = New System.Drawing.Size(1003, 392)
        Me.picImage.TabIndex = 0
        Me.picImage.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 13)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "Select Device..."
        Me.Label1.Visible = False
        '
        'cmbDevice
        '
        Me.cmbDevice.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbDevice.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.cmbDevice.FormattingEnabled = True
        Me.cmbDevice.Location = New System.Drawing.Point(6, 43)
        Me.cmbDevice.Name = "cmbDevice"
        Me.cmbDevice.Size = New System.Drawing.Size(321, 21)
        Me.cmbDevice.TabIndex = 35
        Me.cmbDevice.Visible = False
        '
        'btnExitCamera
        '
        Me.btnExitCamera.AutoSize = True
        Me.btnExitCamera.BackgroundImage = Global.GUI.My.Resources.Resources._exit
        Me.btnExitCamera.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExitCamera.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExitCamera.Location = New System.Drawing.Point(958, 18)
        Me.btnExitCamera.Name = "btnExitCamera"
        Me.btnExitCamera.Size = New System.Drawing.Size(48, 46)
        Me.btnExitCamera.TabIndex = 34
        Me.btnExitCamera.TabStop = False
        Me.btnExitCamera.UseVisualStyleBackColor = True
        '
        'btnSavePhoto
        '
        Me.btnSavePhoto.AutoSize = True
        Me.btnSavePhoto.BackgroundImage = Global.GUI.My.Resources.Resources.edit
        Me.btnSavePhoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSavePhoto.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSavePhoto.Location = New System.Drawing.Point(910, 18)
        Me.btnSavePhoto.Name = "btnSavePhoto"
        Me.btnSavePhoto.Size = New System.Drawing.Size(48, 46)
        Me.btnSavePhoto.TabIndex = 33
        Me.btnSavePhoto.TabStop = False
        Me.btnSavePhoto.UseVisualStyleBackColor = True
        '
        'btnTakePhoto
        '
        Me.btnTakePhoto.AutoSize = True
        Me.btnTakePhoto.BackgroundImage = Global.GUI.My.Resources.Resources.Camera
        Me.btnTakePhoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnTakePhoto.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTakePhoto.Location = New System.Drawing.Point(862, 18)
        Me.btnTakePhoto.Name = "btnTakePhoto"
        Me.btnTakePhoto.Size = New System.Drawing.Size(48, 46)
        Me.btnTakePhoto.TabIndex = 32
        Me.btnTakePhoto.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnTakePhoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnTakePhoto.UseVisualStyleBackColor = True
        '
        'sfdImage
        '
        Me.sfdImage.Filter = "JPEG|*.jpeg"
        '
        'dlgOpenFile
        '
        Me.dlgOpenFile.FileName = "OpenFileDialog1"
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
        Me.BarCode.ReadOnly = True
        '
        'ItemCategory
        '
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemCategory.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemCategory.HeaderText = "ItemCategory"
        Me.ItemCategory.Name = "ItemCategory"
        Me.ItemCategory.ReadOnly = True
        Me.ItemCategory.Width = 150
        '
        'ItemName
        '
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle4
        Me.ItemName.HeaderText = "Item Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 200
        '
        'Brand
        '
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Brand.DefaultCellStyle = DataGridViewCellStyle5
        Me.Brand.HeaderText = "Brand"
        Me.Brand.Name = "Brand"
        Me.Brand.ReadOnly = True
        Me.Brand.Width = 91
        '
        'ReferenceNo
        '
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReferenceNo.DefaultCellStyle = DataGridViewCellStyle6
        Me.ReferenceNo.HeaderText = "Ref.No"
        Me.ReferenceNo.Name = "ReferenceNo"
        Me.ReferenceNo.ReadOnly = True
        Me.ReferenceNo.Width = 91
        '
        'SizeName
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SizeName.DefaultCellStyle = DataGridViewCellStyle7
        Me.SizeName.HeaderText = "Size"
        Me.SizeName.Name = "SizeName"
        Me.SizeName.ReadOnly = True
        Me.SizeName.Width = 50
        '
        'Color
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Color.DefaultCellStyle = DataGridViewCellStyle8
        Me.Color.HeaderText = "Color"
        Me.Color.Name = "Color"
        Me.Color.ReadOnly = True
        Me.Color.Width = 50
        '
        'Stock
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.Format = "N0"
        DataGridViewCellStyle9.NullValue = Nothing
        Me.Stock.DefaultCellStyle = DataGridViewCellStyle9
        Me.Stock.HeaderText = "Stock"
        Me.Stock.Name = "Stock"
        Me.Stock.ReadOnly = True
        Me.Stock.Width = 50
        '
        'SellRate
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = Nothing
        Me.SellRate.DefaultCellStyle = DataGridViewCellStyle10
        Me.SellRate.HeaderText = "Rate"
        Me.SellRate.Name = "SellRate"
        Me.SellRate.Width = 70
        '
        'TakePhoto
        '
        Me.TakePhoto.HeaderText = "Photo"
        Me.TakePhoto.Name = "TakePhoto"
        Me.TakePhoto.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TakePhoto.Width = 60
        '
        'frmStockImageUpdates
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(1018, 498)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.grpCamera)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.MaximizeBox = False
        Me.Name = "frmStockImageUpdates"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stock Image Updates"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgStock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpCamera.ResumeLayout(False)
        Me.grpCamera.PerformLayout()
        CType(Me.picImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblSelectedItem As System.Windows.Forms.Label
    Friend WithEvents dgStock As System.Windows.Forms.DataGridView
    Friend WithEvents txtSellRate As platinumTextbox.platinumTextBox
    Friend WithEvents txtStock As platinumTextbox.platinumTextBox
    Friend WithEvents txtColor As platinumTextbox.platinumTextBox
    Friend WithEvents txtSize As platinumTextbox.platinumTextBox
    Friend WithEvents txtReferenceNo As platinumTextbox.platinumTextBox
    Friend WithEvents txtBrand As platinumTextbox.platinumTextBox
    Friend WithEvents txtItemName As platinumTextbox.platinumTextBox
    Friend WithEvents txtItemCategory As platinumTextbox.platinumTextBox
    Friend WithEvents txtBarCode As platinumTextbox.platinumTextBox
    Friend WithEvents grpCamera As System.Windows.Forms.GroupBox
    Friend WithEvents picImage As System.Windows.Forms.PictureBox
    Friend WithEvents btnSavePhoto As System.Windows.Forms.Button
    Friend WithEvents btnTakePhoto As System.Windows.Forms.Button
    Friend WithEvents btnExitCamera As System.Windows.Forms.Button
    Friend WithEvents cmbDevice As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents sfdImage As System.Windows.Forms.SaveFileDialog
    Friend WithEvents btnPhoto As System.Windows.Forms.Button
    Friend WithEvents dlgOpenFile As System.Windows.Forms.OpenFileDialog
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BarCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCategory As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Brand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ReferenceNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Color As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Stock As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SellRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TakePhoto As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
