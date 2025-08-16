Public Class Form15
    Private Sub Form15_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)

        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)
        Panel1.BackColor = Color.Black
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
        lblroute.Text = "REROUTE ORDER"
        lblreceiver.Text = "RECEIVER'S NAME"
        lbladress.Text = "ADRESS"
        lbllocation.Text = "LOCATION"
        lbltime.Text = "TIME REROUTED"
        btnback.Text = "BACK"
        btnclose.Text = "CLOSE"
        btndone.Text = "DONE"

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

    Private Sub lblreceiver_Click(sender As Object, e As EventArgs) Handles lblreceiver.Click

    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()

    End Sub

    Private Sub btnback_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim F4 As New Form4
        F4.Show()
        Me.Hide()

    End Sub

    Private Sub btndone_Click(sender As Object, e As EventArgs) Handles btndone.Click
        MsgBox("ORDER RE-ROUTED")
    End Sub
End Class