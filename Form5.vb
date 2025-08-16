Public Class Form5
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        lbldelivery.Text = "DELIVERY"
        lbldelivery.BackColor = Color.Red
        lblusername.Text = "USERNAME"
        lblpassword.Text = "PASSWORD"
        btnlogin.Text = "LOGIN"

    End Sub

    Private Sub lblhome_Click(sender As Object, e As EventArgs) Handles lblhome.Click
        Dim f1 As New Form1
        f1.Show()
        Me.Hide()

    End Sub

    Private Sub lblmenu_Click(sender As Object, e As EventArgs) Handles lblmenu.Click
        Dim f2 As New Form2
        f2.Show()
        Me.Hide()

    End Sub

    Private Sub lblorder_Click(sender As Object, e As EventArgs) Handles lblorder.Click
        Dim f3 As New Form3(car:=Form6)
        f3.Show()
        Me.Hide()

    End Sub

    Private Sub lbldelivery_Click(sender As Object, e As EventArgs) Handles lbldelivery.Click
        Dim f4 As New Form4
        f4.Show()
        Me.Hide()

    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim username As String
        Dim password As String
        username = txtusername.Text
        password = txtpasswprd.Text


        Dim validusername As String
        Dim validpassword As String

        validpassword = "MISH"
        validusername = "MISH2"


        If Username = validUsername AndAlso Password = validPassword Then
            MessageBox.Show("LOGIN SUCCESSFUL!")

            Dim f2 As New Form10
            f2.Show()
            Me.Hide()

        Else
            MessageBox.Show("INVALID USERNAME AND PASSWORD.", "Error")

        End If


    End Sub
End Class