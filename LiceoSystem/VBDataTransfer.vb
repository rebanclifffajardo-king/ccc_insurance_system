Public Class VBDataTransfer
    Public Sub loaddata()
        Try
            Dim dtall As New DataTable
            myCommand.CommandText = "Select * From  ledgertbl "     
            myDataAdapter.SelectCommand = myCommand
            dtall.Rows.Clear()
            myDataAdapter.Fill(dtall)
            DataGridView1.DataSource = dtall
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Sub loaddata_online()
        Try
            Dim dtall As New DataTable
            myCommand.CommandText = "Select * From  ledgertbl "
            myDataAdapter.SelectCommand = myCommand
            dtall.Rows.Clear()
            myDataAdapter.Fill(dtall)
            DataGridView2.DataSource = dtall


        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Function checkData(ByVal id As String, ByVal month As String) As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  * From ledgertbl where cid='" & id & "' and month='" & month & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub
    Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label4.Click

    End Sub
    Private Sub VBDataTransfer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'local -my computer database-
        If Not connectDB1() Then
            connectDB1()
        End If

        loaddata()
        Label3.Text = "Number of Records: " & DataGridView1.Rows.Count
    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            '' The asynchronous task you want to perform goes here
            '' the following is an example of how it typically goes.
            Dim Max As Integer = DataGridView1.Rows.Count

            For i = 0 To Max - 1
                '' do something
                '' (I put a sleep to simulate time consumed)
                Threading.Thread.Sleep(100)
                Dim id As String = DataGridView1.Rows(i).Cells(1).Value
                Dim month_ As String = DataGridView1.Rows(i).Cells(2).Value
                ' MsgBox(checkData(id))
                If checkData(id, month_) <> True Then

                    Dim payment_ As String = DataGridView1.Rows(i).Cells(3).Value
                    Dim date_l As String = DataGridView1.Rows(i).Cells(4).Value
                   



                    myCommand.CommandText = "INSERT INTO  ledgertbl(cid,month,payment,date_) " & _
                                            "VALUES('" & id & "','" & month_ & "','" & payment_ & "','" & date_l & "')"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()


                End If

               
                '' report progress at regular intervals
                BackgroundWorker1.ReportProgress(CInt(100 * i / Max), "Running..." & i.ToString)


                '' check at regular intervals for CancellationPending
                If BackgroundWorker1.CancellationPending Then
                    BackgroundWorker1.ReportProgress(CInt(100 * i / Max), "Cancelling...")
                    Exit For
                End If
            Next

            '' any cleanup code go here
            '' ensure that you close all open resources before exitting out of this Method.
            '' try to skip off whatever is not desperately necessary if CancellationPending is True

            '' set the e.Cancel to True to indicate to the RunWorkerCompleted that you cancelled out
            If BackgroundWorker1.CancellationPending Then
                e.Cancel = True
                BackgroundWorker1.ReportProgress(100, "Cancelled.")

            End If
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(ByVal sender As System.Object, ByVal e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        '' This event is fired when you call the ReportProgress method from inside your DoWork.
        '' Any visual indicators about the progress should go here.
        Label1.Text = CType(e.UserState, String)
        Label2.Text = e.ProgressPercentage.ToString & "% complete."
        Me.ProgressBar1.Value = e.ProgressPercentage

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        '' This event is fired when your BackgroundWorker exits.
        '' It may have exitted Normally after completing its task, 
        '' or because of Cancellation, or due to any Error.

        If e.Error IsNot Nothing Then
            '' if BackgroundWorker terminated due to error
            MessageBox.Show(e.Error.Message)
            Label1.Text = "Error occurred!"

        ElseIf e.Cancelled Then
            '' otherwise if it was cancelled
            MessageBox.Show("Task cancelled!")
            Label1.Text = "Task Cancelled!"

        Else
            '' otherwise it completed normally
            MessageBox.Show("Task completed!")
            Label1.Text = "Task completed!"
            Label4.Text = "Status: Successfully transfered to Online database"
        End If

        Button1.Enabled = True
        Button2.Enabled = True
        loaddata_online()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            If MessageBox.Show(" Are you sure you want to transfer files to online? Existing account will not be added.", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Button1.Enabled = False
                If Not connectDB_() Then
                    connectDB_()
                    Label4.Text = "Status: Connected to Online database"
                Else
                    Label4.Text = "Status: Sending to Online database"
                End If
                BackgroundWorker1.WorkerSupportsCancellation = True
                BackgroundWorker1.WorkerReportsProgress = True

                '' call this method to start your asynchronous Task.
                BackgroundWorker1.RunWorkerAsync()


            End If

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Button2.Enabled = False
        BackgroundWorker1.CancelAsync()
    End Sub
End Class