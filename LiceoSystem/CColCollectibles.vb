Imports System.Globalization
Public Class CColCollectibles
    Public Sub displayCol()
        cmbcol.Items.Clear()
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
            cmbcol.Items.Add(tmpName)
        Next

    End Sub
    Public Function searchPlan(ByVal plan As String) As String
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From plantbl where plan ='" & plan & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim planN As String = dtCol.Rows(0)("plan")
            Dim planA As String = dtCol.Rows(0)("pay")
            Return planN & "=" & planA
        Else
            Return ""
        End If
    End Function
    Public Function getPlanAmt(ByVal plan As String) As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From plantbl where plan ='" & plan & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then

            Dim planA As Double = dtCol.Rows(0)("pay")
            Return planA
        Else
            Return 0
        End If
    End Function
    Public Function searchLastMonthPaid(ByVal cid As String) As String
        Try
            Dim dtCol, dtCol_ As New DataTable
            myCommand.CommandText = "Select max(id) as val From  ledgertbl where cid ='" & cid & "' and payment>0"
            myDataAdapter.SelectCommand = myCommand
            dtCol.Rows.Clear()
            myDataAdapter.Fill(dtCol)
            If dtCol.Rows.Count > 0 Then
                Dim valID As String = dtCol.Rows(0)("val")
                myCommand.CommandText = "Select month From  ledgertbl where id ='" & valID & "' and payment>0"
                myDataAdapter.SelectCommand = myCommand
                dtCol_.Rows.Clear()
                myDataAdapter.Fill(dtCol_)
                If dtCol_.Rows.Count > 0 Then
                    Dim maxMonth As String = dtCol_.Rows(0)("month")
                    Dim date_ As DateTime = DateTime.ParseExact(maxMonth, "MM/yyyy", CultureInfo.InvariantCulture)
                    Dim formatDate As String = date_.ToString("MMMM")
                    Return formatDate
                Else
                    Return ""
                End If


            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
       
    End Function
    Public Function searchLastdatePaid(ByVal cid As String) As String
        Try
            Dim dtCol, dtCol_ As New DataTable
            myCommand.CommandText = "Select max(id) as val From  ledgertbl where cid ='" & cid & "' and payment>0"
            myDataAdapter.SelectCommand = myCommand
            dtCol.Rows.Clear()
            myDataAdapter.Fill(dtCol)
            If dtCol.Rows.Count > 0 Then
                Dim valID As String = dtCol.Rows(0)("val")
                myCommand.CommandText = "Select date_ From  ledgertbl where id ='" & valID & "' and payment>0"
                myDataAdapter.SelectCommand = myCommand
                dtCol_.Rows.Clear()
                myDataAdapter.Fill(dtCol_)
                If dtCol_.Rows.Count > 0 Then
                    Dim maxDate As String = dtCol_.Rows(0)("date_")
                    Dim date_ As DateTime = DateTime.ParseExact(maxDate, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                    Dim formatDate As String = date_.ToString("dd/MM/yyyy")
                    Return formatDate
                Else
                    Return ""
                End If


            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
      
    End Function
    Public Function noMonthPaid(ByVal cid As String) As Integer
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From  ledgertbl where cid ='" & cid & "' and payment<>0 and date_<>''"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then

            Return dtCol.Rows.Count
        Else
            Return 0
        End If
    End Function
    Public Function checkPast(ByVal cid As String, ByVal selDate As Date) As String
        Dim dpVal As String = ""
        Dim dtDate As New DataTable
        myCommand.CommandText = " Select * FROM ledgertbl WHERE   cid='" & cid & "' and date_=''"
        myDataAdapter.SelectCommand = myCommand
        dtDate.Rows.Clear()
        myDataAdapter.Fill(dtDate)
        If dtDate.Rows.Count > 0 Then
            Dim num As Integer = dtDate.Rows.Count
            For i As Integer = 0 To num - 1
                Dim date_ As Date = dtDate.Rows(i)("month")
                Dim date_s As String = dtDate.Rows(i)("month")
                Dim diff As Integer = DateDiff(DateInterval.Month, selDate, date_)
                If diff < 0 Then
                    Dim date_c As DateTime = DateTime.ParseExact(date_s, "MM/yyyy", CultureInfo.InvariantCulture)
                    Dim formatDate As String = date_c.ToString("MMMM")
                    dpVal = dpVal & formatDate & "-"
                End If
            Next
            Return dpVal
        Else
            Return dpVal
        End If
    End Function
    Public Function checkPastNo(ByVal cid As String, ByVal selDate As Date) As Integer
        Dim dpVal As Integer = 0
        Dim dtDate As New DataTable
        myCommand.CommandText = " Select * FROM ledgertbl WHERE   cid='" & cid & "' and date_=''"
        myDataAdapter.SelectCommand = myCommand
        dtDate.Rows.Clear()
        myDataAdapter.Fill(dtDate)
        If dtDate.Rows.Count > 0 Then
            Dim num As Integer = dtDate.Rows.Count
            For i As Integer = 0 To num - 1
                Dim date_ As Date = dtDate.Rows(i)("month")

                Dim diff As Integer = DateDiff(DateInterval.Month, selDate, date_)
                If diff < 0 Then
                    dpVal = dpVal + 1
                End If
            Next
            Return dpVal
        Else
            Return dpVal
        End If
    End Function

    Private Sub CColCollectibles_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        displayCol()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        If cmbcol.Text = "" Then
            MessageBox.Show("Please select collector!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        myCommand.CommandText = "DELETE FROM  memreporttbl"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()


        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl where collector='" & cmbcol.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim num As Integer
            num = dtCol.Rows.Count

            For i As Integer = 0 To num - 1

                Dim id, ma, name, mi, mem, agent, plan, cont, addc, addb, addp, lmp, ldp, um As String
                Dim nomp As Integer
                Dim pdue As Double
                id = dtCol.Rows(i)("id")

                ma = dtCol.Rows(i)("edate")
                mi = dtCol.Rows(i)("mname")
                name = dtCol.Rows(i)("lname") & " " & dtCol.Rows(i)("fname") & " " & mi(0) & "."
                mem = dtCol.Rows(i)("member")
                agent = dtCol.Rows(i)("agent")
                cont = dtCol.Rows(i)("phone")
                addc = dtCol.Rows(i)("resAdd")
                addb = dtCol.Rows(i)("resBgry")
                addp = dtCol.Rows(i)("resPrk")
                plan = searchPlan(dtCol.Rows(i)("plan"))
                lmp = searchLastMonthPaid(id)
                ' lmp = ""
                nomp = noMonthPaid(id)
                ldp = searchLastdatePaid(id)
                ' ldp = ""
                um = checkPast(id, dtNow.Text)
                pdue = checkPastNo(id, dtNow.Text) * getPlanAmt(dtCol.Rows(i)("plan"))

                myCommand.CommandText = "INSERT INTO   memreporttbl() VALUES(" & id & ",'" & ma & "','" & name & "','" & mem & "','" & agent & "','" & plan & "','" & lmp & "','" & nomp & "','" & ldp & "','" & um & "','" & pdue & "','" & cont & "','" & addc & "','" & addb & "','" & addp & "')"
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()

            Next

        End If
        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "CCollectibles.rpt")
        Dim controls() As String = {"txtcol"}
        Dim values() As String = {cmbcol.Text}

        For i As Integer = 0 To values.Length - 1
            Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
            myTextObjectOnReport.Text = values(i)
        Next
        myCommand.CommandText = "SELECT  ma as c1, name as c2, mem as c3, agent as c4, plan as c5, lmp as c6, nomp as c7, ldp as c8, um as c9, pd as c10, cn as c11, CONCAT(city,' ',brgy,' ',prk) as c12 FROM memreporttbl ORDER BY city,brgy,prk"
        myCommand.Parameters.Clear()
        dtRpt.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtRpt)

        frmReport.rptEnrolReport.SetDataSource(dtRpt)
        frmReport.CrystalReportViewer1.ReportSource = frmReport.rptEnrolReport
        frmReport.Show()
    End Sub
End Class