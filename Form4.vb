Public Class Form4

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DELIVERIESDataSet.DELIVERIES' table. You can move, or remove it, as needed.
        Me.DELIVERIESTableAdapter.Fill(Me.DELIVERIESDataSet.DELIVERIES)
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
        lblbeliverer.Text = "NAME OF DELIVERER"
        lbladress.Text = "ADRESS"
        lbllocation.Text = "LOCATION"
        lbltime.Text = "TIME TAKEN"
        btndone.Text = "DONE"
        btnnext.Text = "NEXT"
        btnprevious.Text = "PREVIOUS"
        btnclose.Text = "TIPS/DONATIONS"


    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txtadress.TextChanged

    End Sub

    Private Sub CANCELORDERToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CANCELORDERToolStripMenuItem.Click
        MsgBox("YOUR ORDER HAS BEEN CANCELLED")
        Me.Close()

    End Sub


    Private Sub lbltime_Click(sender As Object, e As EventArgs) Handles lbltime.Click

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

    Private Sub btndone_Click(sender As Object, e As EventArgs) Handles btndone.Click
        MsgBox("YOUR DELIVERY IS ON ITS WAY ARRIVING IN" & txtime.Text)

        MsgBox("THANK  YOU FOR ORDERING KFC")

    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        MsgBox("YOUR DELIVERY IS ON ITS WAY ARRIVING IN" & txtime.Text)


        Dim result As DialogResult = MessageBox.Show("WOULD YOU LOVE TO LEAVE A TIP?", "Confirmation", MessageBoxButtons.YesNo)


        If result = DialogResult.Yes Then
            ' User clicked Yes for deliveries
            Dim F11 As New Form11
            F11.Show()
            Me.Hide()

        Else
            MsgBox("THANK  YOU FOR ORDERING KFC")
        End If

    End Sub

    Private Sub REROUTEORDERToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles REROUTEORDERToolStripMenuItem.Click

        Form15.Show()

    End Sub


    Private Sub btnnext_Click(sender As Object, e As EventArgs) Handles btnnext.Click
        DELIVERIESBindingSource.MoveNext()

    End Sub

    Private Sub btnprevious_Click(sender As Object, e As EventArgs) Handles btnprevious.Click
        DELIVERIESBindingSource.MovePrevious()

    End Sub
End Class