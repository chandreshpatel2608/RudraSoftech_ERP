<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSlideShowItems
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
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSlideShowItems))
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.WebSysTextBox6 = New platinumTextbox.platinumTextBox
        Me.WebSysTextBox5 = New platinumTextbox.platinumTextBox
        Me.WebSysTextBox4 = New platinumTextbox.platinumTextBox
        Me.WebSysTextBox3 = New platinumTextbox.platinumTextBox
        Me.WebSysTextBox2 = New platinumTextbox.platinumTextBox
        Me.WebSysTextBox1 = New platinumTextbox.platinumTextBox
        Me.txtSearchItem = New platinumTextbox.platinumTextBox
        Me.dgSearch = New System.Windows.Forms.DataGridView
        Me.HeaderToolBar = New System.Windows.Forms.ToolStrip
        Me.btnSave = New System.Windows.Forms.ToolStripButton
        Me.btnSaveSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.btnExit = New System.Windows.Forms.ToolStripButton
        Me.IneternalCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ItemCategory = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Brand = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Style = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Pattern = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SizeName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ColorName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Image = New System.Windows.Forms.DataGridViewImageColumn
        Me.SelectItem = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HeaderToolBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.WebSysTextBox6)
        Me.GroupBox1.Controls.Add(Me.WebSysTextBox5)
        Me.GroupBox1.Controls.Add(Me.WebSysTextBox4)
        Me.GroupBox1.Controls.Add(Me.WebSysTextBox3)
        Me.GroupBox1.Controls.Add(Me.WebSysTextBox2)
        Me.GroupBox1.Controls.Add(Me.WebSysTextBox1)
        Me.GroupBox1.Controls.Add(Me.txtSearchItem)
        Me.GroupBox1.Controls.Add(Me.dgSearch)
        Me.GroupBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(1, 58)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(827, 431)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Item List"
        '
        'WebSysTextBox6
        '
        Me.WebSysTextBox6.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox6.Location = New System.Drawing.Point(538, 20)
        Me.WebSysTextBox6.MaxLength = 50
        Me.WebSysTextBox6.Name = "WebSysTextBox6"
        Me.WebSysTextBox6.Required = False
        Me.WebSysTextBox6.ShowErrorIcon = True
        Me.WebSysTextBox6.Size = New System.Drawing.Size(47, 21)
        Me.WebSysTextBox6.TabIndex = 75
        Me.WebSysTextBox6.TextBox = ""
        Me.WebSysTextBox6.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'WebSysTextBox5
        '
        Me.WebSysTextBox5.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox5.Location = New System.Drawing.Point(486, 20)
        Me.WebSysTextBox5.MaxLength = 50
        Me.WebSysTextBox5.Name = "WebSysTextBox5"
        Me.WebSysTextBox5.Required = False
        Me.WebSysTextBox5.ShowErrorIcon = True
        Me.WebSysTextBox5.Size = New System.Drawing.Size(51, 21)
        Me.WebSysTextBox5.TabIndex = 74
        Me.WebSysTextBox5.TextBox = ""
        Me.WebSysTextBox5.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'WebSysTextBox4
        '
        Me.WebSysTextBox4.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox4.Location = New System.Drawing.Point(397, 20)
        Me.WebSysTextBox4.MaxLength = 50
        Me.WebSysTextBox4.Name = "WebSysTextBox4"
        Me.WebSysTextBox4.Required = False
        Me.WebSysTextBox4.ShowErrorIcon = True
        Me.WebSysTextBox4.Size = New System.Drawing.Size(88, 21)
        Me.WebSysTextBox4.TabIndex = 73
        Me.WebSysTextBox4.TextBox = ""
        Me.WebSysTextBox4.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'WebSysTextBox3
        '
        Me.WebSysTextBox3.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox3.Location = New System.Drawing.Point(323, 20)
        Me.WebSysTextBox3.MaxLength = 50
        Me.WebSysTextBox3.Name = "WebSysTextBox3"
        Me.WebSysTextBox3.Required = False
        Me.WebSysTextBox3.ShowErrorIcon = True
        Me.WebSysTextBox3.Size = New System.Drawing.Size(73, 21)
        Me.WebSysTextBox3.TabIndex = 72
        Me.WebSysTextBox3.TextBox = ""
        Me.WebSysTextBox3.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'WebSysTextBox2
        '
        Me.WebSysTextBox2.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox2.Location = New System.Drawing.Point(246, 20)
        Me.WebSysTextBox2.MaxLength = 50
        Me.WebSysTextBox2.Name = "WebSysTextBox2"
        Me.WebSysTextBox2.Required = False
        Me.WebSysTextBox2.ShowErrorIcon = True
        Me.WebSysTextBox2.Size = New System.Drawing.Size(76, 21)
        Me.WebSysTextBox2.TabIndex = 71
        Me.WebSysTextBox2.TextBox = ""
        Me.WebSysTextBox2.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'WebSysTextBox1
        '
        Me.WebSysTextBox1.BackColor = System.Drawing.Color.White
        Me.WebSysTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.WebSysTextBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WebSysTextBox1.Location = New System.Drawing.Point(157, 20)
        Me.WebSysTextBox1.MaxLength = 50
        Me.WebSysTextBox1.Name = "WebSysTextBox1"
        Me.WebSysTextBox1.Required = False
        Me.WebSysTextBox1.ShowErrorIcon = True
        Me.WebSysTextBox1.Size = New System.Drawing.Size(88, 21)
        Me.WebSysTextBox1.TabIndex = 70
        Me.WebSysTextBox1.TextBox = ""
        Me.WebSysTextBox1.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'txtSearchItem
        '
        Me.txtSearchItem.BackColor = System.Drawing.Color.White
        Me.txtSearchItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchItem.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchItem.Location = New System.Drawing.Point(7, 20)
        Me.txtSearchItem.MaxLength = 50
        Me.txtSearchItem.Name = "txtSearchItem"
        Me.txtSearchItem.Required = False
        Me.txtSearchItem.ShowErrorIcon = True
        Me.txtSearchItem.Size = New System.Drawing.Size(149, 21)
        Me.txtSearchItem.TabIndex = 68
        Me.txtSearchItem.TextBox = ""
        Me.txtSearchItem.ValidationMode = platinumTextbox.platinumTextBox.ValidationModes.None
        '
        'dgSearch
        '
        Me.dgSearch.AllowUserToAddRows = False
        Me.dgSearch.AllowUserToDeleteRows = False
        Me.dgSearch.AllowUserToResizeRows = False
        Me.dgSearch.BackgroundColor = System.Drawing.Color.LightSlateGray
        Me.dgSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgSearch.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.dgSearch.ColumnHeadersHeight = 25
        Me.dgSearch.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IneternalCode, Me.ItemName, Me.ItemCategory, Me.Brand, Me.Style, Me.Pattern, Me.SizeName, Me.ColorName, Me.Image, Me.SelectItem})
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.InactiveCaptionText
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgSearch.DefaultCellStyle = DataGridViewCellStyle19
        Me.dgSearch.EnableHeadersVisualStyles = False
        Me.dgSearch.GridColor = System.Drawing.Color.WhiteSmoke
        Me.dgSearch.Location = New System.Drawing.Point(6, 45)
        Me.dgSearch.MultiSelect = False
        Me.dgSearch.Name = "dgSearch"
        Me.dgSearch.RowHeadersVisible = False
        DataGridViewCellStyle20.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle20.ForeColor = System.Drawing.Color.Blue
        DataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle20.SelectionForeColor = System.Drawing.Color.White
        Me.dgSearch.RowsDefaultCellStyle = DataGridViewCellStyle20
        Me.dgSearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgSearch.Size = New System.Drawing.Size(813, 382)
        Me.dgSearch.TabIndex = 2
        '
        'HeaderToolBar
        '
        Me.HeaderToolBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderToolBar.AutoSize = False
        Me.HeaderToolBar.Dock = System.Windows.Forms.DockStyle.None
        Me.HeaderToolBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnSave, Me.btnSaveSeparator, Me.btnExit})
        Me.HeaderToolBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.HeaderToolBar.Location = New System.Drawing.Point(0, 1)
        Me.HeaderToolBar.Name = "HeaderToolBar"
        Me.HeaderToolBar.Size = New System.Drawing.Size(828, 55)
        Me.HeaderToolBar.Stretch = True
        Me.HeaderToolBar.TabIndex = 17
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
        Me.btnExit.Text = "Exit"
        Me.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'IneternalCode
        '
        Me.IneternalCode.HeaderText = "Code"
        Me.IneternalCode.Name = "IneternalCode"
        Me.IneternalCode.Visible = False
        '
        'ItemName
        '
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemName.DefaultCellStyle = DataGridViewCellStyle12
        Me.ItemName.HeaderText = "Item Name"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 150
        '
        'ItemCategory
        '
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemCategory.DefaultCellStyle = DataGridViewCellStyle13
        Me.ItemCategory.HeaderText = "Category"
        Me.ItemCategory.Name = "ItemCategory"
        Me.ItemCategory.ReadOnly = True
        Me.ItemCategory.Width = 90
        '
        'Brand
        '
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Brand.DefaultCellStyle = DataGridViewCellStyle14
        Me.Brand.HeaderText = "Brand"
        Me.Brand.Name = "Brand"
        Me.Brand.ReadOnly = True
        Me.Brand.Width = 75
        '
        'Style
        '
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Style.DefaultCellStyle = DataGridViewCellStyle15
        Me.Style.HeaderText = "Style"
        Me.Style.Name = "Style"
        Me.Style.ReadOnly = True
        Me.Style.Width = 75
        '
        'Pattern
        '
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pattern.DefaultCellStyle = DataGridViewCellStyle16
        Me.Pattern.HeaderText = "Pattern"
        Me.Pattern.Name = "Pattern"
        Me.Pattern.ReadOnly = True
        Me.Pattern.Width = 90
        '
        'SizeName
        '
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SizeName.DefaultCellStyle = DataGridViewCellStyle17
        Me.SizeName.HeaderText = "Size"
        Me.SizeName.Name = "SizeName"
        Me.SizeName.ReadOnly = True
        Me.SizeName.Width = 50
        '
        'ColorName
        '
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ColorName.DefaultCellStyle = DataGridViewCellStyle18
        Me.ColorName.HeaderText = "Color"
        Me.ColorName.Name = "ColorName"
        Me.ColorName.ReadOnly = True
        Me.ColorName.Width = 50
        '
        'Image
        '
        Me.Image.HeaderText = "Image"
        Me.Image.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch
        Me.Image.Name = "Image"
        Me.Image.ReadOnly = True
        Me.Image.ToolTipText = "Click On Cell For Zoom..."
        Me.Image.Width = 70
        '
        'SelectItem
        '
        Me.SelectItem.HeaderText = ""
        Me.SelectItem.Name = "SelectItem"
        Me.SelectItem.Width = 40
        '
        'frmSlideShowItems
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(829, 491)
        Me.Controls.Add(Me.HeaderToolBar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmSlideShowItems"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Slide Show Items"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgSearch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HeaderToolBar.ResumeLayout(False)
        Me.HeaderToolBar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgSearch As System.Windows.Forms.DataGridView
    Friend WithEvents txtSearchItem As platinumTextbox.platinumTextBox
    Friend WithEvents WebSysTextBox1 As platinumTextbox.platinumTextBox
    Friend WithEvents WebSysTextBox6 As platinumTextbox.platinumTextBox
    Friend WithEvents WebSysTextBox5 As platinumTextbox.platinumTextBox
    Friend WithEvents WebSysTextBox4 As platinumTextbox.platinumTextBox
    Friend WithEvents WebSysTextBox3 As platinumTextbox.platinumTextBox
    Friend WithEvents WebSysTextBox2 As platinumTextbox.platinumTextBox
    Friend WithEvents HeaderToolBar As System.Windows.Forms.ToolStrip
    Friend WithEvents btnSave As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSaveSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnExit As System.Windows.Forms.ToolStripButton
    Friend WithEvents IneternalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCategory As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Brand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Style As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Pattern As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SizeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ColorName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Image As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents SelectItem As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
