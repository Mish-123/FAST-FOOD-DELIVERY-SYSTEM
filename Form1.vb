Public Class Form1
    Private WithEvents slideTimer As New Timer
    Private targetForm As Form = New Form6()
    Private stepX As Integer = 20
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)

        slideTimer.Interval = 10

        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)
        Panel1.BackColor = Color.Red
        Me.ForeColor = Color.Black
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
        lblheading.Text = "WELCOME TO KFC"
        lblheading.Font = New Drawing.Font("showcard gothic", 15, FontStyle.Bold)
        lblheading.BackColor = Color.Red
        lblmake.Text = "MAKE YOUR ORDER"
        lblmake.Font = New Drawing.Font("showcard gothic", 15, FontStyle.Bold)
        lblmake.BackColor = Color.Red
        lblfamily.Text = "FAMILY MEAL"
        lblfamily.BackColor = Color.White
        lblkids.Text = "KIDS MEAL"
        lblkids.BackColor = Color.White
        lbllunch.Text = "LUNCH MEAL"
        lbllunch.BackColor = Color.White
    End Sub

    Private Sub lblhome_Click(sender As Object, e As EventArgs) Handles lblhome.Click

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

    Private Sub lblmake_Click(sender As Object, e As EventArgs) Handles lblmake.Click

        targetForm.Show()
        slideTimer.Start()


    End Sub

    Private Sub lbllunch_Click(sender As Object, e As EventArgs) Handles lbllunch.Click


    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub
End Class
