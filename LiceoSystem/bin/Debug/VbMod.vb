Imports System.Data.OleDb
Imports System.Drawing.Imaging
Imports System.IO
Imports CrystalDecisions.Shared
Imports MySql.Data.MySqlClient
Imports Microsoft.Win32
Module VbMod
    Public myConnection As New MySqlConnection
    Public myCommand As New MySqlCommand
    Public myDataAdapter As New MySqlDataAdapter

    Public Function connectDB1() As Boolean
        Try
            If myConnection.State = ConnectionState.Closed Then
                ' myConnection.ConnectionString = "Server = localhost; Database= ccc;Uid=root;Pwd="
                myConnection.ConnectionString = "Server=192.168.254.11; Database=ccc;Uid=root;Pwd="

                myConnection.Open()
                myCommand.Connection = myConnection

                Return True
            Else
                myConnection.Close()
                Return False
            End If
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return False
        End Try
    End Function
    Public Function connectDB_() As Boolean
        Try
            If myConnection.State = ConnectionState.Closed Then
                myConnection.ConnectionString = "Server = localhost; Database= ccc;Uid=root;Pwd="
                'myConnection.ConnectionString = "Server=192.168.254.11; Database=ccc;Uid=root;Pwd="

                myConnection.Open()
                myCommand.Connection = myConnection

                Return True
            Else
                myConnection.Close()
                Return False
            End If
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return False
        End Try
    End Function
    Sub Main()

        Dim keyName As String = Registry.CurrentUser.ToString() & "\Control Panel\International"

        Dim valueName As String = "sShortDate"

        Dim s As String = Registry.GetValue(keyName, valueName, String.Empty).ToString()

        Registry.SetValue(keyName, valueName, "dd/MM/yyyy")

    End Sub
End Module
