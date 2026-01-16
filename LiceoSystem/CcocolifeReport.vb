Public Class CcocolifeReport

    Private Sub CcocolifeReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        


        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CCocolifeMember.rpt")
        Dim controls() As String = {"asoftxt"}
        Dim values() As String = {"Date End: " & yearDateTimePicker.Text}

        For i As Integer = 0 To values.Length - 1
            Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
            myTextObjectOnReport.Text = values(i)
        Next
        myCommand.CommandText = "SELECT CONCAT(fname,' ',lname) as c1,cocoFrom as c2 FROM membertbl where cocolife=true and  DATE_FORMAT(STR_TO_DATE(cocoTo, '%d/%m/%Y'),'%m/%Y') ='" & yearDateTimePicker.Text & "' "
        myCommand.Parameters.Clear()
        dtRpt.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtRpt)
        frmReport.rptEnrolReport.SetDataSource(dtRpt)
        frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
        frmReport.ShowDialog()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub


End Class