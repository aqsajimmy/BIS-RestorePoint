Imports Microsoft.Data.SqlClient

Module DatabaseHelper

    ''' <summary>
    ''' Cache tanggal yang diambil dari database.
    ''' Diisi saat Form1_Load SEBELUM service SQL dimatikan.
    ''' </summary>
    Public CachedTanggal As String = ""

    ''' <summary>
    ''' Mengambil tanggal dari tabel dbo.settanggal di database BPR
    ''' dan menyimpannya ke cache. Dipanggil sekali saat app start.
    ''' Jika gagal, fallback ke DateTime.Now.
    ''' </summary>
    Public Function GetTanggalDariDatabase() As String
        Try
            Dim connString As String = "Server=127.0.0.1;Database=BPR;User Id=sa;Password=bisto123!;TrustServerCertificate=True;Connect Timeout=5"
            Using conn As New SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT TOP 1 SETTANGGAL FROM dbo.settanggal", conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        ' Coba parse sebagai DateTime
                        Dim tgl As DateTime
                        If TypeOf result Is DateTime Then
                            tgl = CType(result, DateTime)
                            CachedTanggal = tgl.ToString("dd-MM-yyyy")
                            Return CachedTanggal
                        Else
                            ' Jika tipe string, coba parse
                            If DateTime.TryParse(result.ToString(), tgl) Then
                                CachedTanggal = tgl.ToString("dd-MM-yyyy")
                                Return CachedTanggal
                            Else
                                ' Kembalikan sebagai string apa adanya (bersihkan karakter tidak valid untuk folder)
                                Dim raw As String = result.ToString().Trim()
                                CachedTanggal = SanitizeFolderName(raw)
                                Return CachedTanggal
                            End If
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Fallback ke tanggal sekarang jika gagal connect / query
            System.Diagnostics.Debug.WriteLine("DatabaseHelper Error: " & ex.Message)
        End Try

        ' Fallback
        CachedTanggal = DateTime.Now.ToString("dd-MM-yyyy")
        Return CachedTanggal
    End Function

    ''' <summary>
    ''' Mengambil tanggal dari cache. Jika cache kosong, return fallback.
    ''' Digunakan oleh UCBackup dan UCRestore untuk nama folder.
    ''' </summary>
    Public Function GetCachedTanggal() As String
        If String.IsNullOrEmpty(CachedTanggal) Then
            Return DateTime.Now.ToString("dd-MM-yyyy")
        End If
        Return CachedTanggal
    End Function

    ''' <summary>
    ''' Membersihkan karakter yang tidak valid untuk nama folder Windows
    ''' </summary>
    Private Function SanitizeFolderName(name As String) As String
        For Each c As Char In IO.Path.GetInvalidFileNameChars()
            name = name.Replace(c, "_"c)
        Next
        Return name
    End Function
    ''' <summary>
    ''' Menghitung SHA256 checksum dari file untuk verifikasi integritas data dengan pelaporan progress.
    ''' </summary>
    Public Function ComputeFileChecksum(filePath As String, progressDialog As ProgressDialog, statusPrefix As String) As String
        Using sha256 As System.Security.Cryptography.SHA256 = System.Security.Cryptography.SHA256.Create()
            Using stream As New IO.FileStream(filePath, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite)
                Dim totalBytes As Long = stream.Length
                Dim bytesReadTotal As Long = 0
                Dim bufferSize As Integer = 1048576 ' 1 MB buffer
                Dim buffer(bufferSize - 1) As Byte
                Dim bytesRead As Integer

                Do
                    bytesRead = stream.Read(buffer, 0, bufferSize)
                    If bytesRead > 0 Then
                        sha256.TransformBlock(buffer, 0, bytesRead, buffer, 0)
                        bytesReadTotal += bytesRead
                        
                        Dim persen As Integer = CInt((bytesReadTotal * 100) \ totalBytes)
                        If persen > 100 Then persen = 100
                        progressDialog.UpdateProgress(persen, $"{statusPrefix} {persen}%")
                    End If
                Loop While bytesRead > 0

                sha256.TransformFinalBlock(Array.Empty(Of Byte)(), 0, 0)
                Return BitConverter.ToString(sha256.Hash).Replace("-", "").ToUpperInvariant()
            End Using
        End Using
    End Function

End Module
