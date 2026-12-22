<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRepSalesAnalysis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRepSalesAnalysis))
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnToolPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.btnToolExit = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.grpMain = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.btnShowData = New System.Windows.Forms.Button
        Me.cmbAnalysisBy = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.dgSummary = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.dgStockData = New System.Windows.Forms.DataGridView
        Me.SrNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Description = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SaleQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalesAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Percentage = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripButton1 = New System.Windows.Forms.ToolStripButton
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.dtpFromDate = New Platinum.platinumDateTextBox(Me.components)
        Me.dtpToDate = New Platinum.platinumDateTextBox(Me.components)
        Me.HeaderToolBar.SuspendLayout()
        Me.grpMain.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgSummary, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgStockData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnToolPrint, Me.ToolStripSeparator4, Me.btnToolExit, Me.ToolStripLabel1})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 0)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(998, 43)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 32
        Me.HeaderToolBar.TabStop = True
        Me.HeaderToolBar.Text = "ToolStrip2"
        '
        'btnToolPrint
        '
        Me.btnToolPrint.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnToolPrint.Image = Global.GUI.My.Resources.Resources.search
        Me.btnToolPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnToolPrint.Name = "btnToolPrint"
        Me.btnToolPrint.Size = New System.Drawing.Size(41, 40)
        Me.btnToolPrint.Text = "&View"
        Me.btnToolPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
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
        'grpMain
        '
        Me.grpMain.Controls.Add(Me.dtpToDate)
        Me.grpMain.Controls.Add(Me.dtpFromDate)
        Me.grpMain.Controls.Add(Me.Label1)
        Me.grpMain.Controls.Add(Me.Label9)
        Me.grpMain.Controls.Add(Me.btnShowData)
        Me.grpMain.Controls.Add(Me.cmbAnalysisBy)
        Me.grpMain.Controls.Add(Me.Label2)
        Me.grpMain.Location = New System.Drawing.Point(0, 40)
        Me.grpMain.Name = "grpMain"
        Me.grpMain.Size = New System.Drawing.Size(998, 56)
        Me.grpMain.TabIndex = 33
        Me.grpMain.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(635, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "To Date"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(431, 24)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(75, 13)
        Me.Label9.TabIndex = 13
        Me.Label9.Text = "From Date"
        '
        'btnShowData
        '
        Me.btnShowData.AutoSize = True
        Me.btnShowData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowData.Location = New System.Drawing.Point(882, 18)
        Me.btnShowData.Name = "btnShowData"
        Me.btnShowData.Size = New System.Drawing.Size(104, 25)
        Me.btnShowData.TabIndex = 12
        Me.btnShowData.Text = "&Show Data"
        Me.btnShowData.UseVisualStyleBackColor = True
        '
        'cmbAnalysisBy
        '
        Me.cmbAnalysisBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAnalysisBy.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbAnalysisBy.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAnalysisBy.FormattingEnabled = True
        Me.cmbAnalysisBy.Items.AddRange(New Object() {"Item Category", "Department", "Brand", "Style", "Pattern", "Item", "Size", "Color", "DesignNo", "LotNo"})
        Me.cmbAnalysisBy.Location = New System.Drawing.Point(104, 20)
        Me.cmbAnalysisBy.Name = "cmbAnalysisBy"
        Me.cmbAnalysisBy.Size = New System.Drawing.Size(299, 21)
        Me.cmbAnalysisBy.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(14, 24)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Analysis By"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dgSummary)
        Me.Panel1.Controls.Add(Me.dgStockData)
        Me.Panel1.Controls.Add(Me.ToolStrip1)
        Me.Panel1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.Location = New System.Drawing.Point(2, 98)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(995, 487)
        Me.Panel1.TabIndex = 56
        Me.Panel1.TabStop = True
        '
        'dgSummary
        '
        Me.dgSummary.AllowUserToAddRows = False
        Me.dgSummary.AllowUserToDeleteRows = False
        Me.dgSummary.AllowUserToResizeRows = False
        Me.dgSummary.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgSummary.BackgroundColor = System.Drawing.Color.LightGray
        Me.dgSummary.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle25.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSummary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle25
        Me.dgSummary.ColumnHeadersHeight = 25
        Me.dgSummary.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn6})
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle29.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle29.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle29.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle29.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSummary.DefaultCellStyle = DataGridViewCellStyle29
        Me.dgSummary.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSummary.Location = New System.Drawing.Point(0, 456)
        Me.dgSummary.MultiSelect = False
        Me.dgSummary.Name = "dgSummary"
        Me.dgSummary.RowHeadersVisible = False
        DataGridViewCellStyle30.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle30.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle30.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle30.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.White
        Me.dgSummary.RowsDefaultCellStyle = DataGridViewCellStyle30
        Me.dgSummary.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSummary.Size = New System.Drawing.Size(988, 28)
        Me.dgSummary.TabIndex = 144
        Me.dgSummary.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = ""
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Width = 50
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = ""
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Width = 300
        '
        'DataGridViewTextBoxColumn3
        '
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle26.Format = "N0"
        DataGridViewCellStyle26.NullValue = Nothing
        Me.DataGridViewTextBoxColumn3.DefaultCellStyle = DataGridViewCellStyle26
        Me.DataGridViewTextBoxColumn3.HeaderText = ""
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Width = 150
        '
        'DataGridViewTextBoxColumn4
        '
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle27.Format = "N2"
        DataGridViewCellStyle27.NullValue = Nothing
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle27
        Me.DataGridViewTextBoxColumn4.HeaderText = ""
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 150
        '
        'DataGridViewTextBoxColumn6
        '
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle28.Format = "N2"
        DataGridViewCellStyle28.NullValue = Nothing
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle28
        Me.DataGridViewTextBoxColumn6.HeaderText = ""
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'dgStockData
        '
        Me.dgStockData.AllowUserToAddRows = False
        Me.dgStockData.AllowUserToDeleteRows = False
        Me.dgStockData.AllowUserToResizeRows = False
        Me.dgStockData.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgStockData.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgStockData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle31.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle31.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle31.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle31.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgStockData.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle31
        Me.dgStockData.ColumnHeadersHeight = 25
        Me.dgStockData.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SrNo, Me.Description, Me.SaleQuantity, Me.SalesAmount, Me.Percentage})
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle35.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle35.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle35.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle35.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgStockData.DefaultCellStyle = DataGridViewCellStyle35
        Me.dgStockData.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgStockData.Location = New System.Drawing.Point(2, 28)
        Me.dgStockData.MultiSelect = False
        Me.dgStockData.Name = "dgStockData"
        Me.dgStockData.RowHeadersVisible = False
        DataGridViewCellStyle36.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle36.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle36.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle36.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle36.SelectionForeColor = System.Drawing.Color.White
        Me.dgStockData.RowsDefaultCellStyle = DataGridViewCellStyle36
        Me.dgStockData.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgStockData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgStockData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgStockData.Size = New System.Drawing.Size(988, 412)
        Me.dgStockData.TabIndex = 143
        Me.dgStockData.TabStop = False
        '
        'SrNo
        '
        Me.SrNo.HeaderText = "No"
        Me.SrNo.Name = "SrNo"
        Me.SrNo.ReadOnly = True
        Me.SrNo.Width = 50
        '
        'Description
        '
        Me.Description.HeaderText = "Description"
        Me.Description.Name = "Description"
        Me.Description.ReadOnly = True
        Me.Description.Width = 300
        '
        'SaleQuantity
        '
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle32.Format = "N0"
        DataGridViewCellStyle32.NullValue = Nothing
        Me.SaleQuantity.DefaultCellStyle = DataGridViewCellStyle32
        Me.SaleQuantity.HeaderText = "Sales Quantity"
        Me.SaleQuantity.Name = "SaleQuantity"
        Me.SaleQuantity.ReadOnly = True
        Me.SaleQuantity.Width = 150
        '
        'SalesAmount
        '
        DataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle33.Format = "N2"
        DataGridViewCellStyle33.NullValue = Nothing
        Me.SalesAmount.DefaultCellStyle = DataGridViewCellStyle33
        Me.SalesAmount.HeaderText = "Sales Amount"
        Me.SalesAmount.Name = "SalesAmount"
        Me.SalesAmount.ReadOnly = True
        Me.SalesAmount.Width = 150
        '
        'Percentage
        '
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle34.Format = "N2"
        DataGridViewCellStyle34.NullValue = Nothing
        Me.Percentage.DefaultCellStyle = DataGridViewCellStyle34
        Me.Percentage.HeaderText = "%"
        Me.Percentage.Name = "Percentage"
        Me.Percentage.ReadOnly = True
        '
        'ToolStrip1
        '
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripButton1, Me.ToolStripLabel2})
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
        Me.ToolStripLabel2.Size = New System.Drawing.Size(96, 22)
        Me.ToolStripLabel2.Text = "Report Data..."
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
        Me.dtpFromDate.Location = New System.Drawing.Point(511, 20)
        Me.dtpFromDate.Mask = "00/00/0000"
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(110, 21)
        Me.dtpFromDate.TabIndex = 5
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
        Me.dtpToDate.Location = New System.Drawing.Point(697, 20)
        Me.dtpToDate.Mask = "00/00/0000"
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(110, 21)
        Me.dtpToDate.TabIndex = 7
        '
        'frmRepSalesAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(998, 586)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.grpMain)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmRepSalesAnalysis"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Analysis"
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.grpMain.ResumeLayout(False)
        Me.grpMain.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgSummary, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgStockData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnToolPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnToolExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents grpMain As System.Windows.Forms.GroupBox
    Friend WithEvents cmbAnalysisBy As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnShowData As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents dgStockData As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripButton1 As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents dgSummary As System.Windows.Forms.DataGridView
    Friend WithEvents SrNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Description As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SaleQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Percentage As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dtpFromDate As Platinum.platinumDateTextBox
    Friend WithEvents dtpToDate As Platinum.platinumDateTextBox
End Class
