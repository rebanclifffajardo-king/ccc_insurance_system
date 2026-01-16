Public Class CAgent
    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select name from agent"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView.DataSource = dtAll

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub

    Public Sub saveMember()
        myCommand.CommandText = "INSERT INTO  agent() VALUES('','" & txtname.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
    End Sub
    Private Sub CAgent_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        loadtoGrid()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtname.Text = "" Then
            MessageBox.Show("Please enter name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        saveMember()
        MessageBox.Show("New Agent Account Recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        txtname.Clear()
        loadtoGrid()
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If MessageBox.Show("Are you sure you want to delete  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            Dim delId As String = userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("name").Value
            myCommand.CommandText = "DELETE FROM agent where name='" & delId & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()
            loadtoGrid()
        End If
    End Sub

    Private Sub userDataGridView_RowEnter(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles userDataGridView.RowEnter

    End Sub
End Class