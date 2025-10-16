Imports System.IO

Public Class UCRestore
    Private Sub btnSetSumber_Click(sender As Object, e As EventArgs) Handles btnSetSumber.Click
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            Dim foldersumber As String = FolderBrowserDialog1.SelectedPath
            txtSumber.Text = foldersumber + "\BPR.MDF"
        End If
    End Sub

    Private Sub btnSetTujuan_Click(sender As Object, e As EventArgs) Handles btnSetTujuan.Click
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            txtTujuan.Text = FolderBrowserDialog1.SelectedPath ' FileName tunggal
            My.Settings.tujuan = FolderBrowserDialog1.SelectedPath
            My.Settings.Save()
        End If
    End Sub

    Private Sub UCRestore_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtTujuan.Text = My.Settings.tujuan
    End Sub

    Private Async Sub btnProsesRestore_Click(sender As Object, e As EventArgs) Handles btnProsesRestore.Click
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
        btnProsesRestore.Enabled = False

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
        btnProsesRestore.Enabled = True
        MessageBox.Show("✅ Proses Restore selesai!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
