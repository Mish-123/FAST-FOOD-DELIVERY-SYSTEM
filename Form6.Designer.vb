<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Me.lblhome = New System.Windows.Forms.Label()
        Me.lblstaff = New System.Windows.Forms.Label()
        Me.lbldeliveries = New System.Windows.Forms.Label()
        Me.lblorder = New System.Windows.Forms.Label()
        Me.lblmenu = New System.Windows.Forms.Label()
        Me.lblserver = New System.Windows.Forms.Label()
        Me.lblmeal = New System.Windows.Forms.Label()
        Me.lblprice = New System.Windows.Forms.Label()
        Me.txtserver = New System.Windows.Forms.TextBox()
        Me.MENUITEMSBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DELIVERIESDataSet = New FINAL_PROJECT.DELIVERIESDataSet()
        Me.txtmeal = New System.Windows.Forms.TextBox()
        Me.txtprice = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.MEALDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRICEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SERVERDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnnext = New System.Windows.Forms.Button()
        Me.btnprevious = New System.Windows.Forms.Button()
        Me.btnadd = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.lblother = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.CToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BACKToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VIEWORDERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btview = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.MENUITEMSTableAdapter = New FINAL_PROJECT.DELIVERIESDataSetTableAdapters.MENUITEMSTableAdapter()
        Me.DELIVERIESDataSet1 = New FINAL_PROJECT.DELIVERIESDataSet1()
        Me.MENUITEMSBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.MENUITEMSTableAdapter1 = New FINAL_PROJECT.DELIVERIESDataSet1TableAdapters.MENUITEMSTableAdapter()
        Me.Panel1.SuspendLayout()
        CType(Me.MENUITEMSBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MENUITEMSBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblhome)
        Me.Panel1.Controls.Add(Me.lblstaff)
        Me.Panel1.Controls.Add(Me.lbldeliveries)
        Me.Panel1.Controls.Add(Me.lblorder)
        Me.Panel1.Controls.Add(Me.lblmenu)
        Me.Panel1.Location = New System.Drawing.Point(30, 24)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(846, 86)
        Me.Panel1.TabIndex = 0
        '
        'lblhome
        '
        Me.lblhome.AutoSize = True
        Me.lblhome.Location = New System.Drawing.Point(22, 36)
        Me.lblhome.Name = "lblhome"
        Me.lblhome.Size = New System.Drawing.Size(51, 20)
        Me.lblhome.TabIndex = 4
        Me.lblhome.Text = "label1"
        '
        'lblstaff
        '
        Me.lblstaff.AutoSize = True
        Me.lblstaff.Location = New System.Drawing.Point(721, 36)
        Me.lblstaff.Name = "lblstaff"
        Me.lblstaff.Size = New System.Drawing.Size(57, 20)
        Me.lblstaff.TabIndex = 8
        Me.lblstaff.Text = "Label5"
        '
        'lbldeliveries
        '
        Me.lbldeliveries.AutoSize = True
        Me.lbldeliveries.Location = New System.Drawing.Point(545, 36)
        Me.lbldeliveries.Name = "lbldeliveries"
        Me.lbldeliveries.Size = New System.Drawing.Size(57, 20)
        Me.lbldeliveries.TabIndex = 7
        Me.lbldeliveries.Text = "Label4"
        '
        'lblorder
        '
        Me.lblorder.AutoSize = True
        Me.lblorder.Location = New System.Drawing.Point(351, 36)
        Me.lblorder.Name = "lblorder"
        Me.lblorder.Size = New System.Drawing.Size(57, 20)
        Me.lblorder.TabIndex = 6
        Me.lblorder.Text = "Label3"
        '
        'lblmenu
        '
        Me.lblmenu.AutoSize = True
        Me.lblmenu.Location = New System.Drawing.Point(161, 36)
        Me.lblmenu.Name = "lblmenu"
        Me.lblmenu.Size = New System.Drawing.Size(57, 20)
        Me.lblmenu.TabIndex = 5
        Me.lblmenu.Text = "Label2"
        '
        'lblserver
        '
        Me.lblserver.AutoSize = True
        Me.lblserver.Location = New System.Drawing.Point(299, 214)
        Me.lblserver.Name = "lblserver"
        Me.lblserver.Size = New System.Drawing.Size(57, 20)
        Me.lblserver.TabIndex = 10
        Me.lblserver.Text = "Label7"
        '
        'lblmeal
        '
        Me.lblmeal.AutoSize = True
        Me.lblmeal.Location = New System.Drawing.Point(333, 309)
        Me.lblmeal.Name = "lblmeal"
        Me.lblmeal.Size = New System.Drawing.Size(57, 20)
        Me.lblmeal.TabIndex = 11
        Me.lblmeal.Text = "Label8"
        '
        'lblprice
        '
        Me.lblprice.AutoSize = True
        Me.lblprice.Location = New System.Drawing.Point(333, 391)
        Me.lblprice.Name = "lblprice"
        Me.lblprice.Size = New System.Drawing.Size(57, 20)
        Me.lblprice.TabIndex = 12
        Me.lblprice.Text = "Label9"
        '
        'txtserver
        '
        Me.txtserver.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MENUITEMSBindingSource1, "SERVER", True))
        Me.txtserver.Location = New System.Drawing.Point(457, 214)
        Me.txtserver.Name = "txtserver"
        Me.txtserver.Size = New System.Drawing.Size(100, 26)
        Me.txtserver.TabIndex = 14
        '
        'MENUITEMSBindingSource
        '
        Me.MENUITEMSBindingSource.DataMember = "MENUITEMS"
        Me.MENUITEMSBindingSource.DataSource = Me.DELIVERIESDataSet
        '
        'DELIVERIESDataSet
        '
        Me.DELIVERIESDataSet.DataSetName = "DELIVERIESDataSet"
        Me.DELIVERIESDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'txtmeal
        '
        Me.txtmeal.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MENUITEMSBindingSource1, "MEAL", True))
        Me.txtmeal.Location = New System.Drawing.Point(457, 303)
        Me.txtmeal.Multiline = True
        Me.txtmeal.Name = "txtmeal"
        Me.txtmeal.Size = New System.Drawing.Size(100, 26)
        Me.txtmeal.TabIndex = 15
        '
        'txtprice
        '
        Me.txtprice.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.MENUITEMSBindingSource1, "PRICE", True))
        Me.txtprice.Location = New System.Drawing.Point(457, 385)
        Me.txtprice.Name = "txtprice"
        Me.txtprice.Size = New System.Drawing.Size(100, 26)
        Me.txtprice.TabIndex = 17
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.MEALDataGridViewTextBoxColumn, Me.PRICEDataGridViewTextBoxColumn, Me.SERVERDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.MENUITEMSBindingSource1
        Me.DataGridView1.Location = New System.Drawing.Point(85, 512)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(517, 72)
        Me.DataGridView1.TabIndex = 18
        '
        'MEALDataGridViewTextBoxColumn
        '
        Me.MEALDataGridViewTextBoxColumn.DataPropertyName = "MEAL"
        Me.MEALDataGridViewTextBoxColumn.HeaderText = "MEAL"
        Me.MEALDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.MEALDataGridViewTextBoxColumn.Name = "MEALDataGridViewTextBoxColumn"
        Me.MEALDataGridViewTextBoxColumn.Width = 150
        '
        'PRICEDataGridViewTextBoxColumn
        '
        Me.PRICEDataGridViewTextBoxColumn.DataPropertyName = "PRICE"
        Me.PRICEDataGridViewTextBoxColumn.HeaderText = "PRICE"
        Me.PRICEDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.PRICEDataGridViewTextBoxColumn.Name = "PRICEDataGridViewTextBoxColumn"
        Me.PRICEDataGridViewTextBoxColumn.Width = 150
        '
        'SERVERDataGridViewTextBoxColumn
        '
        Me.SERVERDataGridViewTextBoxColumn.DataPropertyName = "SERVER"
        Me.SERVERDataGridViewTextBoxColumn.HeaderText = "SERVER"
        Me.SERVERDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.SERVERDataGridViewTextBoxColumn.Name = "SERVERDataGridViewTextBoxColumn"
        Me.SERVERDataGridViewTextBoxColumn.Width = 150
        '
        'btnnext
        '
        Me.btnnext.Location = New System.Drawing.Point(640, 142)
        Me.btnnext.Name = "btnnext"
        Me.btnnext.Size = New System.Drawing.Size(139, 40)
        Me.btnnext.TabIndex = 19
        Me.btnnext.Text = "Button1"
        Me.btnnext.UseVisualStyleBackColor = True
        '
        'btnprevious
        '
        Me.btnprevious.Location = New System.Drawing.Point(640, 214)
        Me.btnprevious.Name = "btnprevious"
        Me.btnprevious.Size = New System.Drawing.Size(139, 38)
        Me.btnprevious.TabIndex = 20
        Me.btnprevious.Text = "Button2"
        Me.btnprevious.UseVisualStyleBackColor = True
        '
        'btnadd
        '
        Me.btnadd.Location = New System.Drawing.Point(640, 290)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(139, 39)
        Me.btnadd.TabIndex = 21
        Me.btnadd.Text = "Button3"
        Me.btnadd.UseVisualStyleBackColor = True
        '
        'btndelete
        '
        Me.btndelete.Location = New System.Drawing.Point(640, 375)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(139, 36)
        Me.btndelete.TabIndex = 22
        Me.btndelete.Text = "Button4"
        Me.btndelete.UseVisualStyleBackColor = True
        '
        'btnsave
        '
        Me.btnsave.Location = New System.Drawing.Point(640, 441)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(139, 41)
        Me.btnsave.TabIndex = 23
        Me.btnsave.Text = "Button5"
        Me.btnsave.UseVisualStyleBackColor = True
        '
        'lblother
        '
        Me.lblother.AutoSize = True
        Me.lblother.Location = New System.Drawing.Point(422, 152)
        Me.lblother.Name = "lblother"
        Me.lblother.Size = New System.Drawing.Size(57, 20)
        Me.lblother.TabIndex = 24
        Me.lblother.Text = "Label6"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.GripMargin = New System.Windows.Forms.Padding(2, 2, 0, 2)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(30, 169)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(128, 33)
        Me.MenuStrip1.TabIndex = 25
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'CToolStripMenuItem
        '
        Me.CToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BACKToolStripMenuItem, Me.VIEWORDERToolStripMenuItem})
        Me.CToolStripMenuItem.Name = "CToolStripMenuItem"
        Me.CToolStripMenuItem.Size = New System.Drawing.Size(120, 29)
        Me.CToolStripMenuItem.Text = "CLICK HERE"
        '
        'BACKToolStripMenuItem
        '
        Me.BACKToolStripMenuItem.Name = "BACKToolStripMenuItem"
        Me.BACKToolStripMenuItem.Size = New System.Drawing.Size(215, 34)
        Me.BACKToolStripMenuItem.Text = "BACK"
        '
        'VIEWORDERToolStripMenuItem
        '
        Me.VIEWORDERToolStripMenuItem.Name = "VIEWORDERToolStripMenuItem"
        Me.VIEWORDERToolStripMenuItem.Size = New System.Drawing.Size(215, 34)
        Me.VIEWORDERToolStripMenuItem.Text = "MAIN MENU"
        '
        'btview
        '
        Me.btview.Location = New System.Drawing.Point(360, 441)
        Me.btview.Name = "btview"
        Me.btview.Size = New System.Drawing.Size(147, 47)
        Me.btview.TabIndex = 26
        Me.btview.Text = "Button6"
        Me.btview.UseVisualStyleBackColor = True
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.FINAL_PROJECT.My.Resources.Resources.f1
        Me.PictureBox3.Location = New System.Drawing.Point(12, 263)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(261, 148)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox3.TabIndex = 3
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.FINAL_PROJECT.My.Resources.Resources.f10
        Me.PictureBox2.Location = New System.Drawing.Point(821, 270)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(275, 183)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 2
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FINAL_PROJECT.My.Resources.Resources.log6
        Me.PictureBox1.Location = New System.Drawing.Point(911, 11)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(185, 200)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'MENUITEMSTableAdapter
        '
        Me.MENUITEMSTableAdapter.ClearBeforeFill = True
        '
        'DELIVERIESDataSet1
        '
        Me.DELIVERIESDataSet1.DataSetName = "DELIVERIESDataSet1"
        Me.DELIVERIESDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MENUITEMSBindingSource1
        '
        Me.MENUITEMSBindingSource1.DataMember = "MENUITEMS"
        Me.MENUITEMSBindingSource1.DataSource = Me.DELIVERIESDataSet1
        '
        'MENUITEMSTableAdapter1
        '
        Me.MENUITEMSTableAdapter1.ClearBeforeFill = True
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FINAL_PROJECT.My.Resources.Resources.wp9888494_kfc_chicken_wallpapers
        Me.ClientSize = New System.Drawing.Size(1116, 596)
        Me.Controls.Add(Me.btview)
        Me.Controls.Add(Me.lblother)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.btnprevious)
        Me.Controls.Add(Me.btnnext)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.txtprice)
        Me.Controls.Add(Me.txtmeal)
        Me.Controls.Add(Me.txtserver)
        Me.Controls.Add(Me.lblprice)
        Me.Controls.Add(Me.lblmeal)
        Me.Controls.Add(Me.lblserver)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form6"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form6"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.MENUITEMSBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MENUITEMSBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblhome As Label
    Friend WithEvents lblstaff As Label
    Friend WithEvents lbldeliveries As Label
    Friend WithEvents lblorder As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents lblmenu As Label
    Friend WithEvents lblserver As Label
    Friend WithEvents lblmeal As Label
    Friend WithEvents lblprice As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnnext As Button
    Friend WithEvents btnprevious As Button
    Friend WithEvents btnadd As Button
    Friend WithEvents btndelete As Button
    Friend WithEvents btnsave As Button
    Friend WithEvents lblother As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents btview As Button
    Friend WithEvents CToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BACKToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VIEWORDERToolStripMenuItem As ToolStripMenuItem
    Public WithEvents txtserver As TextBox
    Public WithEvents txtmeal As TextBox
    Public WithEvents txtprice As TextBox
    Friend WithEvents DELIVERIESDataSet As DELIVERIESDataSet
    Friend WithEvents MENUITEMSBindingSource As BindingSource
    Friend WithEvents MENUITEMSTableAdapter As DELIVERIESDataSetTableAdapters.MENUITEMSTableAdapter
    Friend WithEvents MEALDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PRICEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SERVERDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DELIVERIESDataSet1 As DELIVERIESDataSet1
    Friend WithEvents MENUITEMSBindingSource1 As BindingSource
    Friend WithEvents MENUITEMSTableAdapter1 As DELIVERIESDataSet1TableAdapters.MENUITEMSTableAdapter
End Class
