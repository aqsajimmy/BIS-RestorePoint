<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProgressDialog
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
        Label1 = New Label()
        txtKeterangan = New Label()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(126, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(105, 15)
        Label1.TabIndex = 1
        Label1.Text = "Mohon Tunggu ...."
        ' 
        ' txtKeterangan
        ' 
        txtKeterangan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtKeterangan.AutoSize = True
        txtKeterangan.Location = New Point(168, 144)
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.Size = New Size(16, 15)
        txtKeterangan.TabIndex = 2
        txtKeterangan.Text = "..."
        txtKeterangan.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.icons8_loading
        PictureBox1.Location = New Point(128, 48)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(96, 88)
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' ProgressDialog
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(356, 179)
        Controls.Add(PictureBox1)
        Controls.Add(txtKeterangan)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "ProgressDialog"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ProgressDialog"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents txtKeterangan As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
