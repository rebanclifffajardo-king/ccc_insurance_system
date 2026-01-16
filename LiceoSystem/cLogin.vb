Public Class cLogin
    Public atype, name, user, pass As String
    Public Function checkUser() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From usertbl where  username='" & UsernameTextBox.Text & "' and password='" & PasswordTextBox.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            atype = dtCol.Rows(0)("type")
            name = dtCol.Rows(0)("name")
            user = dtCol.Rows(0)("username")
            pass = dtCol.Rows(0)("password")

            VBMain.atype = dtCol.Rows(0)("type")
            VBMain.name = dtCol.Rows(0)("name")
            VBMain.user = dtCol.Rows(0)("username")
            VBMain.pass = dtCol.Rows(0)("password")

            Return True
        Else
            Return False
        End If
    End Function
    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click


        If UsernameTextBox.Text = "" Or PasswordTextBox.Text = "" Then
            MessageBox.Show("Empty Field/s", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If checkUser() Then
            If atype = "admin" Or atype = "accountant" Then
                VBMain.tsplanholder.Visible = True
                VBMain.tsmem.Visible = True
                VBMain.tscol.Visible = True
                VBMain.tsagent.Visible = True
                VBMain.tspay.Visible = True
                VBMain.tsrep.Visible = True
                VBMain.tssys.Visible = True
                VBMain.tsaddacc.Visible = True
                Close()
            ElseIf atype = "cashier" Then

                VBMain.tsplanholder.Visible = False
                VBMain.tsmem.Visible = False
                VBMain.tscol.Visible = False
                VBMain.tsagent.Visible = False
                VBMain.tspay.Visible = True
                VBMain.tsrep.Visible = True
                VBMain.tssys.Visible = True
                VBMain.tsaddacc.Visible = False
                Close()
            ElseIf atype = "encoder" Then
                VBMain.tsplanholder.Visible = True
                VBMain.tsmem.Visible = False
                VBMain.tscol.Visible = False
                VBMain.tsagent.Visible = False
                VBMain.tspay.Visible = False
                VBMain.tsrep.Visible = False
                VBMain.tssys.Visible = True
                VBMain.tsaddacc.Visible = False
                Close()
            End If
            VBMain.lblUser.Text = name
        Else
            MessageBox.Show("Invalid Account", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Close()
        VBMain.Close()
    End Sub



    Private Sub cLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
    End Sub


    Private Sub UsernameLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsernameLabel.Click

    End Sub

    Private Sub PasswordTextBox_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordTextBox.Enter

    End Sub
End Class
