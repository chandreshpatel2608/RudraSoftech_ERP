<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCourier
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCourier))
        Me.pnlHeader = New DividerPanel.DividerPanel
        Me.lblInstructions = New System.Windows.Forms.Label
        Me.label1 = New System.Windows.Forms.Label
        Me.TabControlMain = New System.Windows.Forms.TabControl
        Me.tabEntry = New System.Windows.Forms.TabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.txtCity = New platinumTextbox.platinumTextBox
        Me.txtAddress2 = New platinumTextbox.platinumTextBox
        Me.txtAddress1 = New platinumTextbox.platinumTextBox
        Me.txtName = New platinumTextbox.platinumTextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.lblCity = New System.Windows.Forms.Label
        Me.tabSearch = New System.Windows.Forms.TabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.txtSearchName = New platinumTextbox.platinumTextBox
        Me.btnSearch = New System.Windows.Forms.Button
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Agent = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.pnlFooter = New DividerPanel.DividerPanel
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnCancel = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnEdit = New System.Windows.Forms.Button
        Me.btnAdd = New System.Windows.Forms.Button
        Me.btnDelete = New System.Windows.Forms.Button
        Me.pnlHelpGrid = New System.Windows.Forms.Panel
        Me.btnHelpClose = New System.Windows.Forms.Button
        Me.lblHelpName = New System.Windows.Forms.Label
        Me.SearchControl = New GUI.SearchControl
        Me.pnlHeader.SuspendLayout()
        Me.TabControlMain.SuspendLayout()
        Me.tabEntry.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.tabSearch.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFooter.SuspendLayout()
        Me.pnlHelpGrid.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.AllowDrop = True
        Me.pnlHeader.BackColor = System.Drawing.SystemColors.Window
        Me.pnlHeader.BorderSide = System.Windows.Forms.Border3DSide.Bottom
        Me.pnlHeader.Controls.Add(Me.lblInstructions)
        Me.pnlHeader.Controls.Add(Me.label1)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "dividerPanel2"
        Me.pnlHeader.Size = New System.Drawing.Size(748, 32)
        Me.pnlHeader.TabIndex = 3
        '
        'lblInstructions
        '
        Me.lblInstructions.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInstructions.Location = New System.Drawing.Point(379, 9)
        Me.lblInstructions.Name = "lblInstructions"
        Me.lblInstructions.Size = New System.Drawing.Size(364, 13)
        Me.lblInstructions.TabIndex = 1
        Me.lblInstructions.Text = "Instructions going here..."
        Me.lblInstructions.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label1.Location = New System.Drawing.Point(3, 6)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(73, 18)
        Me.label1.TabIndex = 0
        Me.label1.Text = "Courier"
        '
        'TabControlMain
        '
        Me.TabControlMain.Controls.Add(Me.tabEntry)
        Me.TabControlMain.Controls.Add(Me.tabSearch)
        Me.TabControlMain.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControlMain.Location = New System.Drawing.Point(0, 37)
        Me.TabControlMain.Multiline = True
        Me.TabControlMain.Name = "TabControlMain"
        Me.TabControlMain.SelectedIndex = 0
        Me.TabControlMain.Size = New System.Drawing.Size(748, 363)
        Me.TabControlMain.TabIndex = 9
        Me.TabControlMain.TabStop = False
        '
        'tabEntry
        '
        Me.tabEntry.Controls.Add(Me.Panel1)
        Me.tabEntry.Location = New System.Drawing.Point(4, 22)
        Me.tabEntry.Name = "tabEntry"
        Me.tabEntry.Padding = New System.Windows.Forms.Padding(1)
        Me.tabEntry.Size = New System.Drawing.Size(740, 337)
        Me.tabEntry.TabIndex = 0
        Me.tabEntry.Text = "Entry"
        Me.tabEntry.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtCity)
        Me.Panel1.Controls.Add(Me.txtAddress2)
        Me.Panel1.Controls.Add(Me.txtAddress1)
        Me.Panel1.Controls.Add(Me.txtName)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.lblCity)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(1, 1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(738, 335)
        Me.Panel1.TabIndex = 0
        '
        'txtCity
        '
        Me.txtCity.BackColor = System.Drawing.Color.White
        Me.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCity.Location = New System.Drawing.Point(90, 158)
        Me.txtCity.MaxLength = 100
        Me.txtCity.Name = "txtCity"
        Me.txtCity.Required = False
        Me.txtCity.ShowErrorIcon = True
        Me.txtCity.Size = New System.Drawing.Size(275, 21)
        Me.txtCity.TabIndex = 3
        Me.txtCity.TextBox = ""
        Me.txtCity.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAddress2
        '
        Me.txtAddress2.BackColor = System.Drawing.Color.White
        Me.txtAddress2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress2.Location = New System.Drawing.Point(90, 130)
        Me.txtAddress2.MaxLength = 255
        Me.txtAddress2.Name = "txtAddress2"
        Me.txtAddress2.Required = False
        Me.txtAddress2.ShowErrorIcon = True
        Me.txtAddress2.Size = New System.Drawing.Size(629, 21)
        Me.txtAddress2.TabIndex = 2
        Me.txtAddress2.TextBox = ""
        Me.txtAddress2.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtAddress1
        '
        Me.txtAddress1.BackColor = System.Drawing.Color.White
        Me.txtAddress1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAddress1.Location = New System.Drawing.Point(90, 102)
        Me.txtAddress1.MaxLength = 255
        Me.txtAddress1.Name = "txtAddress1"
        Me.txtAddress1.Required = False
        Me.txtAddress1.ShowErrorIcon = True
        Me.txtAddress1.Size = New System.Drawing.Size(629, 21)
        Me.txtAddress1.TabIndex = 1
        Me.txtAddress1.TextBox = ""
        Me.txtAddress1.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtName
        '
        Me.txtName.BackColor = System.Drawing.Color.White
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Location = New System.Drawing.Point(90, 57)
        Me.txtName.MaxLength = 100
        Me.txtName.Name = "txtName"
        Me.txtName.Required = False
        Me.txtName.ShowErrorIcon = True
        Me.txtName.Size = New System.Drawing.Size(629, 21)
        Me.txtName.TabIndex = 0
        Me.txtName.TextBox = ""
        Me.txtName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(16, 60)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(44, 13)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(16, 134)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(68, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Address2"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(16, 106)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 13)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Address1"
        '
        'lblCity
        '
        Me.lblCity.AutoSize = True
        Me.lblCity.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCity.Location = New System.Drawing.Point(16, 162)
        Me.lblCity.Name = "lblCity"
        Me.lblCity.Size = New System.Drawing.Size(32, 13)
        Me.lblCity.TabIndex = 12
        Me.lblCity.Text = "City"
        '
        'tabSearch
        '
        Me.tabSearch.Controls.Add(Me.Panel2)
        Me.tabSearch.Location = New System.Drawing.Point(4, 22)
        Me.tabSearch.Name = "tabSearch"
        Me.tabSearch.Padding = New System.Windows.Forms.Padding(1)
        Me.tabSearch.Size = New System.Drawing.Size(740, 337)
        Me.tabSearch.TabIndex = 1
        Me.tabSearch.Text = "Search"
        Me.tabSearch.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtSearchName)
        Me.Panel2.Controls.Add(Me.btnSearch)
        Me.Panel2.Controls.Add(Me.dgSearch)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(1, 1)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(738, 335)
        Me.Panel2.TabIndex = 1
        '
        'txtSearchName
        '
        Me.txtSearchName.BackColor = System.Drawing.Color.White
        Me.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchName.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchName.Location = New System.Drawing.Point(2, 3)
        Me.txtSearchName.MaxLength = 50
        Me.txtSearchName.Name = "txtSearchName"
        Me.txtSearchName.Required = False
        Me.txtSearchName.ShowErrorIcon = True
        Me.txtSearchName.Size = New System.Drawing.Size(502, 21)
        Me.txtSearchName.TabIndex = 60
        Me.txtSearchName.TextBox = ""
        Me.txtSearchName.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'btnSearch
        '
        Me.btnSearch.BackgroundImage = Global.GUI.My.Resources.Resources.refresh
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSearch.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSearch.Location = New System.Drawing.Point(696, 1)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(34, 25)
        Me.btnSearch.TabIndex = 56
        Me.btnSearch.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.Agent})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(1, 27)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.ReadOnly = True
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(734, 305)
        Me.dgSearch.TabIndex = 1
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.ReadOnly = True
        Me.IneternalCode.Visible = False
        '
        'Agent
        '
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Agent.DefaultCellStyle = DataGridViewCellStyle2
        Me.Agent.HeaderText = "Stock Point"
        Me.Agent.Name = "Agent"
        Me.Agent.ReadOnly = True
        Me.Agent.Width = 500
        '
        'pnlFooter
        '
        Me.pnlFooter.AllowDrop = True
        Me.pnlFooter.BackColor = System.Drawing.SystemColors.Window
        Me.pnlFooter.BorderSide = System.Windows.Forms.Border3DSide.Top
        Me.pnlFooter.Controls.Add(Me.btnExit)
        Me.pnlFooter.Controls.Add(Me.btnCancel)
        Me.pnlFooter.Controls.Add(Me.btnSave)
        Me.pnlFooter.Controls.Add(Me.btnEdit)
        Me.pnlFooter.Controls.Add(Me.btnAdd)
        Me.pnlFooter.Controls.Add(Me.btnDelete)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Location = New System.Drawing.Point(0, 395)
        Me.pnlFooter.Name = "dividerPanel1"
        Me.pnlFooter.Size = New System.Drawing.Size(748, 30)
        Me.pnlFooter.TabIndex = 10
        '
        'btnExit
        '
        Me.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnExit.BackColor = System.Drawing.SystemColors.Control
        Me.btnExit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(529, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 24)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnCancel.BackColor = System.Drawing.SystemColors.Control
        Me.btnCancel.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Location = New System.Drawing.Point(454, 3)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(75, 24)
        Me.btnCancel.TabIndex = 4
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(304, 3)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 24)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnEdit.BackColor = System.Drawing.SystemColors.Control
        Me.btnEdit.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Location = New System.Drawing.Point(229, 3)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(75, 24)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "&Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnAdd.BackColor = System.Drawing.SystemColors.Control
        Me.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(154, 3)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 24)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnDelete.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelete.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Location = New System.Drawing.Point(379, 3)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 24)
        Me.btnDelete.TabIndex = 0
        Me.btnDelete.Text = "&Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'pnlHelpGrid
        '
        Me.pnlHelpGrid.BackColor = System.Drawing.Color.LightSteelBlue
        Me.pnlHelpGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHelpGrid.Controls.Add(Me.btnHelpClose)
        Me.pnlHelpGrid.Controls.Add(Me.lblHelpName)
        Me.pnlHelpGrid.Controls.Add(Me.SearchControl)
        Me.pnlHelpGrid.Location = New System.Drawing.Point(0, 30)
        Me.pnlHelpGrid.Name = "pnlHelpGrid"
        Me.pnlHelpGrid.Size = New System.Drawing.Size(748, 364)
        Me.pnlHelpGrid.TabIndex = 39
        Me.pnlHelpGrid.Visible = False
        '
        'btnHelpClose
        '
        Me.btnHelpClose.BackgroundImage = Global.GUI.My.Resources.Resources.delete
        Me.btnHelpClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHelpClose.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHelpClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHelpClose.Location = New System.Drawing.Point(710, 5)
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
        Me.SearchControl.Size = New System.Drawing.Size(743, 327)
        Me.SearchControl.TabIndex = 0
        Me.SearchControl.TableName = Nothing
        Me.SearchControl.TableQuery = Nothing
        '
        'frmCourier
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(748, 425)
        Me.Controls.Add(Me.pnlFooter)
        Me.Controls.Add(Me.TabControlMain)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlHelpGrid)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmCourier"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmCourier"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.TabControlMain.ResumeLayout(False)
        Me.tabEntry.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.tabSearch.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFooter.ResumeLayout(False)
        Me.pnlHelpGrid.ResumeLayout(False)
        Me.pnlHelpGrid.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents pnlHeader As DividerPanel.DividerPanel
    Private WithEvents lblInstructions As System.Windows.Forms.Label
    Private WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents TabControlMain As System.Windows.Forms.TabControl
    Friend WithEvents tabEntry As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtCity As platinumTextbox.platinumTextBox
    Friend WithEvents txtAddress2 As platinumTextbox.platinumTextBox
    Friend WithEvents txtAddress1 As platinumTextbox.platinumTextBox
    Friend WithEvents txtName As platinumTextbox.platinumTextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lblCity As System.Windows.Forms.Label
    Friend WithEvents tabSearch As System.Windows.Forms.TabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtSearchName As platinumTextbox.platinumTextBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Agent As System.Windows.Forms.DataGridViewTextBoxColumn
    Private WithEvents pnlFooter As DividerPanel.DividerPanel
    Private WithEvents btnExit As System.Windows.Forms.Button
    Private WithEvents btnCancel As System.Windows.Forms.Button
    Private WithEvents btnSave As System.Windows.Forms.Button
    Private WithEvents btnEdit As System.Windows.Forms.Button
    Private WithEvents btnAdd As System.Windows.Forms.Button
    Private WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents pnlHelpGrid As System.Windows.Forms.Panel
    Friend WithEvents btnHelpClose As System.Windows.Forms.Button
    Friend WithEvents lblHelpName As System.Windows.Forms.Label
    Friend WithEvents SearchControl As GUI.SearchControl
End Class
