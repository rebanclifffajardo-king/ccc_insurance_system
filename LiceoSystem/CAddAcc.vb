Public Class CAddAcc
    Public Function checkUser() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From usertbl where  username='" & UsernameTextBox.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then

            Return True
        Else
            Return False
        End If
    End Function
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If UsernameTextBox.Text = "" Or PasswordTextBox.Text = "" Or nametxtbox.Text = "" Or cmbtype.Text = "" Then
            MessageBox.Show("Empty Field/s", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If PasswordTextBox.Text <> cpasswordtxt.Text Then
            MessageBox.Show("Password and Confirm Password must be the same", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If checkUser() Then
            MessageBox.Show("That account is already been used by others!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        myCommand.CommandText = "INSERT INTO  usertbl() VALUES('" & _
                  UsernameTextBox.Text & "','" & PasswordTextBox.Text & "','" & nametxtbox.Text & "','" & cmbtype.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        MessageBox.Show(" account has been successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        UsernameTextBox.Clear()
        PasswordTextBox.Clear()
        cpasswordtxt.Clear()
        nametxtbox.Clear()
        nametxtbox.Clear()
        cmbtype.Text = ""
    End Sub

    Private Sub CAddAcc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
    End Sub
End Class