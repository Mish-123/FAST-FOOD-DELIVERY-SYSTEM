Public Class Form9
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles lblgender.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f3 As New Form3(car:=Form6)
        f3.Show()
        Me.Hide()

    End Sub

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DELIVERIESDataSet1.REGISTRATION' table. You can move, or remove it, as needed.
        Me.REGISTRATIONTableAdapter1.Fill(Me.DELIVERIESDataSet1.REGISTRATION)
        'TODO: This line of code loads data into the 'DELIVERIESDataSet.REGISTRATION' table. You can move, or remove it, as needed.
        Me.REGISTRATIONTableAdapter.Fill(Me.DELIVERIESDataSet.REGISTRATION)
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
        lblname.Text = "NAME"
        lblname.BackColor = Color.Red
        lblsurname.Text = "SURNAME"
        lblsurname.BackColor = Color.Red
        lblgender.Text = "GENDER"
        lblgender.BackColor = Color.Red
        lbldate.Text = "REGISTRATION DATE"
        lbldate.BackColor = Color.Red
        lblregister.Text = "REGISTRATION FORM"
        lblregister.Font = New Drawing.Font("showcard gothic", 20, FontStyle.Bold)
        lblregister.BackColor = Color.Red
        btnback.Text = "BACK"
        btnback.BackColor = Color.Red
        btnmembernumber.Text = "NUMBER"
        btnpay.Text = "PAYMENT"
        btnsave.Text = "SAVE INFO"
        btnadd.Text = "ADD NEW"



    End Sub
    Private Sub lblmenu_Click(sender As Object, e As EventArgs) Handles lblmenu.Click
        Dim f2 As New Form2
        f2.Show()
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

    Private Sub lblhome_Click(sender As Object, e As EventArgs) Handles lblhome.Click
        Dim f1 As New Form1
        f1.Show()
        Me.Hide()

    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        MsgBox("YOU ARE NOW A MEMBER")
        REGISTRATIONBindingSource1.EndEdit()
        REGISTRATIONTableAdapter1.Update(DELIVERIESDataSet1.REGISTRATION)
    End Sub

    Private Sub btnmembernumber_Click(sender As Object, e As EventArgs) Handles btnmembernumber.Click
        MsgBox("YOU MEMBER NUMBER IS 235")
        MsgBox("YOU WILL START EARNIN DISCOUNT ON YOUR NEXT PURCHASE")
    End Sub

    Private Sub btnpay_Click(sender As Object, e As EventArgs) Handles btnpay.Click
        Dim f14 As New Form14
        f14.Show()
        Me.Hide()

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

    End Sub

    Private Sub lbldate_Click(sender As Object, e As EventArgs) Handles lbldate.Click

    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        REGISTRATIONBindingSource1.AddNew()

    End Sub

    Private Sub txtgender_TextChanged(sender As Object, e As EventArgs) Handles txtgender.TextChanged

    End Sub
End Class