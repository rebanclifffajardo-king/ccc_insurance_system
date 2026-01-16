Public Class CSStatus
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
    Public Sub displaycluster()
        cmbcluster.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  cluster From clustertbl"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count

        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("cluster")
            cmbcluster.Items.Add(tmpName)
        Next

    End Sub
    Private Sub saveData()
        If cmbStat.Text = "active" Then
            myCommand.CommandText = "INSERT INTO  memclustertbl() VALUES('','" & _
      idLabel.Text & "','" & cmbcluster.Text & "','" & cmbStat.Text & "','')"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

        ElseIf cmbStat.Text = "deceased" Then
            myCommand.CommandText = "INSERT INTO  memclustertbl() VALUES('','" & _
      idLabel.Text & "','" & cmbcluster.Text & "','" & cmbStat.Text & "','" & dtDate.Text & "')"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

        End If
       
    End Sub
    Private Function searchPayLed(ByVal cid As String, ByVal payfor As String) As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From senledtbl where  cid='" & cid & "' and payfor='" & payfor & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub addToLedger()

        myCommand.CommandText = "DELETE FROM senledtbl where cid='" & idLabel.Text & "'"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()



        Dim idV As String
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select m.cid,CONCAT(s.lname,', ',s.fname,' ',s.mname) as name From memclustertbl m INNER JOIN seniorcittbl s ON s.id=m.cid  where m.status='active' and m.cluster='" & cmbcluster.Text & "'"
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim num As Integer = dtCol.Rows.Count
            For i As Integer = 0 To num - 1
                idV = dtCol.Rows(i)("cid")

                If searchPayLed(idV, idLabel.Text) = False Then
                    myCommand.CommandText = "INSERT INTO  senledtbl() VALUES('','" & _
                        idV & "','" & idLabel.Text & "','" & nameLabel.Text & "','0','')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()


                End If

            Next
        End If

    End Sub
    Private Sub addToLedgerA()
        myCommand.CommandText = "DELETE FROM senledtbl where payfor='" & idLabel.Text & "'"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()



        Dim idV, iName As String
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select m.cid,CONCAT(s.lname,', ',s.fname,' ',s.mname) as name From memclustertbl m INNER JOIN seniorcittbl s ON s.id=m.cid where m.status='deceased' and m.cluster='" & cmbcluster.Text & "'"
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim num As Integer = dtCol.Rows.Count
            For i As Integer = 0 To num - 1
                idV = dtCol.Rows(i)("cid")
                iName = dtCol.Rows(i)("name")
                If searchPayLed(idV, idLabel.Text) = False Then
                    myCommand.CommandText = "INSERT INTO  senledtbl() VALUES('','" & _
                    idLabel.Text & "','" & idV & "','" & iName & "','0','')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()
                End If

            Next
        End If

    End Sub

    Private Sub searchCluster()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From memclustertbl  WHERE cid ='" & idLabel.Text & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            displaycluster()
            cmbcluster.Text = dtCol.Rows(0)("cluster")
            cmbStat.Text = dtCol.Rows(0)("status")

            If cmbStat.Text = "deceased" Then
                dtDate.Visible = True
                lbldate.Visible = True
                dtDate.Text = dtCol.Rows(0)("date_death")
            Else
                dtDate.Visible = False
                lbldate.Visible = False
            End If
           
        Else

            displaycluster()
            cmbcluster.Text = ""
            cmbStat.Text = "active"
            dtDate.Visible = False
            lbldate.Visible = False
        End If
    End Sub
    Private Sub clear()
        idLabel.Text = "-"
        nameLabel.Text = "-"
        colLabel.Text = "-"
        agLabel.Text = "-"
        cmbcluster.Text = ""
        cmbStat.Text = ""
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub CSStatus_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()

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

            searchCluster()


        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If cmbcluster.Text = "" Or cmbStat.Text = "" Or idLabel.Text = "-" Or nameLabel.Text = "-" Or planLabel.Text = "-" Then
            MessageBox.Show("Empty Field/s!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If MessageBox.Show("Are you sure you want to update  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            myCommand.CommandText = "DELETE FROM memclustertbl where cid='" & idLabel.Text & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()
            saveData()
            MessageBox.Show("Update Success!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If cmbStat.Text = "deceased" Then
                addToLedger()
            Else
                addToLedgerA()
            End If

            clear()
            ' loadtoGrid()
            Exit Sub
        End If

    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        CCluster.ShowDialog()
    End Sub

    Private Sub cmbStat_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbStat.SelectedIndexChanged
        If cmbStat.Text = "deceased" Then
            dtDate.Visible = True
            lbldate.Visible = True

        Else
            dtDate.Visible = False
            lbldate.Visible = False
        End If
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

                searchCluster()


            End If
        Catch ex As Exception
            '    MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    
   

  
    'Private Sub userDataGridView_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles userDataGridView.KeyDown
    '    Try

    '        If e.KeyCode = Keys.Down Then
    '            Dim crRowIndex As Integer = Me.userDataGridView.CurrentCell.RowIndex
    '            If crRowIndex + 1 = userDataGridView.Rows.Count Then
    '                'MsgBox("This is last row!")
    '            Else
    '                userDataGridView.Rows(crRowIndex).Selected = False
    '                userDataGridView.Rows(crRowIndex + 1).Selected = True
    '                '  Me.userDataGridView.CurrentCell = Me.userDataGridView(0, crRowIndex + 1)

    '                Dim valS As String = Me.userDataGridView.Rows(crRowIndex + 1).Cells("id").Value.ToString
    '                ' MessageBox.Show(valS, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

    '                Dim dtCol As New DataTable
    '                myCommand.CommandText = "Select * From seniorcittbl  WHERE id ='" & valS & "' "
    '                myCommand.Parameters.Clear()
    '                dtCol.Rows.Clear()
    '                myDataAdapter.SelectCommand = myCommand
    '                myDataAdapter.Fill(dtCol)
    '                If dtCol.Rows.Count > 0 Then
    '                    idLabel.Text = Me.userDataGridView.Rows(crRowIndex + 1).Cells("id").Value.ToString
    '                    nameLabel.Text = Me.userDataGridView.Rows(crRowIndex + 1).Cells("name").Value.ToString
    '                    planLabel.Text = dtCol.Rows(0)("plan")
    '                    colLabel.Text = dtCol.Rows(0)("collector")
    '                    agLabel.Text = dtCol.Rows(0)("agent")

    '                    searchCluster()


    '                End If
    '            End If

    '        End If
    '        If e.KeyCode = Keys.Up Then
    '            Dim crRowIndex As Integer = Me.userDataGridView.CurrentCell.RowIndex
    '            If crRowIndex + 1 = userDataGridView.Rows.Count Then
    '                ' MsgBox("This is last row!")
    '            Else
    '                userDataGridView.Rows(crRowIndex).Selected = False
    '                userDataGridView.Rows(crRowIndex - 1).Selected = True
    '                '  Me.userDataGridView.CurrentCell = Me.userDataGridView(0, crRowIndex + 1)
    '               Dim valS As String = Me.userDataGridView.Rows(crRowIndex - 1).Cells("id").Value.ToString
    '                '   MessageBox.Show(valS, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

    '                Dim dtCol As New DataTable
    '                myCommand.CommandText = "Select * From seniorcittbl  WHERE id ='" & valS & "' "
    '                myCommand.Parameters.Clear()
    '                dtCol.Rows.Clear()
    '                myDataAdapter.SelectCommand = myCommand
    '                myDataAdapter.Fill(dtCol)
    '                If dtCol.Rows.Count > 0 Then
    '                    idLabel.Text = Me.userDataGridView.Rows(crRowIndex - 1).Cells("id").Value.ToString
    '                    nameLabel.Text = Me.userDataGridView.Rows(crRowIndex - 1).Cells("name").Value.ToString
    '                    planLabel.Text = dtCol.Rows(0)("plan")
    '                    colLabel.Text = dtCol.Rows(0)("collector")
    '                    agLabel.Text = dtCol.Rows(0)("agent")

    '                    searchCluster()


    '                End If

    '            End If

    '        End If



    '    Catch ex As Exception

    '    End Try

    'End Sub
End Class