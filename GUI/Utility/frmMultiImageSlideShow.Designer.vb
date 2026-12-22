<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMultiImageSlideShow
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMultiImageSlideShow))
        Me.grpFirst = New System.Windows.Forms.GroupBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.picBox1 = New System.Windows.Forms.PictureBox
        Me.PicBox2 = New System.Windows.Forms.PictureBox
        Me.picBox3 = New System.Windows.Forms.PictureBox
        Me.btnPic1Next = New System.Windows.Forms.Button
        Me.btnPic1Back = New System.Windows.Forms.Button
        Me.btnPic2Back = New System.Windows.Forms.Button
        Me.btnPic2Next = New System.Windows.Forms.Button
        Me.btnPic3Back = New System.Windows.Forms.Button
        Me.btnPic3Next = New System.Windows.Forms.Button
        Me.grpFirst.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.picBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpFirst
        '
        Me.grpFirst.Controls.Add(Me.btnPic1Back)
        Me.grpFirst.Controls.Add(Me.btnPic1Next)
        Me.grpFirst.Location = New System.Drawing.Point(3, 0)
        Me.grpFirst.Name = "grpFirst"
        Me.grpFirst.Size = New System.Drawing.Size(96, 166)
        Me.grpFirst.TabIndex = 0
        Me.grpFirst.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnPic2Back)
        Me.GroupBox1.Controls.Add(Me.btnPic2Next)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 162)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(96, 166)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnPic3Back)
        Me.GroupBox2.Controls.Add(Me.btnPic3Next)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 324)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(96, 166)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.picBox1)
        Me.Panel1.Location = New System.Drawing.Point(101, 7)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(773, 159)
        Me.Panel1.TabIndex = 3
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Black
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.PicBox2)
        Me.Panel2.Location = New System.Drawing.Point(101, 170)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(773, 159)
        Me.Panel2.TabIndex = 4
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Black
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Me.picBox3)
        Me.Panel3.Location = New System.Drawing.Point(101, 332)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(773, 159)
        Me.Panel3.TabIndex = 5
        '
        'picBox1
        '
        Me.picBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picBox1.Location = New System.Drawing.Point(0, 0)
        Me.picBox1.Name = "picBox1"
        Me.picBox1.Size = New System.Drawing.Size(769, 155)
        Me.picBox1.TabIndex = 1
        Me.picBox1.TabStop = False
        '
        'PicBox2
        '
        Me.PicBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PicBox2.Location = New System.Drawing.Point(0, 0)
        Me.PicBox2.Name = "PicBox2"
        Me.PicBox2.Size = New System.Drawing.Size(769, 155)
        Me.PicBox2.TabIndex = 2
        Me.PicBox2.TabStop = False
        '
        'picBox3
        '
        Me.picBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picBox3.Location = New System.Drawing.Point(0, 0)
        Me.picBox3.Name = "picBox3"
        Me.picBox3.Size = New System.Drawing.Size(769, 155)
        Me.picBox3.TabIndex = 2
        Me.picBox3.TabStop = False
        '
        'btnPic1Next
        '
        Me.btnPic1Next.Location = New System.Drawing.Point(5, 12)
        Me.btnPic1Next.Name = "btnPic1Next"
        Me.btnPic1Next.Size = New System.Drawing.Size(88, 23)
        Me.btnPic1Next.TabIndex = 4
        Me.btnPic1Next.Text = "Next >>"
        '
        'btnPic1Back
        '
        Me.btnPic1Back.Location = New System.Drawing.Point(5, 138)
        Me.btnPic1Back.Name = "btnPic1Back"
        Me.btnPic1Back.Size = New System.Drawing.Size(88, 23)
        Me.btnPic1Back.TabIndex = 5
        Me.btnPic1Back.Text = "<< Back"
        '
        'btnPic2Back
        '
        Me.btnPic2Back.Location = New System.Drawing.Point(4, 137)
        Me.btnPic2Back.Name = "btnPic2Back"
        Me.btnPic2Back.Size = New System.Drawing.Size(88, 23)
        Me.btnPic2Back.TabIndex = 9
        Me.btnPic2Back.Text = "<< Back"
        '
        'btnPic2Next
        '
        Me.btnPic2Next.Location = New System.Drawing.Point(4, 11)
        Me.btnPic2Next.Name = "btnPic2Next"
        Me.btnPic2Next.Size = New System.Drawing.Size(88, 23)
        Me.btnPic2Next.TabIndex = 8
        Me.btnPic2Next.Text = "Next >>"
        '
        'btnPic3Back
        '
        Me.btnPic3Back.Location = New System.Drawing.Point(4, 139)
        Me.btnPic3Back.Name = "btnPic3Back"
        Me.btnPic3Back.Size = New System.Drawing.Size(88, 23)
        Me.btnPic3Back.TabIndex = 9
        Me.btnPic3Back.Text = "<< Back"
        '
        'btnPic3Next
        '
        Me.btnPic3Next.Location = New System.Drawing.Point(4, 12)
        Me.btnPic3Next.Name = "btnPic3Next"
        Me.btnPic3Next.Size = New System.Drawing.Size(88, 23)
        Me.btnPic3Next.TabIndex = 8
        Me.btnPic3Next.Text = "Next >>"
        '
        'frmMultiImageSlideShow
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(877, 493)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.grpFirst)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle

        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmMultiImageSlideShow"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Multi Image Item Slider"
        Me.grpFirst.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.picBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grpFirst As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Private WithEvents picBox1 As System.Windows.Forms.PictureBox
    Private WithEvents PicBox2 As System.Windows.Forms.PictureBox
    Private WithEvents picBox3 As System.Windows.Forms.PictureBox
    Private WithEvents btnPic1Back As System.Windows.Forms.Button
    Private WithEvents btnPic1Next As System.Windows.Forms.Button
    Private WithEvents btnPic2Back As System.Windows.Forms.Button
    Private WithEvents btnPic2Next As System.Windows.Forms.Button
    Private WithEvents btnPic3Back As System.Windows.Forms.Button
    Private WithEvents btnPic3Next As System.Windows.Forms.Button
End Class
