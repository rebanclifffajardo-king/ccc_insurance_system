Public Class Geomar

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        myCommand.CommandText = "DELETE FROM fmc_star"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        Dim fmcDt As New DataTable
        Dim num As Integer
        myCommand.CommandText = "Select *  FROM tblposition where fmc=true"
        myDataAdapter.SelectCommand = myCommand
        fmcDt.Rows.Clear()
        myDataAdapter.Fill(fmcDt)
        If fmcDt.Rows.Count > 0 Then
            num = fmcDt.Rows.Count

            For i As Integer = 0 To num - 1
                Dim name, mopi As String
                name = fmcDt.Rows(0)("fname") & " " & fmcDt.Rows(0)("lname")
                mopi = "Monthly" & vbNewLine & "Quarterly" & vbNewLine & "Semi-Annual" & vbNewLine & "Annual" & vbNewLine & "Lump Sum" & vbNewLine & "Spot Cash"

                myCommand.CommandText = "INSERT INTO fmc_star(fmc_name,mod) VALUES('" & name & "','" & mopi & "')"
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()



            Next

            Dim dtStud As New DataTable
            frmReport.rpt.Load(My.Settings.ReportsPath & "FMC_Star.rpt")
            myCommand.CommandText = "SELECT  a.fmc_name as c1, a.mod as c2, a.tot_adv as c3, a.months_covered as c4, a.totD as c5, a.x300 as c6,a.equal300 as c7, a.totND as c8, a.x250 as c8, a.equal250 as c9, a.grand as c10 FROM fmc_star a "
            myCommand.Parameters.Clear()
            dtStud.Rows.Clear()
            myDataAdapter.SelectCommand = myCommand
            myDataAdapter.Fill(dtStud)

            frmReport.rptEnrolReport.SetDataSource(dtStud)
            frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
            frmReport.Show()
        End If



    End Sub

    Public Function fmcName() As String
        Dim fmcDt As New DataTable
        myCommand.CommandText = "Select fname,midname,lname  FROM tblposition where fmc=true"
        myDataAdapter.SelectCommand = myCommand
        fmcDt.Rows.Clear()
        myDataAdapter.Fill(fmcDt)
        If fmcDt.Rows.Count > 0 Then

            Return fmcDt.Rows(0)("fname") & " " & fmcDt.Rows(0)("lname")
        End If
        Return ""
 
    End Function
End Class