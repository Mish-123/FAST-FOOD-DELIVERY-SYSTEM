Imports System.ComponentModel.Design

Public Class Form10
    Public commission As Single
    Public total As Single
    Public salary As Single
    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DELIVERIESDataSet1.STAFF' table. You can move, or remove it, as needed.
        Me.STAFFTableAdapter1.Fill(Me.DELIVERIESDataSet1.STAFF)
        'TODO: This line of code loads data into the 'DELIVERIESDataSet.STAFF' table. You can move, or remove it, as needed.
        Me.STAFFTableAdapter.Fill(Me.DELIVERIESDataSet.STAFF)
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

        lbltotal.Text = "TOTAL PRICE"
        btnnext.Text = "NEXT"
        btnprevious.Text = "PREVIOUS"
        btnsave.Text = "SAVE"
        btnadd.Text = "ADD NEW"
        lblcommisioned.Text = "COMM RECEIVED"
        lblcommission.Text = "COMMISION"
        lblsurname.Text = "SURNAME"
        lblgener.Text = "GENDER"
        lblsalary.Text = "SALARY"
        lbltotal.Text = "TOTAL"
        btnpay.Text = "PAYMENT"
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
        MsgBox("YOU WILL RECEIVE YOUR SALARY OF:" & total & "  IN THE NEXT 48HOURS")
    End Sub





    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        STAFFBindingSource1.EndEdit()
        STAFFTableAdapter1.Update(DELIVERIESDataSet1.STAFF)

    End Sub

    Private Sub btclose_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        STAFFBindingSource1.AddNew()


    End Sub

    Private Sub txtname_TextChanged(sender As Object, e As EventArgs) Handles txtname.TextChanged

    End Sub

    Private Sub btnnext_Click(sender As Object, e As EventArgs) Handles btnnext.Click
        STAFFBindingSource1.MoveNext()

    End Sub

    Private Sub btnprevious_Click(sender As Object, e As EventArgs) Handles btnprevious.Click
        STAFFBindingSource1.MovePrevious()

    End Sub



    Private Sub txtcomm_Click(sender As Object, e As EventArgs) Handles txtcomm.Click
        salary = txtsalary.Text
        commission = (salary * txtcommission.Text) / 100
        txtcomm.Text = commission
        total = salary + commission
        txtotal.Text = total
        MsgBox("YOUR COMMISSION IS:" & commission)
    End Sub
End Class