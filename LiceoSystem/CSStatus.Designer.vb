<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CSStatus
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CSStatus))
        Me.srchTextBox = New System.Windows.Forms.TextBox
        Me.userDataGridView = New System.Windows.Forms.DataGridView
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
        Me.Label35 = New System.Windows.Forms.Label
        Me.cmbcluster = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.cmbStat = New System.Windows.Forms.ComboBox
        Me.btnPrint = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label9 = New System.Windows.Forms.Label
        Me.Button4 = New System.Windows.Forms.Button
        Me.Button3 = New System.Windows.Forms.Button
        Me.lbldate = New System.Windows.Forms.Label
        Me.dtDate = New System.Windows.Forms.DateTimePicker
        CType(Me.userDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'srchTextBox
        '
        Me.srchTextBox.Location = New System.Drawing.Point(14, 34)
        Me.srchTextBox.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.srchTextBox.Name = "srchTextBox"
        Me.srchTextBox.Size = New System.Drawing.Size(438, 21)
        Me.srchTextBox.TabIndex = 8
        '
        'userDataGridView
        '
        Me.userDataGridView.AllowUserToAddRows = False
        Me.userDataGridView.AllowUserToDeleteRows = False
        Me.userDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.userDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllHeaders
        Me.userDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.userDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.userDataGridView.Location = New System.Drawing.Point(14, 72)
        Me.userDataGridView.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.userDataGridView.Name = "userDataGridView"
        Me.userDataGridView.ReadOnly = True
        Me.userDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.userDataGridView.Size = New System.Drawing.Size(441, 224)
        Me.userDataGridView.TabIndex = 7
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
        Me.GroupBox2.Location = New System.Drawing.Point(461, 34)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(341, 117)
        Me.GroupBox2.TabIndex = 47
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
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.Location = New System.Drawing.Point(476, 169)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(52, 17)
        Me.Label35.TabIndex = 99
        Me.Label35.Text = "Cluster:"
        '
        'cmbcluster
        '
        Me.cmbcluster.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbcluster.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbcluster.FormattingEnabled = True
        Me.cmbcluster.Location = New System.Drawing.Point(558, 166)
        Me.cmbcluster.Name = "cmbcluster"
        Me.cmbcluster.Size = New System.Drawing.Size(214, 25)
        Me.cmbcluster.TabIndex = 98
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(508, 201)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 17)
        Me.Label2.TabIndex = 102
        Me.Label2.Text = "Status:"
        '
        'cmbStat
        '
        Me.cmbStat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStat.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbStat.FormattingEnabled = True
        Me.cmbStat.Items.AddRange(New Object() {"active", "deceased"})
        Me.cmbStat.Location = New System.Drawing.Point(558, 198)
        Me.cmbStat.Name = "cmbStat"
        Me.cmbStat.Size = New System.Drawing.Size(214, 25)
        Me.cmbStat.TabIndex = 101
        '
        'btnPrint
        '
        Me.btnPrint.BackColor = System.Drawing.Color.Transparent
        Me.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnPrint.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.Color.DarkCyan
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.Location = New System.Drawing.Point(777, 167)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(27, 24)
        Me.btnPrint.TabIndex = 107
        Me.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), System.Drawing.Image)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Location = New System.Drawing.Point(5, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(775, 28)
        Me.Panel1.TabIndex = 106
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Teal
        Me.Label9.Location = New System.Drawing.Point(277, 3)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(222, 19)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "SENIOR CITIZEN PLAN STATUS"
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.SystemColors.Control
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.Button4.Image = CType(resources.GetObject("Button4.Image"), System.Drawing.Image)
        Me.Button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button4.Location = New System.Drawing.Point(715, 278)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(87, 27)
        Me.Button4.TabIndex = 105
        Me.Button4.Text = "Save Agent"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.Control
        Me.Button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Red
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button3.Location = New System.Drawing.Point(786, 3)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(27, 28)
        Me.Button3.TabIndex = 104
        Me.Button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button3.UseVisualStyleBackColor = False
        '
        'lbldate
        '
        Me.lbldate.AutoSize = True
        Me.lbldate.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldate.Location = New System.Drawing.Point(461, 229)
        Me.lbldate.Name = "lbldate"
        Me.lbldate.Size = New System.Drawing.Size(96, 17)
        Me.lbldate.TabIndex = 109
        Me.lbldate.Text = "Date of Death:"
        Me.lbldate.Visible = False
        '
        'dtDate
        '
        Me.dtDate.CustomFormat = "MM/yyyy"
        Me.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtDate.Location = New System.Drawing.Point(558, 229)
        Me.dtDate.Name = "dtDate"
        Me.dtDate.Size = New System.Drawing.Size(214, 21)
        Me.dtDate.TabIndex = 108
        Me.dtDate.Visible = False
        '
        'CSStatus
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(817, 313)
        Me.Controls.Add(Me.lbldate)
        Me.Controls.Add(Me.dtDate)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmbStat)
        Me.Controls.Add(Me.Label35)
        Me.Controls.Add(Me.cmbcluster)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.srchTextBox)
        Me.Controls.Add(Me.userDataGridView)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "CSStatus"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Status"
        CType(Me.userDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents srchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents userDataGridView As System.Windows.Forms.DataGridView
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
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents cmbcluster As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbStat As System.Windows.Forms.ComboBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents lbldate As System.Windows.Forms.Label
    Friend WithEvents dtDate As System.Windows.Forms.DateTimePicker
End Class
