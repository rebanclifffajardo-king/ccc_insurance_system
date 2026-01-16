Public Class CSPlan
    Dim cell As Boolean

    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select plan from splantbl"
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
        txtpaydiv.Clear()
    End Sub
    Public Sub lock(ByVal status As Boolean)

        Dim opStat As Boolean
        If status = True Then
            opStat = False
        Else
            opStat = True
        End If
        GroupBox1.Enabled = opStat
    End Sub
    Public Sub saveMember()
        myCommand.CommandText = "INSERT INTO  splantbl() VALUES('','" & txtplan.Text & "','" & txtpayment.Text & "','" & txtcom.Text & "','" & txtorc.Text & "','" & txtpaydiv.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
    End Sub
    Public Function existMem() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From splantbl where  plan='" & lblplanOR.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub CSPlan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        loadtoGrid()
        cell = False
        lock(True)
    End Sub

    Private Sub userDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellClick
        cell = True
        Dim plan As String = userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("plan").Value
        Dim dtAll As New DataTable
        myCommand.CommandText = "Select * from splantbl where plan='" & plan & "'"
        myDataAdapter.SelectCommand = myCommand
        dtAll.Rows.Clear()
        myDataAdapter.Fill(dtAll)
        If dtAll.Rows.Count > 0 Then
            txtplan.Text = dtAll.Rows(0)("plan")
            lblplanOR.Text = dtAll.Rows(0)("plan")
            txtpayment.Text = dtAll.Rows(0)("pay")
            txtcom.Text = dtAll.Rows(0)("com")
            txtorc.Text = dtAll.Rows(0)("orc")
            txtpaydiv.Text = dtAll.Rows(0)("paydiv")
         
           

        End If
    End Sub

    Private Sub cb2nd_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cb3rd_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
     
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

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

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If txtplan.Text = "" Or txtpayment.Text = "" Or txtcom.Text = "" Or txtorc.Text = "" Or txtpaydiv.Text = "" Then
            MessageBox.Show("Please enter required field/s! 1styear info", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If existMem() Then
            If MessageBox.Show("Plan type already exist! Are you sure you want to update  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                myCommand.CommandText = "DELETE FROM splantbl where plan='" & lblplanOR.Text & "'"
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()
                saveMember()

                myCommand.CommandText = "UPDATE  seniorcittbl SET plan	='" & txtplan.Text & "' where plan ='" & lblplanOR.Text & "' "
                myCommand.Parameters.Clear()
                myCommand.ExecuteNonQuery()


                MessageBox.Show(" Plan Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                clear()
                lock(True)
                loadtoGrid()
                Exit Sub
            End If
            Exit Sub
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

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()

    End Sub
End Class