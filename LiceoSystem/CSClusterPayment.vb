Public Class CSClusterPayment
    Dim sqlC As String
    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select id,CONCAT(fname,' ',mname,' ',lname) as name from seniorcittbl"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView.DataSource = dtAll

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Private Sub PayloadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "   Select senledtbl.payfor,senledtbl.name,senledtbl.payment,senledtbl.date_ from senledtbl   where senledtbl.cid='" & idLabel.Text & "' "
            sqlC = "   Select a.name as c1,a.payment as c2,a.date_ as c3 from senledtbl a   where a.cid='" & idLabel.Text & "' "
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            payDataGridView.DataSource = dtAll
            payDataGridView.RowHeadersVisible = False

            For i = 0 To payDataGridView.Rows.Count - 1
                Me.payDataGridView.Columns("payfor").Visible = False
                If payDataGridView.Rows(i).Cells(2).Value <> 0 Then
                    payDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.MistyRose
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Private Sub clear()
        idLabel.Text = "-"
        nameLabel.Text = "-"
        colLabel.Text = "-"
        agLabel.Text = "-"
        orTextBox.Text = ""
        totpayLabel.Text = "-"

    End Sub
    Public Function checkOR() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From paymenttbl where  ornum='" & orTextBox.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Sub savePayment()

        myCommand.CommandText = "INSERT INTO  paymenttbl() VALUES('','" & _
       idLabel.Text & "','" & totpayLabel.Text & "','0','0','0','" & orDateTimePicker.Text & "','" & orTextBox.Text & "','Cashier',false,'" & colLabel.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        myCommand.CommandText = "UPDATE  senledtbl SET payment='" & totpayLabel.Text & "',date_='" & orDateTimePicker.Text & "' where cid ='" & idLabel.Text & "' and payfor='" & payforLabel.Text & "'"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        '  loadtoGrid()




    End Sub

    Public Function totPay() As Double
        Try
            Dim dtCol As New DataTable
            myCommand.CommandText = "Select sum(payment) as pay From senledtbl where  cid='" & idLabel.Text & "'"
            myDataAdapter.SelectCommand = myCommand
            dtCol.Rows.Clear()
            myDataAdapter.Fill(dtCol)
            If dtCol.Rows.Count > 0 Then
                Return dtCol.Rows(0)("pay")
            Else
                Return 0.0
            End If
        Catch ex As Exception
            Return 0.0
        End Try

    End Function
    Public Function PayDiv() As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From splantbl where  plan='" & planLabel.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return dtCol.Rows(0)("paydiv")
        Else
            Return 0.0
        End If
    End Function

    Public Function totBal() As Integer
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From senledtbl where  cid='" & idLabel.Text & "' and payment=0"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return dtCol.Rows.Count
        Else
            Return 0.0
        End If
    End Function
    Private Sub CSClusterPayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()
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
            Label14.Visible = False
            changeLabel.Visible = False
            PayloadtoGrid()
            totalLabel.Text = totPay()
            totbalLabel.Text = totBal() * PayDiv()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub payDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles payDataGridView.CellClick
        Dim valPayFor As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payfor").Value
        Dim valPayForN As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("name").Value

        Dim val As Double = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payment").Value

        If val <> 0 Then
            MessageBox.Show("That account is already been paid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            payforLabel.Text = "-"
            Exit Sub
        End If
        totpayLabel.Text = PayDiv()
        payforLabel.Text = valPayFor
        payfornameLabel.Text = valPayForN

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If nameLabel.Text = "-" Then
            MessageBox.Show("Please select account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If payforLabel.Text = "-" Then
            MessageBox.Show("Please select account to pay!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If orTextBox.Text = "" Then
            MessageBox.Show("Please enter the OR Number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        '  If checkOR() Then
        'MessageBox.Show("That OR Number is already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ' Exit Sub
        '  End If
        Dim orValue As Double = Double.Parse(totpayLabel.Text)
        Dim myValue As String = InputBox("Total Amount to Pay:" & orValue & vbNewLine & vbNewLine & vbNewLine & "Enter Amount", "Payment", "0")
        Dim myValue_ As Double
        If myValue = "" Then
            Exit Sub
        Else
            myValue_ = Double.Parse(myValue)
        End If


        If myValue_ < orValue Then
            MessageBox.Show("Not enough amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Label14.Visible = True
        changeLabel.Visible = True
        changeLabel.Text = myValue_ - orValue
        savePayment()

        MessageBox.Show("Payment Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        totalLabel.Text = totPay()
        totbalLabel.Text = totBal() * PayDiv()
        PayloadtoGrid()
        orTextBox.Clear()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()

    End Sub

    Private Sub srchTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles srchTextBox.TextChanged
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select id,CONCAT(fname,' ',mname,' ',lname) as name From seniorcittbl  WHERE id  like '%" & srchTextBox.Text & "%' or fname  like '%" & srchTextBox.Text & "%' or mname  like '%" & srchTextBox.Text & "%'  or lname  like '%" & srchTextBox.Text & "%'"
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

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim dtRpt As New DataTable
        frmReport.rptEnrolReport.Load(My.Settings.ReportsPath & "SLedger.rpt")
        Dim controls() As String = {"nametxt", "totamt", "totbal"}
        Dim values() As String = {nameLabel.Text, totalLabel.Text, totbalLabel.Text}

        For i As Integer = 0 To values.Length - 1
            Dim myTextObjectOnReport = CType(frmReport.rptEnrolReport.ReportDefinition.ReportObjects.Item(controls(i)), CrystalDecisions.CrystalReports.Engine.TextObject)
            myTextObjectOnReport.Text = values(i)
        Next
        myCommand.CommandText = sqlC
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
            myCommand.CommandText = "Select * From seniorcittbl  WHERE id ='" & userDataGridView.Rows(e.RowIndex).Cells("id").Value & "' "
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
                Label14.Visible = False
                changeLabel.Visible = False
                PayloadtoGrid()
                totalLabel.Text = totPay()
                totbalLabel.Text = totBal() * PayDiv()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim myAccount As String = InputBox("Enter Admin Password:", "Security Delete", "")
        If checkSecPass(myAccount) Then
            If MessageBox.Show("Are you sure you want to delete this payment?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                deletePay()
            End If
        Else
            MessageBox.Show("Wrong admin password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

     

    End Sub
    Function checkSecPass(ByVal pass As String)
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From usertbl  WHERE password ='" & pass & "' and type='admin' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Sub deletePay()
        Try
            Dim valPayFor As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payfor").Value
            Dim valPayForN As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("name").Value
            Dim datePayForN As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("date_").Value


            ' myCommand.CommandText = "UPDATE senledtbl SET payment=0,date_='' where cid='" & idLabel.Text & "' and payfor='" & valPayFor & "' and name='" & valPayForN & "'"
            'myCommand.Parameters.Clear()
            ' myCommand.ExecuteNonQuery()


            myCommand.CommandText = "DELETE FROM senledtbl where cid='" & idLabel.Text & "' and payfor='" & valPayFor & "' and name='" & valPayForN & "' "
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()


            myCommand.CommandText = "DELETE FROM paymenttbl where cid='" & idLabel.Text & "' and payment='" & PayDiv() & "' and date_='" & datePayForN & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()


            PayloadtoGrid()
            
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
End Class