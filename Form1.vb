Imports System.ServiceProcess

Public Class Form1

    Function checkMSSQL() As Boolean
        Try
            Dim serviceName As String = "MSSQLSERVER"
            Dim sc As New ServiceController(serviceName)

            ' Cek status service
            If sc.Status = ServiceControllerStatus.Running Then
                ToolStripStatusLabel1.Text = "✅ Service MSSQLSERVER Sudah Berjalan"
                Return True
            Else
                ToolStripStatusLabel1.Text = "Service MSSQLSERVER tidak berjalan. Mencoba menyalakan..."
                Threading.Thread.Sleep(2000)
                sc.Start()
                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10))

                If sc.Status = ServiceControllerStatus.Running Then
                    ToolStripStatusLabel1.Text = "✅ Service MSSQLSERVER berhasil dinyalakan."

                    Return True
                Else
                    ToolStripStatusLabel1.Text = "❎ Gagal menyalakan Service MSSQLSERVER."

                    Return False
                End If
            End If

        Catch ex As Exception
            ToolStripStatusLabel1.Text = "Terjadi kesalahan: " & ex.Message
            Return False
        End Try
    End Function
    Public Async Function StopMSSQLServerAsync() As Task
        Try
            Dim serviceName As String = "MSSQLSERVER"
            Dim sc As New ServiceController(serviceName)

            If sc.Status = ServiceControllerStatus.Running Then
                ' Stop service secara async
                sc.Stop()

                ' Tunggu service benar-benar stop, tapi jangan blocking UI
                Await Task.Run(Sub()
                                   sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30))
                               End Sub)

                MessageBox.Show("✅ BIS RestorePoint Siap di Gunakan...", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Service MSSQLSERVER sudah dalam kondisi stopped.")
            End If

        Catch ex As Exception
            MessageBox.Show("❎ Gagal Menghentikan Service MSSQLSERVER", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
        End Try
    End Function
    Private Async Function RunWithButtonLockAsync(action As Func(Of Task)) As Task
        Try
            ' Disable semua button
            UcBackup1.btnProsesBackup.Enabled = False
            UcRestore1.btnProsesRestore.Enabled = False

            ' Jalankan task async yang dikirim
            Await action()

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        Finally
            ' Enable kembali
            UcBackup1.btnProsesBackup.Enabled = True
            UcRestore1.btnProsesRestore.Enabled = True
        End Try
    End Function

    Private Sub btnBackup_Click_1(sender As Object, e As EventArgs) Handles btnBackup.Click
        UcBackup1.BringToFront()
    End Sub

    Private Sub btnRestores_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        UcRestore1.BringToFront()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If checkMSSQL() Then
            MessageBox.Show("✅ Server Ready...", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Close()
        Else
            MessageBox.Show("❎ Service Server Belum Berjalan Sempurna", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Ambil tanggal dari database SEBELUM service dimatikan
        Dim tanggal As String = DatabaseHelper.GetTanggalDariDatabase()
        lblTanggalSistem.Text = "Tanggal Sistem BIS : " & tanggal

        ' 2. Baru matikan service SQL Server
        Await RunWithButtonLockAsync(Async Function()
                                         Await StopMSSQLServerAsync()
                                     End Function)
    End Sub

    Private Sub ToolStripStatusLabelCopyright_Click(sender As Object, e As EventArgs) Handles ToolStripStatusLabelCopyright.Click
        Process.Start(New ProcessStartInfo("https://jimx.dev") With {.UseShellExecute = True})
    End Sub
End Class
