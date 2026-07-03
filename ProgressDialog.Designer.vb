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
        ProgressBar1 = New ProgressBar()
        lblPersentase = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        Label1.Location = New Point(112, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 20)
        Label1.TabIndex = 1
        Label1.Text = "Mohon Tunggu ...."
        ' 
        ' txtKeterangan
        ' 
        txtKeterangan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtKeterangan.Font = New Font("Segoe UI", 9.0F)
        txtKeterangan.Location = New Point(12, 148)
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.Size = New Size(332, 20)
        txtKeterangan.TabIndex = 2
        txtKeterangan.Text = "Mempersiapkan..."
        txtKeterangan.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.icons8_loading
        PictureBox1.Location = New Point(140, 48)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(80, 80)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(12, 180)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(280, 25)
        ProgressBar1.TabIndex = 4
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0
        ProgressBar1.Style = ProgressBarStyle.Continuous
        ' 
        ' lblPersentase
        ' 
        lblPersentase.AutoSize = True
        lblPersentase.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblPersentase.Location = New Point(298, 182)
        lblPersentase.Name = "lblPersentase"
        lblPersentase.Size = New Size(30, 19)
        lblPersentase.TabIndex = 5
        lblPersentase.Text = "0%"
        ' 
        ' ProgressDialog
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(356, 220)
        Controls.Add(lblPersentase)
        Controls.Add(ProgressBar1)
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
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblPersentase As Label
End Class
