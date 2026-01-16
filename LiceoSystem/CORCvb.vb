Public Class CORCvb
    Public Function totAmt() As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(orc) as tot From paymenttbl where DATE_FORMAT(STR_TO_DATE(date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            If dtCol.Rows(0)("tot").ToString <> "" Then
                Return Format(Double.Parse(dtCol.Rows(0)("tot").ToString), "#,##0.00")
            Else
                Return 0.0
            End If

        Else
            Return 0.0
        End If
    End Function
    Public Sub genORCREg()
        myCommand.CommandText = "DELETE FROM orcreporttbl"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()


        Dim dtCol As New DataTable
        Dim cid, date_, subagent, memb As String
        Dim orc, orc1, orc2 As Double
        myCommand.CommandText = "Select paymenttbl.cid,paymenttbl.orc,paymenttbl.date_, membertbl.member, membertbl.subagent From paymenttbl INNER JOIN  membertbl ON paymenttbl.cid= membertbl.id "
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim num As Integer = dtCol.Rows.Count
            For i As Integer = 0 To num - 1
                cid = dtCol.Rows(i)("cid")
                orc = dtCol.Rows(i)("orc")
                date_ = dtCol.Rows(i)("date_")
                memb = dtCol.Rows(i)("member")
                subagent = dtCol.Rows(i)("subagent")
                If subagent <> "" Then
                    orc1 = orc * 0.5
                    orc2 = orc - orc1
                    myCommand.CommandText = "INSERT INTO  orcreporttbl() VALUES('" & memb & "','" & orc1 & "','" & date_ & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                    myCommand.CommandText = "INSERT INTO  orcreporttbl() VALUES('" & subagent & "','" & orc2 & "','" & date_ & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                Else
                    myCommand.CommandText = "INSERT INTO  orcreporttbl() VALUES('" & memb & "','" & orc & "','" & date_ & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()
                End If
             

            Next


        End If

    End Sub
    Public Sub genORCReport()
       


        Dim dtCol As New DataTable
        Dim cid, date_, subagent, memb As String
        Dim orc, orc1, orc2 As Double
        myCommand.CommandText = "Select paymenttbl.cid,paymenttbl.orc,paymenttbl.date_,seniorcittbl.member,seniorcittbl.subagent From paymenttbl INNER JOIN seniorcittbl ON paymenttbl.cid=seniorcittbl.id "
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim num As Integer = dtCol.Rows.Count
            For i As Integer = 0 To num - 1
                cid = dtCol.Rows(i)("cid")
                orc = dtCol.Rows(i)("orc")
                date_ = dtCol.Rows(i)("date_")
                memb = dtCol.Rows(i)("member")
                subagent = dtCol.Rows(i)("subagent")
                If subagent <> "" Then
                    orc1 = orc * 0.6
                    orc2 = orc - orc1
                    myCommand.CommandText = "INSERT INTO  orcreporttbl() VALUES('" & memb & "','" & orc1 & "','" & date_ & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                    myCommand.CommandText = "INSERT INTO  orcreporttbl() VALUES('" & subagent & "','" & orc2 & "','" & date_ & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                Else
                    myCommand.CommandText = "INSERT INTO  orcreporttbl() VALUES('" & memb & "','" & orc & "','" & date_ & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()
                End If

            Next


        End If

    End Sub
    Private Sub CORCvb_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
    End Sub

   

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        genORCREg()
        genORCReport()





        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CORC.rpt")
        Dim controls() As String = {"totamt"}
        Dim values() As String = {totAmt()}

        For i As Integer = 0 To values.Length - 1
            Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
            myTextObjectOnReport.Text = values(i)
        Next
        myCommand.CommandText = "SELECT a.agent as c1,SUM(a.orc) as c2, a.date_ as c3 FROM orcreporttbl a  WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "' GROUP BY a.agent"
        myCommand.Parameters.Clear()
        dtRpt.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtRpt)

        frmReport.rptEnrolReport.SetDataSource(dtRpt)
        frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
        frmReport.Show()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()

    End Sub
End Class