<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSalesUtility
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSalesUtility))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.grpMain = New System.Windows.Forms.GroupBox
        Me.dtpToDate = New Platinum.platinumDateTextBox(Me.components)
        Me.dtpFromDate = New Platinum.platinumDateTextBox(Me.components)
        Me.btnShowNormalData = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.btnProcess = New System.Windows.Forms.Button
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolDone = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.pnlCardSalesData = New System.Windows.Forms.Panel
        Me.dgSummary = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SummaryBarcode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dgStockData = New System.Windows.Forms.DataGridView
        Me.SalesHeaderCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesDetailCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocumentNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.TagItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Barcode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Quantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Amount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.lblInstructions = New System.Windows.Forms.ToolStripLabel
        Me.pnlNormalSalesData = New System.Windows.Forms.Panel
        Me.dgExchangeSales = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RowsUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesBillDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesBillNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip2 = New System.Windows.Forms.ToolStrip
        Me.ToolStripButton2 = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel
        Me.grpMain.SuspendLayout()
        Me.HeaderToolBar.SuspendLayout()
        Me.pnlCardSalesData.SuspendLayout()
        CType(Me.dgSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgStockData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.pnlNormalSalesData.SuspendLayout()
        CType(Me.dgExchangeSales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip2.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpMain
        '
        Me.grpMain.Controls.Add(Me.dtpToDate)
        Me.grpMain.Controls.Add(Me.dtpFromDate)
        Me.grpMain.Controls.Add(Me.btnShowNormalData)
        Me.grpMain.Controls.Add(Me.Label2)
        Me.grpMain.Controls.Add(Me.Label1)
        Me.grpMain.Controls.Add(Me.btnProcess)
        Me.grpMain.Location = New System.Drawing.Point(2, 40)
        Me.grpMain.Name = "grpMain"
        Me.grpMain.Size = New System.Drawing.Size(995, 44)
        Me.grpMain.TabIndex = 0
        Me.grpMain.TabStop = False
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
        Me.dtpToDate.Location = New System.Drawing.Point(574, 15)
        Me.dtpToDate.Mask = "00/00/0000"
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(112, 21)
        Me.dtpToDate.TabIndex = 2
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
        Me.dtpFromDate.Location = New System.Drawing.Point(389, 15)
        Me.dtpFromDate.Mask = "00/00/0000"
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(112, 21)
        Me.dtpFromDate.TabIndex = 1
        '
        'btnShowNormalData
        '
        Me.btnShowNormalData.AutoSize = True
        Me.btnShowNormalData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowNormalData.Location = New System.Drawing.Point(121, 11)
        Me.btnShowNormalData.Name = "btnShowNormalData"
        Me.btnShowNormalData.Size = New System.Drawing.Size(91, 28)
        Me.btnShowNormalData.TabIndex = 25
        Me.btnShowNormalData.Text = "&Show Panel"
        Me.btnShowNormalData.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(513, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 13)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "To Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(309, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "From Date"
        '
        'btnProcess
        '
        Me.btnProcess.AutoSize = True
        Me.btnProcess.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProcess.Location = New System.Drawing.Point(892, 11)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(88, 28)
        Me.btnProcess.TabIndex = 3
        Me.btnProcess.Text = "&Process"
        Me.btnProcess.UseVisualStyleBackColor = True
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolDone, Me.ToolStripSeparator4, Me.btnToolExit, Me.ToolStripLabel1})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 6
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnToolDone
        '
        Me.btnToolDone.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolDone.Image = Global.GUI.My.Resources.Resources.Correct
        Me.btnToolDone.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolDone.Name = "btnToolDone"
        Me.btnToolDone.Size = New System.Drawing.Size(44, 40)
        Me.btnToolDone.Text = "&Done"
        Me.btnToolDone.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 43)
        '
        'btnToolExit
        '
        Me.btnToolExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolExit.Image = CType(resources.GetObject("btnToolExit.Image"), System.Drawing.Image)
        Me.btnToolExit.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolExit.Name = "btnToolExit"
        Me.btnToolExit.Size = New System.Drawing.Size(36, 40)
        Me.btnToolExit.Text = "E&xit"
        Me.btnToolExit.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal
        Me.btnToolExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.AutoSize = False
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(130, 40)
        '
        'pnlCardSalesData
        '
        Me.pnlCardSalesData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCardSalesData.Controls.Add(Me.dgSummary)
        Me.pnlCardSalesData.Controls.Add(Me.dgStockData)
        Me.pnlCardSalesData.Controls.Add(Me.ToolStrip1)
        Me.pnlCardSalesData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlCardSalesData.Location = New System.Drawing.Point(2, 87)
        Me.pnlCardSalesData.Name = "pnlCardSalesData"
        Me.pnlCardSalesData.Size = New System.Drawing.Size(995, 497)
        Me.pnlCardSalesData.TabIndex = 7
        '
        'dgSummary
        '
        Me.dgSummary.AllowUserToAddRows = False
        Me.dgSummary.AllowUserToDeleteRows = False
        Me.dgSummary.AllowUserToResizeRows = False
        Me.dgSummary.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSummary.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSummary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSummary.ColumnHeadersHeight = 25
        Me.dgSummary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.SummaryBarcode, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8})
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSummary.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgSummary.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSummary.Location = New System.Drawing.Point(2, 465)
        Me.dgSummary.MultiSelect = False
        Me.dgSummary.Name = "dgSummary"
        Me.dgSummary.RowHeadersVisible = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White
        Me.dgSummary.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgSummary.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSummary.Size = New System.Drawing.Size(988, 26)
        Me.dgSummary.TabIndex = 144
        Me.dgSummary.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "SalesHeaderCode"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "SalesDetailCode"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        DataGridViewCellStyle2.Format = "d"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn3.HeaderText = ""
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = ""
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 150
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.HeaderText = "TagItemCode"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Visible = False
        '
        'SummaryBarcode
        '
        Me.SummaryBarcode.HeaderText = ""
        Me.SummaryBarcode.Name = "SummaryBarcode"
        Me.SummaryBarcode.ReadOnly = True
        '
        'DataGridViewTextBoxColumn6
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn6.HeaderText = "Total :"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        Me.DataGridViewTextBoxColumn6.Width = 300
        '
        'DataGridViewTextBoxColumn7
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridViewTextBoxColumn7.HeaderText = "Quantity"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Width = 80
        '
        'DataGridViewTextBoxColumn8
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.DataGridViewTextBoxColumn8.DefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridViewTextBoxColumn8.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Width = 150
        '
        'dgStockData
        '
        Me.dgStockData.AllowUserToAddRows = False
        Me.dgStockData.AllowUserToDeleteRows = False
        Me.dgStockData.AllowUserToResizeRows = False
        Me.dgStockData.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgStockData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgStockData.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgStockData.ColumnHeadersHeight = 25
        Me.dgStockData.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesHeaderCode, Me.SalesDetailCode, Me.DocumentDate, Me.DocumentNo, Me.TagItemCode, Me.Barcode, Me.ItemName, Me.Quantity, Me.Amount})
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgStockData.DefaultCellStyle = DataGridViewCellStyle12
        Me.dgStockData.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgStockData.Location = New System.Drawing.Point(2, 26)
        Me.dgStockData.MultiSelect = False
        Me.dgStockData.Name = "dgStockData"
        Me.dgStockData.RowHeadersVisible = False
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle13.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.White
        Me.dgStockData.RowsDefaultCellStyle = DataGridViewCellStyle13
        Me.dgStockData.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgStockData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgStockData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgStockData.Size = New System.Drawing.Size(988, 437)
        Me.dgStockData.TabIndex = 143
        Me.dgStockData.TabStop = False
        '
        'SalesHeaderCode
        '
        Me.SalesHeaderCode.HeaderText = "SalesHeaderCode"
        Me.SalesHeaderCode.Name = "SalesHeaderCode"
        Me.SalesHeaderCode.Visible = False
        '
        'SalesDetailCode
        '
        Me.SalesDetailCode.HeaderText = "SalesDetailCode"
        Me.SalesDetailCode.Name = "SalesDetailCode"
        Me.SalesDetailCode.Visible = False
        '
        'DocumentDate
        '
        DataGridViewCellStyle9.Format = "d"
        DataGridViewCellStyle9.NullValue = Nothing
        Me.DocumentDate.DefaultCellStyle = DataGridViewCellStyle9
        Me.DocumentDate.HeaderText = "Date"
        Me.DocumentDate.Name = "DocumentDate"
        Me.DocumentDate.ReadOnly = True
        '
        'DocumentNo
        '
        Me.DocumentNo.HeaderText = "Document No"
        Me.DocumentNo.Name = "DocumentNo"
        Me.DocumentNo.ReadOnly = True
        Me.DocumentNo.Width = 150
        '
        'TagItemCode
        '
        Me.TagItemCode.HeaderText = "TagItemCode"
        Me.TagItemCode.Name = "TagItemCode"
        Me.TagItemCode.Visible = False
        '
        'Barcode
        '
        Me.Barcode.HeaderText = "BarCode"
        Me.Barcode.Name = "Barcode"
        Me.Barcode.ReadOnly = True
        '
        'ItemName
        '
        Me.ItemName.HeaderText = "Item Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 300
        '
        'Quantity
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.Quantity.DefaultCellStyle = DataGridViewCellStyle10
        Me.Quantity.HeaderText = "Quantity"
        Me.Quantity.Name = "Quantity"
        Me.Quantity.ReadOnly = True
        Me.Quantity.Width = 80
        '
        'Amount
        '
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle11.Format = "N2"
        DataGridViewCellStyle11.NullValue = Nothing
        Me.Amount.DefaultCellStyle = DataGridViewCellStyle11
        Me.Amount.HeaderText = "Amount"
        Me.Amount.Name = "Amount"
        Me.Amount.ReadOnly = True
        Me.Amount.Width = 150
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.ToolStripLabel2, Me.lblInstructions})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(993, 25)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripButton1
        '
        Me.ToolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton1.Image = Global.GUI.My.Resources.Resources.sales
        Me.ToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton1.Name = "ToolStripButton1"
        Me.ToolStripButton1.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton1.Text = "ToolStripButton1"
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.ForeColor = System.Drawing.Color.Blue
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(112, 22)
        Me.ToolStripLabel2.Text = "Sales Data...      "
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.ForeColor = System.Drawing.Color.Red
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(0, 22)
        '
        'pnlNormalSalesData
        '
        Me.pnlNormalSalesData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlNormalSalesData.Controls.Add(Me.dgExchangeSales)
        Me.pnlNormalSalesData.Controls.Add(Me.ToolStrip2)
        Me.pnlNormalSalesData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlNormalSalesData.Location = New System.Drawing.Point(2, 87)
        Me.pnlNormalSalesData.Name = "pnlNormalSalesData"
        Me.pnlNormalSalesData.Size = New System.Drawing.Size(995, 496)
        Me.pnlNormalSalesData.TabIndex = 8
        Me.pnlNormalSalesData.Visible = False
        '
        'dgExchangeSales
        '
        Me.dgExchangeSales.AllowUserToAddRows = False
        Me.dgExchangeSales.AllowUserToDeleteRows = False
        Me.dgExchangeSales.AllowUserToResizeRows = False
        Me.dgExchangeSales.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgExchangeSales.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgExchangeSales.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.dgExchangeSales.ColumnHeadersHeight = 25
        Me.dgExchangeSales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn22, Me.RowsUpdated, Me.SalesBillDate, Me.SalesBillNo})
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgExchangeSales.DefaultCellStyle = DataGridViewCellStyle15
        Me.dgExchangeSales.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgExchangeSales.Location = New System.Drawing.Point(2, 26)
        Me.dgExchangeSales.MultiSelect = False
        Me.dgExchangeSales.Name = "dgExchangeSales"
        Me.dgExchangeSales.RowHeadersVisible = False
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle16.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.White
        Me.dgExchangeSales.RowsDefaultCellStyle = DataGridViewCellStyle16
        Me.dgExchangeSales.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgExchangeSales.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgExchangeSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgExchangeSales.Size = New System.Drawing.Size(988, 467)
        Me.dgExchangeSales.TabIndex = 143
        Me.dgExchangeSales.TabStop = False
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.HeaderText = "SalesHeaderCode"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.HeaderText = "SalesDetailCode"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.HeaderText = "TagItemCode"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        '
        'RowsUpdated
        '
        Me.RowsUpdated.HeaderText = "RowsUpdated"
        Me.RowsUpdated.Name = "RowsUpdated"
        Me.RowsUpdated.ReadOnly = True
        '
        'SalesBillDate
        '
        Me.SalesBillDate.HeaderText = "Date"
        Me.SalesBillDate.Name = "SalesBillDate"
        Me.SalesBillDate.ReadOnly = True
        Me.SalesBillDate.Width = 150
        '
        'SalesBillNo
        '
        Me.SalesBillNo.HeaderText = "BillNo"
        Me.SalesBillNo.Name = "SalesBillNo"
        Me.SalesBillNo.ReadOnly = True
        Me.SalesBillNo.Width = 200
        '
        'ToolStrip2
        '
        Me.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton2, Me.ToolStripLabel3})
        Me.ToolStrip2.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip2.Name = "ToolStrip2"
        Me.ToolStrip2.Size = New System.Drawing.Size(993, 25)
        Me.ToolStrip2.TabIndex = 1
        Me.ToolStrip2.Text = "ToolStrip2"
        '
        'ToolStripButton2
        '
        Me.ToolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripButton2.Image = Global.GUI.My.Resources.Resources.sales
        Me.ToolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripButton2.Name = "ToolStripButton2"
        Me.ToolStripButton2.Size = New System.Drawing.Size(23, 22)
        Me.ToolStripButton2.Text = "ToolStripButton1"
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel3.ForeColor = System.Drawing.Color.Blue
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(127, 22)
        Me.ToolStripLabel3.Text = "Normal Sales Data"
        '
        'frmSalesUtility
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 586)
        Me.Controls.Add(Me.pnlNormalSalesData)
        Me.Controls.Add(Me.pnlCardSalesData)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.grpMain)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmSalesUtility"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Utility"
        Me.grpMain.ResumeLayout(False)
        Me.grpMain.PerformLayout()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.pnlCardSalesData.ResumeLayout(False)
        Me.pnlCardSalesData.PerformLayout()
        CType(Me.dgSummary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgStockData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.pnlNormalSalesData.ResumeLayout(False)
        Me.pnlNormalSalesData.PerformLayout()
        CType(Me.dgExchangeSales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip2.ResumeLayout(False)
        Me.ToolStrip2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grpMain As System.Windows.Forms.GroupBox
    Friend WithEvents btnProcess As System.Windows.Forms.Button
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolDone As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pnlCardSalesData As System.Windows.Forms.Panel
    Friend WithEvents dgStockData As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents dgSummary As System.Windows.Forms.DataGridView
    Friend WithEvents SalesHeaderCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocumentNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TagItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Barcode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Quantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Amount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SummaryBarcode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlNormalSalesData As System.Windows.Forms.Panel
    Friend WithEvents dgExchangeSales As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip2 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripButton2 As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel3 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents btnShowNormalData As System.Windows.Forms.Button
    Friend WithEvents lblInstructions As System.Windows.Forms.ToolStripLabel
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RowsUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesBillDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesBillNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dtpFromDate As Platinum.platinumDateTextBox
    Friend WithEvents dtpToDate As Platinum.platinumDateTextBox
End Class
