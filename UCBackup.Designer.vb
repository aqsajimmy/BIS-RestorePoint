<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UCBackup
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        btnProsesBackup = New Button()
        Label1 = New Label()
        txtSumber = New TextBox()
        txtTujuan = New TextBox()
        Label2 = New Label()
        btnSetSumber = New Button()
        btnSetTujuan = New Button()
        OpenFileDialog1 = New OpenFileDialog()
        FolderBrowserDialog1 = New FolderBrowserDialog()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' btnProsesBackup
        ' 
        btnProsesBackup.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnProsesBackup.Location = New Point(169, 336)
        btnProsesBackup.Name = "btnProsesBackup"
        btnProsesBackup.Size = New Size(193, 51)
        btnProsesBackup.TabIndex = 0
        btnProsesBackup.Text = "Proses Backup"
        btnProsesBackup.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(16, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(119, 21)
        Label1.TabIndex = 1
        Label1.Text = "Sumber Backup"
        ' 
        ' txtSumber
        ' 
        txtSumber.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSumber.Location = New Point(16, 104)
        txtSumber.Multiline = True
        txtSumber.Name = "txtSumber"
        txtSumber.Size = New Size(408, 50)
        txtSumber.TabIndex = 3
        ' 
        ' txtTujuan
        ' 
        txtTujuan.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTujuan.Location = New Point(16, 223)
        txtTujuan.Multiline = True
        txtTujuan.Name = "txtTujuan"
        txtTujuan.Size = New Size(408, 50)
        txtTujuan.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(16, 188)
        Label2.Name = "Label2"
        Label2.Size = New Size(111, 21)
        Label2.TabIndex = 4
        Label2.Text = "Tujuan Backup"
        ' 
        ' btnSetSumber
        ' 
        btnSetSumber.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSetSumber.Location = New Point(430, 104)
        btnSetSumber.Name = "btnSetSumber"
        btnSetSumber.Size = New Size(78, 50)
        btnSetSumber.TabIndex = 6
        btnSetSumber.Text = "Set"
        btnSetSumber.UseVisualStyleBackColor = True
        ' 
        ' btnSetTujuan
        ' 
        btnSetTujuan.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnSetTujuan.Location = New Point(430, 223)
        btnSetTujuan.Name = "btnSetTujuan"
        btnSetTujuan.Size = New Size(78, 50)
        btnSetTujuan.TabIndex = 7
        btnSetTujuan.Text = "Set"
        btnSetTujuan.UseVisualStyleBackColor = True
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(168, 24)
        Label3.Name = "Label3"
        Label3.Size = New Size(195, 21)
        Label3.TabIndex = 8
        Label3.Text = "Backup / Cadangkan Data"
        ' 
        ' UCBackup
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImageLayout = ImageLayout.Center
        Controls.Add(Label3)
        Controls.Add(btnSetTujuan)
        Controls.Add(btnSetSumber)
        Controls.Add(txtTujuan)
        Controls.Add(Label2)
        Controls.Add(txtSumber)
        Controls.Add(Label1)
        Controls.Add(btnProsesBackup)
        Name = "UCBackup"
        Size = New Size(530, 445)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnProsesBackup As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSumber As TextBox
    Friend WithEvents txtTujuan As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnSetSumber As Button
    Friend WithEvents btnSetTujuan As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents FolderBrowserDialog1 As FolderBrowserDialog
    Friend WithEvents Label3 As Label

End Class
