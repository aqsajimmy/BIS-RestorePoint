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

        ' Konfirmasi sebelum proses
        Dim konfirmasi = MessageBox.Show("Apakah Anda yakin ingin melakukan restore?" & vbCrLf &
                                          "Data di folder tujuan akan ditimpa!", "Konfirmasi Restore",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If konfirmasi <> DialogResult.Yes Then
            Return
        End If

        ' Tampilkan ProgressDialog
        Dim progressDialog As New ProgressDialog()
        progressDialog.Show()
        btnProsesRestore.Enabled = False

        Dim berhasil As Boolean = False
        Dim checksumReport As String = ""

        Await Task.Run(Sub()
                           Try
                               Dim sumberFolder As String = Path.GetDirectoryName(sumber)
                               Dim namaFileUtama As String = Path.GetFileName(sumber)
                               Dim fullTujuanUtama As String = Path.Combine(tujuan, namaFileUtama)

                               ' --- Cek apakah file log ada ---
                               Dim fileUtamaTanpaExt As String = Path.GetFileNameWithoutExtension(sumber)
                               Dim namaLogYangDicari As String = fileUtamaTanpaExt & "_LOG.LDF"

                               Dim logFile As String = Directory.GetFiles(sumberFolder, "*", SearchOption.TopDirectoryOnly) _
                               .FirstOrDefault(Function(f) String.Equals(Path.GetFileName(f), namaLogYangDicari, StringComparison.OrdinalIgnoreCase))

                               ' Hitung total bytes untuk progress
                               Dim totalBytes As Long = New FileInfo(sumber).Length
                               If logFile IsNot Nothing Then
                                   totalBytes += New FileInfo(logFile).Length
                               End If

                               Dim bytesCopied As Long = 0

                               ' --- Salin file utama (.MDF) dengan progress ---
                               progressDialog.UpdateProgress(0, "Sedang merestore data Utama...")
                               CopyFileWithProgress(sumber, fullTujuanUtama, totalBytes, bytesCopied, progressDialog)

                               ' --- Kalau ada file log, salin juga ---
                               Dim fullTujuanLog As String = ""
                               If logFile IsNot Nothing Then
                                   progressDialog.UpdateProgress(CInt((bytesCopied * 100) \ totalBytes), "Sedang merestore data Log...")
                                   fullTujuanLog = Path.Combine(tujuan, Path.GetFileName(logFile))
                                   CopyFileWithProgress(logFile, fullTujuanLog, totalBytes, bytesCopied, progressDialog)
                               End If

                               ' --- Verifikasi checksum SHA256 ---
                               progressDialog.UpdateProgress(0, "Memulai verifikasi integritas data...")

                               Dim hashSumberUtama As String = DatabaseHelper.ComputeFileChecksum(sumber, progressDialog, "Verifikasi MDF Sumber:")
                               Dim hashTujuanUtama As String = DatabaseHelper.ComputeFileChecksum(fullTujuanUtama, progressDialog, "Verifikasi MDF Tujuan:")
                               Dim mdfOk As Boolean = (hashSumberUtama = hashTujuanUtama)

                               checksumReport = "📋 Verifikasi Checksum (SHA256):" & vbCrLf & vbCrLf
                               checksumReport &= "MDF: " & If(mdfOk, "✅ COCOK", "❎ TIDAK COCOK") & vbCrLf
                               checksumReport &= "  Sumber : " & hashSumberUtama.Substring(0, 16) & "..." & vbCrLf
                               checksumReport &= "  Tujuan : " & hashTujuanUtama.Substring(0, 16) & "..." & vbCrLf

                               If logFile IsNot Nothing AndAlso fullTujuanLog <> "" Then
                                   Dim hashSumberLog As String = DatabaseHelper.ComputeFileChecksum(logFile, progressDialog, "Verifikasi LDF Sumber:")
                                   Dim hashTujuanLog As String = DatabaseHelper.ComputeFileChecksum(fullTujuanLog, progressDialog, "Verifikasi LDF Tujuan:")
                                   Dim ldfOk As Boolean = (hashSumberLog = hashTujuanLog)

                                   checksumReport &= vbCrLf & "LDF: " & If(ldfOk, "✅ COCOK", "❎ TIDAK COCOK") & vbCrLf
                                   checksumReport &= "  Sumber : " & hashSumberLog.Substring(0, 16) & "..." & vbCrLf
                                   checksumReport &= "  Tujuan : " & hashTujuanLog.Substring(0, 16) & "..." & vbCrLf

                                   berhasil = mdfOk AndAlso ldfOk
                               Else
                                   berhasil = mdfOk
                               End If
                               progressDialog.UpdateProgress(100, "Verifikasi selesai!")

                           Catch ex As Exception
                               MessageBox.Show("❎ Gagal melakukan restore: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                           End Try
                       End Sub)

        progressDialog.Close()
        btnProsesRestore.Enabled = True
        If berhasil Then
            MessageBox.Show("✅ Proses Restore selesai!" & vbCrLf & vbCrLf & checksumReport, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf checksumReport <> "" Then
            MessageBox.Show("⚠️ Restore selesai tapi checksum TIDAK COCOK!" & vbCrLf & vbCrLf & checksumReport, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ''' <summary>
    ''' Menyalin file dengan melaporkan progress per chunk.
    ''' </summary>
    Private Sub CopyFileWithProgress(sourcePath As String, destPath As String,
                                      totalBytes As Long, ByRef bytesCopied As Long,
                                      progressDialog As ProgressDialog)
        Dim bufferSize As Integer = 65536 ' 64 KB
        Dim buffer(bufferSize - 1) As Byte

        Using sourceStream As New FileStream(sourcePath, FileMode.Open, FileAccess.Read)
            Using destStream As New FileStream(destPath, FileMode.Create, FileAccess.Write)
                Dim bytesRead As Integer
                Do
                    bytesRead = sourceStream.Read(buffer, 0, bufferSize)
                    If bytesRead > 0 Then
                        destStream.Write(buffer, 0, bytesRead)
                        bytesCopied += bytesRead

                        ' Hitung persentase dan update progress
                        Dim persen As Integer = CInt((bytesCopied * 100) \ totalBytes)
                        If persen > 100 Then persen = 100
                        progressDialog.UpdateProgress(persen, $"Menyalin... {FormatBytes(bytesCopied)} / {FormatBytes(totalBytes)}")
                    End If
                Loop While bytesRead > 0
            End Using
        End Using
    End Sub

    ''' <summary>
    ''' Format bytes ke bentuk yang mudah dibaca (KB, MB, GB)
    ''' </summary>
    Private Function FormatBytes(bytes As Long) As String
        If bytes >= 1073741824 Then
            Return (bytes / 1073741824).ToString("F2") & " GB"
        ElseIf bytes >= 1048576 Then
            Return (bytes / 1048576).ToString("F1") & " MB"
        ElseIf bytes >= 1024 Then
            Return (bytes / 1024).ToString("F0") & " KB"
        Else
            Return bytes.ToString() & " B"
        End If
    End Function
End Class
