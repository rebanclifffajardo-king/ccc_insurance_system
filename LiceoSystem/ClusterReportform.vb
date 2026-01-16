Public Class ClusterReportform
    Public Sub displayCluster()
        cmbcluster.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  cluster From clustertbl"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("cluster")
            cmbcluster.Items.Add(tmpName)
        Next

    End Sub
    Private Sub searchCluster()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From memclustertbl  WHERE cid ='" & idLabel.Text & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            displayCluster()

            cmbcluster.Text = dtCol.Rows(0)("cluster")
            Dim stat As String = dtCol.Rows(0)("status")

            If stat = "deceased" Then
                lbldate.Text = dtCol.Rows(0)("date_death")
            Else
                lbldate.Text = "-"
            End If

        Else

           lbldate.Text = "-"
        End If
    End Sub
    Private Sub clear()
        idLabel.Text = "-"
        nameLabel.Text = "-"
        colLabel.Text = "-"
        agLabel.Text = "-"
        lbldate.Text = "-"
        planLabel.Text = "-"
    End Sub
    Private Sub ClusterReportform_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        displayCluster()
    End Sub

    Private Sub userDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellClick
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From seniorcittbl  WHERE id ='" & userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("id").Value & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            idLabel.Text = userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("id").Value
            nameLabel.Text = userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("name").Value
            planLabel.Text = dtCol.Rows(0)("plan")
            colLabel.Text = dtCol.Rows(0)("collector")
            agLabel.Text = dtCol.Rows(0)("agent")

            searchCluster()

        End If
      
    End Sub

    Private Sub cmbcluster_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbcluster.SelectedIndexChanged
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select s.id,CONCAT(s.fname,' ',s.mname,' ',s.lname) as name From seniorcittbl s INNER JOIN memclustertbl m ON m.cid=s.id  WHERE m.cluster ='" & cmbcluster.Text & "' and  status='deceased'"
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            userDataGridView.DataSource = dtCol
        Else
            userDataGridView.DataSource = Nothing
            clear()
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If cmbcluster.Text = "" Then
            MessageBox.Show("Please select cluster!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If idLabel.Text = "-" Then
            Dim dtRpt As New DataTable
            frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CClusterRep.rpt")
            Dim controls() As String = {"txtcluster", "txtmember", "txtdate"}
            Dim values() As String = {cmbcluster.Text, "[ALL]", "[ALL]"}
            For i As Integer = 0 To values.Length - 1
                Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
                myTextObjectOnReport.Text = values(i)
            Next
            myCommand.CommandText = "SELECT   CONCAT(s.lname,', ',s.fname,' ',s.mname) as c1,CONCAT(s.tru_lname,', ',s.tru_fname,' ',s.tru_mname) as c2,p.paydiv as c3,s.tru_contact as c4,CONCAT(s.tru_city,' ',s.tru_brgy,' ',s.tru_prk) as c5  FROM memclustertbl a INNER JOIN seniorcittbl s ON a.cid=s.id  INNER JOIN splantbl p ON p.plan=s.plan WHERE a.cluster='" & cmbcluster.Text & "'"
            myCommand.Parameters.Clear()
            dtRpt.Rows.Clear()
            myDataAdapter.SelectCommand = myCommand
            myDataAdapter.Fill(dtRpt)

            frmReport.rptEnrolReport.SetDataSource(dtRpt)
            frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
            frmReport.Show()
        Else
            Dim dtRpt As New DataTable
            frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CClusterRep.rpt")
            Dim controls() As String = {"txtcluster", "txtmember", "txtdate"}
            Dim values() As String = {cmbcluster.Text, nameLabel.Text, lbldate.Text}
            For i As Integer = 0 To values.Length - 1
                Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
                myTextObjectOnReport.Text = values(i)
            Next
            myCommand.CommandText = "SELECT   CONCAT(s.lname,', ',s.fname,' ',s.mname) as c1,CONCAT(s.tru_lname,', ',s.tru_fname,' ',s.tru_mname) as c2,p.paydiv as c3,s.contact as c4,CONCAT(s.city,' ',s.brgy,' ',s.prk) as c5  FROM senledtbl a INNER JOIN seniorcittbl s ON  a.cid=s.id  INNER JOIN splantbl p ON p.plan=s.plan WHERE a.payfor='" & idLabel.Text & "'"
            myCommand.Parameters.Clear()
            dtRpt.Rows.Clear()
            myDataAdapter.SelectCommand = myCommand
            myDataAdapter.Fill(dtRpt)

            frmReport.rptEnrolReport.SetDataSource(dtRpt)
            frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
            frmReport.Show()
        End If
       
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    'Private Sub userDataGridView_RowEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.RowEnter
    '    Try
    '        Dim dtCol As New DataTable
    '        myCommand.CommandText = "Select * From seniorcittbl  WHERE id ='" & userDataGridView.Rows(e.RowIndex).Cells("id").Value & "' "
    '        myCommand.Parameters.Clear()
    '        dtCol.Rows.Clear()
    '        myDataAdapter.SelectCommand = myCommand
    '        myDataAdapter.Fill(dtCol)
    '        If dtCol.Rows.Count > 0 Then
    '            idLabel.Text = userDataGridView.Rows(e.RowIndex).Cells("id").Value
    '            nameLabel.Text = userDataGridView.Rows(e.RowIndex).Cells("name").Value
    '            planLabel.Text = dtCol.Rows(0)("plan")
    '            colLabel.Text = dtCol.Rows(0)("collector")
    '            agLabel.Text = dtCol.Rows(0)("agent")

    '            searchCluster()

    '        End If
    '    Catch ex As Exception

    '    End Try

    'End Sub
End Class