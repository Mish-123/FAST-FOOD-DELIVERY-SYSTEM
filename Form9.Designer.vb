<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form9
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
        Me.lblregister = New System.Windows.Forms.Label()
        Me.lblname = New System.Windows.Forms.Label()
        Me.lblsurname = New System.Windows.Forms.Label()
        Me.lblgender = New System.Windows.Forms.Label()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.txtsurname = New System.Windows.Forms.TextBox()
        Me.lbldate = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.btnpay = New System.Windows.Forms.Button()
        Me.btnmembernumber = New System.Windows.Forms.Button()
        Me.btnback = New System.Windows.Forms.Button()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.txtgender = New System.Windows.Forms.TextBox()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.REGISTRATIONBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DELIVERIESDataSet = New FINAL_PROJECT.DELIVERIESDataSet()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NAMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SURNAMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GENDERDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DATEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.REGISTRATIONTableAdapter = New FINAL_PROJECT.DELIVERIESDataSetTableAdapters.REGISTRATIONTableAdapter()
        Me.DELIVERIESDataSet1 = New FINAL_PROJECT.DELIVERIESDataSet1()
        Me.REGISTRATIONBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.REGISTRATIONTableAdapter1 = New FINAL_PROJECT.DELIVERIESDataSet1TableAdapters.REGISTRATIONTableAdapter()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.REGISTRATIONBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.REGISTRATIONBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblstaff)
        Me.Panel1.Controls.Add(Me.lbldeliveries)
        Me.Panel1.Controls.Add(Me.lblorder)
        Me.Panel1.Controls.Add(Me.lblmenu)
        Me.Panel1.Controls.Add(Me.lblhome)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(133, 525)
        Me.Panel1.TabIndex = 0
        '
        'lblstaff
        '
        Me.lblstaff.AutoSize = True
        Me.lblstaff.Location = New System.Drawing.Point(31, 453)
        Me.lblstaff.Name = "lblstaff"
        Me.lblstaff.Size = New System.Drawing.Size(57, 20)
        Me.lblstaff.TabIndex = 7
        Me.lblstaff.Text = "Label5"
        '
        'lbldeliveries
        '
        Me.lbldeliveries.AutoSize = True
        Me.lbldeliveries.Location = New System.Drawing.Point(31, 349)
        Me.lbldeliveries.Name = "lbldeliveries"
        Me.lbldeliveries.Size = New System.Drawing.Size(57, 20)
        Me.lbldeliveries.TabIndex = 6
        Me.lbldeliveries.Text = "Label4"
        '
        'lblorder
        '
        Me.lblorder.AutoSize = True
        Me.lblorder.Location = New System.Drawing.Point(31, 254)
        Me.lblorder.Name = "lblorder"
        Me.lblorder.Size = New System.Drawing.Size(57, 20)
        Me.lblorder.TabIndex = 5
        Me.lblorder.Text = "Label3"
        '
        'lblmenu
        '
        Me.lblmenu.AutoSize = True
        Me.lblmenu.Location = New System.Drawing.Point(31, 150)
        Me.lblmenu.Name = "lblmenu"
        Me.lblmenu.Size = New System.Drawing.Size(57, 20)
        Me.lblmenu.TabIndex = 4
        Me.lblmenu.Text = "Label2"
        '
        'lblhome
        '
        Me.lblhome.AutoSize = True
        Me.lblhome.Location = New System.Drawing.Point(31, 69)
        Me.lblhome.Name = "lblhome"
        Me.lblhome.Size = New System.Drawing.Size(57, 20)
        Me.lblhome.TabIndex = 3
        Me.lblhome.Text = "Label1"
        '
        'lblregister
        '
        Me.lblregister.AutoSize = True
        Me.lblregister.Location = New System.Drawing.Point(299, 33)
        Me.lblregister.Name = "lblregister"
        Me.lblregister.Size = New System.Drawing.Size(57, 20)
        Me.lblregister.TabIndex = 8
        Me.lblregister.Text = "Label6"
        '
        'lblname
        '
        Me.lblname.AutoSize = True
        Me.lblname.Location = New System.Drawing.Point(258, 108)
        Me.lblname.Name = "lblname"
        Me.lblname.Size = New System.Drawing.Size(57, 20)
        Me.lblname.TabIndex = 9
        Me.lblname.Text = "Label7"
        '
        'lblsurname
        '
        Me.lblsurname.AutoSize = True
        Me.lblsurname.Location = New System.Drawing.Point(258, 175)
        Me.lblsurname.Name = "lblsurname"
        Me.lblsurname.Size = New System.Drawing.Size(57, 20)
        Me.lblsurname.TabIndex = 10
        Me.lblsurname.Text = "Label8"
        '
        'lblgender
        '
        Me.lblgender.AutoSize = True
        Me.lblgender.Location = New System.Drawing.Point(258, 253)
        Me.lblgender.Name = "lblgender"
        Me.lblgender.Size = New System.Drawing.Size(57, 20)
        Me.lblgender.TabIndex = 12
        Me.lblgender.Text = "Label9"
        '
        'btnsave
        '
        Me.btnsave.Location = New System.Drawing.Point(594, 127)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(136, 45)
        Me.btnsave.TabIndex = 14
        Me.btnsave.Text = "Button3"
        Me.btnsave.UseVisualStyleBackColor = True
        '
        'txtname
        '
        Me.txtname.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.REGISTRATIONBindingSource1, "NAME", True))
        Me.txtname.Location = New System.Drawing.Point(416, 102)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(100, 26)
        Me.txtname.TabIndex = 16
        '
        'txtsurname
        '
        Me.txtsurname.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.REGISTRATIONBindingSource1, "SURNAME", True))
        Me.txtsurname.Location = New System.Drawing.Point(416, 172)
        Me.txtsurname.Name = "txtsurname"
        Me.txtsurname.Size = New System.Drawing.Size(100, 26)
        Me.txtsurname.TabIndex = 17
        '
        'lbldate
        '
        Me.lbldate.AutoSize = True
        Me.lbldate.Location = New System.Drawing.Point(175, 341)
        Me.lbldate.Name = "lbldate"
        Me.lbldate.Size = New System.Drawing.Size(66, 20)
        Me.lbldate.TabIndex = 21
        Me.lbldate.Text = "Label10"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.REGISTRATIONBindingSource1, "DATE", True))
        Me.DateTimePicker1.Location = New System.Drawing.Point(375, 335)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(200, 26)
        Me.DateTimePicker1.TabIndex = 22
        '
        'btnpay
        '
        Me.btnpay.Location = New System.Drawing.Point(594, 316)
        Me.btnpay.Name = "btnpay"
        Me.btnpay.Size = New System.Drawing.Size(136, 45)
        Me.btnpay.TabIndex = 23
        Me.btnpay.Text = "Button1"
        Me.btnpay.UseVisualStyleBackColor = True
        '
        'btnmembernumber
        '
        Me.btnmembernumber.Location = New System.Drawing.Point(594, 220)
        Me.btnmembernumber.Name = "btnmembernumber"
        Me.btnmembernumber.Size = New System.Drawing.Size(136, 45)
        Me.btnmembernumber.TabIndex = 24
        Me.btnmembernumber.Text = "Button2"
        Me.btnmembernumber.UseVisualStyleBackColor = True
        '
        'btnback
        '
        Me.btnback.Location = New System.Drawing.Point(322, 400)
        Me.btnback.Name = "btnback"
        Me.btnback.Size = New System.Drawing.Size(136, 45)
        Me.btnback.TabIndex = 25
        Me.btnback.Text = "Button1"
        Me.btnback.UseVisualStyleBackColor = True
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.FINAL_PROJECT.My.Resources.Resources.f17
        Me.PictureBox2.Location = New System.Drawing.Point(777, 253)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(275, 183)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 2
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FINAL_PROJECT.My.Resources.Resources.log6
        Me.PictureBox1.Location = New System.Drawing.Point(828, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(185, 200)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.NAMEDataGridViewTextBoxColumn, Me.SURNAMEDataGridViewTextBoxColumn, Me.GENDERDataGridViewTextBoxColumn, Me.DATEDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.REGISTRATIONBindingSource1
        Me.DataGridView1.Location = New System.Drawing.Point(179, 467)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(773, 70)
        Me.DataGridView1.TabIndex = 28
        '
        'txtgender
        '
        Me.txtgender.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.REGISTRATIONBindingSource1, "GENDER", True))
        Me.txtgender.Location = New System.Drawing.Point(416, 253)
        Me.txtgender.Name = "txtgender"
        Me.txtgender.Size = New System.Drawing.Size(100, 26)
        Me.txtgender.TabIndex = 29
        '
        'btnadd
        '
        Me.btnadd.Location = New System.Drawing.Point(594, 33)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(136, 45)
        Me.btnadd.TabIndex = 30
        Me.btnadd.Text = "Button3"
        Me.btnadd.UseVisualStyleBackColor = True
        '
        'REGISTRATIONBindingSource
        '
        Me.REGISTRATIONBindingSource.DataMember = "REGISTRATION"
        Me.REGISTRATIONBindingSource.DataSource = Me.DELIVERIESDataSet
        '
        'DELIVERIESDataSet
        '
        Me.DELIVERIESDataSet.DataSetName = "DELIVERIESDataSet"
        Me.DELIVERIESDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'DATEDataGridViewTextBoxColumn
        '
        Me.DATEDataGridViewTextBoxColumn.DataPropertyName = "DATE"
        Me.DATEDataGridViewTextBoxColumn.HeaderText = "DATE"
        Me.DATEDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.DATEDataGridViewTextBoxColumn.Name = "DATEDataGridViewTextBoxColumn"
        Me.DATEDataGridViewTextBoxColumn.Width = 150
        '
        'REGISTRATIONTableAdapter
        '
        Me.REGISTRATIONTableAdapter.ClearBeforeFill = True
        '
        'DELIVERIESDataSet1
        '
        Me.DELIVERIESDataSet1.DataSetName = "DELIVERIESDataSet1"
        Me.DELIVERIESDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'REGISTRATIONBindingSource1
        '
        Me.REGISTRATIONBindingSource1.DataMember = "REGISTRATION"
        Me.REGISTRATIONBindingSource1.DataSource = Me.DELIVERIESDataSet1
        '
        'REGISTRATIONTableAdapter1
        '
        Me.REGISTRATIONTableAdapter1.ClearBeforeFill = True
        '
        'Form9
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FINAL_PROJECT.My.Resources.Resources.wp9888494_kfc_chicken_wallpapers1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(1060, 565)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.txtgender)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnback)
        Me.Controls.Add(Me.btnmembernumber)
        Me.Controls.Add(Me.btnpay)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.lbldate)
        Me.Controls.Add(Me.txtsurname)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.lblgender)
        Me.Controls.Add(Me.lblsurname)
        Me.Controls.Add(Me.lblname)
        Me.Controls.Add(Me.lblregister)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form9"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form9"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.REGISTRATIONBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.REGISTRATIONBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblhome As Label
    Friend WithEvents lblmenu As Label
    Friend WithEvents lblorder As Label
    Friend WithEvents lbldeliveries As Label
    Friend WithEvents lblstaff As Label
    Friend WithEvents lblregister As Label
    Friend WithEvents lblname As Label
    Friend WithEvents lblsurname As Label
    Friend WithEvents lblgender As Label
    Friend WithEvents btnsave As Button
    Friend WithEvents txtname As TextBox
    Friend WithEvents txtsurname As TextBox
    Friend WithEvents lbldate As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents btnpay As Button
    Friend WithEvents btnmembernumber As Button
    Friend WithEvents btnback As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtgender As TextBox
    Friend WithEvents DELIVERIESDataSet As DELIVERIESDataSet
    Friend WithEvents REGISTRATIONBindingSource As BindingSource
    Friend WithEvents REGISTRATIONTableAdapter As DELIVERIESDataSetTableAdapters.REGISTRATIONTableAdapter
    Friend WithEvents btnadd As Button
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NAMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SURNAMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents GENDERDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DATEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DELIVERIESDataSet1 As DELIVERIESDataSet1
    Friend WithEvents REGISTRATIONBindingSource1 As BindingSource
    Friend WithEvents REGISTRATIONTableAdapter1 As DELIVERIESDataSet1TableAdapters.REGISTRATIONTableAdapter
End Class
