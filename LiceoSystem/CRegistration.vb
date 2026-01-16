
Imports System.Globalization

Public Class CRegistration
    Public Sub displayPlans()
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

    End Sub
    Public Sub displayAgent()
        agentcmb.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  name From agent union select name from upline"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count

        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("name")
            agentcmb.Items.Add(tmpName)
        Next

    End Sub
    Public Sub displayCol()
        refcmb.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  name From collectortbl"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("name")
            refcmb.Items.Add(tmpName)
        Next

    End Sub
    Public Sub displayMem_()
        cmbmem.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  name From upline"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("name")
            cmbmem.Items.Add(tmpName)
        Next

    End Sub
    Public Sub displaySubAgent()
        cmbsubagent.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  name From agent"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        cmbsubagent.Items.Add("")
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("name")
            cmbsubagent.Items.Add(tmpName)
        Next

    End Sub
    Private Sub loadtoGrid()
        Try
            Dim dtAll As New DataTable
            myCommand.CommandText = "Select * from membertbl"
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView.DataSource = dtAll

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Function addID() As Boolean
        Dim dtID As New DataTable
        myCommand.CommandText = "Select * From  membertbl"
        myDataAdapter.SelectCommand = myCommand
        dtID.Rows.Clear()
        myDataAdapter.Fill(dtID)
        If dtID.Rows.Count > 0 Then
            Return True

        Else
            Return False
        End If


    End Function

    Public Function genID() As Double
        Dim tmpID As Double
        Dim dtID As New DataTable
        myCommand.CommandText = "Select max(id) as valID From  membertbl"
        myDataAdapter.SelectCommand = myCommand
        dtID.Rows.Clear()
        myDataAdapter.Fill(dtID)
        If dtID.Rows.Count > 0 Then

            tmpID = Double.Parse(dtID.Rows(0)("valID"))
            tmpID = tmpID + 1

        End If
        Return tmpID

    End Function

    Public Function existMem() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl where  id='" & idtxt.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Sub SearchMember()

        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl where  id='" & idtxt.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            idtxt.Text = dtCol.Rows(0)("id")
            txtcom.Text = dtCol.Rows(0)("emp")
            txtlastname.Text = dtCol.Rows(0)("lname")
            txtfirstname.Text = dtCol.Rows(0)("fname")
            txtmidname.Text = dtCol.Rows(0)("mname")
            cmbsex.Text = dtCol.Rows(0)("sex")
            txtbirthPlace.Text = dtCol.Rows(0)("pbirth")
            dtbday.Text = dtCol.Rows(0)("dbirth")
            txtage.Text = dtCol.Rows(0)("age")
            txtnat.Text = dtCol.Rows(0)("nationality")
            cmbstatus.Text = dtCol.Rows(0)("cstatus")
            txtphone.Text = dtCol.Rows(0)("phone")
            txtresidence.Text = dtCol.Rows(0)("resAdd")
            txtresidence1.Text = dtCol.Rows(0)("resBgry")
            txtresidence2.Text = dtCol.Rows(0)("resPrk")
            txtOffice.Text = dtCol.Rows(0)("offAdd")

            Dim occAdd As String = dtCol.Rows(0)("occupation")
            If occAdd = "Employed" Then
                empRadioButton.Checked = True
                sempRadioButton.Checked = False
                txtdes.Text = dtCol.Rows(0)("Des_Bus_Occ")
                txtyr.Text = dtCol.Rows(0)("term")
                txteadd.Text = dtCol.Rows(0)("occAdd")
            Else
                empRadioButton.Checked = False
                sempRadioButton.Checked = True
                txtbus.Text = dtCol.Rows(0)("Des_Bus_Occ")
                txtsadd.Text = dtCol.Rows(0)("occAdd")
            End If

            txtem.Text = dtCol.Rows(0)("cperson")
            txtemcont.Text = dtCol.Rows(0)("cnumber")
            planCmb.Text = dtCol.Rows(0)("plan")

            txtheight.Text = dtCol.Rows(0)("height")
            txtweight.Text = dtCol.Rows(0)("weight")
            txttin.Text = dtCol.Rows(0)("tin")
            txtsss.Text = dtCol.Rows(0)("sss")
            txtgsis.Text = dtCol.Rows(0)("gsis")
            eDateTimePicker.Text = dtCol.Rows(0)("edate")
            cmbmem.Text = dtCol.Rows(0)("member")
            refcmb.Text = dtCol.Rows(0)("collector")
            agentcmb.Text = dtCol.Rows(0)("agent")
            cmbsubagent.Text = dtCol.Rows(0)("subagent")

            Dim coco As Boolean = dtCol.Rows(0)("cocolife")
            If coco = True Then
                cccCheckBox.Checked = True
                cocofDateTimePicker1.Text = dtCol.Rows(0)("cocoFrom")
                cocotDateTimePicker2.Text = dtCol.Rows(0)("cocoTo")
            Else
                cccCheckBox.Checked = False
            End If
        Else
            clear()

        End If




    End Sub
    Public Sub saveMember()

        Dim occ, desBusOcc, term, occAdd, emp As String
        Dim ccc As Boolean
        If empRadioButton.Checked = True Then
            occ = "Employed"
            desBusOcc = txtdes.Text
            term = txtyr.Text
            occAdd = txteadd.Text
            emp = txtcom.Text
        Else
            occ = "Self-Employed"
            desBusOcc = txtbus.Text
            term = ""
            occAdd = txtsadd.Text
            emp = ""
        End If
        If cccCheckBox.Checked = True Then
            ccc = True
        Else
            ccc = False
        End If
        Dim myid As Double = Double.Parse(idtxt.Text)
        MsgBox(myid)
        myCommand.CommandText = "INSERT INTO  membertbl() VALUES(" & myid & ",'" & _
         txtfirstname.Text & "','" & txtmidname.Text & "','" & txtlastname.Text & "','" & cmbsex.Text & "','" & txtbirthPlace.Text & "','" & dtbday.Text & "','" & txtage.Text & "','" & _
         txtnat.Text & "','" & cmbstatus.Text & "','" & txtphone.Text & "','" & txtresidence.Text & "','" & txtresidence1.Text & "','" & txtresidence2.Text & "','" & txtOffice.Text & "','" & occ & "','" & desBusOcc & "','" & _
         term & "','" & occAdd & "','" & emp & "','" & txtem.Text & "','" & txtemcont.Text & "','" & planCmb.Text & "'," & ccc & _
         ",'" & txtheight.Text & "','" & txtweight.Text & "','" & txttin.Text & "','" & txtsss.Text & "','" & _
         txtgsis.Text & "','" & eDateTimePicker.Text & "','" & cmbmem.Text & "','" & refcmb.Text & "','" & agentcmb.Text & "','" & cmbsubagent.Text & "',false,'" & cocofDateTimePicker1.Text & "','" & cocotDateTimePicker2.Text & "')"

        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        MessageBox.Show("New account has been successfully recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub
    Public Sub addLedger()
        'If planCmb.Text = "PLAN 150" Then
        '    Dim date_ As DateTime = DateTime.ParseExact(eDateTimePicker.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        '    Dim formatDate As String = date_.ToString("MM/yyyy")


        '    myCommand.CommandText = "INSERT INTO ledgertbl() VALUES('','" & idtxt.Text & "','" & formatDate & "','0','')"
        '    myCommand.Parameters.Clear()
        '    myCommand.ExecuteNonQuery()

        '    Dim date_month As DateTime = Convert.ToDateTime(formatDate)
        '    Dim date_monthAdd As DateTime = date_month.AddMonths(1)
        '    Dim date_monthAddString As String = date_monthAdd.ToString("MM/yyyy")
        '    myCommand.CommandText = "INSERT INTO ledgertbl() VALUES('','" & idtxt.Text & "','" & date_monthAddString & "','0','')"
        '    myCommand.Parameters.Clear()
        '    myCommand.ExecuteNonQuery()

        'Else
        Dim date_ As DateTime = DateTime.ParseExact(eDateTimePicker.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim formatDate As String = date_.ToString("MM/yyyy")


        myCommand.CommandText = "INSERT INTO ledgertbl() VALUES('','" & idtxt.Text & "','" & formatDate & "','0','')"
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()

        Dim date_month As DateTime = Convert.ToDateTime(formatDate)

        Dim num As Integer = 12 * 10
        Dim date_monthAdd As DateTime
        Dim x As Integer = 1
        For i As Integer = 0 To num - 1
            date_monthAdd = date_month.AddMonths(x)
            Dim date_monthAddString As String = date_monthAdd.ToString("MM/yyyy")
            myCommand.CommandText = "INSERT INTO ledgertbl() VALUES('','" & idtxt.Text & "','" & date_monthAddString & "','0','')"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()
            x = x + 1
        Next
        '   End If

    End Sub
    Public Function GetCurrentAge(ByVal dob As Date) As Integer
        Dim age As Integer
        age = Today.Year - dob.Year
        If (dob > Today.AddYears(-age)) Then age -= 1
        Return age
    End Function
    Public Sub clear()
        idtxt.Clear()
        txtfirstname.Clear()
        txtmidname.Clear()
        txtlastname.Clear()
        cmbsex.Text = ""
        txtbirthPlace.Clear()
        dtbday.Text = ""
        txtage.Clear()
        txtnat.Clear()
        cmbstatus.Text = ""
        txtphone.Clear()
        txtresidence.Clear()
        txtresidence1.Clear()
        txtresidence2.Clear()

        txtOffice.Clear()
        refcmb.Text = ""
        txtdes.Clear()
        txtyr.Clear()
        txtcom.Clear()
        txteadd.Clear()
        txtbus.Clear()
        txtsadd.Clear()
        txtem.Clear()
        txtemcont.Clear()
        txtheight.Clear()
        txtweight.Clear()
        txtsss.Clear()
        txttin.Clear()
        txtgsis.Clear()
        planCmb.Text = ""
        agentcmb.Text = ""
        cmbsubagent.Text = ""
        cmbmem.Text = ""

        cccCheckBox.Checked = False
    End Sub
    Public Sub lock(ByVal status As Boolean)
        ' idtxt.ReadOnly = status
        txtfirstname.ReadOnly = status
        txtmidname.ReadOnly = status
        txtlastname.ReadOnly = status
        txtbirthPlace.ReadOnly = status
        txtage.ReadOnly = status
        txtnat.ReadOnly = status
        txtphone.ReadOnly = status
        txtresidence.ReadOnly = status
        txtresidence1.ReadOnly = status
        txtresidence2.ReadOnly = status
        txtOffice.ReadOnly = status
        txtdes.ReadOnly = status
        txtyr.ReadOnly = status
        txtcom.ReadOnly = status
        txteadd.ReadOnly = status
        txtbus.ReadOnly = status
        txtsadd.ReadOnly = status
        txtem.ReadOnly = status
        txtemcont.ReadOnly = status
        txtheight.ReadOnly = status
        txtweight.ReadOnly = status
        txtsss.ReadOnly = status
        txttin.ReadOnly = status
        txtgsis.ReadOnly = status
        cccCheckBox.Checked = False
        Dim opStat As Boolean
        If status = True Then
            opStat = False
        Else
            opStat = True
        End If
        cmbsex.Enabled = opStat
        dtbday.Enabled = opStat
        cmbstatus.Enabled = opStat
        refcmb.Enabled = opStat
        planCmb.Enabled = opStat
        eDateTimePicker.Enabled = opStat
        agentcmb.Enabled = opStat
        cmbsubagent.Enabled = opStat
        cmbmem.Enabled = opStat
        cocofDateTimePicker1.Enabled = opStat
        cocotDateTimePicker2.Enabled = opStat
    End Sub

    Private Sub CRegistration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If
        Main()
        loadtoGrid()

        empRadioButton.Checked = True
        lock(True)
        GroupBox1.Enabled = False
        displayAgent()
        displayCol()
        displayMem_()
        displaySubAgent()
        displayPlans()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub empRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles empRadioButton.CheckedChanged
        
        txtdes.ReadOnly = False
        txtyr.ReadOnly = False
        txtcom.ReadOnly = False
        txteadd.ReadOnly = False
        txtbus.ReadOnly = True
        txtsadd.ReadOnly = True
    End Sub

    Private Sub sempRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sempRadioButton.CheckedChanged
        

        txtbus.ReadOnly = False
        txtsadd.ReadOnly = False

        txtdes.ReadOnly = True
        txtyr.ReadOnly = True
        txtcom.ReadOnly = True
        txteadd.ReadOnly = True
    End Sub

    Private Sub userDataGridView_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles userDataGridView.DoubleClick
        TabControl1.SelectedTab = TabPage2
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl  WHERE id ='" & userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("id").Value & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            idtxt.Text = dtCol.Rows(0)("id")
            txtcom.Text = dtCol.Rows(0)("emp")

            txtlastname.Text = dtCol.Rows(0)("lname")
            txtfirstname.Text = dtCol.Rows(0)("fname")
            txtmidname.Text = dtCol.Rows(0)("mname")
            cmbsex.Text = dtCol.Rows(0)("sex")
            txtbirthPlace.Text = dtCol.Rows(0)("pbirth")
            dtbday.Text = dtCol.Rows(0)("dbirth")
            txtage.Text = dtCol.Rows(0)("age")
            txtnat.Text = dtCol.Rows(0)("nationality")
            cmbstatus.Text = dtCol.Rows(0)("cstatus")
            txtphone.Text = dtCol.Rows(0)("phone")
            txtresidence.Text = dtCol.Rows(0)("resAdd")
            txtresidence1.Text = dtCol.Rows(0)("resBgry")
            txtresidence2.Text = dtCol.Rows(0)("resPrk")
            txtOffice.Text = dtCol.Rows(0)("offAdd")

            Dim occAdd As String = dtCol.Rows(0)("occupation")
            If occAdd = "Employed" Then
                empRadioButton.Checked = True
                sempRadioButton.Checked = False
                txtdes.Text = dtCol.Rows(0)("Des_Bus_Occ")
                txtyr.Text = dtCol.Rows(0)("term")
                txteadd.Text = dtCol.Rows(0)("occAdd")
            Else
                empRadioButton.Checked = False
                sempRadioButton.Checked = True
                txtbus.Text = dtCol.Rows(0)("Des_Bus_Occ")
                txtsadd.Text = dtCol.Rows(0)("occAdd")
            End If

            txtem.Text = dtCol.Rows(0)("cperson")
            txtemcont.Text = dtCol.Rows(0)("cnumber")
            planCmb.Text = dtCol.Rows(0)("plan")

            txtheight.Text = dtCol.Rows(0)("height")
            txtweight.Text = dtCol.Rows(0)("weight")
            txttin.Text = dtCol.Rows(0)("tin")
            txtsss.Text = dtCol.Rows(0)("sss")
            txtgsis.Text = dtCol.Rows(0)("gsis")
            eDateTimePicker.Text = dtCol.Rows(0)("edate")
            cmbmem.Text = dtCol.Rows(0)("member")
            refcmb.Text = dtCol.Rows(0)("collector")
            agentcmb.Text = dtCol.Rows(0)("agent")
            cmbsubagent.Text = dtCol.Rows(0)("subagent")

            Dim coco As Boolean = dtCol.Rows(0)("cocolife")
            If coco = True Then
                cccCheckBox.Checked = True
                cocofDateTimePicker1.Text = dtCol.Rows(0)("cocoFrom")
                cocotDateTimePicker2.Text = dtCol.Rows(0)("cocoTo")
            Else
                cccCheckBox.Checked = False
                cocofDateTimePicker1.Text = dtCol.Rows(0)("cocoFrom")
                cocotDateTimePicker2.Text = dtCol.Rows(0)("cocoTo")
            End If
        Else
            clear()

        End If

    End Sub

    Private Sub dtbday_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtbday.ValueChanged
        txtage.Text = GetCurrentAge(dtbday.Text)
    End Sub

    Private Sub txtage_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtage.TextChanged

    End Sub

    Private Sub srchtxt_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles srchTextBox.TextChanged
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl  WHERE id  like '%" & srchTextBox.Text & "%' or fname  like '%" & srchTextBox.Text & "%' or mname  like '%" & srchTextBox.Text & "%' or lname  like '%" & srchTextBox.Text & "%' or sex  like '%" & srchTextBox.Text & "%' or pbirth  like '%" & srchTextBox.Text & "%' or age  like '%" & srchTextBox.Text & "%' or nationality  like '%" & srchTextBox.Text & "%' or cstatus  like '%" & srchTextBox.Text & "%' or phone  like '%" & srchTextBox.Text & "%' or resAdd  like '%" & srchTextBox.Text & "%' or offAdd  like '%" & srchTextBox.Text & "%' or occupation  like '%" & srchTextBox.Text & "%' or Des_Bus_Occ  like '%" & srchTextBox.Text & "%' or term  like '%" & srchTextBox.Text & "%' or occAdd  like '%" & srchTextBox.Text & "%' or cperson  like '%" & srchTextBox.Text & "%' or plan  like '%" & srchTextBox.Text & "%' or height  like '%" & srchTextBox.Text & "%' or edate  like '%" & srchTextBox.Text & "%' or collector  like '%" & srchTextBox.Text & "%' or agent  like '%" & srchTextBox.Text & "%'"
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

    Private Sub cccCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If cccCheckBox.Checked = True Then
            cocofDateTimePicker1.Enabled = True
            cocotDateTimePicker2.Enabled = True
        Else
            cocofDateTimePicker1.Enabled = False
            cocotDateTimePicker2.Enabled = False
        End If

    End Sub

    Private Sub cocofDateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim date_ As DateTime = DateTime.ParseExact(cocofDateTimePicker1.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim formatDate As String = date_.ToString("dd/MM/yyyy")
        Dim date_yr As DateTime = Convert.ToDateTime(formatDate)
        Dim date_yrAdd As DateTime
        date_yrAdd = date_yr.AddYears(1)
        formatDate = date_yrAdd.ToString("dd/MM/yyyy")
        cocotDateTimePicker2.Text = formatDate
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Close()
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Close()

    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        clear()
        lock(False)
        'idtxt.Enabled = False
        If addID() = False Then
            idtxt.Text = "1001"
            

        Else
            idtxt.Text = genID()
        End If
        GroupBox1.Enabled = True
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        lock(False)
        GroupBox1.Enabled = True
    End Sub


    Private Function checkIfNewEDate(ByVal id As String, ByVal edate As String) As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From membertbl  WHERE id  ='" & id & "'  "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            Dim orig_edate As String = dtCol.Rows(0)("edate")
            If orig_edate = edate Then
                Return True

            Else
                Return False

            End If


        Else
            Return False
        End If
    End Function
    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Try

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
        If idtxt.Text = "" Or txtlastname.Text = "" Or txtfirstname.Text = "" Or txtmidname.Text = "" Or cmbsex.Text = "" Or _
        txtage.Text = "" Or txtnat.Text = "" Or cmbstatus.Text = "" Or txtphone.Text = "" Or txtresidence.Text = "" Or txtOffice.Text = "" Or _
        refcmb.Text = "" Or agentcmb.Text = "" Or txtem.Text = "" Or txtemcont.Text = "" Or txtheight.Text = "" Or txtweight.Text = "" Or txttin.Text = "" Or txtsss.Text = "" Or txtgsis.Text = "" Or planCmb.Text = "" Or _
        txtresidence1.Text = "" Or txtresidence2.Text = "" Or cmbmem.Text = "" Then
            MessageBox.Show("Please complete required field/s!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If existMem() Then
            If MessageBox.Show("Account already exist! Are you sure you want to update  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

               
                If checkIfNewEDate(idtxt.Text, eDateTimePicker.Text) Then
                    MessageBox.Show(checkIfNewEDate(idtxt.Text, eDateTimePicker.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    myCommand.CommandText = "DELETE FROM membertbl where id='" & idtxt.Text & "'"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()
                    saveMember()
                    ' addLedger()
                    GroupBox1.Enabled = False
                    loadtoGrid()

                    Exit Sub

                Else
                 
                    myCommand.CommandText = "DELETE FROM membertbl where id='" & idtxt.Text & "'"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                    myCommand.CommandText = "DELETE FROM ledgertbl where cid='" & idtxt.Text & "'"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()
                    saveMember()

                    addLedger()
                    GroupBox1.Enabled = False
                    loadtoGrid()

                    Exit Sub

                End If
               
            End If
        Else
            saveMember()
            addLedger()
            clear()
            lock(True)
            GroupBox1.Enabled = False
            loadtoGrid()
        End If

    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        clear()
        lock(True)
        ' idtxt.Enabled = True
        GroupBox1.Enabled = True
        GroupBox1.Enabled = False
    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SearchMember()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        cprintregular.ShowDialog()
    End Sub

    Private Sub cocofDateTimePicker1_ValueChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cocofDateTimePicker1.ValueChanged
        Dim date_ As DateTime = DateTime.ParseExact(cocofDateTimePicker1.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
        Dim formatDate As String = date_.ToString("dd/MM/yyyy")
        Dim date_yr As DateTime = Convert.ToDateTime(formatDate)
        Dim date_yrAdd As DateTime
        date_yrAdd = date_yr.AddYears(1)
        formatDate = date_yrAdd.ToString("dd/MM/yyyy")
        cocotDateTimePicker2.Text = formatDate
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If MessageBox.Show(" Are you sure you want to delete  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            myCommand.CommandText = "DELETE FROM membertbl where id='" & userDataGridView.Rows(userDataGridView.CurrentRow.Index).Cells("id").Value & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

            loadtoGrid()

            Exit Sub
        End If
    End Sub
End Class