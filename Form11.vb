Public Class Form11


    Private Sub Form11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)

        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)

        Me.ForeColor = Color.Black
        Me.BackColor = Color.Bisque
        lblname.Text = "NAME"
        lbltype.Text = "TYPE"
        lblamount.Text = "AMOUNT"
        lblform.Text = "FORM"
        btndonate.Text = "DONE"
        btnclose.Text = "CLOSE"
        lbltips.Text = "TIPS/DONATIONS"
        lbltips.BackColor = Color.Red
        lbltips.Font = New Drawing.Font("showcard gothic", 20, FontStyle.Bold)
        btnback.Text = "BACK"
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()

    End Sub

    Private Sub btndonate_Click(sender As Object, e As EventArgs) Handles btndonate.Click
        MsgBox("THAN YOU " & txtname.Text & " FOR MAKING YOUR  " & ComboBox2.Text)
        MsgBox("ALL DONATIONS GO TO FEEDING THE POOR")
    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f4 As New Form4
        f4.Show()
        Me.Hide()

    End Sub
End Class