Public Class ProgressDialog

    ''' <summary>
    ''' Update progress bar dan label keterangan secara thread-safe.
    ''' Bisa dipanggil dari background thread.
    ''' </summary>
    Public Sub UpdateProgress(percentage As Integer, statusText As String)
        If Me.InvokeRequired Then
            Me.Invoke(Sub()
                          UpdateProgressInternal(percentage, statusText)
                      End Sub)
        Else
            UpdateProgressInternal(percentage, statusText)
        End If
    End Sub

    Private Sub UpdateProgressInternal(percentage As Integer, statusText As String)
        ' Clamp antara 0-100
        If percentage < 0 Then percentage = 0
        If percentage > 100 Then percentage = 100

        ProgressBar1.Value = percentage
        lblPersentase.Text = percentage.ToString() & "%"
        txtKeterangan.Text = statusText
    End Sub

End Class