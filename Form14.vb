Public Class Form14
    Private Sub Form14_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)





        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)
        Panel1.BackColor = Color.Black
        Me.ForeColor = Color.Black
        Me.BackColor = Color.Bisque
        lblmenu.Text = "MENU"
        lblmenu.BackColor = Color.Red
        lblorder.Text = "ORDER"
        lblorder.BackColor = Color.Red
        lblhome.Text = "HOME"
        lblhome.BackColor = Color.Red
        lblstaff.Text = "STAFF"
        lblstaff.BackColor = Color.Red
        lbldeliveries.Text = "DELIVERIES"
        lbldeliveries.BackColor = Color.Red

        lblname.Text = "NAME"
        lblmemberpay.Text = "MEMBER PAYMENT FORM"
        lblmemberpay.BackColor = Color.Red
        lblmemberpay.Font = New Drawing.Font("showcard gothic", 17, FontStyle.Bold)
        lblnumber.Text = "MEMBER NUMBER"
        lblprice.Text = "PRICE"
        lblform.Text = "PAYMENT FORM"


        btnpay.Text = "PAY NOW"
        btnclose.Text = "CLOSE"
        btnback.Text = "BACK"
        btnpay.BackColor = Color.Red
    End Sub





    Private Sub lblstaff_Click(sender As Object, e As EventArgs) Handles lblstaff.Click
        Dim f5 As New Form5
        f5.Show()
        Me.Hide()

    End Sub





    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub


    Private Sub lblhome_Click(sender As Object, e As EventArgs) Handles lblhome.Click
        Dim f1 As New Form1
        f1.Show()
        Me.Hide()

    End Sub

    Private Sub lblmenu_Click(sender As Object, e As EventArgs) Handles lblmenu.Click
        Dim F2 As New Form2
        F2.Show()
        Me.Hide()

    End Sub

    Private Sub lblorder_Click(sender As Object, e As EventArgs) Handles lblorder.Click
        Dim f3 As New Form3(car:=Form6)
        f3.Show()
        Me.Hide()

    End Sub

    Private Sub lbldeliveries_Click(sender As Object, e As EventArgs) Handles lbldeliveries.Click
        Dim f4 As New Form4
        f4.Show()
        Me.Hide()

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
            ' Perform alternative action here, if needed
        End If

    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f3 As New Form3(car:=Form6)
        f3.Show()
        Me.Hide()

    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()

    End Sub
End Class