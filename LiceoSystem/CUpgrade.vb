Public Class CUpgrade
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
    Public Sub displayPlan()
        planCmb.Items.Clear()

        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  plan From plantbl"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("plan")
            planCmb.Items.Add(tmpName)
        Next
        planCmb.Items.Remove(planLabel.Text)
    End Sub
    Private Sub CUpgrade_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()
        displayPlan()
    End Sub

    Private Sub userDataGridView_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellClick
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
            '  displayPlan()
        End If
   
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub


    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub userDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.CellContentClick

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If nameLabel.Text = "-" Then
            MessageBox.Show("Please select account!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If MessageBox.Show("Are you sure you want to update  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

            myCommand.CommandText = "UPDATE  membertbl SET plan='" & planCmb.Text & "', upgrade=true where id ='" & idLabel.Text & "' "
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()



            MessageBox.Show(" account has been successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End If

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
                '  displayPlan()
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class