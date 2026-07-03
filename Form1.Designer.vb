<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        SplitContainer1 = New SplitContainer()
        Panel1 = New Panel()
        lblTanggalSistem = New Label()
        btnRestore = New Button()
        btnExit = New Button()
        btnBackup = New Button()
        Logo = New Button()
        StatusStrip2 = New StatusStrip()
        ToolStripStatusLabel1 = New ToolStripStatusLabel()
        ToolStripStatusLabelCopyright = New ToolStripStatusLabel()
        UcBackup1 = New UCBackup()
        UcRestore1 = New UCRestore()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer1.Panel1.SuspendLayout()
        SplitContainer1.Panel2.SuspendLayout()
        SplitContainer1.SuspendLayout()
        Panel1.SuspendLayout()
        StatusStrip2.SuspendLayout()
        SuspendLayout()
        ' 
        ' SplitContainer1
        ' 
        SplitContainer1.Dock = DockStyle.Fill
        SplitContainer1.Location = New Point(0, 0)
        SplitContainer1.Name = "SplitContainer1"
        ' 
        ' SplitContainer1.Panel1
        ' 
        SplitContainer1.Panel1.BackgroundImageLayout = ImageLayout.Stretch
        SplitContainer1.Panel1.Controls.Add(Panel1)
        SplitContainer1.Panel1.Controls.Add(StatusStrip2)
        ' 
        ' SplitContainer1.Panel2
        ' 
        SplitContainer1.Panel2.Controls.Add(UcBackup1)
        SplitContainer1.Panel2.Controls.Add(UcRestore1)
        SplitContainer1.Size = New Size(800, 450)
        SplitContainer1.SplitterDistance = 266
        SplitContainer1.TabIndex = 0
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(lblTanggalSistem)
        Panel1.Controls.Add(btnRestore)
        Panel1.Controls.Add(btnExit)
        Panel1.Controls.Add(btnBackup)
        Panel1.Controls.Add(Logo)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(266, 428)
        Panel1.TabIndex = 5
        ' 
        ' btnRestore
        ' 
        btnRestore.Dock = DockStyle.Top
        btnRestore.FlatAppearance.BorderSize = 0
        btnRestore.FlatStyle = FlatStyle.Flat
        btnRestore.Font = New Font("Segoe UI", 21.75F)
        btnRestore.Image = My.Resources.Resources.icons8_database_restore_40
        btnRestore.ImageAlign = ContentAlignment.MiddleLeft
        btnRestore.Location = New Point(0, 161)
        btnRestore.Name = "btnRestore"
        btnRestore.Size = New Size(266, 65)
        btnRestore.TabIndex = 6
        btnRestore.Text = "Restore"
        btnRestore.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Dock = DockStyle.Bottom
        btnExit.FlatAppearance.BorderSize = 0
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.Font = New Font("Segoe UI", 21.75F)
        btnExit.ForeColor = Color.Red
        btnExit.Image = My.Resources.Resources.icons8_logout_40
        btnExit.ImageAlign = ContentAlignment.MiddleLeft
        btnExit.Location = New Point(0, 363)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(266, 65)
        btnExit.TabIndex = 5
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnBackup
        ' 
        btnBackup.Dock = DockStyle.Top
        btnBackup.FlatAppearance.BorderSize = 0
        btnBackup.FlatStyle = FlatStyle.Flat
        btnBackup.Font = New Font("Segoe UI", 21.75F)
        btnBackup.Image = My.Resources.Resources.icons8_database_export_40__2_
        btnBackup.ImageAlign = ContentAlignment.MiddleLeft
        btnBackup.Location = New Point(0, 96)
        btnBackup.Name = "btnBackup"
        btnBackup.Size = New Size(266, 65)
        btnBackup.TabIndex = 4
        btnBackup.Text = "Backup"
        btnBackup.UseVisualStyleBackColor = True
        ' 
        ' Logo
        ' 
        Logo.BackgroundImage = My.Resources.Resources.logo
        Logo.BackgroundImageLayout = ImageLayout.Zoom
        Logo.Dock = DockStyle.Top
        Logo.Enabled = False
        Logo.FlatAppearance.BorderSize = 0
        Logo.FlatStyle = FlatStyle.Flat
        Logo.Font = New Font("Segoe UI", 21.75F)
        Logo.Location = New Point(0, 0)
        Logo.Name = "Logo"
        Logo.Size = New Size(266, 96)
        Logo.TabIndex = 3
        Logo.UseVisualStyleBackColor = True
        ' 
        ' lblTanggalSistem
        ' 
        lblTanggalSistem.Dock = DockStyle.Top
        lblTanggalSistem.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        lblTanggalSistem.ForeColor = Color.DarkBlue
        lblTanggalSistem.BackColor = Color.LightYellow
        lblTanggalSistem.Location = New Point(0, 226)
        lblTanggalSistem.Name = "lblTanggalSistem"
        lblTanggalSistem.Size = New Size(266, 30)
        lblTanggalSistem.TabIndex = 7
        lblTanggalSistem.Text = "Tanggal Sistem BIS : ..."
        lblTanggalSistem.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' StatusStrip2
        ' 
        StatusStrip2.Items.AddRange(New ToolStripItem() {ToolStripStatusLabel1, ToolStripStatusLabelCopyright})
        StatusStrip2.Location = New Point(0, 428)
        StatusStrip2.Name = "StatusStrip2"
        StatusStrip2.Size = New Size(266, 22)
        StatusStrip2.TabIndex = 4
        StatusStrip2.Text = "StatusStrip2"
        ' 
        ' ToolStripStatusLabel1
        ' 
        ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        ToolStripStatusLabel1.Size = New Size(57, 17)
        ToolStripStatusLabel1.Text = "Welcome"
        ' 
        ' ToolStripStatusLabelCopyright
        ' 
        ToolStripStatusLabelCopyright.Alignment = ToolStripItemAlignment.Right
        ToolStripStatusLabelCopyright.Name = "ToolStripStatusLabelCopyright"
        ToolStripStatusLabelCopyright.Size = New Size(120, 17)
        ToolStripStatusLabelCopyright.Text = "© jimx.dev"
        ToolStripStatusLabelCopyright.IsLink = True
        ToolStripStatusLabelCopyright.LinkBehavior = LinkBehavior.HoverUnderline
        ' 
        ' UcBackup1
        ' 
        UcBackup1.BackgroundImageLayout = ImageLayout.Center
        UcBackup1.Dock = DockStyle.Fill
        UcBackup1.Location = New Point(0, 0)
        UcBackup1.Name = "UcBackup1"
        UcBackup1.Size = New Size(530, 450)
        UcBackup1.TabIndex = 1
        ' 
        ' UcRestore1
        ' 
        UcRestore1.Dock = DockStyle.Fill
        UcRestore1.Location = New Point(0, 0)
        UcRestore1.Name = "UcRestore1"
        UcRestore1.Size = New Size(530, 450)
        UcRestore1.TabIndex = 0
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(SplitContainer1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BIS RestorePoint"
        SplitContainer1.Panel1.ResumeLayout(False)
        SplitContainer1.Panel1.PerformLayout()
        SplitContainer1.Panel2.ResumeLayout(False)
        CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer1.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        StatusStrip2.ResumeLayout(False)
        StatusStrip2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents StatusStrip2 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnExit As Button
    Friend WithEvents btnBackup As Button
    Friend WithEvents Logo As Button
    Friend WithEvents btnRestore As Button
    Friend WithEvents UcBackup1 As UCBackup
    Friend WithEvents UcRestore1 As UCRestore
    Friend WithEvents lblTanggalSistem As Label
    Friend WithEvents ToolStripStatusLabelCopyright As ToolStripStatusLabel

End Class
