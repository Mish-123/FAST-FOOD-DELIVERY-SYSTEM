Public Class Form8
    Public discounted As Single
    Public total As Single
    Public price As Single
    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DELIVERIESDataSet1.MEMBER' table. You can move, or remove it, as needed.
        Me.MEMBERTableAdapter1.Fill(Me.DELIVERIESDataSet1.MEMBER)
        'TODO: This line of code loads data into the 'DELIVERIESDataSet.MEMBER' table. You can move, or remove it, as needed.
        Me.MEMBERTableAdapter.Fill(Me.DELIVERIESDataSet.MEMBER)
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
        lblmember.Text = "MEMBER INFORMATION"
        lblmember.BackColor = Color.Red
        lblname.Text = "NAME"
        lblgender.Text = "GENDER"
        lblnumber.Text = "NUMBER"
        lbldicounted.Text = "DISCOUNTED"
        lbldiscount.Text = "DISCOUNT"
        lblprice.Text = "PRICE"
        lbltotal.Text = "TOTAL PRICE"
        btnadd.Text = "NEXT"
        btnprevious.Text = "PREVIOUS"
        btnlast.Text = "LAST"
        btnpay.Text = "PAYMENT"

    End Sub



    Private Sub txtdiscounted_Click(sender As Object, e As EventArgs) Handles txtdiscounted.Click
        price = txtprice.Text
        discounted = (price * txtdiscount.Text) / 100
        txtdiscounted.Text = discounted
        total = price - discounted
        txttotal.Text = total
        MsgBox("YOUR DISCOUNT IS:" & discounted)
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
        Dim f14 As New Form14
        f14.Show()
        Me.Hide()
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        MEMBERBindingSource1.MoveNext()

    End Sub

    Private Sub btnprevious_Click(sender As Object, e As EventArgs) Handles btnprevious.Click
        MEMBERBindingSource1.MovePrevious()

    End Sub

    Private Sub btnlast_Click(sender As Object, e As EventArgs) Handles btnlast.Click
        MEMBERBindingSource1.MoveLast()

    End Sub

    Private Sub txtdiscounted_TextChanged(sender As Object, e As EventArgs) Handles txtdiscounted.TextChanged

    End Sub
End Class