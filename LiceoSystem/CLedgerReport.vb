Imports System.Globalization
Public Class CLedgerReport
    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select id,CONCAT(fname,' ',mname,' ',lname) as name from membertbl"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView.DataSource = dtAll

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Sub addMonth()
        myCommand.CommandText = "DELETE FROM reporttbl"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('JAN')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('FEB')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('MAR')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('APR')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('MAY')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('JUNE')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('JULY')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('AUG')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('SEP')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('OCT')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('NOV')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('DEC')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
    End Sub
    Public Sub firstMonth()
        Dim dateV_ As DateTime = DateTime.ParseExact(edateLabel.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim dateV1_ As String = dateV_.ToString("MM/yyyy")

        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From ledgertbl  WHERE cid ='" & idLabel.Text & "' and month='" & dateV1_ & "'"
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim date_ As DateTime = DateTime.ParseExact(dtCol.Rows(0)("month"), "MM/yyyy", CultureInfo.InvariantCulture)
            'Dim formatDate As String = date_.ToString("MM/yyyy")
            Dim formatDay As String = date_.ToString("MMMM")
            Dim amtTmp As Double = dtCol.Rows(0)("payment")
            Dim amtString, dateString As String
            If amtTmp <> 0 Then
                amtString = dtCol.Rows(0)("payment").ToString
                dateString = dtCol.Rows(0)("date_").ToString
            Else
                amtString = ""
                dateString = ""
            End If
            '   MsgBox(formatDay & " " & amtString)
            If formatDay = "January" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='JAN' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "February" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='FEB' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "March" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='MAR' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "April" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='APR' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "May" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='MAY' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "June" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='JUNE' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "July" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='JULY' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "August" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='AUG' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "September" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='SEP' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "October" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='OCT' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "November" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='NOV' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            ElseIf formatDay = "December" Then
                myCommand.CommandText = "UPDATE  reporttbl SET amt1='" & amtString & "',date1='" & dateString & "' where month ='DEC' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            End If

        End If
    End Sub
    Public Sub tryLedger()
        Dim yr As Integer = 10
        Dim dateV_ As DateTime = DateTime.ParseExact(edateLabel.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim dateV1_ As String = dateV_.ToString("MM/yyyy")
        Dim date_month As DateTime = Convert.ToDateTime(dateV1_)
        Dim date_yrAdd As DateTime

        For x As Integer = 0 To yr - 1
            date_yrAdd = date_month.AddYears(x)
            Dim date_yrAddString As String = date_yrAdd.ToString("yyyy")

            Dim dtCol As New DataTable
            myCommand.CommandText = "Select * From ledgertbl  WHERE cid ='" & idLabel.Text & "' and DATE_FORMAT(STR_TO_DATE(month, '%m/%Y'),'%Y') ='" & date_yrAddString & "'"
            myCommand.Parameters.Clear()
            dtCol.Rows.Clear()
            myDataAdapter.SelectCommand = myCommand
            myDataAdapter.Fill(dtCol)

            If dtCol.Rows.Count > 0 Then
                Dim lnum As Integer = dtCol.Rows.Count
                For i As Integer = 0 To lnum - 1
                    Dim amount As Double = dtCol.Rows(i)("payment")
                    Dim dateM As String = dtCol.Rows(i)("date_")
                    Dim monthM As String = dtCol.Rows(i)("month")
                    Dim dateM_ As DateTime = DateTime.ParseExact(monthM, "MM/yyyy", CultureInfo.InvariantCulture)
                    Dim date_DayAddString As String = dateM_.ToString("MMMM")


                    Dim amtString, dateString As String
                    If amount <> 0 Then
                        amtString = dtCol.Rows(i)("payment").ToString
                        dateString = dtCol.Rows(i)("date_").ToString
                    Else
                        amtString = ""
                        dateString = ""
                    End If
                    If date_DayAddString = "January" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='JAN' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "February" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='FEB' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "March" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='MAR' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "April" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='APR' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "May" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='MAY' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "June" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='JUNE' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "July" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='JULY' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "August" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='AUG' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "September" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='SEP' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "October" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='OCT' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "November" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='NOV' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    ElseIf date_DayAddString = "December" Then
                        myCommand.CommandText = "UPDATE  reporttbl SET amt" & (x + 1) & "='" & amtString & "',date" & (x + 1) & "='" & dateString & "' where month ='DEC' "
                        myCommand.Parameters.Clear()
                        myCommand.ExecuteNonQuery()
                    End If

                    
                Next

               
            End If



        Next







    End Sub

    Public Function checkPast() As Double
        Dim dtCol As New DataTable
        Dim edateVal, orPlan As String
        Dim orPay As Double
        edateVal = ""
        myCommand.CommandText = "Select * From membertbl where  id='" & idLabel.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            edateVal = dtCol.Rows(0)("edate")
            orPlan = dtCol.Rows(0)("plan")
            If orPlan = "PLAN 1 A" Then
                orPay = 100
            ElseIf orPlan = "PLAN 1 B" Then
                orPay = 100
            ElseIf orPlan = "PLAN 2" Then
                orPay = 200
            ElseIf orPlan = "PLAN 150" Then
                orPay = 150
            End If
        End If
        Dim date_e As DateTime = DateTime.ParseExact(edateVal, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim date_n As DateTime = DateTime.ParseExact(Date.Today, "dd/MM/yyyy", CultureInfo.InvariantCulture)

        Dim formatDate_e As String = date_e.ToString("MM/yyyy")
        Dim formatDate_n As String = date_n.ToString("MM/yyyy")

        Dim dueDate, curDate_ As Date
        dueDate = formatDate_e
        curDate_ = formatDate_n
        Dim diff As Integer
        diff = DateDiff(DateInterval.Month, dueDate, curDate_)
        Dim mustPay As Double = (diff + 1) * orPay
        '  MsgBox((diff + 1) & " " & mustPay)

        Dim date_month As DateTime = Convert.ToDateTime(formatDate_e)
        Dim date_monthAdd As DateTime = date_month.AddMonths(-1)

        Dim totPaid As Double = 0
        Dim num As Integer = diff + 1
        For i As Integer = 0 To num - 1
            date_monthAdd = date_month.AddMonths(i)
            Dim date_monthAddString As String = date_monthAdd.ToString("MM/yyyy")
            ' MsgBox(date_monthAddString)

            Dim dtCol_ As New DataTable

            myCommand.CommandText = "Select * From ledgertbl where  cid='" & idLabel.Text & "' and month='" & date_monthAddString & "'"
            myDataAdapter.SelectCommand = myCommand
            dtCol_.Rows.Clear()
            myDataAdapter.Fill(dtCol_)
            If dtCol_.Rows.Count > 0 Then

                totPaid = totPaid + Double.Parse(dtCol_.Rows(0)("payment"))
            Else
                totPaid = totPaid + 0
            End If

        Next
        '   MsgBox(totPaid)
        If totPaid > mustPay Then
            Return totPaid
        Else
            Return (mustPay - totPaid)
        End If
    End Function


    Public Function totAmt() As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(payment) as tot From ledgertbl  WHERE cid ='" & idLabel.Text & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            If dtCol.Rows(0)("tot").ToString <> "" Then
                Return Double.Parse(dtCol.Rows(0)("tot").ToString)
            Else
                Return 0.0
            End If

        Else
            Return 0.0
        End If
    End Function
    Private Sub srchTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles srchTextBox.TextChanged
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select id,CONCAT(fname,' ',mname,' ',lname) as name From membertbl  WHERE id  like '%" & srchTextBox.Text & "%' or fname  like '%" & srchTextBox.Text & "%' or mname  like '%" & srchTextBox.Text & "%'  or lname  like '%" & srchTextBox.Text & "%'"
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            userDataGridView.DataSource = dtCol
        Else
            userDataGridView.DataSource = Nothing
        End If
    End Sub

    Private Sub CLedgerReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()
    End Sub

    Private Sub userDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellClick
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl  WHERE id ='" & userDataGridView.Rows(e.RowIndex).Cells("id").Value & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            idLabel.Text = userDataGridView.Rows(e.RowIndex).Cells("id").Value
            nameLabel.Text = userDataGridView.Rows(e.RowIndex).Cells("name").Value
            planLabel.Text = dtCol.Rows(0)("plan")
            colLabel.Text = dtCol.Rows(0)("collector")
            agLabel.Text = dtCol.Rows(0)("agent")
            edateLabel.Text = dtCol.Rows(0)("edate")
            addLabel.Text = dtCol.Rows(0)("resAdd")
            conLabel.Text = dtCol.Rows(0)("phone")
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If nameLabel.Text = "-" Then
            MessageBox.Show("Please select account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        addMonth()
        tryLedger()
        '    checkPast()

        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CPaymentReport.rpt")
        Dim controls() As String = {"nameTxt", "addTxt", "contxt", "optTxt", "totamt", "pastTxt"}
        Dim values() As String = {nameLabel.Text, addLabel.Text, conLabel.Text, planLabel.Text, totAmt(), checkPast()}

        For i As Integer = 0 To values.Length - 1
            Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
            myTextObjectOnReport.Text = values(i)
        Next
        myCommand.CommandText = "SELECT  month as c1, amt1 as c2, date1 as c3, amt2 as c4, date2 as c5,amt3 as c6, date3 as c7,amt4 as c8, date4 as c9,amt5 as c10, date5 as c11,amt6 as c12, date6 as c13,amt7 as c14, date7 as c15,amt8 as c16, date8 as c17,amt9 as c18, date9 as c19,amt10 as c20, date10 as c21 FROM reporttbl "
        myCommand.Parameters.Clear()
        dtRpt.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtRpt)

        frmReport.rptEnrolReport.SetDataSource(dtRpt)
        frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
        frmReport.Show()
    End Sub

    Private Sub userDataGridView_RowEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.RowEnter
        Try
            Dim dtCol As New DataTable
            myCommand.CommandText = "Select * From membertbl  WHERE id ='" & userDataGridView.Rows(e.RowIndex).Cells("id").Value & "' "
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
                edateLabel.Text = dtCol.Rows(0)("edate")
                addLabel.Text = dtCol.Rows(0)("resAdd")
                conLabel.Text = dtCol.Rows(0)("phone")
            End If
        Catch ex As Exception

        End Try
        
    End Sub
End Class