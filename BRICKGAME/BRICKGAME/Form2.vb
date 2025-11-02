Public Class Form2
  Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label1.Text = ProgressBar1.Value & "%"
        ProgressBar1.Value += 10
        If ProgressBar1.Value = 100 Then
            Form1.Show()
            Me.Hide()
            Timer1.Dispose()
        End If
    End Sub
End Class
