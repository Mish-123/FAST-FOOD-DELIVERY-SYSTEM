<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form8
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
        Me.lblgender = New System.Windows.Forms.Label()
        Me.lblnumber = New System.Windows.Forms.Label()
        Me.lbldiscount = New System.Windows.Forms.Label()
        Me.lbldicounted = New System.Windows.Forms.Label()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.MEMBERBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DELIVERIESDataSet = New FINAL_PROJECT.DELIVERIESDataSet()
        Me.txtdiscounted = New System.Windows.Forms.TextBox()
        Me.txtdiscount = New System.Windows.Forms.TextBox()
        Me.txtnumber = New System.Windows.Forms.TextBox()
        Me.txtgender = New System.Windows.Forms.TextBox()
        Me.lblmember = New System.Windows.Forms.Label()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NAMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GENDERDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NUMBERDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DISCOUNTDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.txttotal = New System.Windows.Forms.TextBox()
        Me.btnprevious = New System.Windows.Forms.Button()
        Me.btnlast = New System.Windows.Forms.Button()
        Me.btnpay = New System.Windows.Forms.Button()
        Me.txtprice = New System.Windows.Forms.TextBox()
        Me.lblprice = New System.Windows.Forms.Label()
        Me.MEMBERTableAdapter = New FINAL_PROJECT.DELIVERIESDataSetTableAdapters.MEMBERTableAdapter()
        Me.DELIVERIESDataSet1 = New FINAL_PROJECT.DELIVERIESDataSet1()
        Me.MEMBERBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.MEMBERTableAdapter1 = New FINAL_PROJECT.DELIVERIESDataSet1TableAdapters.MEMBERTableAdapter()
        Me.Panel1.SuspendLayout()
        CType(Me.MEMBERBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MEMBERBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblstaff)
        Me.Panel1.Controls.Add(Me.lbldeliveries)
        Me.Panel1.Controls.Add(Me.lblorder)
        Me.Panel1.Controls.Add(Me.lblmenu)
        Me.Panel1.Controls.Add(Me.lblhome)
        Me.Panel1.Location = New System.Drawing.Point(28, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(787, 83)
        Me.Panel1.TabIndex = 0
        '
        'lblstaff
        '
        Me.lblstaff.AutoSize = True
        Me.lblstaff.Location = New System.Drawing.Point(670, 28)
        Me.lblstaff.Name = "lblstaff"
        Me.lblstaff.Size = New System.Drawing.Size(57, 20)
        Me.lblstaff.TabIndex = 7
        Me.lblstaff.Text = "Label5"
        '
        'lbldeliveries
        '
        Me.lbldeliveries.AutoSize = True
        Me.lbldeliveries.Location = New System.Drawing.Point(510, 28)
        Me.lbldeliveries.Name = "lbldeliveries"
        Me.lbldeliveries.Size = New System.Drawing.Size(57, 20)
        Me.lbldeliveries.TabIndex = 6
        Me.lbldeliveries.Text = "Label4"
        '
        'lblorder
        '
        Me.lblorder.AutoSize = True
        Me.lblorder.Location = New System.Drawing.Point(349, 28)
        Me.lblorder.Name = "lblorder"
        Me.lblorder.Size = New System.Drawing.Size(57, 20)
        Me.lblorder.TabIndex = 5
        Me.lblorder.Text = "Label3"
        '
        'lblmenu
        '
        Me.lblmenu.AutoSize = True
        Me.lblmenu.Location = New System.Drawing.Point(193, 28)
        Me.lblmenu.Name = "lblmenu"
        Me.lblmenu.Size = New System.Drawing.Size(57, 20)
        Me.lblmenu.TabIndex = 4
        Me.lblmenu.Text = "Label2"
        '
        'lblhome
        '
        Me.lblhome.AutoSize = True
        Me.lblhome.Location = New System.Drawing.Point(36, 28)
        Me.lblhome.Name = "lblhome"
        Me.lblhome.Size = New System.Drawing.Size(57, 20)
        Me.lblhome.TabIndex = 3
        Me.lblhome.Text = "Label1"
        '
        'lblname
        '
        Me.lblname.AutoSize = True
        Me.lblname.Location = New System.Drawing.Point(322, 184)
        Me.lblname.Name = "lblname"
        Me.lblname.Size = New System.Drawing.Size(57, 20)
        Me.lblname.TabIndex = 8
        Me.lblname.Text = "Label6"
        '
        'lblgender
        '
        Me.lblgender.AutoSize = True
        Me.lblgender.Location = New System.Drawing.Point(322, 248)
        Me.lblgender.Name = "lblgender"
        Me.lblgender.Size = New System.Drawing.Size(57, 20)
        Me.lblgender.TabIndex = 9
        Me.lblgender.Text = "Label7"
        '
        'lblnumber
        '
        Me.lblnumber.AutoSize = True
        Me.lblnumber.Location = New System.Drawing.Point(322, 317)
        Me.lblnumber.Name = "lblnumber"
        Me.lblnumber.Size = New System.Drawing.Size(57, 20)
        Me.lblnumber.TabIndex = 10
        Me.lblnumber.Text = "Label8"
        '
        'lbldiscount
        '
        Me.lbldiscount.AutoSize = True
        Me.lbldiscount.Location = New System.Drawing.Point(322, 389)
        Me.lbldiscount.Name = "lbldiscount"
        Me.lbldiscount.Size = New System.Drawing.Size(57, 20)
        Me.lbldiscount.TabIndex = 11
        Me.lbldiscount.Text = "Label9"
        '
        'lbldicounted
        '
        Me.lbldicounted.AutoSize = True
        Me.lbldicounted.Location = New System.Drawing.Point(569, 280)
        Me.lbldicounted.Name = "lbldicounted"
        Me.lbldicounted.Size = New System.Drawing.Size(66, 20)
        Me.lbldicounted.TabIndex = 12
        Me.lbldicounted.Text = "Label10"
        '
        'txtname
        '
        Me.txtname.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MEMBERBindingSource1, "NAME", True))
        Me.txtname.Location = New System.Drawing.Point(441, 178)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(100, 26)
        Me.txtname.TabIndex = 13
        '
        'MEMBERBindingSource
        '
        Me.MEMBERBindingSource.DataMember = "MEMBER"
        Me.MEMBERBindingSource.DataSource = Me.DELIVERIESDataSet
        '
        'DELIVERIESDataSet
        '
        Me.DELIVERIESDataSet.DataSetName = "DELIVERIESDataSet"
        Me.DELIVERIESDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'txtdiscounted
        '
        Me.txtdiscounted.Location = New System.Drawing.Point(676, 277)
        Me.txtdiscounted.Name = "txtdiscounted"
        Me.txtdiscounted.Size = New System.Drawing.Size(100, 26)
        Me.txtdiscounted.TabIndex = 14
        '
        'txtdiscount
        '
        Me.txtdiscount.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MEMBERBindingSource1, "DISCOUNT", True))
        Me.txtdiscount.Location = New System.Drawing.Point(453, 389)
        Me.txtdiscount.Name = "txtdiscount"
        Me.txtdiscount.Size = New System.Drawing.Size(100, 26)
        Me.txtdiscount.TabIndex = 15
        '
        'txtnumber
        '
        Me.txtnumber.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MEMBERBindingSource1, "NUMBER", True))
        Me.txtnumber.Location = New System.Drawing.Point(441, 314)
        Me.txtnumber.Name = "txtnumber"
        Me.txtnumber.Size = New System.Drawing.Size(100, 26)
        Me.txtnumber.TabIndex = 16
        '
        'txtgender
        '
        Me.txtgender.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MEMBERBindingSource1, "GENDER", True))
        Me.txtgender.Location = New System.Drawing.Point(441, 242)
        Me.txtgender.Name = "txtgender"
        Me.txtgender.Size = New System.Drawing.Size(100, 26)
        Me.txtgender.TabIndex = 17
        '
        'lblmember
        '
        Me.lblmember.AutoSize = True
        Me.lblmember.Location = New System.Drawing.Point(538, 126)
        Me.lblmember.Name = "lblmember"
        Me.lblmember.Size = New System.Drawing.Size(66, 20)
        Me.lblmember.TabIndex = 18
        Me.lblmember.Text = "Label11"
        '
        'btnadd
        '
        Me.btnadd.Location = New System.Drawing.Point(853, 224)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(129, 44)
        Me.btnadd.TabIndex = 19
        Me.btnadd.Text = "Button1"
        Me.btnadd.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.NAMEDataGridViewTextBoxColumn, Me.GENDERDataGridViewTextBoxColumn, Me.NUMBERDataGridViewTextBoxColumn, Me.DISCOUNTDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.MEMBERBindingSource1
        Me.DataGridView1.Location = New System.Drawing.Point(21, 442)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(770, 112)
        Me.DataGridView1.TabIndex = 23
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
        'GENDERDataGridViewTextBoxColumn
        '
        Me.GENDERDataGridViewTextBoxColumn.DataPropertyName = "GENDER"
        Me.GENDERDataGridViewTextBoxColumn.HeaderText = "GENDER"
        Me.GENDERDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.GENDERDataGridViewTextBoxColumn.Name = "GENDERDataGridViewTextBoxColumn"
        Me.GENDERDataGridViewTextBoxColumn.Width = 150
        '
        'NUMBERDataGridViewTextBoxColumn
        '
        Me.NUMBERDataGridViewTextBoxColumn.DataPropertyName = "NUMBER"
        Me.NUMBERDataGridViewTextBoxColumn.HeaderText = "NUMBER"
        Me.NUMBERDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.NUMBERDataGridViewTextBoxColumn.Name = "NUMBERDataGridViewTextBoxColumn"
        Me.NUMBERDataGridViewTextBoxColumn.Width = 150
        '
        'DISCOUNTDataGridViewTextBoxColumn
        '
        Me.DISCOUNTDataGridViewTextBoxColumn.DataPropertyName = "DISCOUNT"
        Me.DISCOUNTDataGridViewTextBoxColumn.HeaderText = "DISCOUNT"
        Me.DISCOUNTDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.DISCOUNTDataGridViewTextBoxColumn.Name = "DISCOUNTDataGridViewTextBoxColumn"
        Me.DISCOUNTDataGridViewTextBoxColumn.Width = 150
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.FINAL_PROJECT.My.Resources.Resources.f2
        Me.PictureBox2.Location = New System.Drawing.Point(-6, 202)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(300, 168)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 2
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FINAL_PROJECT.My.Resources.Resources.logo2
        Me.PictureBox1.Location = New System.Drawing.Point(864, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(179, 168)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(578, 350)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(66, 20)
        Me.lbltotal.TabIndex = 24
        Me.lbltotal.Text = "Label12"
        '
        'txttotal
        '
        Me.txttotal.Location = New System.Drawing.Point(691, 344)
        Me.txttotal.Name = "txttotal"
        Me.txttotal.Size = New System.Drawing.Size(100, 26)
        Me.txttotal.TabIndex = 25
        '
        'btnprevious
        '
        Me.btnprevious.Location = New System.Drawing.Point(853, 305)
        Me.btnprevious.Name = "btnprevious"
        Me.btnprevious.Size = New System.Drawing.Size(129, 44)
        Me.btnprevious.TabIndex = 26
        Me.btnprevious.Text = "Button2"
        Me.btnprevious.UseVisualStyleBackColor = True
        '
        'btnlast
        '
        Me.btnlast.Location = New System.Drawing.Point(853, 389)
        Me.btnlast.Name = "btnlast"
        Me.btnlast.Size = New System.Drawing.Size(129, 44)
        Me.btnlast.TabIndex = 27
        Me.btnlast.Text = "Button3"
        Me.btnlast.UseVisualStyleBackColor = True
        '
        'btnpay
        '
        Me.btnpay.Location = New System.Drawing.Point(864, 480)
        Me.btnpay.Name = "btnpay"
        Me.btnpay.Size = New System.Drawing.Size(129, 44)
        Me.btnpay.TabIndex = 28
        Me.btnpay.Text = "Button4"
        Me.btnpay.UseVisualStyleBackColor = True
        '
        'txtprice
        '
        Me.txtprice.Location = New System.Drawing.Point(676, 199)
        Me.txtprice.Name = "txtprice"
        Me.txtprice.Size = New System.Drawing.Size(100, 26)
        Me.txtprice.TabIndex = 29
        '
        'lblprice
        '
        Me.lblprice.AutoSize = True
        Me.lblprice.Location = New System.Drawing.Point(578, 202)
        Me.lblprice.Name = "lblprice"
        Me.lblprice.Size = New System.Drawing.Size(57, 20)
        Me.lblprice.TabIndex = 30
        Me.lblprice.Text = "Label1"
        '
        'MEMBERTableAdapter
        '
        Me.MEMBERTableAdapter.ClearBeforeFill = True
        '
        'DELIVERIESDataSet1
        '
        Me.DELIVERIESDataSet1.DataSetName = "DELIVERIESDataSet1"
        Me.DELIVERIESDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MEMBERBindingSource1
        '
        Me.MEMBERBindingSource1.DataMember = "MEMBER"
        Me.MEMBERBindingSource1.DataSource = Me.DELIVERIESDataSet1
        '
        'MEMBERTableAdapter1
        '
        Me.MEMBERTableAdapter1.ClearBeforeFill = True
        '
        'Form8
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FINAL_PROJECT.My.Resources.Resources.wp9888494_kfc_chicken_wallpapers1
        Me.ClientSize = New System.Drawing.Size(1055, 578)
        Me.Controls.Add(Me.lblprice)
        Me.Controls.Add(Me.txtprice)
        Me.Controls.Add(Me.btnpay)
        Me.Controls.Add(Me.btnlast)
        Me.Controls.Add(Me.btnprevious)
        Me.Controls.Add(Me.txttotal)
        Me.Controls.Add(Me.lbltotal)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.lblmember)
        Me.Controls.Add(Me.txtgender)
        Me.Controls.Add(Me.txtnumber)
        Me.Controls.Add(Me.txtdiscount)
        Me.Controls.Add(Me.txtdiscounted)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.lbldicounted)
        Me.Controls.Add(Me.lbldiscount)
        Me.Controls.Add(Me.lblnumber)
        Me.Controls.Add(Me.lblgender)
        Me.Controls.Add(Me.lblname)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form8"
        Me.Text = "Form8"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.MEMBERBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MEMBERBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblstaff As Label
    Friend WithEvents lbldeliveries As Label
    Friend WithEvents lblorder As Label
    Friend WithEvents lblmenu As Label
    Friend WithEvents lblhome As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblname As Label
    Friend WithEvents lblgender As Label
    Friend WithEvents lblnumber As Label
    Friend WithEvents lbldiscount As Label
    Friend WithEvents lbldicounted As Label
    Friend WithEvents txtname As TextBox
    Friend WithEvents txtdiscounted As TextBox
    Friend WithEvents txtdiscount As TextBox
    Friend WithEvents txtnumber As TextBox
    Friend WithEvents txtgender As TextBox
    Friend WithEvents lblmember As Label
    Friend WithEvents btnadd As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lbltotal As Label
    Friend WithEvents txttotal As TextBox
    Friend WithEvents btnprevious As Button
    Friend WithEvents btnlast As Button
    Friend WithEvents btnpay As Button
    Friend WithEvents txtprice As TextBox
    Friend WithEvents lblprice As Label
    Friend WithEvents DELIVERIESDataSet As DELIVERIESDataSet
    Friend WithEvents MEMBERBindingSource As BindingSource
    Friend WithEvents MEMBERTableAdapter As DELIVERIESDataSetTableAdapters.MEMBERTableAdapter
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NAMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents GENDERDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NUMBERDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DISCOUNTDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DELIVERIESDataSet1 As DELIVERIESDataSet1
    Friend WithEvents MEMBERBindingSource1 As BindingSource
    Friend WithEvents MEMBERTableAdapter1 As DELIVERIESDataSet1TableAdapters.MEMBERTableAdapter
End Class
