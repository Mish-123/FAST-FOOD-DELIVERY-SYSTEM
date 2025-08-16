Public Class Form7




    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
        lblpayment.Text = "MAKE PAYMENT"
        lblpayment.BackColor = Color.Red
        lblmpesa.Text = "MPESA"
        lblcash.Text = "CASH"
        lblbank.Text = "BANK"
        btnback.Text = "BACK"
        btnback.BackColor = Color.Red
        btncancel.Text = "CANCEL ORDER"
        btncancel.BackColor = Color.Red
        btnsumit.Text = "SUBMIT"
        btnsumit.BackColor = Color.Red
        lblprice.Text = "PRICE"

    End Sub


    Private Sub lblhome1_Click(sender As Object, e As EventArgs) Handles lblhome.Click
        Dim f1 As New Form1
        f1.Show()
        Me.Hide()

    End Sub





    Private Sub lbldeliveries_Click(sender As Object, e As EventArgs) Handles lbldeliveries.Click
        Dim f4 As New Form4
        f4.Show()
        Me.Hide()

    End Sub

    Private Sub lblstaff_Click(sender As Object, e As EventArgs) Handles lblstaff.Click
        Dim f5 As New Form5
        f5.Show()
        Me.Hide()

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        MsgBox("ORDER CANCELLED")
        Me.Close()
    End Sub

    Private Sub btnsumit_Click(sender As Object, e As EventArgs) Handles btnsumit.Click

        MsgBox("PAYMENT OF KSH:" & txtprice.Text & "IS SUCCESSFUL")
        Dim f4 As New Form4
        f4.Show()
        Me.Hide()

    End Sub



    Private Sub lblorder_Click(sender As Object, e As EventArgs) Handles lblorder.Click
        Dim f3 As New Form3(car:=Form6)
        f3.Show()
        Me.Hide()

    End Sub

    Private Sub lblmenu_Click(sender As Object, e As EventArgs) Handles lblmenu.Click
        Dim f2 As New Form2
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged




        Dim F13 As New Form13
            F13.Show()
            Me.Hide()


            ' Perform the desired action here


    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged

        Dim F12 As New Form12
        F12.Show()
        Me.Hide()

    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f3 As New Form3(car:=Form6)
        f3.Show()
        Me.Hide()

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        MsgBox("PAYMENT OF KSH:" & txtprice.Text & vbCrLf & "IS SUCCESSFUL")


        Dim result As DialogResult = MessageBox.Show("DO YOU NEED DELIVERIES?", "Confirmation", MessageBoxButtons.YesNo)

        If result = DialogResult.Yes Then

            Dim f4 As New Form4
            f4.Show()
            Me.Hide()


        Else

            MsgBox("THANK YOU FOR ORDERING KFC")

        End If

    End Sub
End Class