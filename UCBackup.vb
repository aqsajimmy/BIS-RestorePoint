Imports System.IO
Public Class UCBackup

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnSetSumber.Click
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            txtSumber.Text = OpenFileDialog1.FileName ' FileName tunggal
            My.Settings.sumber = OpenFileDialog1.FileName
            My.Settings.Save()
        End If
    End Sub

    Private Sub btnSetTujuan_Click(sender As Object, e As EventArgs) Handles btnSetTujuan.Click
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            Dim basePath As String = FolderBrowserDialog1.SelectedPath

            ' Default nama folder backup
            Dim defaultFolderName As String = "backup_" & DateTime.Now.ToString("dd-MM-yyyy")

            ' Munculkan InputBox agar user bisa custom nama folder
            Dim inputFolderName As String = InputBox("Masukkan nama folder backup:", "Nama Folder Backup", defaultFolderName)

            If String.IsNullOrWhiteSpace(inputFolderName) Then
                MessageBox.Show("Nama folder backup tidak boleh kosong!")
                Exit Sub
            End If

            ' Gabungkan jadi full path
            Dim fullBackupPath As String = Path.Combine(basePath, inputFolderName)

            ' Cek & buat folder backup jika belum ada
            If Not Directory.Exists(fullBackupPath) Then
                Directory.CreateDirectory(fullBackupPath)
            End If

            ' Set ke textbox
            txtTujuan.Text = fullBackupPath
        End If


    End Sub

    Private Async Sub btnProsesBackup_Click(sender As Object, e As EventArgs) Handles btnProsesBackup.Click
        Dim sumber As String = txtSumber.Text
        Dim tujuan As String = txtTujuan.Text

        If Not File.Exists(sumber) Then
            MessageBox.Show("File sumber tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not Directory.Exists(tujuan) Then
            MessageBox.Show("Folder tujuan tidak valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Tampilkan ProgressDialog
        Dim progressDialog As New ProgressDialog()
        progressDialog.Show()
        btnProsesBackup.Enabled = False

        Await Task.Run(Sub()
                           Try
                               Dim sumberFolder As String = Path.GetDirectoryName(sumber)
                               Dim namaFileUtama As String = Path.GetFileName(sumber)
                               Dim fullTujuanUtama As String = Path.Combine(tujuan, namaFileUtama)

                               ' --- Salin file utama (.MDF) ---
                               progressDialog.txtKeterangan.Text = "Sedang menyalin data Utama"
                               My.Computer.FileSystem.CopyFile(
                               sumber,
                               fullTujuanUtama,
                               overwrite:=True)

                               ' --- Cek apakah file log ada ---
                               Dim fileUtamaTanpaExt As String = Path.GetFileNameWithoutExtension(sumber)
                               Dim namaLogYangDicari As String = fileUtamaTanpaExt & "_LOG.LDF"

                               Dim logFile As String = Directory.GetFiles(sumberFolder, "*", SearchOption.TopDirectoryOnly) _
                               .FirstOrDefault(Function(f) String.Equals(Path.GetFileName(f), namaLogYangDicari, StringComparison.OrdinalIgnoreCase))

                               ' --- Kalau ada file log, salin juga ---
                               If logFile IsNot Nothing Then
                                   progressDialog.txtKeterangan.Text = "Sedang menyalin data Log"
                                   Dim fullTujuanLog As String = Path.Combine(tujuan, Path.GetFileName(logFile))
                                   My.Computer.FileSystem.CopyFile(
                                   logFile,
                                   fullTujuanLog,
                                   overwrite:=True)
                               End If
                           Catch ex As Exception
                               MessageBox.Show("❎ Gagal melakukan backup: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                           End Try
                       End Sub)

        progressDialog.Close()
        btnProsesBackup.Enabled = True
        MessageBox.Show("✅ Proses Backup selesai!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub



    Private Sub UCBackup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtSumber.Text = My.Settings.sumber
    End Sub
End Class
