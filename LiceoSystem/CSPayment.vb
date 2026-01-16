Public Class CSPayment
    Dim pay, com, orc, cf As Double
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
    Private Sub loadtoGridHidden()
        '  Try
        Dim dtAll As New DataTable
        myCommand.CommandText = "Select * from senledtbl"
        myDataAdapter.SelectCommand = myCommand
        dtAll.Rows.Clear()
        myDataAdapter.Fill(dtAll)
        DataGridView1.DataSource = dtAll

        Dim TTLrows As Double = (Me.DataGridView1.RowCount - 1)
        Dim CheckVal, CheckID As String

        With Me.DataGridView1
            For Xx = TTLrows To 0 Step -1
                CheckVal = .Rows(Xx).Cells(2).Value
                CheckID = .Rows(Xx).Cells(1).Value
                If CheckVal = "REGISTRATION" Then

                    Dim TTLrows_ As Double = (Me.userDataGridView.RowCount - 1)
                    Dim CheckVal_ As String

                    With Me.userDataGridView
                        For Xx_ = TTLrows To 0 Step -1
                            CheckVal_ = .Rows(Xx_).Cells(0).Value
                            If CheckVal_ = CheckID Then
                                ' MessageBox.Show("id :" & CheckID, "Info!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                .Rows.Remove(.Rows(Xx_))
                            End If
                        Next
                    End With



                End If
            Next
        End With

        '   Catch ex As Exception
        '   MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        '  End Try
    End Sub
    Public Sub setPayment(ByVal plan As String)
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  * From splantbl where plan='" & plan & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            totpayLabel.Text = dtCol.Rows(0)("pay")
            pay = dtCol.Rows(0)("pay")
            orc = dtCol.Rows(0)("orc")
            com = dtCol.Rows(0)("com")

     
        Else
            pay = 0
            com = 0
            orc = 0

          
        End If
        totpayLabel.Text = pay
        comLabel.Text = com
        orcLabel.Text = orc

    End Sub
    Public Sub savePayment()
      
        myCommand.CommandText = "INSERT INTO  paymenttbl() VALUES('','" & _
       idLabel.Text & "','" & totpayLabel.Text & "','" & comLabel.Text & "','" & orcLabel.Text & "','0','" & orDateTimePicker.Text & "','" & orTextBox.Text & "','Cashier',false,'" & colLabel.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        myCommand.CommandText = "INSERT INTO  senledtbl() VALUES('','" & _
      idLabel.Text & "','REGISTRATION','REGISTRATION','" & totpayLabel.Text & "','" & orDateTimePicker.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        loadtoGrid()
        loadtoGridHidden()



    End Sub
    Private Function checkOR() As Boolean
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
    Private Sub clear()
        idLabel.Text = "-"
        nameLabel.Text = "-"
        colLabel.Text = "-"
        agLabel.Text = "-"
        orTextBox.Text = ""
        totpayLabel.Text = "-"
        orcLabel.Text = "0.00"
        comLabel.Text = "0.00"
    End Sub
    Private Function checkPayment() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From paymenttbl where  cid='" & idLabel.Text & "' and payment='" & totpayLabel.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub CSPayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()
        ' loadtoGridHidden()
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
            setPayment(planLabel.Text)
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If nameLabel.Text = "-" Then
            MessageBox.Show("Please select account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If orTextBox.Text = "" Then
            MessageBox.Show("Please enter the OR Number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If checkOR() Then
            MessageBox.Show("That OR Number is already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If checkPayment() Then
            MessageBox.Show("That account already paid his/her registration fee!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

        Label14.Visible = True
        changeLabel.Visible = True
        changeLabel.Text = myValue_ - orValue
        savePayment()
        MessageBox.Show("Payment Success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        clear()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()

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
                setPayment(planLabel.Text)
            End If
        Catch ex As Exception

        End Try
    
    End Sub
End Class