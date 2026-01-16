<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CSPayment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CSPayment))
        Me.srchTextBox = New System.Windows.Forms.TextBox
        Me.userDataGridView = New System.Windows.Forms.DataGridView
        Me.Label3 = New System.Windows.Forms.Label
        Me.orDateTimePicker = New System.Windows.Forms.DateTimePicker
        Me.Label2 = New System.Windows.Forms.Label
        Me.orTextBox = New System.Windows.Forms.TextBox
        Me.changeLabel = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.totpayLabel = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.comLabel = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.orcLabel = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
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
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Button2 = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label9 = New System.Windows.Forms.Label
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        CType(Me.userDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'srchTextBox
        '
        Me.srchTextBox.Location = New System.Drawing.Point(12, 58)
        Me.srchTextBox.Name = "srchTextBox"
        Me.srchTextBox.Size = New System.Drawing.Size(376, 21)
        Me.srchTextBox.TabIndex = 6
        '
        'userDataGridView
        '
        Me.userDataGridView.AllowUserToAddRows = False
        Me.userDataGridView.AllowUserToDeleteRows = False
        Me.userDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.userDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders
        Me.userDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.userDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.userDataGridView.Location = New System.Drawing.Point(12, 89)
        Me.userDataGridView.Name = "userDataGridView"
        Me.userDataGridView.ReadOnly = True
        Me.userDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.userDataGridView.Size = New System.Drawing.Size(378, 213)
        Me.userDataGridView.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(440, 242)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 16)
        Me.Label3.TabIndex = 34
        Me.Label3.Text = "OR Date:"
        '
        'orDateTimePicker
        '
        Me.orDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.orDateTimePicker.Location = New System.Drawing.Point(504, 238)
        Me.orDateTimePicker.Name = "orDateTimePicker"
        Me.orDateTimePicker.Size = New System.Drawing.Size(158, 21)
        Me.orDateTimePicker.TabIndex = 33
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(424, 213)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 16)
        Me.Label2.TabIndex = 32
        Me.Label2.Text = "OR Number:"
        '
        'orTextBox
        '
        Me.orTextBox.Location = New System.Drawing.Point(504, 210)
        Me.orTextBox.Name = "orTextBox"
        Me.orTextBox.Size = New System.Drawing.Size(158, 21)
        Me.orTextBox.TabIndex = 31
        '
        'changeLabel
        '
        Me.changeLabel.AutoSize = True
        Me.changeLabel.ForeColor = System.Drawing.Color.Red
        Me.changeLabel.Location = New System.Drawing.Point(486, 305)
        Me.changeLabel.Name = "changeLabel"
        Me.changeLabel.Size = New System.Drawing.Size(29, 16)
        Me.changeLabel.TabIndex = 30
        Me.changeLabel.Text = "0.00"
        Me.changeLabel.Visible = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(424, 305)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(56, 16)
        Me.Label14.TabIndex = 29
        Me.Label14.Text = "Change:"
        Me.Label14.Visible = False
        '
        'totpayLabel
        '
        Me.totpayLabel.AutoSize = True
        Me.totpayLabel.ForeColor = System.Drawing.Color.Red
        Me.totpayLabel.Location = New System.Drawing.Point(504, 187)
        Me.totpayLabel.Name = "totpayLabel"
        Me.totpayLabel.Size = New System.Drawing.Size(12, 16)
        Me.totpayLabel.TabIndex = 27
        Me.totpayLabel.Text = "-"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(409, 187)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(89, 16)
        Me.Label12.TabIndex = 26
        Me.Label12.Text = "Total Payment:"
        '
        'comLabel
        '
        Me.comLabel.AutoSize = True
        Me.comLabel.ForeColor = System.Drawing.Color.Red
        Me.comLabel.Location = New System.Drawing.Point(94, 20)
        Me.comLabel.Name = "comLabel"
        Me.comLabel.Size = New System.Drawing.Size(29, 16)
        Me.comLabel.TabIndex = 42
        Me.comLabel.Text = "0.00"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(15, 20)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(73, 16)
        Me.Label18.TabIndex = 41
        Me.Label18.Text = "Commission:"
        '
        'orcLabel
        '
        Me.orcLabel.AutoSize = True
        Me.orcLabel.ForeColor = System.Drawing.Color.Red
        Me.orcLabel.Location = New System.Drawing.Point(94, 45)
        Me.orcLabel.Name = "orcLabel"
        Me.orcLabel.Size = New System.Drawing.Size(29, 16)
        Me.orcLabel.TabIndex = 40
        Me.orcLabel.Text = "0.00"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(51, 44)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(37, 16)
        Me.Label16.TabIndex = 39
        Me.Label16.Text = "ORC:"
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
        Me.GroupBox2.Location = New System.Drawing.Point(407, 67)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(418, 117)
        Me.GroupBox2.TabIndex = 46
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.comLabel)
        Me.GroupBox3.Controls.Add(Me.Label18)
        Me.GroupBox3.Controls.Add(Me.orcLabel)
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Location = New System.Drawing.Point(668, 193)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(157, 69)
        Me.GroupBox3.TabIndex = 47
        Me.GroupBox3.TabStop = False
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
        Me.Button2.Location = New System.Drawing.Point(807, 3)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(27, 28)
        Me.Button2.TabIndex = 76
        Me.Button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button2.UseVisualStyleBackColor = False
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
        Me.btnSave.Location = New System.Drawing.Point(527, 271)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(135, 31)
        Me.btnSave.TabIndex = 77
        Me.btnSave.Text = "Enter Payment"
        Me.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), System.Drawing.Image)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Location = New System.Drawing.Point(6, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(795, 28)
        Me.Panel1.TabIndex = 101
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Teal
        Me.Label9.Location = New System.Drawing.Point(304, 3)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(250, 19)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "SENIOR CITIZEN PLAN PAYMENTS"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Location = New System.Drawing.Point(12, 308)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.Size = New System.Drawing.Size(378, 29)
        Me.DataGridView1.TabIndex = 102
        Me.DataGridView1.Visible = False
        '
        'CSPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(837, 349)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.orDateTimePicker)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.orTextBox)
        Me.Controls.Add(Me.changeLabel)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.totpayLabel)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.srchTextBox)
        Me.Controls.Add(Me.userDataGridView)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "CSPayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Senior Citizen Registration Payment"
        CType(Me.userDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents srchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents userDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents orDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents orTextBox As System.Windows.Forms.TextBox
    Friend WithEvents changeLabel As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents totpayLabel As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents comLabel As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents orcLabel As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents idLabel As System.Windows.Forms.Label
    Friend WithEvents agLabel As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents colLabel As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents planLabel As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents nameLabel As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
End Class
