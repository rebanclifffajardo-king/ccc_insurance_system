<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CColFeevb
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CColFeevb))
        Me.Label31 = New System.Windows.Forms.Label
        Me.refcmb = New System.Windows.Forms.ComboBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.RadioButton3 = New System.Windows.Forms.RadioButton
        Me.RadioButton2 = New System.Windows.Forms.RadioButton
        Me.RadioButton1 = New System.Windows.Forms.RadioButton
        Me.selLabel = New System.Windows.Forms.Label
        Me.yearDateTimePicker = New System.Windows.Forms.DateTimePicker
        Me.monthDateTimePicker = New System.Windows.Forms.DateTimePicker
        Me.dayDateTimePicker = New System.Windows.Forms.DateTimePicker
        Me.btnClose = New System.Windows.Forms.Button
        Me.btnPrint = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label9 = New System.Windows.Forms.Label
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(128, 101)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(67, 17)
        Me.Label31.TabIndex = 95
        Me.Label31.Text = "Collector:"
        '
        'refcmb
        '
        Me.refcmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.refcmb.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.refcmb.FormattingEnabled = True
        Me.refcmb.Location = New System.Drawing.Point(201, 98)
        Me.refcmb.Name = "refcmb"
        Me.refcmb.Size = New System.Drawing.Size(203, 25)
        Me.refcmb.TabIndex = 94
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadioButton3)
        Me.GroupBox1.Controls.Add(Me.RadioButton2)
        Me.GroupBox1.Controls.Add(Me.RadioButton1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 50)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(106, 110)
        Me.GroupBox1.TabIndex = 96
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Generate By"
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Location = New System.Drawing.Point(19, 72)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(59, 20)
        Me.RadioButton3.TabIndex = 2
        Me.RadioButton3.TabStop = True
        Me.RadioButton3.Text = "Yearly"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        'RadioButton2
        '
        Me.RadioButton2.AutoSize = True
        Me.RadioButton2.Location = New System.Drawing.Point(19, 46)
        Me.RadioButton2.Name = "RadioButton2"
        Me.RadioButton2.Size = New System.Drawing.Size(70, 20)
        Me.RadioButton2.TabIndex = 1
        Me.RadioButton2.TabStop = True
        Me.RadioButton2.Text = "Monthly"
        Me.RadioButton2.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Location = New System.Drawing.Point(19, 20)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(52, 20)
        Me.RadioButton1.TabIndex = 0
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "Daily"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'selLabel
        '
        Me.selLabel.AutoSize = True
        Me.selLabel.Location = New System.Drawing.Point(124, 67)
        Me.selLabel.Name = "selLabel"
        Me.selLabel.Size = New System.Drawing.Size(74, 16)
        Me.selLabel.TabIndex = 11
        Me.selLabel.Text = "Select Date:"
        '
        'yearDateTimePicker
        '
        Me.yearDateTimePicker.CustomFormat = "yyyy"
        Me.yearDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.yearDateTimePicker.Location = New System.Drawing.Point(204, 67)
        Me.yearDateTimePicker.Name = "yearDateTimePicker"
        Me.yearDateTimePicker.Size = New System.Drawing.Size(200, 21)
        Me.yearDateTimePicker.TabIndex = 10
        Me.yearDateTimePicker.Visible = False
        '
        'monthDateTimePicker
        '
        Me.monthDateTimePicker.CustomFormat = "MM/yyyy"
        Me.monthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.monthDateTimePicker.Location = New System.Drawing.Point(204, 67)
        Me.monthDateTimePicker.Name = "monthDateTimePicker"
        Me.monthDateTimePicker.Size = New System.Drawing.Size(200, 21)
        Me.monthDateTimePicker.TabIndex = 9
        Me.monthDateTimePicker.Visible = False
        '
        'dayDateTimePicker
        '
        Me.dayDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dayDateTimePicker.Location = New System.Drawing.Point(204, 67)
        Me.dayDateTimePicker.Name = "dayDateTimePicker"
        Me.dayDateTimePicker.Size = New System.Drawing.Size(200, 21)
        Me.dayDateTimePicker.TabIndex = 8
        Me.dayDateTimePicker.Visible = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.Control
        Me.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnClose.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.Red
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(388, 2)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(32, 28)
        Me.btnClose.TabIndex = 97
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.BackColor = System.Drawing.SystemColors.Control
        Me.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnPrint.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.Color.DarkOliveGreen
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPrint.Location = New System.Drawing.Point(332, 144)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(78, 25)
        Me.btnPrint.TabIndex = 98
        Me.btnPrint.Text = "Print  "
        Me.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), System.Drawing.Image)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Location = New System.Drawing.Point(3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(379, 28)
        Me.Panel1.TabIndex = 99
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Teal
        Me.Label9.Location = New System.Drawing.Point(103, 3)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(196, 19)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "COLLECTOR'S FEE REPORT"
        '
        'CColFeevb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(422, 176)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.selLabel)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.yearDateTimePicker)
        Me.Controls.Add(Me.monthDateTimePicker)
        Me.Controls.Add(Me.Label31)
        Me.Controls.Add(Me.dayDateTimePicker)
        Me.Controls.Add(Me.refcmb)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "CColFeevb"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Collector's Fee Summary"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents refcmb As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents RadioButton3 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton2 As System.Windows.Forms.RadioButton
    Friend WithEvents RadioButton1 As System.Windows.Forms.RadioButton
    Friend WithEvents selLabel As System.Windows.Forms.Label
    Friend WithEvents yearDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents monthDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents dayDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label9 As System.Windows.Forms.Label
End Class
