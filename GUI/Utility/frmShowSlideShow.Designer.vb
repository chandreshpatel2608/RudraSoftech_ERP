<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmShowSlideShow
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmShowSlideShow))
        Me.picSlideShow = New System.Windows.Forms.PictureBox
        Me.tmSlideTiming = New System.Windows.Forms.Timer(Me.components)
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.lblItemName = New System.Windows.Forms.ToolStripStatusLabel
        Me.lblMRP = New System.Windows.Forms.ToolStripStatusLabel
        Me.lblSize = New System.Windows.Forms.ToolStripStatusLabel
        CType(Me.picSlideShow, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'picSlideShow
        '
        Me.picSlideShow.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picSlideShow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picSlideShow.Location = New System.Drawing.Point(0, 41)
        Me.picSlideShow.Name = "picSlideShow"
        Me.picSlideShow.Size = New System.Drawing.Size(790, 433)
        Me.picSlideShow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picSlideShow.TabIndex = 0
        Me.picSlideShow.TabStop = False
        '
        'tmSlideTiming
        '
        Me.tmSlideTiming.Interval = 3000
        '
        'StatusStrip1
        '
        Me.StatusStrip1.AutoSize = False
        Me.StatusStrip1.Dock = System.Windows.Forms.DockStyle.Top
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblItemName, Me.lblMRP, Me.lblSize})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 0)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.StatusStrip1.Size = New System.Drawing.Size(790, 39)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 1
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'lblItemName
        '
        Me.lblItemName.AutoSize = False
        Me.lblItemName.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItemName.ForeColor = System.Drawing.Color.Red
        Me.lblItemName.Name = "lblItemName"
        Me.lblItemName.Size = New System.Drawing.Size(200, 34)
        Me.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblMRP
        '
        Me.lblMRP.AutoSize = False
        Me.lblMRP.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMRP.ForeColor = System.Drawing.Color.Blue
        Me.lblMRP.Name = "lblMRP"
        Me.lblMRP.Size = New System.Drawing.Size(200, 34)
        Me.lblMRP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSize
        '
        Me.lblSize.AutoSize = False
        Me.lblSize.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSize.ForeColor = System.Drawing.Color.Red
        Me.lblSize.Name = "lblSize"
        Me.lblSize.Size = New System.Drawing.Size(200, 34)
        Me.lblSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmShowSlideShow
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(790, 474)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.picSlideShow)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmShowSlideShow"
        Me.Text = "Slide Show"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.picSlideShow, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents picSlideShow As System.Windows.Forms.PictureBox
    Friend WithEvents tmSlideTiming As System.Windows.Forms.Timer
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents lblItemName As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblMRP As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblSize As System.Windows.Forms.ToolStripStatusLabel
End Class
