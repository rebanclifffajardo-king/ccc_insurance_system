Public Class CPayment
    Dim pay, com, orc, cf, pay1, com1, orc1, cf1, pay2, com2, orc2, cf2 As Double
    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select id,CONCAT(fname,' ',mname,' ',lname) as name from membertbl"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView.DataSource = dtAll
            '    userDataGridView.RowHeadersVisible = False

            
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Function month1yrpay() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From ledgertbl where  cid='" & idLabel.Text & "' and payment<>0 "
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count >= 12 And dtCol.Rows.Count < 24 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Function month2yrpay() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From ledgertbl where  cid='" & idLabel.Text & "' and payment<>0 "
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count >= 24 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Function totPay() As Double
       
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select sum(payment) as pay From ledgertbl where  cid='" & idLabel.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return dtCol.Rows(0)("pay")
        Else
            Return 0.0
        End If
    End Function
    Public Function getAmt() As Double
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From plantbl where  plan='" & planLabel.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return dtCol.Rows(0)("pay")
        Else
            Return False
        End If
    End Function
    Public Function accStat() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl where  id='" & idLabel.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return dtCol.Rows(0)("upgrade")
        Else
            Return False
        End If
    End Function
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

    Public Function checkPast(ByVal selDate As Date) As Boolean
        Dim dtDate As New DataTable
        myCommand.CommandText = " Select * FROM ledgertbl WHERE   cid='" & idLabel.Text & "' and date_=''"
        myDataAdapter.SelectCommand = myCommand
        dtDate.Rows.Clear()
        myDataAdapter.Fill(dtDate)
        If dtDate.Rows.Count > 0 Then
            Dim num As Integer = dtDate.Rows.Count
            For i As Integer = 0 To num - 1
                Dim date_ As Date = dtDate.Rows(i)("month")
                Dim diff As Integer = DateDiff(DateInterval.Month, selDate, date_)
                If diff < 0 Then
                    Return True
                End If
            Next
        Else
            Return False
        End If
    End Function
    Private Sub PayloadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select month,payment,date_ from ledgertbl where cid='" & idLabel.Text & "' ORDER BY id"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            payDataGridView.DataSource = dtAll
            payDataGridView.RowHeadersVisible = False
            For i = 0 To payDataGridView.Rows.Count - 1
                If payDataGridView.Rows(i).Cells(1).Value <> 0 Then
                    payDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.MistyRose
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Sub setPayment(ByVal plan As String)
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  * From plantbl where plan='" & plan & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            totpayLabel.Text = dtCol.Rows(0)("pay")
            pay = dtCol.Rows(0)("pay")
            orc = dtCol.Rows(0)("orc")
            com = dtCol.Rows(0)("com")
            cf = dtCol.Rows(0)("cf")
            pay1 = dtCol.Rows(0)("pay1")
            orc1 = dtCol.Rows(0)("orc1")
            com1 = dtCol.Rows(0)("com1")
            cf1 = dtCol.Rows(0)("cf1")
            pay2 = dtCol.Rows(0)("pay2")
            orc2 = dtCol.Rows(0)("orc2")
            com2 = dtCol.Rows(0)("com2")
            cf2 = dtCol.Rows(0)("cf2")
        Else
            pay = 0
            com = 0
            orc = 0
            cf = 0
            pay1 = 0
            com1 = 0
            orc1 = 0
            cf1 = 0
            pay2 = 0
            com2 = 0
            orc2 = 0
            cf2 = 0
        End If
       
    End Sub
    Public Sub setInc()


        If month1yrpay() And pay1 > 0 Then
            orc = orc1
            com = com1
        End If
        If month2yrpay() And pay2 > 0 Then
            orc = orc2
            com = com2
        End If

        If colRadioButton.Checked = True Then


            comLabel.Text = com
            orcLabel.Text = orc
            colfeeLabel.Text = cf

        Else
            comLabel.Text = com
            orcLabel.Text = orc
            colfeeLabel.Text = 0
        End If
    End Sub
    Public Sub genBal()
        Dim valTmp As Double = pay
        Dim valtot As Double = 0
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  * From ledgertbl where cid='" & idLabel.Text & "' and payment<>0 "
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpPay As Double
            tmpPay = valTmp - Double.Parse(dtCol.Rows(i)("payment"))
            valtot = valtot + tmpPay
        Next
        totpayLabel.Text = valtot + valTmp
    End Sub

    Public Sub clear()
        idLabel.Text = "-"
        nameLabel.Text = "-"
        planLabel.Text = "-"
        colLabel.Text = "-"
        agLabel.Text = "-"
        monthLabel.Text = "-"
        totpayLabel.Text = "-"
        comLabel.Text = "0.00"
        orcLabel.Text = "0.00"
        colfeeLabel.Text = "0.00"

    End Sub
    Public Sub savePayment()
        myCommand.CommandText = "UPDATE  ledgertbl SET payment='" & totpayLabel.Text & "',date_='" & orDateTimePicker.Text & "' where cid ='" & idLabel.Text & "' and month='" & monthLabel.Text & "'"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        Dim payby As String
        If colRadioButton.Checked = True Then
            payby = "Collector"
        Else
            payby = "Cashier"
        End If
        myCommand.CommandText = "INSERT INTO  paymenttbl() VALUES('','" & _
       idLabel.Text & "','" & totpayLabel.Text & "','" & comLabel.Text & "','" & orcLabel.Text & "','" & colfeeLabel.Text & "','" & orDateTimePicker.Text & "','" & orTextBox.Text & "','" & payby & "',false,'" & colLabel.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        PayloadtoGrid()
        totalLabel.Text = totPay()

        myCommand.CommandText = "UPDATE  membertbl SET upgrade=false where id ='" & idLabel.Text & "' "
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

    End Sub

    Public Sub savePaymentAdv(ByVal amt As Double, ByVal oramt As Double)
        Dim divisor As Double = amt / getAmt()
        Dim divisor_ As Integer = amt \ getAmt()
        Dim divisorLed As Double = amt / oramt
        Dim divisor_Led As Integer = amt \ oramt
        Dim remainder As Double = divisor - divisor_
       
        '  MsgBox(divisor & " " & divisor_)
        'add
        Dim date_month As DateTime = Convert.ToDateTime(monthLabel.Text)
        Dim date_monthAdd As DateTime = date_month.AddMonths(-1)


        For i As Integer = 0 To divisor_Led - 1
            date_monthAdd = date_month.AddMonths(i)
            Dim date_monthAddString As String = date_monthAdd.ToString("MM/yyyy")
            myCommand.CommandText = "UPDATE  ledgertbl SET payment='" & totpayLabel.Text & "',date_='" & orDateTimePicker.Text & "' where cid ='" & idLabel.Text & "' and month='" & date_monthAddString & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()
        Next
        If amt <> getAmt() Then
            If remainder > 0 Then
                date_monthAdd = date_month.AddMonths(divisor_Led)
                Dim date_monthAddString As String = date_monthAdd.ToString("MM/yyyy")
                Dim amtRem As Double = remainder * oramt
                myCommand.CommandText = "UPDATE  ledgertbl SET payment='" & getAmt() & "',date_='" & orDateTimePicker.Text & "' where cid ='" & idLabel.Text & "' and month='" & date_monthAddString & "'"
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            End If
        Else
            If remainder > 0 Then
                date_monthAdd = date_month.AddMonths(divisor_Led)
                Dim date_monthAddString As String = date_monthAdd.ToString("MM/yyyy")
                Dim amtRem As Double = remainder * oramt
                myCommand.CommandText = "UPDATE  ledgertbl SET payment='" & amtRem & "',date_='" & orDateTimePicker.Text & "' where cid ='" & idLabel.Text & "' and month='" & date_monthAddString & "'"
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
            End If
        End If

       



        Dim payby As String
        If colRadioButton.Checked = True Then
            payby = "Collector"
        Else
            payby = "Cashier"
        End If

        Dim com_, orc_, colfee_ As Double

        orc_ = Double.Parse(orcLabel.Text) * divisor
        colfee_ = Double.Parse(colfeeLabel.Text) * divisor
        com_ = Double.Parse(comLabel.Text) * divisor
        com_ = com_ - colfee_
        myCommand.CommandText = "INSERT INTO  paymenttbl() VALUES('','" & _
       idLabel.Text & "','" & amt & "','" & com_ & "','" & orc_ & "','" & colfee_ & "','" & orDateTimePicker.Text & "','" & orTextBox.Text & "','" & payby & "',true,'" & colLabel.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()


        PayloadtoGrid()
        totalLabel.Text = totPay()

        If remainder > 0 Then
            myCommand.CommandText = "UPDATE  membertbl SET upgrade=true where id ='" & idLabel.Text & "' "
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()
        Else
            myCommand.CommandText = "UPDATE  membertbl SET upgrade=false where id ='" & idLabel.Text & "' "
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()
        End If


    End Sub



    Private Sub CPayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()
     
        advCheckBox.Checked = False
        clear()
        casRadioButton.Checked = False
        colRadioButton.Checked = False
    End Sub

    Private Sub userDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellClick
        Try
            Dim dtCol As New DataTable
            myCommand.CommandText = "Select * From membertbl  WHERE id ='" & userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("id").Value & "' "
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
                PayloadtoGrid()
                setPayment(planLabel.Text)
                totalLabel.Text = totPay()
                advCheckBox.Checked = False
            End If
            Label14.Visible = False
            changeLabel.Visible = False
            setPayment(planLabel.Text)
        Catch ex As Exception

        End Try
       
    End Sub

    Private Sub payDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles payDataGridView.CellClick

        Try
            If accStat() Then
                Dim valMon As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("month").Value
                Dim val As Double = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payment").Value

                If val <> 0 Then
                    MessageBox.Show("That month is already been paid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    monthLabel.Text = "-"
                    Exit Sub
                End If

                monthLabel.Text = valMon


                comLabel.Text = "0.00"
                orcLabel.Text = "0.00"
                colfeeLabel.Text = "0.00"
                genBal()
                setInc()

                Label14.Visible = False
                changeLabel.Visible = False
            Else
                Dim valMon As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("month").Value
                Dim val As Double = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payment").Value

                If val <> 0 Then
                    MessageBox.Show("That month is already been paid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    monthLabel.Text = "-"
                    Exit Sub
                End If
                monthLabel.Text = valMon

                comLabel.Text = "0.00"
                orcLabel.Text = "0.00"
                colfeeLabel.Text = "0.00"
                setInc()

                Label14.Visible = False
                changeLabel.Visible = False
            End If

            advCheckBox.Checked = False
        Catch ex As Exception

        End Try
       
    End Sub



    Private Sub payDataGridView_ColumnAdded(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewColumnEventArgs) Handles payDataGridView.ColumnAdded
        payDataGridView.Columns.Item(e.Column.Index).SortMode = DataGridViewColumnSortMode.NotSortable
        orTextBox.Clear()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub casRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        setInc()
    End Sub

    Private Sub colRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        setInc()
    End Sub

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
   
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If nameLabel.Text = "-" Then
            MessageBox.Show("Please select account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If monthLabel.Text = "-" Then
            MessageBox.Show("Please select month to pay!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If orTextBox.Text = "" Then
            MessageBox.Show("Please enter the OR Number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        'If advCheckBox.Checked = True Then
        'If checkOR() Then
        'MessageBox.Show("That OR Number is already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'Exit Sub
        ' End If
        '   End If
        If colRadioButton.Checked = False And casRadioButton.Checked = False Then
            MessageBox.Show("Select payment by", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If checkPast(monthLabel.Text) Then
            MsgBox("Found Balance Payment in Past Dates! ")
            Exit Sub
        End If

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

        If advCheckBox.Checked = True Then
            If myValue_ <= orValue Then
                MessageBox.Show("amount must be greater than the payment to pay Advance !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


        End If

        If advCheckBox.Checked = True Then
            Label14.Visible = False
            changeLabel.Visible = False
            savePaymentAdv(myValue_, orValue)
        Else
            Label14.Visible = True
            changeLabel.Visible = True
            changeLabel.Text = myValue_ - orValue
            savePayment()
        End If
        orTextBox.Clear()

        MessageBox.Show("Payment Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        colRadioButton.Checked = False
        casRadioButton.Checked = False
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()

    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles casRadioButton.CheckedChanged
        setInc()
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles colRadioButton.CheckedChanged
        setInc()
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
                idLabel.Text = userDataGridView.Rows(e.RowIndex).Cells("id").Value
                nameLabel.Text = userDataGridView.Rows(e.RowIndex).Cells("name").Value
                planLabel.Text = dtCol.Rows(0)("plan")
                colLabel.Text = dtCol.Rows(0)("collector")
                agLabel.Text = dtCol.Rows(0)("agent")
                PayloadtoGrid()
                setPayment(planLabel.Text)
                totalLabel.Text = totPay()
                advCheckBox.Checked = False
            End If
            Label14.Visible = False
            changeLabel.Visible = False
            setPayment(planLabel.Text)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub deletePay()
        Try
            ' Dim valMon As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("month").Value
            ' Dim val As Double = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payment").Value
            ' Dim valDate As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("date_").Value

            Dim valMon As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("month").Value
            Dim val As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("payment").Value
            Dim valDate As String = payDataGridView.Rows(payDataGridView.CurrentRow.Index).Cells("date_").Value


            myCommand.CommandText = "UPDATE ledgertbl SET payment=0,date_='' where cid='" & idLabel.Text & "' and month='" & valMon & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

            myCommand.CommandText = "DELETE FROM paymenttbl where cid='" & idLabel.Text & "' and payment='" & val & "' and date_='" & valDate & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()


            PayloadtoGrid()

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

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

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub
End Class