Imports Microsoft.Data.SqlClient

Module DatabaseHelper

    ''' <summary>
    ''' Mengambil tanggal dari tabel dbo.settanggal di database BPR.
    ''' Jika gagal (service mati / error), fallback ke DateTime.Now.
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
                            Return tgl.ToString("dd-MM-yyyy")
                        Else
                            ' Jika tipe string, coba parse
                            If DateTime.TryParse(result.ToString(), tgl) Then
                                Return tgl.ToString("dd-MM-yyyy")
                            Else
                                ' Kembalikan sebagai string apa adanya (bersihkan karakter tidak valid untuk folder)
                                Dim raw As String = result.ToString().Trim()
                                Return SanitizeFolderName(raw)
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
        Return DateTime.Now.ToString("dd-MM-yyyy")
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

End Module
