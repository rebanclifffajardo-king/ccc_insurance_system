<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CPayment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CPayment))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.casRadioButton = New System.Windows.Forms.RadioButton
        Me.colRadioButton = New System.Windows.Forms.RadioButton
        Me.userDataGridView = New System.Windows.Forms.DataGridView
        Me.srchTextBox = New System.Windows.Forms.TextBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.idLabel = New System.Windows.Forms.Label
        Me.agLabel = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.colLabel = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.planLabel = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.nameLabel = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.payDataGridView = New System.Windows.Forms.DataGridView
        Me.totalLabel = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.monthLabel = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.totpayLabel = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.changeLabel = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.orcLabel = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.comLabel = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.colfeeLabel = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.orTextBox = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.orDateTimePicker = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        Me.advCheckBox = New System.Windows.Forms.CheckBox
        Me.btnSave = New System.Windows.Forms.Button
        Me.Button2 = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label9 = New System.Windows.Forms.Label
        Me.Button3 = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        CType(Me.userDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.payDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.casRadioButton)
        Me.GroupBox1.Controls.Add(Me.colRadioButton)
        Me.GroupBox1.Location = New System.Drawing.Point(409, 173)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(265, 51)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Type of Payment"
        '
        'casRadioButton
        '
        Me.casRadioButton.AutoSize = True
        Me.casRadioButton.Location = New System.Drawing.Point(43, 20)
        Me.casRadioButton.Name = "casRadioButton"
        Me.casRadioButton.Size = New System.Drawing.Size(66, 20)
        Me.casRadioButton.TabIndex = 3
        Me.casRadioButton.Text = "Cashier"
        Me.casRadioButton.UseVisualStyleBackColor = True
        '
        'colRadioButton
        '
        Me.colRadioButton.AutoSize = True
        Me.colRadioButton.Location = New System.Drawing.Point(169, 20)
        Me.colRadioButton.Name = "colRadioButton"
        Me.colRadioButton.Size = New System.Drawing.Size(74, 20)
        Me.colRadioButton.TabIndex = 2
        Me.colRadioButton.Text = "Collector"
        Me.colRadioButton.UseVisualStyleBackColor = True
        '
        'userDataGridView
        '
        Me.userDataGridView.AllowUserToAddRows = False
        Me.userDataGridView.AllowUserToDeleteRows = False
        Me.userDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.userDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders
        Me.userDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.userDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.userDataGridView.Location = New System.Drawing.Point(25, 83)
        Me.userDataGridView.Name = "userDataGridView"
        Me.userDataGridView.ReadOnly = True
        Me.userDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.userDataGridView.Size = New System.Drawing.Size(378, 299)
        Me.userDataGridView.TabIndex = 3
        '
        'srchTextBox
        '
        Me.srchTextBox.Location = New System.Drawing.Point(27, 50)
        Me.srchTextBox.Name = "srchTextBox"
        Me.srchTextBox.Size = New System.Drawing.Size(376, 21)
        Me.srchTextBox.TabIndex = 4
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.idLabel)
        Me.GroupBox2.Controls.Add(Me.agLabel)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.colLabel)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.planLabel)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.nameLabel)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Location = New System.Drawing.Point(409, 50)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(265, 117)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "User Details"
        '
        'idLabel
        '
        Me.idLabel.AutoSize = True
        Me.idLabel.ForeColor = System.Drawing.Color.Red
        Me.idLabel.Location = New System.Drawing.Point(78, 15)
        Me.idLabel.Name = "idLabel"
        Me.idLabel.Size = New System.Drawing.Size(12, 16)
        Me.idLabel.TabIndex = 8
        Me.idLabel.Text = "-"
        Me.idLabel.Visible = False
        '
        'agLabel
        '
        Me.agLabel.AutoSize = True
        Me.agLabel.ForeColor = System.Drawing.Color.Red
        Me.agLabel.Location = New System.Drawing.Point(79, 98)
        Me.agLabel.Name = "agLabel"
        Me.agLabel.Size = New System.Drawing.Size(12, 16)
        Me.agLabel.TabIndex = 7
        Me.agLabel.Text = "-"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(15, 98)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(43, 16)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Agent:"
        '
        'colLabel
        '
        Me.colLabel.AutoSize = True
        Me.colLabel.ForeColor = System.Drawing.Color.Red
        Me.colLabel.Location = New System.Drawing.Point(78, 79)
        Me.colLabel.Name = "colLabel"
        Me.colLabel.Size = New System.Drawing.Size(12, 16)
        Me.colLabel.TabIndex = 5
        Me.colLabel.Text = "-"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(14, 79)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(59, 16)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Collector:"
        '
        'planLabel
        '
        Me.planLabel.AutoSize = True
        Me.planLabel.ForeColor = System.Drawing.Color.Red
        Me.planLabel.Location = New System.Drawing.Point(79, 54)
        Me.planLabel.Name = "planLabel"
        Me.planLabel.Size = New System.Drawing.Size(12, 16)
        Me.planLabel.TabIndex = 3
        Me.planLabel.Text = "-"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 16)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Plan Type:"
        '
        'nameLabel
        '
        Me.nameLabel.AutoSize = True
        Me.nameLabel.ForeColor = System.Drawing.Color.Red
        Me.nameLabel.Location = New System.Drawing.Point(79, 31)
        Me.nameLabel.Name = "nameLabel"
        Me.nameLabel.Size = New System.Drawing.Size(12, 16)
        Me.nameLabel.TabIndex = 1
        Me.nameLabel.Text = "-"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Name:"
        '
        'payDataGridView
        '
        Me.payDataGridView.AllowUserToAddRows = False
        Me.payDataGridView.AllowUserToDeleteRows = False
        Me.payDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.payDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.payDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.payDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        Me.payDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.payDataGridView.Location = New System.Drawing.Point(695, 65)
        Me.payDataGridView.Name = "payDataGridView"
        Me.payDataGridView.ReadOnly = True
        Me.payDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.payDataGridView.Size = New System.Drawing.Size(336, 289)
        Me.payDataGridView.TabIndex = 5
        '
        'totalLabel
        '
        Me.totalLabel.AutoSize = True
        Me.totalLabel.ForeColor = System.Drawing.Color.Red
        Me.totalLabel.Location = New System.Drawing.Point(775, 363)
        Me.totalLabel.Name = "totalLabel"
        Me.totalLabel.Size = New System.Drawing.Size(29, 16)
        Me.totalLabel.TabIndex = 7
        Me.totalLabel.Text = "0.00"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(730, 363)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(37, 16)
        Me.Label8.TabIndex = 6
        Me.Label8.Text = "Total:"
        '
        'monthLabel
        '
        Me.monthLabel.AutoSize = True
        Me.monthLabel.ForeColor = System.Drawing.Color.Red
        Me.monthLabel.Location = New System.Drawing.Point(513, 236)
        Me.monthLabel.Name = "monthLabel"
        Me.monthLabel.Size = New System.Drawing.Size(12, 16)
        Me.monthLabel.TabIndex = 7
        Me.monthLabel.Text = "-"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(454, 236)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(47, 16)
        Me.Label10.TabIndex = 6
        Me.Label10.Text = "Month:"
        '
        'totpayLabel
        '
        Me.totpayLabel.AutoSize = True
        Me.totpayLabel.ForeColor = System.Drawing.Color.Red
        Me.totpayLabel.Location = New System.Drawing.Point(513, 261)
        Me.totpayLabel.Name = "totpayLabel"
        Me.totpayLabel.Size = New System.Drawing.Size(12, 16)
        Me.totpayLabel.TabIndex = 9
        Me.totpayLabel.Text = "-"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(418, 261)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(89, 16)
        Me.Label12.TabIndex = 8
        Me.Label12.Text = "Total Payment:"
        '
        'changeLabel
        '
        Me.changeLabel.AutoSize = True
        Me.changeLabel.ForeColor = System.Drawing.Color.Red
        Me.changeLabel.Location = New System.Drawing.Point(578, 414)
        Me.changeLabel.Name = "changeLabel"
        Me.changeLabel.Size = New System.Drawing.Size(29, 16)
        Me.changeLabel.TabIndex = 12
        Me.changeLabel.Text = "0.00"
        Me.changeLabel.Visible = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(510, 414)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(56, 16)
        Me.Label14.TabIndex = 11
        Me.Label14.Text = "Change:"
        Me.Label14.Visible = False
        '
        'orcLabel
        '
        Me.orcLabel.AutoSize = True
        Me.orcLabel.ForeColor = System.Drawing.Color.Red
        Me.orcLabel.Location = New System.Drawing.Point(774, 411)
        Me.orcLabel.Name = "orcLabel"
        Me.orcLabel.Size = New System.Drawing.Size(29, 16)
        Me.orcLabel.TabIndex = 14
        Me.orcLabel.Text = "0.00"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(731, 410)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(37, 16)
        Me.Label16.TabIndex = 13
        Me.Label16.Text = "ORC:"
        '
        'comLabel
        '
        Me.comLabel.AutoSize = True
        Me.comLabel.ForeColor = System.Drawing.Color.Red
        Me.comLabel.Location = New System.Drawing.Point(774, 386)
        Me.comLabel.Name = "comLabel"
        Me.comLabel.Size = New System.Drawing.Size(29, 16)
        Me.comLabel.TabIndex = 16
        Me.comLabel.Text = "0.00"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(695, 386)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(73, 16)
        Me.Label18.TabIndex = 15
        Me.Label18.Text = "Commission:"
        '
        'colfeeLabel
        '
        Me.colfeeLabel.AutoSize = True
        Me.colfeeLabel.ForeColor = System.Drawing.Color.Red
        Me.colfeeLabel.Location = New System.Drawing.Point(774, 434)
        Me.colfeeLabel.Name = "colfeeLabel"
        Me.colfeeLabel.Size = New System.Drawing.Size(29, 16)
        Me.colfeeLabel.TabIndex = 18
        Me.colfeeLabel.Text = "0.00"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(681, 434)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(87, 16)
        Me.Label20.TabIndex = 17
        Me.Label20.Text = "Collector's Fee:"
        '
        'orTextBox
        '
        Me.orTextBox.Location = New System.Drawing.Point(513, 284)
        Me.orTextBox.Name = "orTextBox"
        Me.orTextBox.Size = New System.Drawing.Size(158, 21)
        Me.orTextBox.TabIndex = 19
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(433, 287)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 16)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "OR Number:"
        '
        'orDateTimePicker
        '
        Me.orDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.orDateTimePicker.Location = New System.Drawing.Point(513, 312)
        Me.orDateTimePicker.Name = "orDateTimePicker"
        Me.orDateTimePicker.Size = New System.Drawing.Size(158, 21)
        Me.orDateTimePicker.TabIndex = 21
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(449, 316)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 16)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "OR Date:"
        '
        'advCheckBox
        '
        Me.advCheckBox.AutoSize = True
        Me.advCheckBox.Location = New System.Drawing.Point(476, 348)
        Me.advCheckBox.Name = "advCheckBox"
        Me.advCheckBox.Size = New System.Drawing.Size(126, 20)
        Me.advCheckBox.TabIndex = 23
        Me.advCheckBox.Text = "Multiple Payments"
        Me.advCheckBox.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.Control
        Me.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(452, 379)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(189, 31)
        Me.btnSave.TabIndex = 75
        Me.btnSave.Text = "Enter Payment"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.SystemColors.Control
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Red
        Me.Button2.Image = CType(resources.GetObject("Button2.Image"), System.Drawing.Image)
        Me.Button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button2.Location = New System.Drawing.Point(1032, 4)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(27, 28)
        Me.Button2.TabIndex = 76
        Me.Button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), System.Drawing.Image)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Location = New System.Drawing.Point(4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1022, 28)
        Me.Panel1.TabIndex = 100
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Teal
        Me.Label9.Location = New System.Drawing.Point(444, 3)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(205, 19)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "REGULAR PLAN PAYMENTS"
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.Control
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button3.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Red
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button3.Location = New System.Drawing.Point(882, 358)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(150, 22)
        Me.Button3.TabIndex = 104
        Me.Button3.Text = "Delete this Payment"
        Me.Button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button3.UseVisualStyleBackColor = False
        '
        'CPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1063, 489)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.advCheckBox)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.orDateTimePicker)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.orTextBox)
        Me.Controls.Add(Me.colfeeLabel)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.comLabel)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.orcLabel)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.changeLabel)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.totpayLabel)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.monthLabel)
        Me.Controls.Add(Me.totalLabel)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.payDataGridView)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.srchTextBox)
        Me.Controls.Add(Me.userDataGridView)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "CPayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payment"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.userDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.payDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents userDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents srchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents colLabel As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents planLabel As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents payDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents nameLabel As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents totalLabel As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents monthLabel As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents totpayLabel As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents changeLabel As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents orcLabel As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents comLabel As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents colfeeLabel As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents orTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents orDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents agLabel As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents idLabel As System.Windows.Forms.Label
    Friend WithEvents advCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents casRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents colRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents Button3 As System.Windows.Forms.Button
End Class
