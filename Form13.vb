Public Class Form13
    Private Sub Form13_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)

        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)

        Me.ForeColor = Color.Black

        lblbankpay.Text = "BANK PAYMENT FORM"
        lblbankpay.BackColor = Color.Red
        lblbankpay.Font = New Drawing.Font("showcard gothic", 18, FontStyle.Bold)
        lblname.Text = "NAME"
        lblbank.Text = "BANK NAME"
        lblaccount.Text = "ACCOUNT NUMBER"
        lblprice.Text = "PRICE"
        btnback.Text = "BACK"
        btnclose.Text = "CLOSE"
        btnpay.Text = "PAY NOW"
        lblpin.Text = "BANK PIN"

    End Sub
    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()

    End Sub



    Private Sub btnpay_Click(sender As Object, e As EventArgs) Handles btnpay.Click
        MsgBox("PAYMENT OF KSH:" & txtprice.Text & vbCrLf & "IS SUCCESSFUL")
        Dim result As DialogResult = MessageBox.Show("DO YOU NEED DELIVERIES?", "Confirmation", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            ' User clicked Yes
            Dim f4 As New Form4
            f4.Show()
            Me.Hide()

            ' Perform the desired action here
        Else
            ' User clicked No or closed the message box
            MsgBox("THANK YOU FOR ORDERING KFC")
            Me.Close()

            ' Perform alternative action here, if needed
        End If
    End Sub

    Private Sub lblaccount_Click(sender As Object, e As EventArgs) Handles lblaccount.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblprice.Click

    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f7 As New Form7
        f7.Show()
        Me.Hide()

    End Sub

    Private Sub txtprice_TextChanged(sender As Object, e As EventArgs) Handles txtprice.TextChanged

    End Sub
End Class