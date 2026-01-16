Imports System.Globalization

Public Class CSeniorCitizenPlanHolder
    Public Sub displayPlans()
        cmbplantype.Items.Clear()
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select  plan From splantbl"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        Dim num As Integer
        num = dtCol.Rows.Count
        For i As Integer = 0 To num - 1
            Dim tmpName As String
            tmpName = dtCol.Rows(i)("plan")
            cmbplantype.Items.Add(tmpName)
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
            myCommand.CommandText = "Select s.id,s.fname,s.mname,s.lname,s.agent,s.subagent,s.member,s.collector,CONCAT(s.city,', ',s.brgy,', ',s.prk) as address,s.tru_lname,s.tru_fname,s.tru_mname,s.sex,s.age,s.pbirth as 'birth place',s.dbirth as 'birth date',s.nationality,s.civilstatus as 'civil status',s.contact as 'contact num', s.height,s.weight,s.sss,s.gsis,s.plan,s.effectivity,s.tru_sex, s.tru_age, s.tru_contact, s.tru_city,s.tru_brgy,s.tru_prk From  seniorcittbl s "
            myDataAdapter.SelectCommand = myCommand
            dtAll.Rows.Clear()
            myDataAdapter.Fill(dtAll)
            userDataGridView1.DataSource = dtAll

        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try
    End Sub
    Public Function addID() As Boolean
        Dim dtID As New DataTable
        myCommand.CommandText = "Select * From  seniorcittbl"
        myDataAdapter.SelectCommand = myCommand
        dtID.Rows.Clear()
        myDataAdapter.Fill(dtID)
        If dtID.Rows.Count > 0 Then
            Return True

        Else
            Return False
        End If


    End Function
    Public Function genID() As Integer
        Dim dtID As New DataTable
        myCommand.CommandText = "Select max(id) as valID From  seniorcittbl"
        myDataAdapter.SelectCommand = myCommand
        dtID.Rows.Clear()
        myDataAdapter.Fill(dtID)
        If dtID.Rows.Count > 0 Then
            Dim tmpID As Integer
            tmpID = dtID.Rows(0)("valID")
            tmpID = tmpID + 1
            Return tmpID
        End If


    End Function
    Public Function existMem() As Boolean
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From seniorcitTbl where  id='" & idPlantxt.Text & "'"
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
        myCommand.CommandText = "Select * From seniorcitTbl where  id='" & idPlantxt.Text & "'"
        myDataAdapter.SelectCommand = myCommand
        dtCol.Rows.Clear()
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            fnamePersonalTxt.Text = dtCol.Rows(0)("fname")
            mNamePersonalTxt.Text = dtCol.Rows(0)("mname")
            lnamePersonalTxt.Text = dtCol.Rows(0)("lname")
            sexPersonalTxt.Text = dtCol.Rows(0)("sex")
            pobPersonalTxt.Text = dtCol.Rows(0)("pbirth")
            dtperdob.Text = dtCol.Rows(0)("dbirth")
            agePersonalTxt.Text = dtCol.Rows(0)("age")
            natPersonalTxt.Text = dtCol.Rows(0)("nationality")
            csPersonalTxt.Text = dtCol.Rows(0)("civilstatus")
            contactNumPersonalTxt.Text = dtCol.Rows(0)("contact")
            cityPersonalTxt.Text = dtCol.Rows(0)("city")
            barPersonalTxt.Text = dtCol.Rows(0)("brgy")
            PurokPersonalTxt.Text = dtCol.Rows(0)("prk")
            heightPersonalTxt.Text = dtCol.Rows(0)("height")
            weightPersonalTxt.Text = dtCol.Rows(0)("weight")
            sssPersonalTxt.Text = dtCol.Rows(0)("sss")
            gsisPersonalTxt.Text = dtCol.Rows(0)("gsis")

            'fnameBenTxt.Text = dtCol.Rows(0)("ben_fname")
            'mnameBenTxt.Text = dtCol.Rows(0)("ben_mname")
            'lnameBenTxt.Text = dtCol.Rows(0)("ben_lname")
            'sexBenTxt.Text = dtCol.Rows(0)("ben_sex")
            'pobBenTxt.Text = dtCol.Rows(0)("ben_pbirth")
            'dtbendob.Text = dtCol.Rows(0)("ben_dbirth")
            'ageBenTxt.Text = dtCol.Rows(0)("ben_age")
            'natBenTxt.Text = dtCol.Rows(0)("ben_nat")
            'csBenTxt.Text = dtCol.Rows(0)("ben_civilstatus")
            'conBenTxt.Text = dtCol.Rows(0)("ben_contact")
            'cityBenTxt.Text = dtCol.Rows(0)("ben_city")
            'barBenTxt.Text = dtCol.Rows(0)("ben_brgy")
            'purokBenTxt.Text = dtCol.Rows(0)("ben_prk")
            'heightBenTxt.Text = dtCol.Rows(0)("ben_height")
            'weightBenTxt.Text = dtCol.Rows(0)("ben_weight")
            'sssBenTxt.Text = dtCol.Rows(0)("ben_sss")
            'gsisBenTxt.Text = dtCol.Rows(0)("ben_gsis")

            fnameTruTxt.Text = dtCol.Rows(0)("tru_fname")
            mnameTruTxt.Text = dtCol.Rows(0)("tru_mname")
            lnameTruTxt.Text = dtCol.Rows(0)("tru_lname")
            sexTruTxt.Text = dtCol.Rows(0)("tru_sex")
            pobTruTxt.Text = dtCol.Rows(0)("tru_pbirth")
            dttrudob.Text = dtCol.Rows(0)("tru_dbirth")
            ageTruTxt.Text = dtCol.Rows(0)("tru_age")
            natTruTxt.Text = dtCol.Rows(0)("tru_nat")
            csTruTxt.Text = dtCol.Rows(0)("tru_civilstatus")
            conTruTxt.Text = dtCol.Rows(0)("tru_contact")
            cityTruTxt.Text = dtCol.Rows(0)("tru_city")
            barTruTxt.Text = dtCol.Rows(0)("tru_brgy")
            purokTruTxt.Text = dtCol.Rows(0)("tru_prk")
            heightTruTxt.Text = dtCol.Rows(0)("tru_height")
            weightTruTxt.Text = dtCol.Rows(0)("tru_weight")
            sssTruTxt.Text = dtCol.Rows(0)("tru_sss")
            gsisTruTxt.Text = dtCol.Rows(0)("tru_gsis")

            cmbplantype.Text = dtCol.Rows(0)("plan")
            dteffectivity.Text = dtCol.Rows(0)("effectivity")
            displayPaymentReg(idPlantxt.Text)
        Else
            clearField()

        End If




    End Sub
    Public Sub saveMember()

        'If cmbplantype.Text = "PLAN 150" Then
        myCommand.CommandText = "INSERT INTO  seniorcitTbl() VALUES(" & idPlantxt.Text & ",'" & _
      fnamePersonalTxt.Text & "','" & mNamePersonalTxt.Text & "','" & lnamePersonalTxt.Text & "','" & sexPersonalTxt.Text & _
      "','" & pobPersonalTxt.Text & "','" & dtperdob.Text & "'," & agePersonalTxt.Text & ",'" & natPersonalTxt.Text & _
       "','" & csPersonalTxt.Text & "','" & contactNumPersonalTxt.Text & "','" & cityPersonalTxt.Text & "','" & barPersonalTxt.Text & "','" & PurokPersonalTxt.Text & _
        "','" & heightPersonalTxt.Text & "','" & weightPersonalTxt.Text & "','" & sssPersonalTxt.Text & "','" & gsisPersonalTxt.Text & "','" & _
     fnameTruTxt.Text & "','" & mnameTruTxt.Text & "','" & lnameTruTxt.Text & "','" & sexTruTxt.Text & _
      "','" & pobTruTxt.Text & "','" & dttrudob.Text & "'," & ageTruTxt.Text & ",'" & natTruTxt.Text & _
       "','" & csTruTxt.Text & "','" & conTruTxt.Text & "','" & cityTruTxt.Text & "','" & barTruTxt.Text & "','" & purokTruTxt.Text & _
        "','" & heightTruTxt.Text & "','" & weightTruTxt.Text & "','" & sssTruTxt.Text & "','" & gsisTruTxt.Text & _
       "','" & cmbplantype.Text & "','" & dteffectivity.Text & _
       "','" & cmbmem.Text & "','" & agentcmb.Text & "','" & cmbsubagent.Text & "','" & refcmb.Text & "')"


        'Else
        '    myCommand.CommandText = "INSERT INTO  seniorcitTbl() VALUES(" & idPlantxt.Text & ",'" & _
        '           fnamePersonalTxt.Text & "','" & mNamePersonalTxt.Text & "','" & lnamePersonalTxt.Text & "','" & sexPersonalTxt.Text & _
        '           "','" & pobPersonalTxt.Text & "','" & dtperdob.Text & "'," & agePersonalTxt.Text & ",'" & natPersonalTxt.Text & _
        '            "','" & csPersonalTxt.Text & "','" & contactNumPersonalTxt.Text & "','" & cityPersonalTxt.Text & "','" & barPersonalTxt.Text & "','" & PurokPersonalTxt.Text & _
        '             "','" & heightPersonalTxt.Text & "','" & weightPersonalTxt.Text & "','" & sssPersonalTxt.Text & "','" & gsisPersonalTxt.Text & "','" & _
        '         "" & " ','" & "" & "','" & "" & "','" & "" & _
        '           "','" & "" & "','" & "" & "',0,'" & "" & _
        '            "','" & "" & " ','" & "" & "','" & "" & " ','" & "" & " ','" & "" & _
        '             "','" & "" & " ','" & "" & "','" & "" & " ','" & "" & _
        '            "','" & cmbplantype.Text & "','" & dteffectivity.Text & _
        '   "','" & cmbmem.Text & "','" & agentcmb.Text & "','" & cmbsubagent.Text & "','" & refcmb.Text & "')"
        'End If
        myCommand.Parameters.Clear()
        myCommand.ExecuteNonQuery()
        MessageBox.Show("New account has been successfully recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Public Function GetCurrentAge(ByVal dob As Date) As Integer
        Dim age As Integer
        age = Today.Year - dob.Year
        If (dob > Today.AddYears(-age)) Then age -= 1
        Return age
    End Function


    Public Sub clearField()
        idPlantxt.Clear()
        fnamePersonalTxt.Clear()
        mNamePersonalTxt.Clear()
        lnamePersonalTxt.Clear()
        sexPersonalTxt.Text = ""
        pobPersonalTxt.Text = ""
        agePersonalTxt.Text = "0"
        natPersonalTxt.Clear()
        csPersonalTxt.Text = ""
        cityPersonalTxt.Clear()
        barPersonalTxt.Clear()
        PurokPersonalTxt.Clear()
        gsisPersonalTxt.Clear()
        heightPersonalTxt.Clear()
        weightPersonalTxt.Clear()
        sssPersonalTxt.Clear()
        gsisPersonalTxt.Clear()
        contactNumPersonalTxt.Clear()
        conTruTxt.Clear()
        'fnameBenTxt.Clear()
        'mnameBenTxt.Clear()
        'lnameBenTxt.Clear()
        'sexBenTxt.Text = ""
        'pobBenTxt.Text = ""
        'ageBenTxt.Text = "0"
        'natBenTxt.Clear()
        'csBenTxt.Text = ""
        'cityBenTxt.Clear()
        'barBenTxt.Clear()
        'purokBenTxt.Clear()
        'gsisBenTxt.Clear()
        'heightBenTxt.Clear()
        'weightBenTxt.Clear()
        'sssBenTxt.Clear()
        'gsisBenTxt.Clear()

        fnameTruTxt.Clear()
        mnameTruTxt.Clear()
        lnameTruTxt.Clear()
        sexTruTxt.Text = ""
        pobTruTxt.Text = ""
        ageTruTxt.Text = "0"
        natTruTxt.Clear()
        csTruTxt.Text = ""
        cityTruTxt.Clear()
        barTruTxt.Clear()
        purokTruTxt.Clear()
        gsisTruTxt.Clear()
        heightTruTxt.Clear()
        weightTruTxt.Clear()
        sssTruTxt.Clear()
        gsisTruTxt.Clear()
        cmbmem.Text = ""
        cmbsubagent.Text = ""
        agentcmb.Text = ""
        refcmb.Text = ""
    End Sub
    Public Sub lockField(ByVal status As Boolean)

        fnamePersonalTxt.ReadOnly = status
        mNamePersonalTxt.ReadOnly = status
        lnamePersonalTxt.ReadOnly = status
        agePersonalTxt.ReadOnly = status
        natPersonalTxt.ReadOnly = status
        cityPersonalTxt.ReadOnly = status
        barPersonalTxt.ReadOnly = status
        PurokPersonalTxt.ReadOnly = status
        gsisPersonalTxt.ReadOnly = status
        heightPersonalTxt.ReadOnly = status
        weightPersonalTxt.ReadOnly = status
        sssPersonalTxt.ReadOnly = status
        gsisPersonalTxt.ReadOnly = status
        'fnameBenTxt.ReadOnly = status
        'mnameBenTxt.ReadOnly = status
        'lnameBenTxt.ReadOnly = status
        'ageBenTxt.ReadOnly = status
        'natBenTxt.ReadOnly = status
        'cityBenTxt.ReadOnly = status
        'barBenTxt.ReadOnly = status
        'purokBenTxt.ReadOnly = status
        'gsisBenTxt.ReadOnly = status
        'heightBenTxt.ReadOnly = status
        'weightBenTxt.ReadOnly = status
        'sssBenTxt.ReadOnly = status
        'gsisBenTxt.ReadOnly = status
        fnameTruTxt.ReadOnly = status
        mnameTruTxt.ReadOnly = status
        lnameTruTxt.ReadOnly = status
        ageTruTxt.ReadOnly = status
        natTruTxt.ReadOnly = status
        cityTruTxt.ReadOnly = status
        barTruTxt.ReadOnly = status
        purokTruTxt.ReadOnly = status
        gsisTruTxt.ReadOnly = status
        heightTruTxt.ReadOnly = status
        weightTruTxt.ReadOnly = status
        sssTruTxt.ReadOnly = status
        gsisTruTxt.ReadOnly = status

        pobPersonalTxt.ReadOnly = status
        'pobBenTxt.ReadOnly = status
        pobTruTxt.ReadOnly = status
        contactNumPersonalTxt.ReadOnly = status
        'conBenTxt.ReadOnly = status
        conTruTxt.ReadOnly = status
        Dim opStat As Boolean
        If status = True Then
            opStat = False
        Else
            opStat = True
        End If
        csPersonalTxt.Enabled = opStat
        sexPersonalTxt.Enabled = opStat
        'sexBenTxt.Enabled = opStat
        'csBenTxt.Enabled = opStat
        sexTruTxt.Enabled = opStat
        csTruTxt.Enabled = opStat
        dtperdob.Enabled = opStat
        'dtbendob.Enabled = opStat
        dttrudob.Enabled = opStat
        dteffectivity.Enabled = opStat
        cmbplantype.Enabled = opStat
        cmbmem.Enabled = opStat
        cmbsubagent.Enabled = opStat
        agentcmb.Enabled = opStat
        refcmb.Enabled = opStat
    End Sub
    Private Sub CSeniorCitizenPlanHolder_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not connectDB1() Then
            connectDB1()
        End If

        loadtoGrid()
        displayPlans()
        displayAgent()
        displayCol()
        displayMem_()
        displaySubAgent()

        cmbplantype.Text = "PLAN 150"

        If cmbplantype.Text = "PLAN 100" Then
            GroupBox9.Enabled = False
        Else
            GroupBox9.Enabled = True
        End If

        'empRadioButton.Checked = True
        'lock(True)
        'GroupBox1.Enabled = False
        'displayAgent()
        'displayCol()
        'displayMem_()
        'displaySubAgent()
        'displayPlans()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub



    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub srchTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles srchTextBox.TextChanged
        Dim dtCol As New DataTable
        ' myCommand.CommandText = "Select l.date_ as 'Registration Paid On', s.id,s.fname,s.mname,s.lname,s.agent,s.subagent,s.member,s.collector,CONCAT(s.city,', ',s.brgy,', ',s.prk) as address,s.tru_lname,s.tru_fname,s.tru_mname,s.sex,s.age,s.pbirth as 'birth place',s.dbirth as 'birth date',s.nationality,s.civilstatus as 'civil status',s.contact as 'contact num', s.height,s.weight,s.sss,s.gsis,s.plan,s.effectivity,s.tru_sex, s.tru_age, s.tru_contact, s.tru_city,s.tru_brgy,s.tru_prk From  seniorcittbl s LEFT JOIN senledtbl l ON s.id = l.cid WHERE s.id  like '%" & srchTextBox.Text & "%' or s.fname  like '%" & srchTextBox.Text & "%' or s.mname  like '%" & srchTextBox.Text & "%' or s.lname  like '%" & srchTextBox.Text & "%' or s.sex  like '%" & srchTextBox.Text & "%' or s.pbirth  like '%" & srchTextBox.Text & "%' or s.age  like '%" & srchTextBox.Text & "%' or s.nationality  like '%" & srchTextBox.Text & "%' or s.civilstatus  like '%" & srchTextBox.Text & "%' or s.contact  like '%" & srchTextBox.Text & "%' or s.city  like '%" & srchTextBox.Text & "%' or s.brgy  like '%" & srchTextBox.Text & "%' or s.prk  like '%" & srchTextBox.Text & "%' or s.tru_fname  like '%" & srchTextBox.Text & "%' or s.tru_mname  like '%" & srchTextBox.Text & "%' or s.tru_lname  like '%" & srchTextBox.Text & "%' or s.plan  like '%" & srchTextBox.Text & "%' or s.plan  like '%" & srchTextBox.Text & "%' or s.member  like '%" & srchTextBox.Text & "%' or s.agent  like '%" & srchTextBox.Text & "%' or s.subagent  like '%" & srchTextBox.Text & "%' or s.collector  like '%" & srchTextBox.Text & "%' GROUP BY s.id"
        myCommand.CommandText = "Select s.id,s.fname,s.mname,s.lname,s.agent,s.subagent,s.member,s.collector,CONCAT(s.city,', ',s.brgy,', ',s.prk) as address,s.tru_lname,s.tru_fname,s.tru_mname,s.sex,s.age,s.pbirth as 'birth place',s.dbirth as 'birth date',s.nationality,s.civilstatus as 'civil status',s.contact as 'contact num', s.height,s.weight,s.sss,s.gsis,s.plan,s.effectivity,s.tru_sex, s.tru_age, s.tru_contact, s.tru_city,s.tru_brgy,s.tru_prk From  seniorcittbl s  WHERE s.id  like '%" & srchTextBox.Text & "%' or s.fname  like '%" & srchTextBox.Text & "%' or s.mname  like '%" & srchTextBox.Text & "%' or s.lname  like '%" & srchTextBox.Text & "%' or s.sex  like '%" & srchTextBox.Text & "%' or s.pbirth  like '%" & srchTextBox.Text & "%' or s.age  like '%" & srchTextBox.Text & "%' or s.nationality  like '%" & srchTextBox.Text & "%' or s.civilstatus  like '%" & srchTextBox.Text & "%' or s.contact  like '%" & srchTextBox.Text & "%' or s.city  like '%" & srchTextBox.Text & "%' or s.brgy  like '%" & srchTextBox.Text & "%' or s.prk  like '%" & srchTextBox.Text & "%' or s.tru_fname  like '%" & srchTextBox.Text & "%' or s.tru_mname  like '%" & srchTextBox.Text & "%' or s.tru_lname  like '%" & srchTextBox.Text & "%' or s.plan  like '%" & srchTextBox.Text & "%' or s.plan  like '%" & srchTextBox.Text & "%' or s.member  like '%" & srchTextBox.Text & "%' or s.agent  like '%" & srchTextBox.Text & "%' or s.subagent  like '%" & srchTextBox.Text & "%' or s.collector  like '%" & srchTextBox.Text & "%' GROUP BY s.id"

        ' myCommand.CommandText = "Select id,fname,mname,lname,agent,subagent,member,collector,CONCAT(city,', ',brgy,', ',prk) as address,tru_lname,tru_fname,tru_mname,sex,age,pbirth as 'birth place',dbirth as 'birth date',nationality,civilstatus as 'civil status',contact as 'contact num', height,weight,sss,gsis,plan,effectivity,tru_sex, tru_age, tru_contact, tru_city,tru_brgy,tru_prk From  seniorcittbl  WHERE id  like '%" & srchTextBox.Text & "%' or fname  like '%" & srchTextBox.Text & "%' or mname  like '%" & srchTextBox.Text & "%' or lname  like '%" & srchTextBox.Text & "%' or sex  like '%" & srchTextBox.Text & "%' or pbirth  like '%" & srchTextBox.Text & "%' or age  like '%" & srchTextBox.Text & "%' or nationality  like '%" & srchTextBox.Text & "%' or civilstatus  like '%" & srchTextBox.Text & "%' or contact  like '%" & srchTextBox.Text & "%' or city  like '%" & srchTextBox.Text & "%' or brgy  like '%" & srchTextBox.Text & "%' or prk  like '%" & srchTextBox.Text & "%' or tru_fname  like '%" & srchTextBox.Text & "%' or tru_mname  like '%" & srchTextBox.Text & "%' or tru_lname  like '%" & srchTextBox.Text & "%' or plan  like '%" & srchTextBox.Text & "%' or plan  like '%" & srchTextBox.Text & "%' or member  like '%" & srchTextBox.Text & "%' or agent  like '%" & srchTextBox.Text & "%' or subagent  like '%" & srchTextBox.Text & "%' or collector  like '%" & srchTextBox.Text & "%'"
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            userDataGridView1.DataSource = dtCol
        Else
            userDataGridView1.DataSource = Nothing
        End If
    End Sub

    Private Sub userDataGridView_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles userDataGridView1.DoubleClick
        TabControl1.SelectedTab = TabPage3
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From seniorcitTbl  WHERE id ='" & userDataGridView1.Rows(userDataGridView1.CurrentRow.Index).Cells("id").Value & "' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            idPlantxt.Text = dtCol.Rows(0)("id")
            fnamePersonalTxt.Text = dtCol.Rows(0)("fname")
            mNamePersonalTxt.Text = dtCol.Rows(0)("mname")
            lnamePersonalTxt.Text = dtCol.Rows(0)("lname")
            sexPersonalTxt.Text = dtCol.Rows(0)("sex")
            pobPersonalTxt.Text = dtCol.Rows(0)("pbirth")
            dtperdob.Text = dtCol.Rows(0)("dbirth")
            agePersonalTxt.Text = dtCol.Rows(0)("age")
            natPersonalTxt.Text = dtCol.Rows(0)("nationality")
            csPersonalTxt.Text = dtCol.Rows(0)("civilstatus")
            contactNumPersonalTxt.Text = dtCol.Rows(0)("contact")
            cityPersonalTxt.Text = dtCol.Rows(0)("city")
            barPersonalTxt.Text = dtCol.Rows(0)("brgy")
            PurokPersonalTxt.Text = dtCol.Rows(0)("prk")
            heightPersonalTxt.Text = dtCol.Rows(0)("height")
            weightPersonalTxt.Text = dtCol.Rows(0)("weight")
            sssPersonalTxt.Text = dtCol.Rows(0)("sss")
            gsisPersonalTxt.Text = dtCol.Rows(0)("gsis")

            'fnameBenTxt.Text = dtCol.Rows(0)("ben_fname")
            'mnameBenTxt.Text = dtCol.Rows(0)("ben_mname")
            'lnameBenTxt.Text = dtCol.Rows(0)("ben_lname")
            'sexBenTxt.Text = dtCol.Rows(0)("ben_sex")
            'pobBenTxt.Text = dtCol.Rows(0)("ben_pbirth")
            'dtbendob.Text = dtCol.Rows(0)("ben_dbirth")
            'ageBenTxt.Text = dtCol.Rows(0)("ben_age")
            'natBenTxt.Text = dtCol.Rows(0)("ben_nat")
            'csBenTxt.Text = dtCol.Rows(0)("ben_civilstatus")
            'conBenTxt.Text = dtCol.Rows(0)("ben_contact")
            'cityBenTxt.Text = dtCol.Rows(0)("ben_city")
            'barBenTxt.Text = dtCol.Rows(0)("ben_brgy")
            'purokBenTxt.Text = dtCol.Rows(0)("ben_prk")
            'heightBenTxt.Text = dtCol.Rows(0)("ben_height")
            'weightBenTxt.Text = dtCol.Rows(0)("ben_weight")
            'sssBenTxt.Text = dtCol.Rows(0)("ben_sss")
            'gsisBenTxt.Text = dtCol.Rows(0)("ben_gsis")

            fnameTruTxt.Text = dtCol.Rows(0)("tru_fname")
            mnameTruTxt.Text = dtCol.Rows(0)("tru_mname")
            lnameTruTxt.Text = dtCol.Rows(0)("tru_lname")
            sexTruTxt.Text = dtCol.Rows(0)("tru_sex")
            pobTruTxt.Text = dtCol.Rows(0)("tru_pbirth")
            dttrudob.Text = dtCol.Rows(0)("tru_dbirth")
            ageTruTxt.Text = dtCol.Rows(0)("tru_age")
            natTruTxt.Text = dtCol.Rows(0)("tru_nat")
            csTruTxt.Text = dtCol.Rows(0)("tru_civilstatus")
            conTruTxt.Text = dtCol.Rows(0)("tru_contact")
            cityTruTxt.Text = dtCol.Rows(0)("tru_city")
            barTruTxt.Text = dtCol.Rows(0)("tru_brgy")
            purokTruTxt.Text = dtCol.Rows(0)("tru_prk")
            heightTruTxt.Text = dtCol.Rows(0)("tru_height")
            weightTruTxt.Text = dtCol.Rows(0)("tru_weight")
            sssTruTxt.Text = dtCol.Rows(0)("tru_sss")
            gsisTruTxt.Text = dtCol.Rows(0)("tru_gsis")

            cmbplantype.Text = dtCol.Rows(0)("plan")
            dteffectivity.Text = dtCol.Rows(0)("effectivity")

            cmbmem.Text = dtCol.Rows(0)("member")
            cmbsubagent.Text = dtCol.Rows(0)("agent")
            agentcmb.Text = dtCol.Rows(0)("subagent")
            refcmb.Text = dtCol.Rows(0)("collector")
            displayPaymentReg(idPlantxt.Text)
        Else
            clearField()
        End If

    End Sub

    Public Sub displayPaymentReg(ByVal id As String)
        Dim dtCol As New DataTable
        myCommand.CommandText = "Select * From senledtbl  WHERE cid ='" & id & "' and payfor='REGISTRATION' "
        myCommand.Parameters.Clear()
        dtCol.Rows.Clear()
        myDataAdapter.SelectCommand = myCommand
        myDataAdapter.Fill(dtCol)
        If dtCol.Rows.Count > 0 Then
            lblregpaid.Text = dtCol.Rows(0)("date_")
        Else
            lblregpaid.Text = "[UNPAID]"
        End If

    End Sub

  

   

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Close()

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Close()

    End Sub

    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        SearchMember()
    End Sub

  

   

  

    Private Sub TabPage1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub cmbplantype_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbplantype.SelectedIndexChanged
        If cmbplantype.Text = "PLAN 100" Then
            GroupBox9.Enabled = False
        Else
            GroupBox9.Enabled = True
        End If
    End Sub

    Private Sub Button7_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        clearField()
        lockField(False)
        If addID() = False Then
            idPlantxt.Text = "10001"


        Else
            idPlantxt.Text = genID()
        End If
    End Sub

    Private Sub Button3_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        lockField(False)
    End Sub

    Private Sub Button4_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Try
            'If cmbplantype.Text = "PLAN 100" Then
            '    If idPlantxt.Text = "" Or fnamePersonalTxt.Text = "" Or mNamePersonalTxt.Text = "" Or lnamePersonalTxt.Text = "" Or sexPersonalTxt.Text = "" Or _
            '     pobPersonalTxt.Text = "" Or natPersonalTxt.Text = "" Or csPersonalTxt.Text = "" Or contactNumPersonalTxt.Text = "" Or _
            '     cityPersonalTxt.Text = "" Or barPersonalTxt.Text = "" Or PurokPersonalTxt.Text = ""  Then
            '        MessageBox.Show("Please complete required field/s!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        Exit Sub
            '    End If
            'ElseIf cmbplantype.Text = "PLAN 150" Then

            'End If
            If idPlantxt.Text = "" Or fnamePersonalTxt.Text = "" Or mNamePersonalTxt.Text = "" Or lnamePersonalTxt.Text = "" Or sexPersonalTxt.Text = "" Or _
                           pobPersonalTxt.Text = "" Or natPersonalTxt.Text = "" Or csPersonalTxt.Text = "" Or contactNumPersonalTxt.Text = "" Or _
                           cityPersonalTxt.Text = "" Or barPersonalTxt.Text = "" Or PurokPersonalTxt.Text = "" Or _
                           fnameTruTxt.Text = "" Or mnameTruTxt.Text = "" Or lnameTruTxt.Text = "" Or sexTruTxt.Text = "" Or _
                           cityTruTxt.Text = "" Or barTruTxt.Text = "" Or purokTruTxt.Text = "" Then
                MessageBox.Show("Please complete required field/s!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If existMem() Then
                If MessageBox.Show("Account already exist! Are you sure you want to update  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    myCommand.CommandText = "DELETE FROM seniorcittbl where id='" & idPlantxt.Text & "'"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                    Dim tmpName As String = fnamePersonalTxt.Text & " " & mNamePersonalTxt.Text & " " & lnamePersonalTxt.Text
                    myCommand.CommandText = "UPDATE  senledtbl SET name='" & tmpName & "' where payfor ='" & idPlantxt.Text & "'"
                    myCommand.Parameters.Clear()
                    myCommand.ExecuteNonQuery()

                    saveMember()
                    clearField()
                    lockField(True)

                    loadtoGrid()

                    Exit Sub
              
                End If
                Exit Sub
            End If
            saveMember()
            clearField()
            lockField(True)
            loadtoGrid()
        Catch ex As Exception
            MessageBox.Show("Error :" & ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End Try

      
    End Sub

    Private Sub dtperdob_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtperdob.ValueChanged
        agePersonalTxt.Text = GetCurrentAge(dtperdob.Text)
    End Sub

  

    Private Sub dttrudob_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dttrudob.ValueChanged
        ageTruTxt.Text = GetCurrentAge(dttrudob.Text)
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        SearchMember()
    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        lockField(True)

    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        cprintsenior.ShowDialog()
    End Sub

    Private Sub Button5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If MessageBox.Show(" Are you sure you want to delete  this account?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            myCommand.CommandText = "DELETE FROM seniorcittbl where id='" & userDataGridView1.Rows(userDataGridView1.CurrentRow.Index).Cells("id").Value & "'"
            myCommand.Parameters.Clear()
            myCommand.ExecuteNonQuery()

            loadtoGrid()

            Exit Sub
        End If
    End Sub
End Class