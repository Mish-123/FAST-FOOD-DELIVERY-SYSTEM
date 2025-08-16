Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.Manual

        ' Set the desired position
        Me.Location = New Point(100, 100)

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
        lblpic1.Text = "KFC SPECIAL"

        lblpic2.Text = "KFC PREFFERED"

        lblpic3.Text = "KFC SNACK"

        lblpic4.Text = "CHIKEN ON A FORK"

        lblpic5.Text = "CHICKEN BIRIYANI"

        lblcombo.Text = "OTHER MENU ITEMS"
        lblcombo.Font = New Drawing.Font("showcard gothic", 17, FontStyle.Bold)
        lblcombo.BackColor = Color.White
        btnmake.Text = "MAKE PAYMENT"
        btnmake.BackColor = Color.Red
        txtspecial.Text = "1900KSH"
        txtspecial.BackColor = Color.Red
        txtpreffered.Text = "2000KSH"
        txtpreffered.BackColor = Color.Red
        txtsnack.Text = "3400KSH"
        txtsnack.BackColor = Color.Red
        txtfork.Text = "1350KSH"
        txtfork.BackColor = Color.Red
        txtbiryani.Text = "1800KSH"
        txtbiryani.BackColor = Color.Red
    End Sub

    Private Sub lblhome_Click(sender As Object, e As EventArgs) Handles lblhome.Click
        Dim f1 As New Form1
        f1.Show()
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

    Private Sub btnmake_Click(sender As Object, e As EventArgs) Handles btnmake.Click
        Dim result As DialogResult = MsgBox("DO YOU NEED DEKIVERIES", "confirmation", MessageBoxButtons.YesNo)

        If result = DialogResult.Yes Then
            ' User clicked Yes
            Dim f3 As New Form6
            f3.Show()
            Me.Hide()

            ' Perform the desired action here
        Else
            ' User clicked No or closed the message box
            Dim f7 As New Form7
            f7.Show()
            Me.Hide()
            ' Perform alternative action here, if needed
        End If






    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim F3 As New Form3(car:=Form6)
        F3.Show()
        Me.Hide()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        MsgBox("YOU HAVE SELECTED THE KFC SPECIAL" & vbCrLf & "@1900KSH" & vbCrLf & "CLICK ON MAKE PAYMENT ")
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        MsgBox("YOU HAVE SELECTED THE KFC PREFFERED" & vbCrLf & "@2000KSH" & vbCrLf & "CLICK ON MAKE PAYMENT ")
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged
        MsgBox("YOU HAVE SELECTED THE KFC SNACK" & vbCrLf & "@3400KSH" & vbCrLf & "CLICK ON MAKE PAYMENT ")
    End Sub

    Private Sub CheckBox5_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox5.CheckedChanged
        MsgBox("YOU HAVE SELECTED THE KFC ON AFORK" & vbCrLf & "@KSH1350" & vbCrLf & "CLICK ON MAKE PAYMENT ")
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        MsgBox("YOU HAVE SELECTED THE CHICKEN BIRYANI" & vbCrLf & "@1800KSH" & vbCrLf & "CLICK ON MAKE PAYMENT ")
    End Sub

    Private Sub lblcombo_Click(sender As Object, e As EventArgs) Handles lblcombo.Click
        Dim f6 As New Form6
        f6.Show()
        Me.Hide()

    End Sub

    Private Sub lblpic3_Click(sender As Object, e As EventArgs) Handles lblpic3.Click

    End Sub
End Class