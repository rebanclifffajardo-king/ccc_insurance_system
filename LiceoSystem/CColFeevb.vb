Public Class CColFeevb
    Public Sub displayCol()
        refcmb.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  name From collectortbl"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("name")
            refcmb.Items.Add(tmpName)
        Next

    End Sub
    Private Sub CColFeevb_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        displayCol()
        RadioButton1.Checked = True
    End Sub
    Public Function totGross(ByVal sql As String) As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(paymenttbl.payment) as tot From paymenttbl where paymenttbl.collector='" & refcmb.Text & "' " & sql & ""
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
    Public Function totCom(ByVal sql As String) As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(paymenttbl.com) as tot From paymenttbl where paymenttbl.collector='" & refcmb.Text & "' " & sql & ""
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
    Public Function totORC(ByVal sql As String) As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(paymenttbl.orc) as tot From paymenttbl where paymenttbl.collector='" & refcmb.Text & "' " & sql & ""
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
    Public Function totColFee(ByVal sql As String) As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(paymenttbl.colfee) as tot From paymenttbl where paymenttbl.collector='" & refcmb.Text & "' " & sql & ""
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
    Public Function totNet(ByVal sql As String) As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select (sum(paymenttbl.payment)-sum(paymenttbl.com)-sum(paymenttbl.orc)-sum(paymenttbl.colfee)) as tot From paymenttbl  where paymenttbl.collector='" & refcmb.Text & "' " & sql & ""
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
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        dayDateTimePicker.Visible = True
        monthDateTimePicker.Visible = False
        yearDateTimePicker.Visible = False
        selLabel.Text = "Select Date:"
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        dayDateTimePicker.Visible = False
        monthDateTimePicker.Visible = True
        yearDateTimePicker.Visible = False
        selLabel.Text = "Select Month:"
    End Sub

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged
        dayDateTimePicker.Visible = False
        monthDateTimePicker.Visible = False
        yearDateTimePicker.Visible = True
        selLabel.Text = "Select Year:"
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If refcmb.Text = "" Then
            MessageBox.Show("Please select collector!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim type, asof, sql_ As String
        If RadioButton1.Checked = True Then
            type = "COLLECTOR'S DAILY SUMMARY"
            asof = " AS OF " & dayDateTimePicker.Text
            sql_ = "AND DATE_FORMAT(STR_TO_DATE( paymenttbl.date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "'"
        ElseIf RadioButton2.Checked = True Then
            type = "COLLECTOR'S MONTHLY SUMMARY"
            asof = " AS OF " & monthDateTimePicker.Text
            sql_ = "AND DATE_FORMAT(STR_TO_DATE( paymenttbl.date_, '%d/%m/%Y'),'%m/%Y') ='" & monthDateTimePicker.Text & "'"

        Else
            type = "COLLECTOR'S YEARLY SUMMARY"
            asof = " AS OF " & yearDateTimePicker.Text
            sql_ = "AND DATE_FORMAT(STR_TO_DATE(paymenttbl.date_, '%d/%m/%Y'),'%Y') ='" & yearDateTimePicker.Text & "'"

        End If

        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CColFee.rpt")
        Dim controls() As String = {"ntxt", "typetxt", "asoftxt", "gtot", "ctot", "otot", "cftot", "ntot"}
        Dim values() As String = {refcmb.Text, type, asof, totGross(sql_), totCom(sql_), totORC(sql_), totColFee(sql_), totNet(sql_)}

        For i As Integer = 0 To values.Length - 1
            Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
            myTextObjectOnReport.Text = values(i)
        Next
        If RadioButton1.Checked = True Then
            ' myCommand.CommandText = "SELECT CONCAT(b.fname,' ', b.lname) as c1, b.plan as c2, a.payment as c3, a.ornum as c4, a.date_ as c5 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "' "
            myCommand.CommandText = "SELECT CONCAT(b.fname,' ', b.lname) as c1,SUM(a.payment) as c2, SUM(a.com) as c3,SUM(a.orc) as c4,SUM(a.colfee) as c5, (SUM(a.payment)-SUM(a.com)-SUM(a.orc)-SUM(a.colfee)) as c6 FROM paymenttbl a  INNER JOIN seniorcittbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "' GROUP BY a.cid UNION SELECT CONCAT(b.fname,' ', b.lname) as c1,SUM(a.payment) as c2, SUM(a.com) as c3,SUM(a.orc) as c4,SUM(a.colfee) as c5, (SUM(a.payment)-SUM(a.com)-SUM(a.orc)-SUM(a.colfee)) as c6 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "' GROUP BY a.cid"

        ElseIf RadioButton2.Checked = True Then
            '  myCommand.CommandText = "SELECT CONCAT(b.fname,' ', b.lname) as c1, b.plan as c2, a.payment as c3, a.ornum as c4, a.date_ as c5 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id   WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%m/%Y') ='" & monthDateTimePicker.Text & "' "
            myCommand.CommandText = "SELECT a.date_ as c1,SUM(a.payment) as c2, SUM(a.com) as c3,SUM(a.orc) as c4,SUM(a.colfee) as c5, (SUM(a.payment)-SUM(a.com)-SUM(a.orc)-SUM(a.colfee)) as c6 FROM paymenttbl a  INNER JOIN seniorcittbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%m/%Y') ='" & monthDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "' GROUP BY DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%m/%Y') UNION SELECT a.date_ as c1,SUM(a.payment) as c2, SUM(a.com) as c3,SUM(a.orc) as c4,SUM(a.colfee) as c5, (SUM(a.payment)-SUM(a.com)-SUM(a.orc)-SUM(a.colfee)) as c6 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%m/%Y') ='" & monthDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "' GROUP BY DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%m/%Y')"

        Else
            '  myCommand.CommandText = "SELECT CONCAT(b.fname,' ', b.lname) as c1, b.plan as c2, a.payment as c3, a.ornum as c4, a.date_ as c5 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(date_, '%d/%m/%Y'),'%Y') ='" & yearDateTimePicker.Text & "' "
            myCommand.CommandText = "SELECT DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%M') as c1,SUM(a.payment) as c2, SUM(a.com) as c3,SUM(a.orc) as c4,SUM(a.colfee) as c5, (SUM(a.payment)-SUM(a.com)-SUM(a.orc)-SUM(a.colfee)) as c6 FROM paymenttbl a  INNER JOIN seniorcittbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%Y') ='" & yearDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "' GROUP BY DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%Y') UNION SELECT DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%M') as c1,SUM(a.payment) as c2, SUM(a.com) as c3,SUM(a.orc) as c4,SUM(a.colfee) as c5, (SUM(a.payment)-SUM(a.com)-SUM(a.orc)-SUM(a.colfee)) as c6 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%Y') ='" & yearDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "' GROUP BY DATE_FORMAT(STR_TO_DATE(a.date_, '%d/%m/%Y'),'%Y')"

        End If

        '   myCommand.CommandText = "SELECT a.date_ as c1,a.payment as c2, a.com as c3, a.orc as c4, a.colfee as c5, (a.payment-a.com-a.orc-a.colfee) as c6 FROM paymenttbl a  INNER JOIN membertbl b on a.cid=b.id WHERE DATE_FORMAT(STR_TO_DATE(date_, '%d/%m/%Y'),'%d/%m/%Y') ='" & dayDateTimePicker.Text & "' and b.collector='" & refcmb.Text & "'"
        myCommand.Parameters.Clear()
        dtRpt.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtRpt)

        frmReport.rptEnrolReport.SetDataSource(dtRpt)
        frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
        frmReport.Show()
    End Sub
End Class