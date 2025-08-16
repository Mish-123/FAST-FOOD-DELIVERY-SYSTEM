Public Class Form6
    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DELIVERIESDataSet1.MENUITEMS' table. You can move, or remove it, as needed.
        Me.MENUITEMSTableAdapter1.Fill(Me.DELIVERIESDataSet1.MENUITEMS)
        'TODO: This line of code loads data into the 'DELIVERIESDataSet.MENUITEMS' table. You can move, or remove it, as needed.
        Me.MENUITEMSTableAdapter.Fill(Me.DELIVERIESDataSet.MENUITEMS)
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
        lblother.Text = "CHOOSE YOUR MEAL"
        lblother.BackColor = Color.Red
        lblserver.Text = "NAME OF SERVER"
        lblmeal.Text = "MEAL"
        lblprice.Text = "PRICE"
        btview.Text = "VIEW YOUR ORDER"
        btnadd.Text = "ADD NEW"
        btnnext.Text = "NEXT"
        btnprevious.Text = "PREVIOUS"
        btnsave.Text = "SAVE"
        btndelete.Text = "DELETE"


    End Sub

    Private Sub lblother_Click(sender As Object, e As EventArgs) Handles lblother.Click

    End Sub

    Private Sub btview_Click(sender As Object, e As EventArgs) Handles btview.Click

        Dim f3 As New Form3(Me)
        f3.ShowDialog()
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
        Dim f2 As New Form2
        f2.Show()
        Me.Hide()


    End Sub

    Private Sub lblorder_Click(sender As Object, e As EventArgs) Handles lblorder.Click
        Dim f3 As New Form3(Me)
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

    Private Sub BACKToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BACKToolStripMenuItem.Click
        Form1.Show()

    End Sub

    Private Sub VIEWORDERToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VIEWORDERToolStripMenuItem.Click
        Form2.Show()




    End Sub

    Private Sub btnnext_Click(sender As Object, e As EventArgs) Handles btnnext.Click
        MENUITEMSBindingSource1.MoveNext()

    End Sub

    Private Sub btnprevious_Click(sender As Object, e As EventArgs) Handles btnprevious.Click
        MENUITEMSBindingSource1.MovePrevious()

    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        MENUITEMSBindingSource1.AddNew()

    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        MENUITEMSBindingSource1.RemoveCurrent()

    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        MENUITEMSBindingSource1.EndEdit()
        MENUITEMSTableAdapter1.Update(DELIVERIESDataSet1.MENUITEMS)

    End Sub
End Class