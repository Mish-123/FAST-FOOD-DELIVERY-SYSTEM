Public Class Form12



    Private Sub Form12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)


        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)

        Me.ForeColor = Color.Black

        lblmpesa.Text = "MPESA PAYMENT FORM"
        lblmpesa.BackColor = Color.Red
        lblmpesa.Font = New Drawing.Font("showcard gothic", 18, FontStyle.Bold)
        lblphone.Text = "PHONE NUMBER"
        lblamount.Text = "AMOUNT"
        lblpin.Text = "MPESA PIN"

        btnback.Text = "BACK"
        btnclose.Text = "CLOSE"
        btnpay.Text = "PAY"

    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()

    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f7 As New Form7
        f7.Show()
        Me.Hide()


    End Sub

    Private Sub btnpay_Click(sender As Object, e As EventArgs) Handles btnpay.Click
        MsgBox("PAYMENT OF KSH:" & txtamount.Text & vbCrLf & "IS SUCCESSFUL")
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


            ' Perform alternative action here, if needed
        End If



    End Sub
End Class