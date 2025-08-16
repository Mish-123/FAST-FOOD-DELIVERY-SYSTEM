Public Class Form3
    Public total As Single
    Dim f6 As Form6

    Public Sub New(ByVal car As Form6)
        InitializeComponent()
        f6 = car
    End Sub


    Private Sub Form_Activated(sender As Object, e As EventArgs)

        Me.BringToFront()

    End Sub



    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtname.Text = f6.txtserver.Text
        txtmeal.Text = f6.txtmeal.Text
        txtprice.Text = f6.txtprice.Text

        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point(100, 100)
        AddHandler Me.Activated, AddressOf Form_Activated



        Me.Font = New Drawing.Font("showcard gothic", 10, FontStyle.Bold)
        Panel1.BackColor = Color.Black
        Me.ForeColor = Color.Black
        lblmenu1.Text = "MENU"
        lblmenu1.BackColor = Color.Red
        lblorder.Text = "ORDER"
        lblorder.BackColor = Color.Red
        lblhome1.Text = "HOME"
        lblhome1.BackColor = Color.Red
        lblstaff.Text = "STAFF"
        lblstaff.BackColor = Color.Red
        lbldeliveries.Text = "DELIVERIES"
        lbldeliveries.BackColor = Color.Red
        lblinfo.Text = "ORDER INFORMATION"
        lblinfo.Font = New Drawing.Font("showcard gothic", 15, FontStyle.Bold)
        lblinfo.BackColor = Color.Red
        lblname1.Text = "NAME OF SERVER"
        lblmeal.Text = "MEAL"
        lblamount.Text = "AMOUNT"
        lblprice.Text = "PRICE"
        lbltotal.Text = "TOTAL PRICE"
        btnback.Text = "BACK"
        btnregister.Text = "REGISTER"
        btnpay.Text = "MAKE PAYMENT"
        btnmemeber.Text = "MEMBER"


    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txtmeal.TextChanged

    End Sub

    Private Sub lblhome1_Click(sender As Object, e As EventArgs) Handles lblhome1.Click
        Dim f1 As New Form1
        f1.Show()
        Me.Hide()

    End Sub

    Private Sub lblmenu1_Click(sender As Object, e As EventArgs) Handles lblmenu1.Click
        Dim f2 As New Form2
        f2.Show()
        Me.Hide()

    End Sub

    Private Sub lblorder_Click(sender As Object, e As EventArgs) Handles lblorder.Click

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

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnback.Click
        Dim f6 As New Form6
        f6.Show()
        Me.Hide()

    End Sub




    Private Sub btnmemeber_Click(sender As Object, e As EventArgs) Handles btnmemeber.Click
        Dim f8 As New Form8
        f8.Show()
        Me.Hide()
    End Sub



    Private Sub btnregister_Click(sender As Object, e As EventArgs) Handles btnregister.Click
        Dim f9 As New Form9
        f9.Show()
        Me.Show()

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        total = txtprice.Text * ComboBox1.Text
        txttotal.Text = total
        MsgBox("THE TOTAL PRICE IS:" & total)
    End Sub

    Private Sub btnpay_Click(sender As Object, e As EventArgs) Handles btnpay.Click

        Dim result As DialogResult = MessageBox.Show("ARE YOU A MEMEBER?", "Confirmation", MessageBoxButtons.YesNo)




        If result = DialogResult.No Then


            Dim registerResult As DialogResult = MessageBox.Show("WOULD YOU LIKE TO REGISTER AS A MEMBER ?", "Member Registration", MessageBoxButtons.YesNo)

            If registerResult = DialogResult.Yes Then

                MessageBox.Show("CLICK ON THE REGISTER BUTTON.")

            ElseIf registerResult = DialogResult.No Then

                MessageBox.Show("YOU CAN GO STRAIGHT TO PAYMENT.")
                Dim F7 As New Form7
                F7.Show()
                Me.Hide()


            End If

        Else

            MsgBox("CLICK ON THE MEMBER BUTTON")

        End If




    End Sub
    Private Sub txtname_TextChanged(sender As Object, e As EventArgs) Handles txtname.TextChanged

    End Sub
End Class