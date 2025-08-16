<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form4
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblmenu = New System.Windows.Forms.Label()
        Me.lblhome = New System.Windows.Forms.Label()
        Me.lblorder = New System.Windows.Forms.Label()
        Me.lbldeliveries = New System.Windows.Forms.Label()
        Me.lblstaff = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DELIVERERDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LOCATIONDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TIMEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DELIVERIESBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DELIVERIESDataSet = New FINAL_PROJECT.DELIVERIESDataSet()
        Me.MenuStrip2 = New System.Windows.Forms.MenuStrip()
        Me.ClickHereToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CANCELORDERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.REROUTEORDERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lbllocation = New System.Windows.Forms.Label()
        Me.lbltime = New System.Windows.Forms.Label()
        Me.lbladress = New System.Windows.Forms.Label()
        Me.lblbeliverer = New System.Windows.Forms.Label()
        Me.txtdeliverer = New System.Windows.Forms.TextBox()
        Me.txtadress = New System.Windows.Forms.TextBox()
        Me.txtlocation = New System.Windows.Forms.TextBox()
        Me.txtime = New System.Windows.Forms.TextBox()
        Me.btnnext = New System.Windows.Forms.Button()
        Me.btnprevious = New System.Windows.Forms.Button()
        Me.btndone = New System.Windows.Forms.Button()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.DELIVERIESTableAdapter = New FINAL_PROJECT.DELIVERIESDataSetTableAdapters.DELIVERIESTableAdapter()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip2.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblmenu)
        Me.Panel1.Controls.Add(Me.lblhome)
        Me.Panel1.Controls.Add(Me.lblorder)
        Me.Panel1.Controls.Add(Me.lbldeliveries)
        Me.Panel1.Controls.Add(Me.lblstaff)
        Me.Panel1.Location = New System.Drawing.Point(12, 21)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(720, 84)
        Me.Panel1.TabIndex = 0
        '
        'lblmenu
        '
        Me.lblmenu.AutoSize = True
        Me.lblmenu.Location = New System.Drawing.Point(148, 31)
        Me.lblmenu.Name = "lblmenu"
        Me.lblmenu.Size = New System.Drawing.Size(57, 20)
        Me.lblmenu.TabIndex = 7
        Me.lblmenu.Text = "Label1"
        '
        'lblhome
        '
        Me.lblhome.AutoSize = True
        Me.lblhome.Location = New System.Drawing.Point(19, 31)
        Me.lblhome.Name = "lblhome"
        Me.lblhome.Size = New System.Drawing.Size(57, 20)
        Me.lblhome.TabIndex = 2
        Me.lblhome.Text = "Label1"
        '
        'lblorder
        '
        Me.lblorder.AutoSize = True
        Me.lblorder.Location = New System.Drawing.Point(291, 31)
        Me.lblorder.Name = "lblorder"
        Me.lblorder.Size = New System.Drawing.Size(57, 20)
        Me.lblorder.TabIndex = 4
        Me.lblorder.Text = "Label3"
        '
        'lbldeliveries
        '
        Me.lbldeliveries.AutoSize = True
        Me.lbldeliveries.Location = New System.Drawing.Point(436, 31)
        Me.lbldeliveries.Name = "lbldeliveries"
        Me.lbldeliveries.Size = New System.Drawing.Size(57, 20)
        Me.lbldeliveries.TabIndex = 5
        Me.lbldeliveries.Text = "Label4"
        '
        'lblstaff
        '
        Me.lblstaff.AutoSize = True
        Me.lblstaff.Location = New System.Drawing.Point(596, 31)
        Me.lblstaff.Name = "lblstaff"
        Me.lblstaff.Size = New System.Drawing.Size(57, 20)
        Me.lblstaff.TabIndex = 6
        Me.lblstaff.Text = "Label5"
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.DELIVERERDataGridViewTextBoxColumn, Me.LOCATIONDataGridViewTextBoxColumn, Me.TIMEDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.DELIVERIESBindingSource
        Me.DataGridView1.Location = New System.Drawing.Point(58, 504)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.Size = New System.Drawing.Size(600, 74)
        Me.DataGridView1.TabIndex = 16
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "ID"
        Me.IDDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.Width = 150
        '
        'DELIVERERDataGridViewTextBoxColumn
        '
        Me.DELIVERERDataGridViewTextBoxColumn.DataPropertyName = "DELIVERER"
        Me.DELIVERERDataGridViewTextBoxColumn.HeaderText = "DELIVERER"
        Me.DELIVERERDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.DELIVERERDataGridViewTextBoxColumn.Name = "DELIVERERDataGridViewTextBoxColumn"
        Me.DELIVERERDataGridViewTextBoxColumn.Width = 150
        '
        'LOCATIONDataGridViewTextBoxColumn
        '
        Me.LOCATIONDataGridViewTextBoxColumn.DataPropertyName = "LOCATION"
        Me.LOCATIONDataGridViewTextBoxColumn.HeaderText = "LOCATION"
        Me.LOCATIONDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.LOCATIONDataGridViewTextBoxColumn.Name = "LOCATIONDataGridViewTextBoxColumn"
        Me.LOCATIONDataGridViewTextBoxColumn.Width = 150
        '
        'TIMEDataGridViewTextBoxColumn
        '
        Me.TIMEDataGridViewTextBoxColumn.DataPropertyName = "TIME"
        Me.TIMEDataGridViewTextBoxColumn.HeaderText = "TIME"
        Me.TIMEDataGridViewTextBoxColumn.MinimumWidth = 8
        Me.TIMEDataGridViewTextBoxColumn.Name = "TIMEDataGridViewTextBoxColumn"
        Me.TIMEDataGridViewTextBoxColumn.Width = 150
        '
        'DELIVERIESBindingSource
        '
        Me.DELIVERIESBindingSource.DataMember = "DELIVERIES"
        Me.DELIVERIESBindingSource.DataSource = Me.DELIVERIESDataSet
        '
        'DELIVERIESDataSet
        '
        Me.DELIVERIESDataSet.DataSetName = "DELIVERIESDataSet"
        Me.DELIVERIESDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MenuStrip2
        '
        Me.MenuStrip2.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip2.GripMargin = New System.Windows.Forms.Padding(2, 2, 0, 2)
        Me.MenuStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible
        Me.MenuStrip2.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClickHereToolStripMenuItem})
        Me.MenuStrip2.Location = New System.Drawing.Point(9, 133)
        Me.MenuStrip2.Name = "MenuStrip2"
        Me.MenuStrip2.Size = New System.Drawing.Size(255, 36)
        Me.MenuStrip2.TabIndex = 18
        Me.MenuStrip2.Text = "MenuStrip2"
        '
        'ClickHereToolStripMenuItem
        '
        Me.ClickHereToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CANCELORDERToolStripMenuItem, Me.REROUTEORDERToolStripMenuItem})
        Me.ClickHereToolStripMenuItem.Name = "ClickHereToolStripMenuItem"
        Me.ClickHereToolStripMenuItem.Size = New System.Drawing.Size(239, 32)
        Me.ClickHereToolStripMenuItem.Text = " CLICK HERE TO RE-ROUTE"
        '
        'CANCELORDERToolStripMenuItem
        '
        Me.CANCELORDERToolStripMenuItem.Name = "CANCELORDERToolStripMenuItem"
        Me.CANCELORDERToolStripMenuItem.Size = New System.Drawing.Size(259, 34)
        Me.CANCELORDERToolStripMenuItem.Text = "CANCEL DELIVERY"
        '
        'REROUTEORDERToolStripMenuItem
        '
        Me.REROUTEORDERToolStripMenuItem.Name = "REROUTEORDERToolStripMenuItem"
        Me.REROUTEORDERToolStripMenuItem.Size = New System.Drawing.Size(259, 34)
        Me.REROUTEORDERToolStripMenuItem.Text = "REROUTE  ORDER"
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.FINAL_PROJECT.My.Resources.Resources.f15
        Me.PictureBox3.Location = New System.Drawing.Point(11, 210)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(206, 244)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox3.TabIndex = 14
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.FINAL_PROJECT.My.Resources.Resources.f17
        Me.PictureBox2.Location = New System.Drawing.Point(695, 395)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(275, 183)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox2.TabIndex = 13
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.FINAL_PROJECT.My.Resources.Resources.logo2
        Me.PictureBox1.Location = New System.Drawing.Point(823, 9)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(179, 168)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'lbllocation
        '
        Me.lbllocation.AutoSize = True
        Me.lbllocation.Location = New System.Drawing.Point(271, 361)
        Me.lbllocation.Name = "lbllocation"
        Me.lbllocation.Size = New System.Drawing.Size(57, 20)
        Me.lbllocation.TabIndex = 9
        Me.lbllocation.Text = "Label8"
        '
        'lbltime
        '
        Me.lbltime.AutoSize = True
        Me.lbltime.Location = New System.Drawing.Point(271, 450)
        Me.lbltime.Name = "lbltime"
        Me.lbltime.Size = New System.Drawing.Size(57, 20)
        Me.lbltime.TabIndex = 10
        Me.lbltime.Text = "Label9"
        '
        'lbladress
        '
        Me.lbladress.AutoSize = True
        Me.lbladress.Location = New System.Drawing.Point(271, 274)
        Me.lbladress.Name = "lbladress"
        Me.lbladress.Size = New System.Drawing.Size(57, 20)
        Me.lbladress.TabIndex = 8
        Me.lbladress.Text = "Label7"
        '
        'lblbeliverer
        '
        Me.lblbeliverer.AutoSize = True
        Me.lblbeliverer.Location = New System.Drawing.Point(241, 184)
        Me.lblbeliverer.Name = "lblbeliverer"
        Me.lblbeliverer.Size = New System.Drawing.Size(57, 20)
        Me.lblbeliverer.TabIndex = 7
        Me.lblbeliverer.Text = "Label6"
        '
        'txtdeliverer
        '
        Me.txtdeliverer.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DELIVERIESBindingSource, "DELIVERER", True))
        Me.txtdeliverer.Location = New System.Drawing.Point(418, 178)
        Me.txtdeliverer.Name = "txtdeliverer"
        Me.txtdeliverer.Size = New System.Drawing.Size(100, 26)
        Me.txtdeliverer.TabIndex = 11
        '
        'txtadress
        '
        Me.txtadress.Location = New System.Drawing.Point(405, 271)
        Me.txtadress.Name = "txtadress"
        Me.txtadress.Size = New System.Drawing.Size(100, 26)
        Me.txtadress.TabIndex = 12
        '
        'txtlocation
        '
        Me.txtlocation.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DELIVERIESBindingSource, "LOCATION", True))
        Me.txtlocation.Location = New System.Drawing.Point(405, 361)
        Me.txtlocation.Name = "txtlocation"
        Me.txtlocation.Size = New System.Drawing.Size(100, 26)
        Me.txtlocation.TabIndex = 13
        '
        'txtime
        '
        Me.txtime.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DELIVERIESBindingSource, "TIME", True))
        Me.txtime.Location = New System.Drawing.Point(405, 447)
        Me.txtime.Name = "txtime"
        Me.txtime.Size = New System.Drawing.Size(100, 26)
        Me.txtime.TabIndex = 14
        '
        'btnnext
        '
        Me.btnnext.Location = New System.Drawing.Point(584, 161)
        Me.btnnext.Name = "btnnext"
        Me.btnnext.Size = New System.Drawing.Size(177, 54)
        Me.btnnext.TabIndex = 19
        Me.btnnext.Text = "Button1"
        Me.btnnext.UseVisualStyleBackColor = True
        '
        'btnprevious
        '
        Me.btnprevious.Location = New System.Drawing.Point(584, 246)
        Me.btnprevious.Name = "btnprevious"
        Me.btnprevious.Size = New System.Drawing.Size(177, 54)
        Me.btnprevious.TabIndex = 20
        Me.btnprevious.Text = "Button2"
        Me.btnprevious.UseVisualStyleBackColor = True
        '
        'btndone
        '
        Me.btndone.Location = New System.Drawing.Point(584, 327)
        Me.btndone.Name = "btndone"
        Me.btndone.Size = New System.Drawing.Size(177, 54)
        Me.btndone.TabIndex = 21
        Me.btndone.Text = "Button3"
        Me.btndone.UseVisualStyleBackColor = True
        '
        'btnclose
        '
        Me.btnclose.Location = New System.Drawing.Point(812, 246)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(158, 54)
        Me.btnclose.TabIndex = 22
        Me.btnclose.Text = "Button1"
        Me.btnclose.UseVisualStyleBackColor = True
        '
        'DELIVERIESTableAdapter
        '
        Me.DELIVERIESTableAdapter.ClearBeforeFill = True
        '
        'Timer1
        '
        Me.Timer1.Interval = 10
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FINAL_PROJECT.My.Resources.Resources.wp9888494_kfc_chicken_wallpapers1
        Me.ClientSize = New System.Drawing.Size(1030, 590)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btndone)
        Me.Controls.Add(Me.btnprevious)
        Me.Controls.Add(Me.btnnext)
        Me.Controls.Add(Me.txtime)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.lbltime)
        Me.Controls.Add(Me.txtlocation)
        Me.Controls.Add(Me.txtadress)
        Me.Controls.Add(Me.lbllocation)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.lbladress)
        Me.Controls.Add(Me.txtdeliverer)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.lblbeliverer)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Form4"
        Me.Text = "Form4"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DELIVERIESDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip2.ResumeLayout(False)
        Me.MenuStrip2.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblhome As Label
    Friend WithEvents lblorder As Label
    Friend WithEvents lbldeliveries As Label
    Friend WithEvents lblstaff As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lblmenu As Label
    Friend WithEvents MenuStrip2 As MenuStrip
    Friend WithEvents ClickHereToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CANCELORDERToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents REROUTEORDERToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lbllocation As Label
    Friend WithEvents lbltime As Label
    Friend WithEvents lbladress As Label
    Friend WithEvents lblbeliverer As Label
    Friend WithEvents txtdeliverer As TextBox
    Friend WithEvents txtadress As TextBox
    Friend WithEvents txtlocation As TextBox
    Friend WithEvents txtime As TextBox
    Friend WithEvents btnnext As Button
    Friend WithEvents btnprevious As Button
    Friend WithEvents btndone As Button
    Friend WithEvents btnclose As Button
    Friend WithEvents DELIVERIESDataSet As DELIVERIESDataSet
    Friend WithEvents DELIVERIESBindingSource As BindingSource
    Friend WithEvents DELIVERIESTableAdapter As DELIVERIESDataSetTableAdapters.DELIVERIESTableAdapter
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DELIVERERDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LOCATIONDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TIMEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Timer1 As Timer
End Class
