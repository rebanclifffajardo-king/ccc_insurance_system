Public Class CPlan
    Dim cell As Boolean

    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select plan from plantbl"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView.DataSource = dtAll

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Sub clear()
        txtplan.Clear()
        txtpayment.Clear()
        txtcom.Clear()
        txtorc.Clear()
        txtcolfee.Clear()
        txtpay1.Text = ""
        txtcom1.Clear()
        txtorc1.Text = ""
        txtcolfee1.Clear()
        txtpay2.Clear()
        txtcom2.Text = ""
        txtorc2.Clear()
        txtcolfee2.Clear()


    End Sub
    Public Sub lock(ByVal status As Boolean)

        Dim opStat As Boolean
        If status = True Then
            opStat = False
        Else
            opStat = True
        End If
        cb2nd.Enabled = opStat
        cb3rd.Enabled = opStat
        GroupBox1.Enabled = opStat

        cb2nd.Checked = False
        cb3rd.Checked = False
        If cb2nd.Checked = True Then
            GroupBox2.Enabled = True
        Else
            GroupBox2.Enabled = False
        End If
        If cb3rd.Checked = True Then
            GroupBox3.Enabled = True
        Else
            GroupBox3.Enabled = False
        End If

    End Sub
    Public Sub saveMember()
        Dim pay1, com1, orc1, cf1, pay2, com2, orc2, cf2 As Double
        If cb2nd.Checked = True Then
            pay1 = txtpay1.Text
            com1 = txtcom1.Text
            orc1 = txtorc1.Text
            cf1 = txtcolfee1.Text
        Else
            pay1 = 0
            com1 = 0
            orc1 = 0
            cf1 = 0
        End If
        If cb3rd.Checked = True Then
            pay2 = txtpay2.Text
            com2 = txtcom2.Text
            orc2 = txtorc2.Text
            cf2 = txtcolfee2.Text
        Else
            pay2 = 0
            com2 = 0
            orc2 = 0
            cf2 = 0
        End If

        myCommand.CommandText = "INSERT INTO  plantbl() VALUES('','" & txtplan.Text & "','" & txtpayment.Text & "','" & txtcom.Text & "','" & txtorc.Text & "','" & txtcolfee.Text & _
                             "','" & pay1 & "','" & com1 & "','" & orc1 & "','" & cf1 & _
                              "','" & pay2 & "','" & com2 & "','" & orc2 & "','" & cf2 & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
    End Sub
    Public Function existMem() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From plantbl where  plan='" & lblplanOR.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cb2nd_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cb3rd_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub CPlan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        loadtoGrid()
        cell = False
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cb2nd_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb2nd.CheckedChanged

        If cb2nd.Checked = True And cell = False Then
            GroupBox2.Enabled = True
        Else
            GroupBox2.Enabled = False
        End If
    End Sub

    Private Sub cb3rd_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb3rd.CheckedChanged
        If cb3rd.Checked = True And cell = False Then
            GroupBox3.Enabled = True
        Else
            GroupBox3.Enabled = False
        End If
    End Sub

    Private Sub userDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellClick
        Try
            cell = True
            Dim plan As String = userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("plan").Value
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select * from plantbl where plan='" & plan & "'"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                txtplan.Text = dtAll.Rows(0)("plan")
                lblplanOR.Text = dtAll.Rows(0)("plan")


                txtpayment.Text = dtAll.Rows(0)("pay")
                txtcom.Text = dtAll.Rows(0)("com")
                txtorc.Text = dtAll.Rows(0)("orc")
                txtcolfee.Text = dtAll.Rows(0)("cf")
                Dim pay1 As Double = dtAll.Rows(0)("pay1")
                Dim pay2 As Double = dtAll.Rows(0)("pay2")
                If pay1 > 0 Then
                    cb2nd.Checked = True
                    txtpay1.Text = dtAll.Rows(0)("pay1")
                    txtcom1.Text = dtAll.Rows(0)("com1")
                    txtorc1.Text = dtAll.Rows(0)("orc1")
                    txtcolfee1.Text = dtAll.Rows(0)("cf1")
                Else
                    cb2nd.Checked = False
                    txtpay1.Text = ""
                    txtcom1.Text = ""
                    txtorc1.Text = ""
                    txtcolfee1.Text = ""
                End If
                If pay2 > 0 Then
                    cb3rd.Checked = True
                    txtpay2.Text = dtAll.Rows(0)("pay2")
                    txtcom2.Text = dtAll.Rows(0)("com2")
                    txtorc2.Text = dtAll.Rows(0)("orc2")
                    txtcolfee2.Text = dtAll.Rows(0)("cf2")
                Else
                    cb3rd.Checked = False
                    txtpay2.Text = ""
                    txtcom2.Text = ""
                    txtorc2.Text = ""
                    txtcolfee2.Text = ""
                End If

            End If
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
       
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Close()

    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        cell = False
        clear()
        lock(False)
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        lock(False)
        cell = False
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtplan.Text = "" Or txtpayment.Text = "" Or txtcom.Text = "" Or txtorc.Text = "" Or txtcolfee.Text = "" Then
            MessageBox.Show("Please enter required field/s! 1styear info", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If cb2nd.Checked = True Then
            If txtpay1.Text = "" Or txtcom1.Text = "" Or txtorc1.Text = "" Or txtcolfee1.Text = "" Then
                MessageBox.Show("Please enter required field/s! 2nddyear info", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If
        If cb3rd.Checked = True Then
            If txtpay2.Text = "" Or txtcom2.Text = "" Or txtorc2.Text = "" Or txtcolfee2.Text = "" Then
                MessageBox.Show("Please enter required field/s for 3rdyear info!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If
        If existMem() Then
            If MessageBox.Show("Plan type already exist! Are you sure you want to update  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                myCommand.CommandText = "DELETE FROM plantbl where plan='" & lblplanOR.Text & "'"
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
                saveMember()

                myCommand.CommandText = "UPDATE  membertbl SET plan	='" & txtplan.Text & "' where plan ='" & lblplanOR.Text & "' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()

                MessageBox.Show(" Plan Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                clear()
                lock(True)
                loadtoGrid()
                Exit Sub
            End If

        End If
        saveMember()
        MessageBox.Show("New Plan Recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        clear()
        lock(True)
        loadtoGrid()
        cell = False
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        lock(True)
        clear()
        cell = False
    End Sub

    Private Sub userDataGridView_RowEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.RowEnter
        Try
            cell = True
            Dim plan As String = userDataGridView.Rows(e.RowIndex).Cells("plan").Value
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select * from plantbl where plan='" & plan & "'"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            If dtAll.Rows.Count > 0 Then
                txtplan.Text = dtAll.Rows(0)("plan")
                lblplanOR.Text = dtAll.Rows(0)("plan")


                txtpayment.Text = dtAll.Rows(0)("pay")
                txtcom.Text = dtAll.Rows(0)("com")
                txtorc.Text = dtAll.Rows(0)("orc")
                txtcolfee.Text = dtAll.Rows(0)("cf")
                Dim pay1 As Double = dtAll.Rows(0)("pay1")
                Dim pay2 As Double = dtAll.Rows(0)("pay2")
                If pay1 > 0 Then
                    cb2nd.Checked = True
                    txtpay1.Text = dtAll.Rows(0)("pay1")
                    txtcom1.Text = dtAll.Rows(0)("com1")
                    txtorc1.Text = dtAll.Rows(0)("orc1")
                    txtcolfee1.Text = dtAll.Rows(0)("cf1")
                Else
                    cb2nd.Checked = False
                    txtpay1.Text = ""
                    txtcom1.Text = ""
                    txtorc1.Text = ""
                    txtcolfee1.Text = ""
                End If
                If pay2 > 0 Then
                    cb3rd.Checked = True
                    txtpay2.Text = dtAll.Rows(0)("pay2")
                    txtcom2.Text = dtAll.Rows(0)("com2")
                    txtorc2.Text = dtAll.Rows(0)("orc2")
                    txtcolfee2.Text = dtAll.Rows(0)("cf2")
                Else
                    cb3rd.Checked = False
                    txtpay2.Text = ""
                    txtcom2.Text = ""
                    txtorc2.Text = ""
                    txtcolfee2.Text = ""
                End If

            End If
        Catch ex As Exception
            '   MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub

    Private Sub Button1_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If MessageBox.Show(" Are you sure you want to delete  this plan?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            Dim plan As String = userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("plan").Value

            myCommand.CommandText = "DELETE FROM plantbl where plan='" & plan & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

            loadtoGrid()

            Exit Sub
        End If
    End Sub
End Class