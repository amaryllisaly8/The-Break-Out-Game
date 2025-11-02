Public Class Form1
    Dim VSpeed As Single = 2
    Dim HSpeed As Single = 2
    Dim Rows As Integer = 8
    Dim Cols As Integer = 10
    Dim TopRow As Single = 0.1
    Dim RowHeight As Single = 0.05
    Dim Score As Integer = 0
    Dim SizeMode As String = "large"
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'Check Top of Screen
        If Ball.Top < 0 Then
            VSpeed = -VSpeed
        End If

        'Check Left Side of Screen
        If Ball.Left < 0 Then
            HSpeed = -HSpeed
        End If

        'Check Bottom of the Screen
        If Ball.Bottom > Me.ClientRectangle.Height Then
            Timer1.Enabled = False
            LabelMessage.Text = "Game Over"
        End If


        Dim C As Single = Ball.Left + Ball.Width / 2
        'Check for a Bat bit
        If C > Bat.Left And C < Bat.Right And VSpeed > 0 And _
            Ball.Bottom > Bat.Top And Ball.Top < Bat.Top Then
            VSpeed = -VSpeed

            'Curve the Bat
            Dim Offset As Single = (Ball.Left + Ball.Width / 2) - (Bat.Left + Bat.Width / 2)
            Dim Ratio As Single = Offset / (Bat.Width / 2)
            HSpeed += 2 * Ratio

        End If

        'Check Right Side of the Screen
        If Ball.Right > Me.ClientRectangle.Width Then
            HSpeed = -HSpeed
        End If

        For Each Cnt As Control In Me.Controls
            If Cnt.Name = "Brick" Then
                CheckBrick(Cnt, Ball)
            End If
        Next


        Ball.Left += HSpeed
        Ball.Top += VSpeed
    End Sub
    Private Sub CheckBrick(ByVal Brick As Button, ByVal Ball As Button)
        If Brick.Visible Then
            Dim Hit As Boolean = False

            Dim C As Single = Ball.Left + Ball.Width / 2
            'Check Buttom of the Brick
            If VSpeed < 0 And C > Brick.Left And C < Brick.Right And _
                Ball.Top < Brick.Bottom And Ball.Bottom > Brick.Bottom Then
                VSpeed = -VSpeed
                Hit = True
            End If
            'Check Top of the Brick
            If VSpeed > 0 And C > Brick.Left And C < Brick.Right And _
                Ball.Bottom > Brick.Top And Ball.Top < Brick.Top Then
                VSpeed = -VSpeed
                Hit = True
            End If

            C = Ball.Top + Ball.Height / 2

            'Check Left Side of the Brick
            If HSpeed > 0 And C > Brick.Top And C < Brick.Bottom And _
                Ball.Right > Brick.Left And Ball.Left < Brick.Left Then
                HSpeed = -HSpeed
                Hit = True
            End If

            'Check Right Side of the Brick
            If HSpeed < 0 And C > Brick.Top And C < Brick.Bottom And _
                Ball.Left < Brick.Right And Ball.Right > Brick.Right Then
                HSpeed = -HSpeed
                Hit = True
            End If
            If Hit Then
                Brick.Visible = False
                Score += Brick.Tag
                If Score > 30 Then

                    If VSpeed < 0 Then VSpeed = -6
                    If VSpeed > 0 Then VSpeed = 6
                Else
                    If VSpeed < 0 Then VSpeed = -3
                    If VSpeed > 0 Then VSpeed = 3
                End If
                LabelMessage.Text = Score.ToString
            End If
        End If

    End Sub
    Private Sub MakeBricks()

        'Clear old bricks
        For i As Integer = Me.Controls.Count - 1 To 0 Step -1
            If Me.Controls(i).Name = "Brick" Then
                Me.Controls.RemoveAt(i)

            End If
        Next

        Select Case SizeMode.ToLower
            Case "small"
                Me.Width = 400
                Me.Height = 300
                Rows = 0
                Cols = 10
            Case "medium"
                Me.Width = 600
                Me.Height = 450
                Rows = 10
                Cols = 12
            Case "Hard"
                Me.Width = 800
                Me.Height = 600
                Rows = 12
                Cols = 14

        End Select

        For R As Integer = 0 To Rows - 1
            For C As Integer = 0 To Cols - 1
                Dim B As New Button
                Me.Controls.Add(B)
                B.Visible = True
                B.Name = "Brick"
                B.Tag = Rows - R
                B.Width = Me.ClientRectangle.Width / Cols
                B.Height = Me.ClientRectangle.Height * RowHeight
                B.Left = C * B.Width
                B.Top = Me.ClientRectangle.Height * (TopRow + R * RowHeight)
                B.BackColor = Color.Red
                If (R + C) Mod 2 = 0 Then
                    B.BackColor = Color.Red
                Else
                    B.BackColor = Color.White
                End If
                B.FlatStyle = FlatStyle.Flat
            Next
        Next

        With Ball

            VSpeed = -3
            HSpeed = 1
        End With

        Timer1.Enabled = True
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        MakeBricks()
    End Sub

    Private Sub Form1_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        Bat.Width = 0.3 * Me.ClientRectangle.Width
        Bat.Height = 0.05 * Me.ClientRectangle.Height
        Bat.Top = 0.95 * Me.ClientRectangle.Height
        Bat.Left = e.X - (0.15 * Me.ClientRectangle.Width)
    End Sub

    
    Private Sub ReStartToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReStartToolStripMenuItem.Click
        MakeBricks()
    End Sub

    Private Sub SmallToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmallToolStripMenuItem.Click, MediumToolStripMenuItem.Click, LargeToolStripMenuItem.Click
        SizeMode = sender.text
        MakeBricks()
    End Sub
End Class
