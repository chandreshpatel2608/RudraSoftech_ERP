<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFinalReportBalanceSheet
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
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFinalReportBalanceSheet))
        Me.pnlLiability = New System.Windows.Forms.Panel
        Me.tsLiabilityOpeningBalanceDifference = New System.Windows.Forms.ToolStrip
        Me.lblLiabilityOpeningBalanceDifferenc = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator
        Me.ToolStripLabel4 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel5 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStrip7 = New System.Windows.Forms.ToolStrip
        Me.lblNetProfit = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator
        Me.ToolStripLabel11 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel12 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStrip4 = New System.Windows.Forms.ToolStrip
        Me.lblLiabilityTotal = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator
        Me.dgLiability = New System.Windows.Forms.DataGridView
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip3 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel3 = New System.Windows.Forms.ToolStripLabel
        Me.pnlAssets = New System.Windows.Forms.Panel
        Me.tsAssetsOpoBalanceDiff = New System.Windows.Forms.ToolStrip
        Me.lblAssetsOpeningBalanceDifferenc = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator5 = New System.Windows.Forms.ToolStripSeparator
        Me.ToolStripLabel6 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStrip6 = New System.Windows.Forms.ToolStrip
        Me.lblNetLoss = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator
        Me.ToolStripLabel8 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel9 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStrip5 = New System.Windows.Forms.ToolStrip
        Me.lblAssetsTotal = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.dgAssets = New System.Windows.Forms.DataGridView
        Me.Code = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.UnderGroupCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.IsAccount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.AccountBalance = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.GroupBalance = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripFooter = New System.Windows.Forms.ToolStrip
        Me.btnDetailCondence = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.btnRefresh = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator8 = New System.Windows.Forms.ToolStripSeparator
        Me.btnPrint = New System.Windows.Forms.ToolStripButton
        Me.ToolStripSeparator9 = New System.Windows.Forms.ToolStripSeparator
        Me.btnPeriod = New System.Windows.Forms.ToolStripButton
        Me.grpPeriod = New System.Windows.Forms.GroupBox
        Me.btnPeriodDone = New System.Windows.Forms.Button
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker
        Me.Label2 = New System.Windows.Forms.Label
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker
        Me.Label1 = New System.Windows.Forms.Label
        Me.pnlLiability.SuspendLayout()
        Me.tsLiabilityOpeningBalanceDifference.SuspendLayout()
        Me.ToolStrip7.SuspendLayout()
        Me.ToolStrip4.SuspendLayout()
        CType(Me.dgLiability, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip3.SuspendLayout()
        Me.pnlAssets.SuspendLayout()
        Me.tsAssetsOpoBalanceDiff.SuspendLayout()
        Me.ToolStrip6.SuspendLayout()
        Me.ToolStrip5.SuspendLayout()
        CType(Me.dgAssets, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.ToolStripFooter.SuspendLayout()
        Me.grpPeriod.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlLiability
        '
        Me.pnlLiability.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlLiability.Controls.Add(Me.tsLiabilityOpeningBalanceDifference)
        Me.pnlLiability.Controls.Add(Me.ToolStrip7)
        Me.pnlLiability.Controls.Add(Me.ToolStrip4)
        Me.pnlLiability.Controls.Add(Me.dgLiability)
        Me.pnlLiability.Controls.Add(Me.ToolStrip3)
        Me.pnlLiability.Location = New System.Drawing.Point(0, 2)
        Me.pnlLiability.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.pnlLiability.Name = "pnlLiability"
        Me.pnlLiability.Size = New System.Drawing.Size(505, 553)
        Me.pnlLiability.TabIndex = 81
        '
        'tsLiabilityOpeningBalanceDifference
        '
        Me.tsLiabilityOpeningBalanceDifference.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.tsLiabilityOpeningBalanceDifference.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsLiabilityOpeningBalanceDifference.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsLiabilityOpeningBalanceDifference.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblLiabilityOpeningBalanceDifferenc, Me.ToolStripSeparator4, Me.ToolStripLabel4, Me.ToolStripLabel5})
        Me.tsLiabilityOpeningBalanceDifference.Location = New System.Drawing.Point(0, 476)
        Me.tsLiabilityOpeningBalanceDifference.Name = "tsLiabilityOpeningBalanceDifference"
        Me.tsLiabilityOpeningBalanceDifference.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsLiabilityOpeningBalanceDifference.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.tsLiabilityOpeningBalanceDifference.Size = New System.Drawing.Size(503, 25)
        Me.tsLiabilityOpeningBalanceDifference.TabIndex = 212
        Me.tsLiabilityOpeningBalanceDifference.Text = "ToolStrip6"
        '
        'lblLiabilityOpeningBalanceDifferenc
        '
        Me.lblLiabilityOpeningBalanceDifferenc.AutoSize = False
        Me.lblLiabilityOpeningBalanceDifferenc.ForeColor = System.Drawing.Color.Blue
        Me.lblLiabilityOpeningBalanceDifferenc.Name = "lblLiabilityOpeningBalanceDifferenc"
        Me.lblLiabilityOpeningBalanceDifferenc.Size = New System.Drawing.Size(120, 22)
        Me.lblLiabilityOpeningBalanceDifferenc.Text = "Amount"
        Me.lblLiabilityOpeningBalanceDifferenc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel4
        '
        Me.ToolStripLabel4.ForeColor = System.Drawing.Color.Red
        Me.ToolStripLabel4.Name = "ToolStripLabel4"
        Me.ToolStripLabel4.Size = New System.Drawing.Size(0, 22)
        '
        'ToolStripLabel5
        '
        Me.ToolStripLabel5.ForeColor = System.Drawing.Color.Blue
        Me.ToolStripLabel5.Name = "ToolStripLabel5"
        Me.ToolStripLabel5.Size = New System.Drawing.Size(195, 22)
        Me.ToolStripLabel5.Text = ": Opening Balance Difference"
        '
        'ToolStrip7
        '
        Me.ToolStrip7.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip7.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip7.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblNetProfit, Me.ToolStripSeparator7, Me.ToolStripLabel11, Me.ToolStripLabel12})
        Me.ToolStrip7.Location = New System.Drawing.Point(0, 501)
        Me.ToolStrip7.Name = "ToolStrip7"
        Me.ToolStrip7.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip7.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ToolStrip7.Size = New System.Drawing.Size(503, 25)
        Me.ToolStrip7.TabIndex = 211
        '
        'lblNetProfit
        '
        Me.lblNetProfit.AutoSize = False
        Me.lblNetProfit.ForeColor = System.Drawing.Color.Red
        Me.lblNetProfit.Name = "lblNetProfit"
        Me.lblNetProfit.Size = New System.Drawing.Size(120, 22)
        Me.lblNetProfit.Text = "Amount"
        Me.lblNetProfit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel11
        '
        Me.ToolStripLabel11.ForeColor = System.Drawing.Color.Red
        Me.ToolStripLabel11.Name = "ToolStripLabel11"
        Me.ToolStripLabel11.Size = New System.Drawing.Size(0, 22)
        '
        'ToolStripLabel12
        '
        Me.ToolStripLabel12.ForeColor = System.Drawing.Color.Red
        Me.ToolStripLabel12.Name = "ToolStripLabel12"
        Me.ToolStripLabel12.Size = New System.Drawing.Size(77, 22)
        Me.ToolStripLabel12.Text = ": Net Profit"
        '
        'ToolStrip4
        '
        Me.ToolStrip4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip4.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip4.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblLiabilityTotal, Me.ToolStripSeparator3})
        Me.ToolStrip4.Location = New System.Drawing.Point(0, 526)
        Me.ToolStrip4.Name = "ToolStrip4"
        Me.ToolStrip4.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip4.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ToolStrip4.Size = New System.Drawing.Size(503, 25)
        Me.ToolStrip4.TabIndex = 207
        Me.ToolStrip4.Text = "ToolStrip4"
        '
        'lblLiabilityTotal
        '
        Me.lblLiabilityTotal.AutoSize = False
        Me.lblLiabilityTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblLiabilityTotal.Name = "lblLiabilityTotal"
        Me.lblLiabilityTotal.Size = New System.Drawing.Size(120, 22)
        Me.lblLiabilityTotal.Text = "Liability Total"
        Me.lblLiabilityTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'dgLiability
        '
        Me.dgLiability.AllowUserToAddRows = False
        Me.dgLiability.AllowUserToDeleteRows = False
        Me.dgLiability.AllowUserToResizeRows = False
        Me.dgLiability.BackgroundColor = System.Drawing.Color.White
        Me.dgLiability.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.dgLiability.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgLiability.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgLiability.ColumnHeadersVisible = False
        Me.dgLiability.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn6})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgLiability.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgLiability.EnableHeadersVisualStyles = False
        Me.dgLiability.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgLiability.Location = New System.Drawing.Point(0, 25)
        Me.dgLiability.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.dgLiability.Name = "dgLiability"
        Me.dgLiability.ReadOnly = True
        Me.dgLiability.RowHeadersVisible = False
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White
        Me.dgLiability.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgLiability.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dgLiability.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.dgLiability.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgLiability.Size = New System.Drawing.Size(503, 450)
        Me.dgLiability.TabIndex = 206
        Me.dgLiability.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "Code"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.HeaderText = "UnderGroupCode"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "IsAccount"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Visible = False
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.HeaderText = "AccountName"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Width = 308
        '
        'DataGridViewTextBoxColumn5
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = Nothing
        Me.DataGridViewTextBoxColumn5.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn5.HeaderText = "AccountBalance"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Width = 90
        '
        'DataGridViewTextBoxColumn6
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.DataGridViewTextBoxColumn6.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn6.HeaderText = "GroupBalance"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'ToolStrip3
        '
        Me.ToolStrip3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip3.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip3.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel3})
        Me.ToolStrip3.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip3.Name = "ToolStrip3"
        Me.ToolStrip3.Size = New System.Drawing.Size(503, 25)
        Me.ToolStrip3.TabIndex = 31
        Me.ToolStrip3.Text = "ToolStrip3"
        '
        'ToolStripLabel3
        '
        Me.ToolStripLabel3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripLabel3.Name = "ToolStripLabel3"
        Me.ToolStripLabel3.Size = New System.Drawing.Size(70, 22)
        Me.ToolStripLabel3.Text = "Liabilities"
        '
        'pnlAssets
        '
        Me.pnlAssets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAssets.Controls.Add(Me.tsAssetsOpoBalanceDiff)
        Me.pnlAssets.Controls.Add(Me.ToolStrip6)
        Me.pnlAssets.Controls.Add(Me.ToolStrip5)
        Me.pnlAssets.Controls.Add(Me.dgAssets)
        Me.pnlAssets.Controls.Add(Me.ToolStrip1)
        Me.pnlAssets.Location = New System.Drawing.Point(506, 2)
        Me.pnlAssets.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.pnlAssets.Name = "pnlAssets"
        Me.pnlAssets.Size = New System.Drawing.Size(505, 553)
        Me.pnlAssets.TabIndex = 82
        '
        'tsAssetsOpoBalanceDiff
        '
        Me.tsAssetsOpoBalanceDiff.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.tsAssetsOpoBalanceDiff.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsAssetsOpoBalanceDiff.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.tsAssetsOpoBalanceDiff.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblAssetsOpeningBalanceDifferenc, Me.ToolStripSeparator5, Me.ToolStripLabel6, Me.ToolStripLabel2})
        Me.tsAssetsOpoBalanceDiff.Location = New System.Drawing.Point(0, 476)
        Me.tsAssetsOpoBalanceDiff.Name = "tsAssetsOpoBalanceDiff"
        Me.tsAssetsOpoBalanceDiff.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.tsAssetsOpoBalanceDiff.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.tsAssetsOpoBalanceDiff.Size = New System.Drawing.Size(503, 25)
        Me.tsAssetsOpoBalanceDiff.TabIndex = 213
        Me.tsAssetsOpoBalanceDiff.Text = "ToolStrip7"
        '
        'lblAssetsOpeningBalanceDifferenc
        '
        Me.lblAssetsOpeningBalanceDifferenc.AutoSize = False
        Me.lblAssetsOpeningBalanceDifferenc.ForeColor = System.Drawing.Color.Blue
        Me.lblAssetsOpeningBalanceDifferenc.Name = "lblAssetsOpeningBalanceDifferenc"
        Me.lblAssetsOpeningBalanceDifferenc.Size = New System.Drawing.Size(120, 22)
        Me.lblAssetsOpeningBalanceDifferenc.Text = "Amount"
        Me.lblAssetsOpeningBalanceDifferenc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator5
        '
        Me.ToolStripSeparator5.Name = "ToolStripSeparator5"
        Me.ToolStripSeparator5.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel6
        '
        Me.ToolStripLabel6.ForeColor = System.Drawing.Color.Red
        Me.ToolStripLabel6.Name = "ToolStripLabel6"
        Me.ToolStripLabel6.Size = New System.Drawing.Size(0, 22)
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.ForeColor = System.Drawing.Color.Blue
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(195, 22)
        Me.ToolStripLabel2.Text = ": Opening Balance Difference"
        '
        'ToolStrip6
        '
        Me.ToolStrip6.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip6.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip6.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblNetLoss, Me.ToolStripSeparator6, Me.ToolStripLabel8, Me.ToolStripLabel9})
        Me.ToolStrip6.Location = New System.Drawing.Point(0, 501)
        Me.ToolStrip6.Name = "ToolStrip6"
        Me.ToolStrip6.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip6.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ToolStrip6.Size = New System.Drawing.Size(503, 25)
        Me.ToolStrip6.TabIndex = 212
        Me.ToolStrip6.Text = "ToolStrip7"
        '
        'lblNetLoss
        '
        Me.lblNetLoss.AutoSize = False
        Me.lblNetLoss.ForeColor = System.Drawing.Color.Red
        Me.lblNetLoss.Name = "lblNetLoss"
        Me.lblNetLoss.Size = New System.Drawing.Size(120, 22)
        Me.lblNetLoss.Text = "Amount"
        Me.lblNetLoss.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripLabel8
        '
        Me.ToolStripLabel8.ForeColor = System.Drawing.Color.Red
        Me.ToolStripLabel8.Name = "ToolStripLabel8"
        Me.ToolStripLabel8.Size = New System.Drawing.Size(0, 22)
        '
        'ToolStripLabel9
        '
        Me.ToolStripLabel9.ForeColor = System.Drawing.Color.Red
        Me.ToolStripLabel9.Name = "ToolStripLabel9"
        Me.ToolStripLabel9.Size = New System.Drawing.Size(70, 22)
        Me.ToolStripLabel9.Text = ": Net Loss"
        '
        'ToolStrip5
        '
        Me.ToolStrip5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip5.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip5.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblAssetsTotal, Me.ToolStripSeparator2})
        Me.ToolStrip5.Location = New System.Drawing.Point(0, 526)
        Me.ToolStrip5.Name = "ToolStrip5"
        Me.ToolStrip5.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip5.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ToolStrip5.Size = New System.Drawing.Size(503, 25)
        Me.ToolStrip5.TabIndex = 206
        Me.ToolStrip5.Text = "ToolStrip5"
        '
        'lblAssetsTotal
        '
        Me.lblAssetsTotal.AutoSize = False
        Me.lblAssetsTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblAssetsTotal.Name = "lblAssetsTotal"
        Me.lblAssetsTotal.Size = New System.Drawing.Size(120, 22)
        Me.lblAssetsTotal.Text = "Assets Total"
        Me.lblAssetsTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'dgAssets
        '
        Me.dgAssets.AllowUserToAddRows = False
        Me.dgAssets.AllowUserToDeleteRows = False
        Me.dgAssets.AllowUserToResizeRows = False
        Me.dgAssets.BackgroundColor = System.Drawing.Color.White
        Me.dgAssets.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.dgAssets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgAssets.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgAssets.ColumnHeadersVisible = False
        Me.dgAssets.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Code, Me.UnderGroupCode, Me.IsAccount, Me.AccountName, Me.AccountBalance, Me.GroupBalance})
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgAssets.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgAssets.EnableHeadersVisualStyles = False
        Me.dgAssets.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgAssets.Location = New System.Drawing.Point(0, 25)
        Me.dgAssets.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.dgAssets.Name = "dgAssets"
        Me.dgAssets.ReadOnly = True
        Me.dgAssets.RowHeadersVisible = False
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White
        Me.dgAssets.RowsDefaultCellStyle = DataGridViewCellStyle10
        Me.dgAssets.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dgAssets.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.dgAssets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgAssets.Size = New System.Drawing.Size(503, 450)
        Me.dgAssets.TabIndex = 205
        Me.dgAssets.TabStop = False
        '
        'Code
        '
        Me.Code.HeaderText = "Code"
        Me.Code.Name = "Code"
        Me.Code.ReadOnly = True
        Me.Code.Visible = False
        '
        'UnderGroupCode
        '
        Me.UnderGroupCode.HeaderText = "UnderGroupCode"
        Me.UnderGroupCode.Name = "UnderGroupCode"
        Me.UnderGroupCode.ReadOnly = True
        Me.UnderGroupCode.Visible = False
        '
        'IsAccount
        '
        Me.IsAccount.HeaderText = "IsAccount"
        Me.IsAccount.Name = "IsAccount"
        Me.IsAccount.ReadOnly = True
        Me.IsAccount.Visible = False
        '
        'AccountName
        '
        Me.AccountName.HeaderText = "AccountName"
        Me.AccountName.Name = "AccountName"
        Me.AccountName.ReadOnly = True
        Me.AccountName.Width = 308
        '
        'AccountBalance
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = Nothing
        Me.AccountBalance.DefaultCellStyle = DataGridViewCellStyle7
        Me.AccountBalance.HeaderText = "AccountBalance"
        Me.AccountBalance.Name = "AccountBalance"
        Me.AccountBalance.ReadOnly = True
        Me.AccountBalance.Width = 90
        '
        'GroupBalance
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = Nothing
        Me.GroupBalance.DefaultCellStyle = DataGridViewCellStyle8
        Me.GroupBalance.HeaderText = "GroupBalance"
        Me.GroupBalance.Name = "GroupBalance"
        Me.GroupBalance.ReadOnly = True
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(503, 25)
        Me.ToolStrip1.TabIndex = 31
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(50, 22)
        Me.ToolStripLabel1.Text = "Assets"
        '
        'ToolStripFooter
        '
        Me.ToolStripFooter.AutoSize = False
        Me.ToolStripFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStripFooter.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripFooter.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStripFooter.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnDetailCondence, Me.ToolStripSeparator1, Me.btnRefresh, Me.ToolStripSeparator8, Me.btnPrint, Me.ToolStripSeparator9, Me.btnPeriod})
        Me.ToolStripFooter.Location = New System.Drawing.Point(0, 556)
        Me.ToolStripFooter.Name = "ToolStripFooter"
        Me.ToolStripFooter.Size = New System.Drawing.Size(1011, 40)
        Me.ToolStripFooter.TabIndex = 83
        Me.ToolStripFooter.Text = "ToolStrip2"
        '
        'btnDetailCondence
        '
        Me.btnDetailCondence.ForeColor = System.Drawing.Color.Black
        Me.btnDetailCondence.Image = Global.GUI.My.Resources.Resources.open
        Me.btnDetailCondence.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnDetailCondence.Name = "btnDetailCondence"
        Me.btnDetailCondence.Size = New System.Drawing.Size(87, 37)
        Me.btnDetailCondence.Text = "&Show Detail"
        Me.btnDetailCondence.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 40)
        '
        'btnRefresh
        '
        Me.btnRefresh.AutoSize = False
        Me.btnRefresh.Image = Global.GUI.My.Resources.Resources.refresh
        Me.btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(87, 37)
        Me.btnRefresh.Text = "&Refresh"
        Me.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator8
        '
        Me.ToolStripSeparator8.Name = "ToolStripSeparator8"
        Me.ToolStripSeparator8.Size = New System.Drawing.Size(6, 40)
        '
        'btnPrint
        '
        Me.btnPrint.AutoSize = False
        Me.btnPrint.Image = Global.GUI.My.Resources.Resources.Print2
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(87, 37)
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ToolStripSeparator9
        '
        Me.ToolStripSeparator9.Name = "ToolStripSeparator9"
        Me.ToolStripSeparator9.Size = New System.Drawing.Size(6, 40)
        '
        'btnPeriod
        '
        Me.btnPeriod.AutoSize = False
        Me.btnPeriod.Image = Global.GUI.My.Resources.Resources.Period
        Me.btnPeriod.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPeriod.Name = "btnPeriod"
        Me.btnPeriod.Size = New System.Drawing.Size(87, 37)
        Me.btnPeriod.Text = "Peri&od"
        Me.btnPeriod.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'grpPeriod
        '
        Me.grpPeriod.Controls.Add(Me.btnPeriodDone)
        Me.grpPeriod.Controls.Add(Me.dtpToDate)
        Me.grpPeriod.Controls.Add(Me.Label2)
        Me.grpPeriod.Controls.Add(Me.dtpFromDate)
        Me.grpPeriod.Controls.Add(Me.Label1)
        Me.grpPeriod.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPeriod.Location = New System.Drawing.Point(398, 243)
        Me.grpPeriod.Name = "grpPeriod"
        Me.grpPeriod.Size = New System.Drawing.Size(236, 133)
        Me.grpPeriod.TabIndex = 194
        Me.grpPeriod.TabStop = False
        Me.grpPeriod.Text = "Period"
        Me.grpPeriod.Visible = False
        '
        'btnPeriodDone
        '
        Me.btnPeriodDone.AutoSize = True
        Me.btnPeriodDone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPeriodDone.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPeriodDone.Location = New System.Drawing.Point(77, 98)
        Me.btnPeriodDone.Name = "btnPeriodDone"
        Me.btnPeriodDone.Size = New System.Drawing.Size(85, 26)
        Me.btnPeriodDone.TabIndex = 192
        Me.btnPeriodDone.TabStop = False
        Me.btnPeriodDone.Text = "Done"
        Me.btnPeriodDone.UseVisualStyleBackColor = True
        '
        'dtpToDate
        '
        Me.dtpToDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpToDate.Location = New System.Drawing.Point(108, 57)
        Me.dtpToDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpToDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.ShowUpDown = True
        Me.dtpToDate.Size = New System.Drawing.Size(106, 20)
        Me.dtpToDate.TabIndex = 190
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(28, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 13)
        Me.Label2.TabIndex = 191
        Me.Label2.Text = "To Date"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFromDate.Location = New System.Drawing.Point(109, 31)
        Me.dtpFromDate.MaxDate = New Date(2100, 12, 31, 0, 0, 0, 0)
        Me.dtpFromDate.MinDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.ShowUpDown = True
        Me.dtpFromDate.Size = New System.Drawing.Size(106, 20)
        Me.dtpFromDate.TabIndex = 188
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(29, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 13)
        Me.Label1.TabIndex = 189
        Me.Label1.Text = "From Date"
        '
        'frmFinalReportBalanceSheet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1011, 596)
        Me.Controls.Add(Me.grpPeriod)
        Me.Controls.Add(Me.ToolStripFooter)
        Me.Controls.Add(Me.pnlAssets)
        Me.Controls.Add(Me.pnlLiability)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmFinalReportBalanceSheet"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Balance Sheet"
        Me.pnlLiability.ResumeLayout(False)
        Me.pnlLiability.PerformLayout()
        Me.tsLiabilityOpeningBalanceDifference.ResumeLayout(False)
        Me.tsLiabilityOpeningBalanceDifference.PerformLayout()
        Me.ToolStrip7.ResumeLayout(False)
        Me.ToolStrip7.PerformLayout()
        Me.ToolStrip4.ResumeLayout(False)
        Me.ToolStrip4.PerformLayout()
        CType(Me.dgLiability, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip3.ResumeLayout(False)
        Me.ToolStrip3.PerformLayout()
        Me.pnlAssets.ResumeLayout(False)
        Me.pnlAssets.PerformLayout()
        Me.tsAssetsOpoBalanceDiff.ResumeLayout(False)
        Me.tsAssetsOpoBalanceDiff.PerformLayout()
        Me.ToolStrip6.ResumeLayout(False)
        Me.ToolStrip6.PerformLayout()
        Me.ToolStrip5.ResumeLayout(False)
        Me.ToolStrip5.PerformLayout()
        CType(Me.dgAssets, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ToolStripFooter.ResumeLayout(False)
        Me.ToolStripFooter.PerformLayout()
        Me.grpPeriod.ResumeLayout(False)
        Me.grpPeriod.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlLiability As System.Windows.Forms.Panel
    Friend WithEvents ToolStrip3 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel3 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents pnlAssets As System.Windows.Forms.Panel
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents dgAssets As System.Windows.Forms.DataGridView
    Friend WithEvents dgLiability As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Code As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UnderGroupCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IsAccount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountBalance As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents GroupBalance As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ToolStripFooter As System.Windows.Forms.ToolStrip
    Friend WithEvents btnDetailCondence As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStrip5 As System.Windows.Forms.ToolStrip
    Friend WithEvents lblAssetsTotal As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnRefresh As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip4 As System.Windows.Forms.ToolStrip
    Friend WithEvents lblLiabilityTotal As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStrip7 As System.Windows.Forms.ToolStrip
    Friend WithEvents lblNetProfit As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator7 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel11 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel12 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStrip6 As System.Windows.Forms.ToolStrip
    Friend WithEvents lblNetLoss As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel8 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel9 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tsLiabilityOpeningBalanceDifference As System.Windows.Forms.ToolStrip
    Friend WithEvents lblLiabilityOpeningBalanceDifferenc As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel4 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel5 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents tsAssetsOpoBalanceDiff As System.Windows.Forms.ToolStrip
    Friend WithEvents lblAssetsOpeningBalanceDifferenc As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripSeparator5 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripLabel6 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents btnPeriod As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator8 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToolStripSeparator9 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents grpPeriod As System.Windows.Forms.GroupBox
    Friend WithEvents dtpFromDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dtpToDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnPeriodDone As System.Windows.Forms.Button
End Class
