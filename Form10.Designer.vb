<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblstaff = New System.Windows.Forms.Label()
        Me.lbldeliveries = New System.Windows.Forms.Label()
        Me.lblorder = New System.Windows.Forms.Label()
        Me.lblmenu = New System.Windows.Forms.Label()
        Me.lblhome = New System.Windows.Forms.Label()
        Me.lblname = New System.Windows.Forms.Label()
        Me.lblsurname = New System.Windows.Forms.Label()
        Me.lblgener = New System.Windows.Forms.Label()
        Me.lblcommission = New System.Windows.Forms.Label()
        Me.lblsalary = New System.Windows.Forms.Label()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.STAFFBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DELIVERIESDataSet1 = New FINAL_PROJECT.DELIVERIESDataSet1()
        Me.STAFFBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DELIVERIESDataSet = New FINAL_PROJECT.DELIVERIESDataSet()
        Me.txtsalary = New System.Windows.Forms.TextBox()
        Me.txtcommission = New System.Windows.Forms.TextBox()
        Me.txtgnder = New System.Windows.Forms.TextBox()
        Me.txtsurname = New System.Windows.Forms.TextBox()
        Me.lblcommisioned = New System.Windows.Forms.Label()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.txtcomm = New System.Windows.Forms.TextBox()
        Me.txtotal = New System.Windows.Forms.TextBox()
        Me.btnnext = New System.Windows.Forms.Button()
        Me.btnprevious = New System.Windows.Forms.Button()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.btnpay = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NAMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SURNAMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GENDERDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.COMMISSIONDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SALARYDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.STAFFTableAdapter = New FINAL_PROJECT.DELIVERIESDataSetTableAdapters.STAFFTableAdapter()
        Me.STAFFTableAdapter1 = New FINAL_PROJECT.DELIVERIESDataSet1TableAdapters.STAFFTableAdapter()
        Me.Panel1.SuspendLayout()
        CType(Me.STAFFBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.STAFFBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblstaff)
        Me.Panel1.Controls.Add(Me.lbldeliveries)
        Me.Panel1.Controls.Add(Me.lblorder)
        Me.Panel1.Controls.Add(Me.lblmenu)
        Me.Panel1.Controls.Add(Me.lblhome)
        Me.Panel1.Location = New System.Drawing.Point(36, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(725, 100)
        Me.Panel1.TabIndex = 0
        '
        'lblstaff
        '
        Me.lblstaff.AutoSize = True
        Me.lblstaff.Location = New System.Drawing.Point(599, 40)
        Me.lblstaff.Name = "lblstaff"
        Me.lblstaff.Size = New System.Drawing.Size(57, 20)
        Me.lblstaff.TabIndex = 6
        Me.lblstaff.Text = "Label5"
        '
        'lbldeliveries
        '
        Me.lbldeliveries.AutoSize = True
        Me.lbldeliveries.Location = New System.Drawing.Point(448, 40)
        Me.lbldeliveries.Name = "lbldeliveries"
        Me.lbldeliveries.Size = New System.Drawing.Size(57, 20)
        Me.lbldeliveries.TabIndex = 5
        Me.lbldeliveries.Text = "Label4"
        '
        'lblorder
        '
        Me.lblorder.AutoSize = True
        Me.lblorder.Location = New System.Drawing.Point(293, 40)
        Me.lblorder.Name = "lblorder"
        Me.lblorder.Size = New System.Drawing.Size(57, 20)
        Me.lblorder.TabIndex = 4
        Me.lblorder.Text = "Label3"
        '
        'lblmenu
        '
        Me.lblmenu.AutoSize = True
        Me.lblmenu.Location = New System.Drawing.Point(149, 40)
        Me.lblmenu.Name = "lblmenu"
        Me.lblmenu.Size = New System.Drawing.Size(57, 20)
        Me.lblmenu.TabIndex = 3
        Me.lblmenu.Text = "Label2"
        '
        'lblhome
        '
        Me.lblhome.AutoSize = True
        Me.lblhome.Location = New System.Drawing.Point(19, 40)
        Me.lblhome.Name = "lblhome"
        Me.lblhome.Size = New System.Drawing.Size(57, 20)
        Me.lblhome.TabIndex = 2
        Me.lblhome.Text = "Label1"
        '
        'lblname
        '
        Me.lblname.AutoSize = True
        Me.lblname.Location = New System.Drawing.Point(304, 156)
        Me.lblname.Name = "lblname"
        Me.lblname.Size = New System.Drawing.Size(57, 20)
        Me.lblname.TabIndex = 7
        Me.lblname.Text = "Label6"
        '
        'lblsurname
        '
        Me.lblsurname.AutoSize = True
        Me.lblsurname.Location = New System.Drawing.Point(304, 223)
        Me.lblsurname.Name = "lblsurname"
        Me.lblsurname.Size = New System.Drawing.Size(57, 20)
        Me.lblsurname.TabIndex = 8
        Me.lblsurname.Text = "Label7"
        '
        'lblgener
        '
        Me.lblgener.AutoSize = True
        Me.lblgener.Location = New System.Drawing.Point(304, 277)
        Me.lblgener.Name = "lblgener"
        Me.lblgener.Size = New System.Drawing.Size(57, 20)
        Me.lblgener.TabIndex = 9
        Me.lblgener.Text = "Label8"
        '
        'lblcommission
        '
        Me.lblcommission.AutoSize = True
        Me.lblcommission.Location = New System.Drawing.Point(313, 345)
        Me.lblcommission.Name = "lblcommission"
        Me.lblcommission.Size = New System.Drawing.Size(57, 20)
        Me.lblcommission.TabIndex = 10
        Me.lblcommission.Text = "Label9"
        '
        'lblsalary
        '
        Me.lblsalary.AutoSize = True
        Me.lblsalary.Location = New System.Drawing.Point(546, 169)
        Me.lblsalary.Name = "lblsalary"
        Me.lblsalary.Size = New System.Drawing.Size(66, 20)
        Me.lblsalary.TabIndex = 11
        Me.lblsalary.Text = "Label10"
        '
        'txtname
        '
        Me.txtname.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.STAFFBindingSource1, "NAME", True))
        Me.txtname.Location = New System.Drawing.Point(412, 150)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(100, 26)
        Me.txtname.TabIndex = 12
        '
        'STAFFBindingSource1
        '
        Me.STAFFBindingSource1.DataMember = "STAFF"
        Me.STAFFBindingSource1.DataSource = Me.DELIVERIESDataSet1
        '
        'DELIVERIESDataSet1
        '
        Me.DELIVERIESDataSet1.DataSetName = "DELIVERIESDataSet1"
        Me.DELIVERIESDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'STAFFBindingSource
        '
        Me.STAFFBindingSource.DataMember = "STAFF"
        Me.STAFFBindingSource.DataSource = Me.DELIVERIESDataSet
        '
        'DELIVERIESDataSet
        '
        Me.DELIVERIESDataSet.DataSetName = "DELIVERIESDataSet"
        Me.DELIVERIESDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'txtsalary
        '
        Me.txtsalary.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.STAFFBindingSource1, "SALARY", True))
        Me.txtsalary.Location = New System.Drawing.Point(661, 166)
        Me.txtsalary.Name = "txtsalary"
        Me.txtsalary.Size = New System.Drawing.Size(100, 26)
        Me.txtsalary.TabIndex = 14
        '
        'txtcommission
        '
        Me.txtcommission.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.STAFFBindingSource1, "COMMISSION", True))
        Me.txtcommission.Location = New System.Drawing.Point(412, 330)
        Me.txtcommission.Name = "txtcommission"
        Me.txtcommission.Size = New System.Drawing.Size(100, 26)
        Me.txtcommission.TabIndex = 15
        '
        'txtgnder
        '
        Me.txtgnder.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.STAFFBindingSource1, "GENDER", True))
        Me.txtgnder.Location = New System.Drawing.Point(412, 271)
        Me.txtgnder.Name = "txtgnder"
        Me.txtgnder.Size = New System.Drawing.Size(100, 26)
        Me.txtgnder.TabIndex = 16
        '
        'txtsurname
        '
        Me.txtsurname.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.STAFFBindingSource1, "SURNAME", True))
        Me.txtsurname.Location = New System.Drawing.Point(412, 217)
        Me.txtsurname.Name = "txtsurname"
        Me.txtsurname.Size = New System.Drawing.Size(100, 26)
        Me.txtsurname.TabIndex = 17
        '
        'lblcommisioned
        '
        Me.lblcommisioned.AutoSize = True
        Me.lblcommisioned.Location = New System.Drawing.Point(518, 234)
        Me.lblcommisioned.Name = "lblcommisioned"
        Me.lblcommisioned.Size = New System.Drawing.Size(66, 20)
        Me.lblcommisioned.TabIndex = 18
        Me.lblcommisioned.Text = "Label11"
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(546, 300)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(66, 20)
        Me.lbltotal.TabIndex = 19
        Me.lbltotal.Text = "Label12"
        '
        'txtcomm
        '
        Me.txtcomm.Location = New System.Drawing.Point(661, 228)
        Me.txtcomm.Name = "txtcomm"
        Me.txtcomm.Size = New System.Drawing.Size(100, 26)
        Me.txtcomm.TabIndex = 20
        '
        'txtotal
        '
        Me.txtotal.Location = New System.Drawing.Point(661, 294)
        Me.txtotal.Name = "txtotal"
        Me.txtotal.Size = New System.Drawing.Size(100, 26)
        Me.txtotal.TabIndex = 21
        '
        'btnnext
        '
        Me.btnnext.Location = New System.Drawing.Point(788, 206)
        Me.btnnext.Name = "btnnext"
        Me.btnnext.Size = New System.Drawing.Size(141, 43)
        Me.btnnext.TabIndex = 22
        Me.btnnext.Text = "Button1"
        Me.btnnext.UseVisualStyleBackColor = True
        '
        'btnprevious
        '
        Me.btnprevious.Location = New System.Drawing.Point(788, 294)
        Me.btnprevious.Name = "btnprevious"
        Me.btnprevious.Size = New System.Drawing.Size(141, 43)
        Me.btnprevious.TabIndex = 23
        Me.btnprevious.Text = "button2"
        Me.btnprevious.UseVisualStyleBackColor = True
        '
        'btnadd
        '
        Me.btnadd.Location = New System.Drawing.Point(788, 374)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(141, 43)
        Me.btnadd.TabIndex = 24
        Me.btnadd.Text = "Button3"
        Me.btnadd.UseVisualStyleBackColor = True
        '
        'btnsave
        '
        Me.btnsave.Location = New System.Drawing.Point(719, 473)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(141, 43)
        Me.btnsave.TabIndex = 25
        Me.btnsave.Text = "Button4"
        Me.btnsave.UseVisualStyleBackColor = True
        '
        'btnpay
        '
        Me.btnpay.Location = New System.Drawing.Point(561, 374)
        Me.btnpay.Name = "btnpay"
        Me.btnpay.Size = New System.Drawing.Size(141, 43)
        Me.btnpay.TabIndex = 26
        Me.btnpay.Text = "Button5"
        Me.btnpay.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.NAMEDataGridViewTextBoxColumn, Me.SURNAMEDataGridViewTextBoxColumn, Me.GENDERDataGridViewTextBoxColumn, Me.COMMISSIONDataGridViewTextBoxColumn, Me.SALARYDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.STAFFBindingSource1
        Me.DataGridView1.Location = New System.Drawing.Point(26, 455)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(604, 91)
        Me.DataGridView1.TabIndex = 28
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "ID"
        Me.IDDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.Width = 150
        '
        'NAMEDataGridViewTextBoxColumn
        '
        Me.NAMEDataGridViewTextBoxColumn.DataPropertyName = "NAME"
        Me.NAMEDataGridViewTextBoxColumn.HeaderText = "NAME"
        Me.NAMEDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.NAMEDataGridViewTextBoxColumn.Name = "NAMEDataGridViewTextBoxColumn"
        Me.NAMEDataGridViewTextBoxColumn.Width = 150
        '
        'SURNAMEDataGridViewTextBoxColumn
        '
        Me.SURNAMEDataGridViewTextBoxColumn.DataPropertyName = "SURNAME"
        Me.SURNAMEDataGridViewTextBoxColumn.HeaderText = "SURNAME"
        Me.SURNAMEDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.SURNAMEDataGridViewTextBoxColumn.Name = "SURNAMEDataGridViewTextBoxColumn"
        Me.SURNAMEDataGridViewTextBoxColumn.Width = 150
        '
        'GENDERDataGridViewTextBoxColumn
        '
        Me.GENDERDataGridViewTextBoxColumn.DataPropertyName = "GENDER"
        Me.GENDERDataGridViewTextBoxColumn.HeaderText = "GENDER"
        Me.GENDERDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.GENDERDataGridViewTextBoxColumn.Name = "GENDERDataGridViewTextBoxColumn"
        Me.GENDERDataGridViewTextBoxColumn.Width = 150
        '
        'COMMISSIONDataGridViewTextBoxColumn
        '
        Me.COMMISSIONDataGridViewTextBoxColumn.DataPropertyName = "COMMISSION"
        Me.COMMISSIONDataGridViewTextBoxColumn.HeaderText = "COMMISSION"
        Me.COMMISSIONDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.COMMISSIONDataGridViewTextBoxColumn.Name = "COMMISSIONDataGridViewTextBoxColumn"
        Me.COMMISSIONDataGridViewTextBoxColumn.Width = 150
        '
        'SALARYDataGridViewTextBoxColumn
        '
        Me.SALARYDataGridViewTextBoxColumn.DataPropertyName = "SALARY"
        Me.SALARYDataGridViewTextBoxColumn.HeaderText = "SALARY"
        Me.SALARYDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.SALARYDataGridViewTextBoxColumn.Name = "SALARYDataGridViewTextBoxColumn"
        Me.SALARYDataGridViewTextBoxColumn.Width = 150
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.FINAL_PROJECT.My.Resources.Resources.logo2
        Me.PictureBox2.Location = New System.Drawing.Point(832, 8)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(179, 168)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 27
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FINAL_PROJECT.My.Resources.Resources.food71
        Me.PictureBox1.Location = New System.Drawing.Point(12, 206)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(274, 184)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'STAFFTableAdapter
        '
        Me.STAFFTableAdapter.ClearBeforeFill = True
        '
        'STAFFTableAdapter1
        '
        Me.STAFFTableAdapter1.ClearBeforeFill = True
        '
        'Form10
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FINAL_PROJECT.My.Resources.Resources.wp9888494_kfc_chicken_wallpapers1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.CausesValidation = False
        Me.ClientSize = New System.Drawing.Size(1054, 558)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.btnpay)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.btnprevious)
        Me.Controls.Add(Me.btnnext)
        Me.Controls.Add(Me.txtotal)
        Me.Controls.Add(Me.txtcomm)
        Me.Controls.Add(Me.lbltotal)
        Me.Controls.Add(Me.lblcommisioned)
        Me.Controls.Add(Me.txtsurname)
        Me.Controls.Add(Me.txtgnder)
        Me.Controls.Add(Me.txtcommission)
        Me.Controls.Add(Me.txtsalary)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.lblsalary)
        Me.Controls.Add(Me.lblcommission)
        Me.Controls.Add(Me.lblgener)
        Me.Controls.Add(Me.lblsurname)
        Me.Controls.Add(Me.lblname)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form10"
        Me.Text = "Form10"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.STAFFBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.STAFFBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblhome As Label
    Friend WithEvents lblmenu As Label
    Friend WithEvents lblorder As Label
    Friend WithEvents lbldeliveries As Label
    Friend WithEvents lblstaff As Label
    Friend WithEvents lblname As Label
    Friend WithEvents lblsurname As Label
    Friend WithEvents lblgener As Label
    Friend WithEvents lblcommission As Label
    Friend WithEvents lblsalary As Label
    Friend WithEvents txtname As TextBox
    Friend WithEvents txtsalary As TextBox
    Friend WithEvents txtcommission As TextBox
    Friend WithEvents txtgnder As TextBox
    Friend WithEvents txtsurname As TextBox
    Friend WithEvents lblcommisioned As Label
    Friend WithEvents lbltotal As Label
    Friend WithEvents txtcomm As TextBox
    Friend WithEvents txtotal As TextBox
    Friend WithEvents btnnext As Button
    Friend WithEvents btnprevious As Button
    Friend WithEvents btnadd As Button
    Friend WithEvents btnsave As Button
    Friend WithEvents btnpay As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DELIVERIESDataSet As DELIVERIESDataSet
    Friend WithEvents STAFFBindingSource As BindingSource
    Friend WithEvents STAFFTableAdapter As DELIVERIESDataSetTableAdapters.STAFFTableAdapter
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NAMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SURNAMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents GENDERDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents COMMISSIONDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SALARYDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DELIVERIESDataSet1 As DELIVERIESDataSet1
    Friend WithEvents STAFFBindingSource1 As BindingSource
    Friend WithEvents STAFFTableAdapter1 As DELIVERIESDataSet1TableAdapters.STAFFTableAdapter
End Class
