Public Class CCluster

    Private Sub CCluster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If txtplan.Text = "" Then
            MessageBox.Show("Empty Field/s!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        myCommand.CommandText = "INSERT INTO  clustertbl() VALUES('','" & txtplan.Text & "')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        MessageBox.Show("Cluster Successfully Added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        CSStatus.displaycluster()
        txtplan.Text = ""
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Close()
    End Sub
End Class