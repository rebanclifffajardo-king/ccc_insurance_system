Public Class CSenLedger
    Dim dName1, dName2, dName3, dName4, dName5, dName6, dName7, dName8, dName9, dName10 As String
    Dim dMemID(10) As String
    Dim dMem(10) As String
    Dim rowval, rowvalR As Integer
    Public Sub displaycluster()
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
    Public Sub addClient()
        Try



            myCommand.CommandText = "DELETE FROM reporttbl"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

            Dim dtAll As New DataTable
            myCommand.CommandText = "Select  seniorcittbl.id,CONCAT(seniorcittbl.fname,' ',seniorcittbl.lname) as name from seniorcittbl INNER JOIN memclustertbl ON seniorcittbl.id=memclustertbl.cid WHERE memclustertbl.status='active' and memclustertbl.cluster='" & cmbcluster.Text & "'"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Dim num As Integer = dtAll.Rows.Count
                Dim tmpName, tmpID As String
                For i As Integer = 0 To num - 1
                    tmpName = dtAll.Rows(i)("name")
                    tmpID = dtAll.Rows(i)("id")
                    myCommand.CommandText = "INSERT INTO reporttbl(month) VALUES('" & tmpName & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                    Dim numArr As Integer = dMemID.Length
                    For j As Integer = 0 To numArr - 1
                        Dim tmpIDA As String = dMemID(j)
                        Dim dtCol As New DataTable
                        myCommand.CommandText = "Select payment,date_ from senledtbl WHERE cid='" & tmpID & "' and  payfor='" & tmpIDA & "'"
                        myDataAdapter.SelectCommand = myCommand
                        dtCol.Rows.Clear()
                        myDataAdapter.Fill(dtCol)

                        If dtCol.Rows.Count > 0 Then
                            Dim numArrA As Integer = dtCol.Rows.Count
                            Dim tmpPaymentA = dtCol.Rows(0)("payment")
                            Dim tmpDateA = dtCol.Rows(0)("date_")

                            myCommand.CommandText = "UPDATE  reporttbl SET amt" & (j + 1) & "='" & tmpPaymentA & "',date" & (j + 1) & "='" & tmpDateA & "' where month ='" & tmpName & " ' "
                            myCommand.Parameters.Clear()
                            myCommand.ExecuteNonQuery()



                        End If


                    Next
                   
                Next


            End If




        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try

    End Sub
    Public Sub addDMemberFirst()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select * from seniorcittbl INNER JOIN memclustertbl ON seniorcittbl.id=memclustertbl.cid WHERE memclustertbl.cluster='" & cmbcluster.Text & "' and memclustertbl.status='deceased' "

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                If dtAll.Rows.Count > 10 Then
                    cmbpage.Items.Clear()
                    rowval = (dtAll.Rows.Count / 10)
                    rowvalR = (dtAll.Rows.Count Mod 10)
                    For i As Integer = 0 To rowval - 1
                        cmbpage.Items.Add(i + 1)
                    Next
                    If rowvalR <> 0 Then
                        cmbpage.Items.Add(rowval + 1)
                    End If
                Else
                    cmbpage.Items.Clear()
                    cmbpage.Items.Add(1)
                End If
                cmbpage.Text = "1"
            Else
                cmbpage.Items.Clear()
                cmbpage.Items.Add(1)
                cmbpage.Text = "1"
            End If



        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub


    Public Sub addDMember(ByVal limitS As Integer, ByVal limitE As Integer)
        Try

            Dim dtAll As New DataTable
            myCommand.CommandText = "Select seniorcittbl.id,CONCAT(seniorcittbl.lname) as name from seniorcittbl INNER JOIN memclustertbl ON seniorcittbl.id=memclustertbl.cid WHERE memclustertbl.cluster='" & cmbcluster.Text & "' and memclustertbl.status='deceased' LIMIT " & limitS & "," & limitE & ""

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then

                Dim num As Integer = dtAll.Rows.Count
                Dim tmpName, tmpID As String

                For i As Integer = 0 To num - 1
                    tmpName = dtAll.Rows(i)("name")
                    tmpID = dtAll.Rows(i)("id")

                    dMem(i) = tmpName
                    dMemID(i) = tmpID

                Next

                dName1 = dMem(0)
                dName2 = dMem(1)
                dName3 = dMem(2)
                dName4 = dMem(3)
                dName5 = dMem(4)
                dName6 = dMem(5)
                dName7 = dMem(6)
                dName8 = dMem(7)
                dName9 = dMem(8)
                dName10 = dMem(9)
            End If




        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try

    End Sub
    Public Sub addDMemberfiltered()

    End Sub
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If cmbcluster.Text = "" Then
            MessageBox.Show("Please select cluster!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If cmbpage.Text = "" Then
            MessageBox.Show("Please select Page Number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        dName1 = ""
        dName2 = ""
        dName3 = ""
        dName4 = ""
        dName5 = ""
        dName6 = ""
        dName7 = ""
        dName8 = ""
        dName9 = ""
        dName10 = ""

        Dim limitE As Integer = Integer.Parse(cmbpage.Text) * 10
        Dim limitS As Integer = limitE - 10


        dMem(0) = ""
        dMem(1) = ""
        dMem(2) = ""
        dMem(3) = ""
        dMem(4) = ""
        dMem(5) = ""
        dMem(6) = ""
        dMem(7) = ""
        dMem(8) = ""
        dMem(9) = ""

        dMemID(0) = ""
        dMemID(1) = ""
        dMemID(2) = ""
        dMemID(3) = ""
        dMemID(4) = ""
        dMemID(5) = ""
        dMemID(6) = ""
        dMemID(7) = ""
        dMemID(8) = ""
        dMemID(9) = ""

        addDMember(limitS, limitE)
        addClient()

        Dim rowValN As Integer
        If rowval <= 0 Then
            rowValN = 1
        End If

        If rowvalR > 0 Then
            rowValN = rowval + 1
        End If

        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "SeniorLedger.rpt")
        Dim controls() As String = {"txtpage", "txtcluster", "Text29", "Text30", "Text31", "Text32", "Text33", "Text34", "Text35", "Text36", "Text37", "Text38", "totamt1", "totamt2", "totamt3", "totamt4", "totamt5", "totamt6", "totamt7", "totamt8", "totamt9", "totamt10"}
        Dim values() As String = {"Page " & cmbpage.Text & " of " & rowValN, cmbcluster.Text, dName1, dName2, dName3, dName4, dName5, dName6, dName7, dName8, dName9, dName10, totamt1_(), totamt2_(), totamt3_(), totamt4_(), totamt5_(), totamt6_(), totamt7_(), totamt8_(), totamt9_(), totamt10_()}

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

    Private Sub CSenLedger_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        displaycluster()
    End Sub
    Public Function totamt1_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt1) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt2_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt2) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt3_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt3) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt4_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt4) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt5_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt5) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt6_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt6) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt7_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt7) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt8_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt8) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt9_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt9) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function
    Public Function totamt10_() As String
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select sum(amt10) as amt from reporttbl"

            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                Return dtAll.Rows(0)("amt")
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try

    End Function

    Private Sub cmbcluster_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbcluster.SelectedIndexChanged
        addDMemberFirst()
    End Sub
End Class