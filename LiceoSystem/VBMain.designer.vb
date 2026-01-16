<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VBMain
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
        Me.components = New System.ComponentModel.Container
        Me.lbltime = New System.Windows.Forms.Label
        Me.lblday = New System.Windows.Forms.Label
        Me.lblmonth = New System.Windows.Forms.Label
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.tsplanholder = New System.Windows.Forms.ToolStripDropDownButton
        Me.ADDMEMBERSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ADDPLANHOLDERToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.ADDPLANTYPESToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.UPGRADEPLANToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.SENIORCITIZENPLANToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ADDPLANHOLDERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ADDPLANTYPEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ADDCLUSTERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.tsmem = New System.Windows.Forms.ToolStripButton
        Me.tscol = New System.Windows.Forms.ToolStripButton
        Me.tsagent = New System.Windows.Forms.ToolStripButton
        Me.tspay = New System.Windows.Forms.ToolStripDropDownButton
        Me.REGULARToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.SENIORCITIZENToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.REGISTRATIONToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.CLUSTERPAYMENTSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.tsrep = New System.Windows.Forms.ToolStripDropDownButton
        Me.COCOLIFEMEMBERSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.CASHIERDAILYSUMMARYToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.REGULARToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.SENIORCITIZENToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.COLLECTORSFEEDAILYSUMMARYToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ORCDAILYSUMMARYToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.LEDGERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.SUMMARYOFPLANHOLDERSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.tssys = New System.Windows.Forms.ToolStripDropDownButton
        Me.ChangeAccountDetToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.LOGOUTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.EXITToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.tsaddacc = New System.Windows.Forms.ToolStripMenuItem
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.lblUser = New System.Windows.Forms.Label
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.REGULARToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem
        Me.SENIORCITIZENToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStrip1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbltime
        '
        Me.lbltime.AutoSize = True
        Me.lbltime.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lbltime.Font = New System.Drawing.Font("Century Gothic", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltime.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.lbltime.Location = New System.Drawing.Point(949, 34)
        Me.lbltime.Name = "lbltime"
        Me.lbltime.Size = New System.Drawing.Size(201, 56)
        Me.lbltime.TabIndex = 6
        Me.lbltime.Text = "8:54 PM"
        '
        'lblday
        '
        Me.lblday.AutoSize = True
        Me.lblday.BackColor = System.Drawing.Color.White
        Me.lblday.Font = New System.Drawing.Font("Century Gothic", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblday.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.lblday.Location = New System.Drawing.Point(1107, 201)
        Me.lblday.Name = "lblday"
        Me.lblday.Size = New System.Drawing.Size(62, 44)
        Me.lblday.TabIndex = 4
        Me.lblday.Text = "24"
        Me.lblday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblmonth
        '
        Me.lblmonth.BackColor = System.Drawing.Color.White
        Me.lblmonth.Font = New System.Drawing.Font("Century Gothic", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmonth.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.lblmonth.Location = New System.Drawing.Point(1026, 157)
        Me.lblmonth.Name = "lblmonth"
        Me.lblmonth.Size = New System.Drawing.Size(224, 44)
        Me.lblmonth.TabIndex = 3
        Me.lblmonth.Text = "FEBRUARY"
        Me.lblmonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ToolStrip1.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1, Me.tsplanholder, Me.tsmem, Me.tscol, Me.tsagent, Me.tspay, Me.tsrep, Me.tssys})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1280, 105)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(86, 102)
        Me.ToolStripLabel1.Text = "SELECT MENU "
        '
        'tsplanholder
        '
        Me.tsplanholder.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ADDMEMBERSToolStripMenuItem, Me.SENIORCITIZENPLANToolStripMenuItem})
        Me.tsplanholder.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsplanholder.Image = Global.FutureLifeCare.My.Resources.Resources.plan_icon
        Me.tsplanholder.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsplanholder.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsplanholder.Name = "tsplanholder"
        Me.tsplanholder.Size = New System.Drawing.Size(135, 102)
        Me.tsplanholder.Text = "         PLAN HOLDERS"
        Me.tsplanholder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ADDMEMBERSToolStripMenuItem
        '
        Me.ADDMEMBERSToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ADDPLANHOLDERToolStripMenuItem1, Me.ADDPLANTYPESToolStripMenuItem, Me.UPGRADEPLANToolStripMenuItem})
        Me.ADDMEMBERSToolStripMenuItem.Name = "ADDMEMBERSToolStripMenuItem"
        Me.ADDMEMBERSToolStripMenuItem.Size = New System.Drawing.Size(248, 22)
        Me.ADDMEMBERSToolStripMenuItem.Text = "REGULAR PLAN HOLDER"
        '
        'ADDPLANHOLDERToolStripMenuItem1
        '
        Me.ADDPLANHOLDERToolStripMenuItem1.Name = "ADDPLANHOLDERToolStripMenuItem1"
        Me.ADDPLANHOLDERToolStripMenuItem1.Size = New System.Drawing.Size(186, 22)
        Me.ADDPLANHOLDERToolStripMenuItem1.Text = "ADD PLAN HOLDER"
        '
        'ADDPLANTYPESToolStripMenuItem
        '
        Me.ADDPLANTYPESToolStripMenuItem.Name = "ADDPLANTYPESToolStripMenuItem"
        Me.ADDPLANTYPESToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.ADDPLANTYPESToolStripMenuItem.Text = "ADD PLAN TYPES"
        '
        'UPGRADEPLANToolStripMenuItem
        '
        Me.UPGRADEPLANToolStripMenuItem.Name = "UPGRADEPLANToolStripMenuItem"
        Me.UPGRADEPLANToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.UPGRADEPLANToolStripMenuItem.Text = "UPGRADE PLAN"
        '
        'SENIORCITIZENPLANToolStripMenuItem
        '
        Me.SENIORCITIZENPLANToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ADDPLANHOLDERToolStripMenuItem, Me.ADDPLANTYPEToolStripMenuItem, Me.ADDCLUSTERToolStripMenuItem})
        Me.SENIORCITIZENPLANToolStripMenuItem.Name = "SENIORCITIZENPLANToolStripMenuItem"
        Me.SENIORCITIZENPLANToolStripMenuItem.Size = New System.Drawing.Size(248, 22)
        Me.SENIORCITIZENPLANToolStripMenuItem.Text = "SENIOR CITIZEN PLAN  HOLDER"
        '
        'ADDPLANHOLDERToolStripMenuItem
        '
        Me.ADDPLANHOLDERToolStripMenuItem.Name = "ADDPLANHOLDERToolStripMenuItem"
        Me.ADDPLANHOLDERToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.ADDPLANHOLDERToolStripMenuItem.Text = "ADD PLAN HOLDER"
        '
        'ADDPLANTYPEToolStripMenuItem
        '
        Me.ADDPLANTYPEToolStripMenuItem.Name = "ADDPLANTYPEToolStripMenuItem"
        Me.ADDPLANTYPEToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.ADDPLANTYPEToolStripMenuItem.Text = "ADD PLAN TYPES"
        '
        'ADDCLUSTERToolStripMenuItem
        '
        Me.ADDCLUSTERToolStripMenuItem.Name = "ADDCLUSTERToolStripMenuItem"
        Me.ADDCLUSTERToolStripMenuItem.Size = New System.Drawing.Size(186, 22)
        Me.ADDCLUSTERToolStripMenuItem.Text = "ADD CLUSTER"
        '
        'tsmem
        '
        Me.tsmem.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsmem.Image = Global.FutureLifeCare.My.Resources.Resources.mem_icon
        Me.tsmem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsmem.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsmem.Name = "tsmem"
        Me.tsmem.Size = New System.Drawing.Size(106, 102)
        Me.tsmem.Text = "        MEMBERS     "
        Me.tsmem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'tscol
        '
        Me.tscol.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tscol.Image = Global.FutureLifeCare.My.Resources.Resources.col_icon
        Me.tscol.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tscol.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tscol.Name = "tscol"
        Me.tscol.Size = New System.Drawing.Size(114, 102)
        Me.tscol.Text = "      COLLECTORS   "
        Me.tscol.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'tsagent
        '
        Me.tsagent.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsagent.Image = Global.FutureLifeCare.My.Resources.Resources.agent_icon
        Me.tsagent.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsagent.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsagent.Name = "tsagent"
        Me.tsagent.Size = New System.Drawing.Size(112, 102)
        Me.tsagent.Text = "         AGENTS         "
        Me.tsagent.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'tspay
        '
        Me.tspay.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.REGULARToolStripMenuItem, Me.SENIORCITIZENToolStripMenuItem})
        Me.tspay.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tspay.Image = Global.FutureLifeCare.My.Resources.Resources.pay_icon
        Me.tspay.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tspay.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tspay.Name = "tspay"
        Me.tspay.Size = New System.Drawing.Size(124, 102)
        Me.tspay.Text = "         PAYMENTS     "
        Me.tspay.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'REGULARToolStripMenuItem
        '
        Me.REGULARToolStripMenuItem.Name = "REGULARToolStripMenuItem"
        Me.REGULARToolStripMenuItem.Size = New System.Drawing.Size(162, 22)
        Me.REGULARToolStripMenuItem.Text = "REGULAR"
        '
        'SENIORCITIZENToolStripMenuItem
        '
        Me.SENIORCITIZENToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.REGISTRATIONToolStripMenuItem, Me.CLUSTERPAYMENTSToolStripMenuItem})
        Me.SENIORCITIZENToolStripMenuItem.Name = "SENIORCITIZENToolStripMenuItem"
        Me.SENIORCITIZENToolStripMenuItem.Size = New System.Drawing.Size(162, 22)
        Me.SENIORCITIZENToolStripMenuItem.Text = "SENIOR CITIZEN"
        '
        'REGISTRATIONToolStripMenuItem
        '
        Me.REGISTRATIONToolStripMenuItem.Name = "REGISTRATIONToolStripMenuItem"
        Me.REGISTRATIONToolStripMenuItem.Size = New System.Drawing.Size(188, 22)
        Me.REGISTRATIONToolStripMenuItem.Text = "REGISTRATION"
        '
        'CLUSTERPAYMENTSToolStripMenuItem
        '
        Me.CLUSTERPAYMENTSToolStripMenuItem.Name = "CLUSTERPAYMENTSToolStripMenuItem"
        Me.CLUSTERPAYMENTSToolStripMenuItem.Size = New System.Drawing.Size(188, 22)
        Me.CLUSTERPAYMENTSToolStripMenuItem.Text = "CLUSTER PAYMENTS"
        '
        'tsrep
        '
        Me.tsrep.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.COCOLIFEMEMBERSToolStripMenuItem, Me.CASHIERDAILYSUMMARYToolStripMenuItem, Me.COLLECTORSFEEDAILYSUMMARYToolStripMenuItem, Me.ORCDAILYSUMMARYToolStripMenuItem, Me.AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem, Me.LEDGERToolStripMenuItem, Me.SUMMARYOFPLANHOLDERSToolStripMenuItem, Me.SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem})
        Me.tsrep.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsrep.Image = Global.FutureLifeCare.My.Resources.Resources.rep_icom
        Me.tsrep.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsrep.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsrep.Name = "tsrep"
        Me.tsrep.Size = New System.Drawing.Size(103, 102)
        Me.tsrep.Text = "        REPORTS   "
        Me.tsrep.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'COCOLIFEMEMBERSToolStripMenuItem
        '
        Me.COCOLIFEMEMBERSToolStripMenuItem.Name = "COCOLIFEMEMBERSToolStripMenuItem"
        Me.COCOLIFEMEMBERSToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.COCOLIFEMEMBERSToolStripMenuItem.Text = "COCOLIFE MEMBERS"
        '
        'CASHIERDAILYSUMMARYToolStripMenuItem
        '
        Me.CASHIERDAILYSUMMARYToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.REGULARToolStripMenuItem1, Me.SENIORCITIZENToolStripMenuItem1})
        Me.CASHIERDAILYSUMMARYToolStripMenuItem.Name = "CASHIERDAILYSUMMARYToolStripMenuItem"
        Me.CASHIERDAILYSUMMARYToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.CASHIERDAILYSUMMARYToolStripMenuItem.Text = "CASHIER DAILY SUMMARY"
        '
        'REGULARToolStripMenuItem1
        '
        Me.REGULARToolStripMenuItem1.Name = "REGULARToolStripMenuItem1"
        Me.REGULARToolStripMenuItem1.Size = New System.Drawing.Size(162, 22)
        Me.REGULARToolStripMenuItem1.Text = "REGULAR"
        '
        'SENIORCITIZENToolStripMenuItem1
        '
        Me.SENIORCITIZENToolStripMenuItem1.Name = "SENIORCITIZENToolStripMenuItem1"
        Me.SENIORCITIZENToolStripMenuItem1.Size = New System.Drawing.Size(162, 22)
        Me.SENIORCITIZENToolStripMenuItem1.Text = "SENIOR CITIZEN"
        '
        'COLLECTORSFEEDAILYSUMMARYToolStripMenuItem
        '
        Me.COLLECTORSFEEDAILYSUMMARYToolStripMenuItem.Name = "COLLECTORSFEEDAILYSUMMARYToolStripMenuItem"
        Me.COLLECTORSFEEDAILYSUMMARYToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.COLLECTORSFEEDAILYSUMMARYToolStripMenuItem.Text = "COLLECTOR'S FEE DAILY SUMMARY"
        '
        'ORCDAILYSUMMARYToolStripMenuItem
        '
        Me.ORCDAILYSUMMARYToolStripMenuItem.Name = "ORCDAILYSUMMARYToolStripMenuItem"
        Me.ORCDAILYSUMMARYToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.ORCDAILYSUMMARYToolStripMenuItem.Text = "ORC DAILY SUMMARY"
        '
        'AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem
        '
        Me.AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem.Name = "AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem"
        Me.AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem.Text = "AGENT'S COMMISSION DAILY SUMMARY"
        '
        'LEDGERToolStripMenuItem
        '
        Me.LEDGERToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.REGULARToolStripMenuItem2, Me.SENIORCITIZENToolStripMenuItem2})
        Me.LEDGERToolStripMenuItem.Name = "LEDGERToolStripMenuItem"
        Me.LEDGERToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.LEDGERToolStripMenuItem.Text = "LEDGER"
        '
        'SUMMARYOFPLANHOLDERSToolStripMenuItem
        '
        Me.SUMMARYOFPLANHOLDERSToolStripMenuItem.Name = "SUMMARYOFPLANHOLDERSToolStripMenuItem"
        Me.SUMMARYOFPLANHOLDERSToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.SUMMARYOFPLANHOLDERSToolStripMenuItem.Text = "SUMMARY OF PLAN HOLDERS"
        '
        'SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem
        '
        Me.SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem.Name = "SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem"
        Me.SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem.Size = New System.Drawing.Size(312, 22)
        Me.SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem.Text = "SUMMARY OF SENIOR CITIZEN BY CLUSTER"
        '
        'tssys
        '
        Me.tssys.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChangeAccountDetToolStripMenuItem, Me.LOGOUTToolStripMenuItem, Me.EXITToolStripMenuItem, Me.tsaddacc})
        Me.tssys.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tssys.Image = Global.FutureLifeCare.My.Resources.Resources.sys_icon
        Me.tssys.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tssys.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tssys.Name = "tssys"
        Me.tssys.Size = New System.Drawing.Size(127, 102)
        Me.tssys.Text = "            SYSTEM         "
        Me.tssys.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ChangeAccountDetToolStripMenuItem
        '
        Me.ChangeAccountDetToolStripMenuItem.Name = "ChangeAccountDetToolStripMenuItem"
        Me.ChangeAccountDetToolStripMenuItem.Size = New System.Drawing.Size(237, 22)
        Me.ChangeAccountDetToolStripMenuItem.Text = "CHANGE ACCOUNT DETAILS"
        '
        'LOGOUTToolStripMenuItem
        '
        Me.LOGOUTToolStripMenuItem.Name = "LOGOUTToolStripMenuItem"
        Me.LOGOUTToolStripMenuItem.Size = New System.Drawing.Size(237, 22)
        Me.LOGOUTToolStripMenuItem.Text = "LOGOUT"
        '
        'EXITToolStripMenuItem
        '
        Me.EXITToolStripMenuItem.Name = "EXITToolStripMenuItem"
        Me.EXITToolStripMenuItem.Size = New System.Drawing.Size(237, 22)
        Me.EXITToolStripMenuItem.Text = "EXIT"
        '
        'tsaddacc
        '
        Me.tsaddacc.Name = "tsaddacc"
        Me.tsaddacc.Size = New System.Drawing.Size(237, 22)
        Me.tsaddacc.Text = "ADD ACCOUNTS"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.Label1.Location = New System.Drawing.Point(1214, 145)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 16)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "2016"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.SkyBlue
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(1128, 460)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(84, 18)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "WELCOME"
        '
        'lblUser
        '
        Me.lblUser.BackColor = System.Drawing.Color.SkyBlue
        Me.lblUser.Font = New System.Drawing.Font("Century Gothic", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.Location = New System.Drawing.Point(1071, 497)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(145, 32)
        Me.lblUser.TabIndex = 12
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 625)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1280, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 13
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.FutureLifeCare.My.Resources.Resources.unnamed
        Me.PictureBox2.Location = New System.Drawing.Point(1012, 377)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(256, 258)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 10
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.FutureLifeCare.My.Resources.Resources.calendar_date_icon_blank
        Me.PictureBox1.Location = New System.Drawing.Point(1012, 108)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(256, 273)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'REGULARToolStripMenuItem2
        '
        Me.REGULARToolStripMenuItem2.Name = "REGULARToolStripMenuItem2"
        Me.REGULARToolStripMenuItem2.Size = New System.Drawing.Size(162, 22)
        Me.REGULARToolStripMenuItem2.Text = "REGULAR"
        '
        'SENIORCITIZENToolStripMenuItem2
        '
        Me.SENIORCITIZENToolStripMenuItem2.Name = "SENIORCITIZENToolStripMenuItem2"
        Me.SENIORCITIZENToolStripMenuItem2.Size = New System.Drawing.Size(162, 22)
        Me.SENIORCITIZENToolStripMenuItem2.Text = "SENIOR CITIZEN"
        '
        'VBMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FutureLifeCare.My.Resources.Resources.c4logo
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(1280, 647)
        Me.ControlBox = False
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lbltime)
        Me.Controls.Add(Me.lblday)
        Me.Controls.Add(Me.lblmonth)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Century Gothic", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.IsMdiContainer = True
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.name = "VBMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbltime As System.Windows.Forms.Label
    Friend WithEvents lblday As System.Windows.Forms.Label
    Friend WithEvents lblmonth As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents tsplanholder As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents ADDMEMBERSToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ADDPLANHOLDERToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ADDPLANTYPESToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UPGRADEPLANToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SENIORCITIZENPLANToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ADDPLANHOLDERToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ADDPLANTYPEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ADDCLUSTERToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmem As System.Windows.Forms.ToolStripButton
    Friend WithEvents tscol As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsagent As System.Windows.Forms.ToolStripButton
    Friend WithEvents tspay As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents REGULARToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SENIORCITIZENToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents REGISTRATIONToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CLUSTERPAYMENTSToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsrep As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents COCOLIFEMEMBERSToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CASHIERDAILYSUMMARYToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents COLLECTORSFEEDAILYSUMMARYToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ORCDAILYSUMMARYToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LEDGERToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SUMMARYOFPLANHOLDERSToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tssys As System.Windows.Forms.ToolStripDropDownButton
    Friend WithEvents ChangeAccountDetToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LOGOUTToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EXITToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents tsaddacc As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents REGULARToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SENIORCITIZENToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents REGULARToolStripMenuItem2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SENIORCITIZENToolStripMenuItem2 As System.Windows.Forms.ToolStripMenuItem
End Class
