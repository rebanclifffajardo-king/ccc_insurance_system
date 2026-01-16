Imports Microsoft.Win32
Public Class VBMain
    Public atype, name, user, pass As String
    Sub Main()

        Dim keyName As String = Registry.CurrentUser.ToString() & "\Control Panel\International"

        Dim valueName As String = "sShortDate"

        Dim s As String = Registry.GetValue(keyName, valueName, String.Empty).ToString()

        Registry.SetValue(keyName, valueName, "dd/MM/yyyy")

    End Sub
    Private Sub VBMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            If Not connectDB1() Then
                connectDB1()
            End If
            Main()
            cLogin.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
       
    End Sub

    Private Sub ADDMEMBERSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDMEMBERSToolStripMenuItem.Click

    End Sub

    Private Sub UPGRADEPLANToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tspay.Click

    End Sub

    Private Sub COCOLIFEMEMBERSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COCOLIFEMEMBERSToolStripMenuItem.Click
        CcocolifeReport.ShowDialog()
    End Sub

    Private Sub CASHIERDAILYSUMMARYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CASHIERDAILYSUMMARYToolStripMenuItem.Click

    End Sub

    Private Sub COLLECTORSFEEDAILYSUMMARYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COLLECTORSFEEDAILYSUMMARYToolStripMenuItem.Click
        CColFeevb.ShowDialog()
    End Sub

    Private Sub ORCDAILYSUMMARYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ORCDAILYSUMMARYToolStripMenuItem.Click
        CORCvb.ShowDialog()
    End Sub

    Private Sub LEDGERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LEDGERToolStripMenuItem.Click

    End Sub

    Private Sub AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AGENTSCOMMISSIONDAILYSUMMARYToolStripMenuItem.Click
        CCommissionvb.ShowDialog()
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsagent.Click
        CAgent.ShowDialog()
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsmem.Click
        CMember.ShowDialog()
    End Sub

    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tscol.Click
        CCollector.ShowDialog()
    End Sub

    Private Sub SUMMARYOFPLANHOLDERSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUMMARYOFPLANHOLDERSToolStripMenuItem.Click
        CColCollectibles.ShowDialog()
    End Sub

    Private Sub ToolStripButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CPlan.ShowDialog()
    End Sub

    Private Sub SENIORCITIZENPLANToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SENIORCITIZENPLANToolStripMenuItem.Click

    End Sub

    Private Sub ADDPLANHOLDERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDPLANHOLDERToolStripMenuItem.Click
        CSeniorCitizenPlanHolder.ShowDialog()
    End Sub

    Private Sub ADDPLANHOLDERToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDPLANHOLDERToolStripMenuItem1.Click
        CRegistration.ShowDialog()
    End Sub

    Private Sub ADDPLANTYPESToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDPLANTYPESToolStripMenuItem.Click
        CPlan.ShowDialog()
    End Sub

    Private Sub UPGRADEPLANToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UPGRADEPLANToolStripMenuItem.Click
        CUpgrade.ShowDialog()
    End Sub

    Private Sub REGULARToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles REGULARToolStripMenuItem.Click
        CPayment.ShowDialog()
    End Sub

    Private Sub ADDPLANTYPEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDPLANTYPEToolStripMenuItem.Click
        CSPlan.ShowDialog()
    End Sub

    Private Sub REGISTRATIONToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles REGISTRATIONToolStripMenuItem.Click
        CSPayment.ShowDialog()
    End Sub

    Private Sub CLUSTERPAYMENTSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CLUSTERPAYMENTSToolStripMenuItem.Click
        CSClusterPayment.ShowDialog()
    End Sub

    Private Sub ADDCLUSTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADDCLUSTERToolStripMenuItem.Click
        CSStatus.ShowDialog()
    End Sub

    Private Sub EXITToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXITToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        lbltime.Text = Format(Date.Now, "Long Time")
        lblmonth.Text = Date.Today.ToString("MMMM")
        lblday.Text = Date.Today.ToString("dd")
    End Sub

    Private Sub ToolStrip1_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked
       
    End Sub

    Private Sub LOGOUTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LOGOUTToolStripMenuItem.Click
        cLogin.ShowDialog()
    End Sub

    Private Sub ChangeAccountDetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChangeAccountDetToolStripMenuItem.Click
        CUserChange.ShowDialog()
    End Sub

    Private Sub ADDACCOUNTSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tsaddacc.Click
        CAddAcc.ShowDialog()
    End Sub

    Private Sub SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SUMMARYOFSENIORCITIZENBYCLUSTERToolStripMenuItem.Click
        ClusterReportform.ShowDialog()
    End Sub

    Private Sub REGULARToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles REGULARToolStripMenuItem1.Click
        CCashierReport.lbltype.Text = "regular"
        CCashierReport.ShowDialog()
    End Sub

    Private Sub SENIORCITIZENToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SENIORCITIZENToolStripMenuItem1.Click
        CCashierReport.lbltype.Text = "senior"
        CCashierReport.ShowDialog()
    End Sub

    Private Sub REGULARToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles REGULARToolStripMenuItem2.Click
        CLedgerReport.ShowDialog()
    End Sub

    Private Sub SENIORCITIZENToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SENIORCITIZENToolStripMenuItem2.Click
        CSenLedger.ShowDialog()
    End Sub
End Class