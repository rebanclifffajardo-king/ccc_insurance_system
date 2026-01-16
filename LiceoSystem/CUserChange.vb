Public Class CUserChange
    Public Sub disData()
        UsernameTextBox.Text = VBMain.user
        PasswordTextBox.Text = VBMain.pass
        userhiddenlbl.Text = VBMain.user
        nametxtbox.Text = VBMain.name
    End Sub
    Public Function checkUser() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From usertbl where  username='" & UsernameTextBox.Text & "' and username<>'" & userhiddenlbl.Text & "'"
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

    Private Sub CUserChange_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        disData()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If UsernameTextBox.Text = "" Or PasswordTextBox.Text = "" Or nametxtbox.Text = "" Then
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
        myCommand.CommandText = "UPDATE  usertbl SET username='" & UsernameTextBox.Text & "', password='" & PasswordTextBox.Text & "' where username ='" & userhiddenlbl.Text & "' "
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()



        MessageBox.Show(" account has been successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        userhiddenlbl.Text = UsernameTextBox.Text
        VBMain.user = UsernameTextBox.Text
        VBMain.pass = PasswordTextBox.Text
        VBMain.user = userhiddenlbl.Text
        VBMain.name = nametxtbox.Text
        VBMain.lblUser.Text = nametxtbox.Text
    End Sub

    Private Sub Label9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label9.Click

    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class