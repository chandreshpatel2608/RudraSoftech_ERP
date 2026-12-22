Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Text
Public Class DbConnections
    Public ID As Integer
    Public Name As String
    Public ServerName As String
    Public Authentication As String
    Public UserID As String
    Public Password As String
    Public DatabaseName As String
End Class
Module StartUp
    Public enteredby, User_Name, strSql, coadd1, coadd2, CstNo, TinNo, CmpCreate_pwd, tmppassword As String
    Public Glb_dt As Date
    Public UserCode As Integer
    Public checkdt As Date
    Public total As Double = 0
    Public CmpCode As Integer = 1
    Public valn As String = ""
    Dim msg_pass As New MsgBoxResult
    Public allowblankvalue, allowforwarddate, allowpreviousdate, checkaccountingperiod As Boolean
    Public result As MsgBoxResult
    Public Rollbacktrans As SqlTransaction
    Public cnnAuto As New SqlClient.SqlConnection
    Public cmdMain As New SqlClient.SqlCommand
    Public ConStr As String = ConfigurationManager.AppSettings("SQLConnectionString").ToString
    'Public coName As String = ConfigurationManager.AppSettings("coName").ToString
    'Public CoAddress As String = ConfigurationManager.AppSettings("CoAdd").ToString
    'Public CoPhoneNo As String = ConfigurationManager.AppSettings("CoPh").ToString
    'Public EmailAddress As String = ConfigurationManager.AppSettings("CoEmail").ToString
    'Public CoSign As String = ConfigurationManager.AppSettings("Cosignature").ToString
    'Public ApiUser As String = ConfigurationManager.AppSettings("ApiUser").ToString
    'Public ApiPassword As String = ConfigurationManager.AppSettings("ApiPassword").ToString
    'Public ApiSenderID As String = ConfigurationManager.AppSettings("ApiSenderID").ToString
    'Public ApiUrl As String = ConfigurationManager.AppSettings("ApiUrl").ToString
    'Public startDate As Date = ConfigurationManager.AppSettings("AccStartDt").ToString
    'Public endDate As Date = ConfigurationManager.AppSettings("AccEndDt").ToString
    Public ItemName As String
    Public ItemCode As Integer
    Public intParaValue As Integer
    'Public log As EventLog
    Sub main()

        'If Not EventLog.SourceExists("Sudhakar") Then
        '    EventLog.CreateEventSource("Sudhakar", "Sudhakar")
        'End If

        'log = New EventLog
        'log.Source = "Sudhakar"

        'log.WriteEntry("Project Loaded Succeefully '" & Now & "'", EventLogEntryType.Information)

        'Dim ds As New DataSet


        'ds.ReadXml(Application.StartupPath & "\MyXML.xml")
        'ConStr = ds.Tables(0).Rows(0).Item(0)


        'ConStr = "data source=" & strserverName & ";initial catalog=" & strDbName & ";integrated security=true;"
        cnnAuto = New SqlClient.SqlConnection(ConStr)
        Try
            cnnAuto.Open()
        Catch ex As Exception
            Throw ex
        End Try

        Glb_dt = getdat()
        Dim comm As New SqlCommand
        comm.Connection = cnnAuto
        comm.CommandText = "Set dateformat 'dmy'"
        comm.ExecuteNonQuery()


        Dim frmMain As New frmMain
        frmMain.ShowDialog()

        'Dim frmMain As New FrmCompanySelection
        'frmMain.ShowDialog()


        'Dim f As New Frm_Login
        'f.ShowDialog()

        'Dim L_F As Integer = 1
        'L_F = f.LF

        'If L_F = 0 Then
        '    Dim MF As New MDIFrm
        '    Application.Run(MF)
        'End If

    End Sub







    Public Function genmsg(ByVal msg As String, ByVal no As Int16) As MsgBoxResult
        Select Case no
            Case 0
                msg_pass = MsgBox(msg, MsgBoxStyle.OkOnly + MsgBoxStyle.Information, "Attention")
            Case 1
                msg_pass = MsgBox(msg, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Attention")
            Case 2
                msg_pass = MsgBox(msg, MsgBoxStyle.OkOnly + MsgBoxStyle.Question, "Attention")
            Case 3
                msg_pass = MsgBox(msg, MsgBoxStyle.OkOnly + MsgBoxStyle.Critical, "Attention")

            Case 4
                msg_pass = MsgBox(msg, MsgBoxStyle.OkCancel + MsgBoxStyle.Information, "Attention")
            Case 5
                msg_pass = MsgBox(msg, MsgBoxStyle.OkCancel + MsgBoxStyle.Exclamation, "Attention")
            Case 6
                msg_pass = MsgBox(msg, MsgBoxStyle.OkCancel + MsgBoxStyle.Question, "Attention")
            Case 7
                msg_pass = MsgBox(msg, MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Attention")

            Case 8
                msg_pass = MsgBox(msg, MsgBoxStyle.YesNo + MsgBoxStyle.Information, "Attention")
            Case 9
                msg_pass = MsgBox(msg, MsgBoxStyle.YesNo + MsgBoxStyle.Exclamation, "Attention")
            Case 10
                msg_pass = MsgBox(msg, MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Attention")

            Case 11
                msg_pass = MsgBox(msg, MsgBoxStyle.YesNoCancel + MsgBoxStyle.Information, "Attention")
            Case 12
                msg_pass = MsgBox(msg, MsgBoxStyle.YesNoCancel + MsgBoxStyle.Exclamation, "Attention")
            Case 13
                msg_pass = MsgBox(msg, MsgBoxStyle.YesNoCancel + MsgBoxStyle.Question, "Attention")
        End Select
        Return msg_pass
    End Function
    Public Function getdat() As Object
        Try
            Dim srv_dt As Date
            Dim cmd As New SqlClient.SqlCommand
            Dim con As New SqlConnection(ConStr)
            Dim str As String = "select GETDATE()"
            cmd.CommandText = str
            cmd.Connection = con
            con.Open()
            srv_dt = cmd.ExecuteScalar
            con.Close()
            Return srv_dt.ToShortDateString
        Catch ex As Exception
            'Dim cmd1 As New SqlClient.SqlCommand
            'Dim con1 As New SqlConnection("data source=" & ConfigurationManager.AppSettings("ServerName").ToString & ";Initial Catalog=master;user id=sa;password=vbsoft;Connection Timeout=500;")
            'Dim str1 As String = "alter database " & ConfigurationManager.AppSettings("Database").ToString & " set offline ;alter database " & ConfigurationManager.AppSettings("Database").ToString & " set online"
            'cmd1.CommandText = str1
            'cmd1.Connection = con1
            'con1.Open()
            'cmd1.ExecuteScalar()
            'con1.Close()
        End Try

    End Function
    Public Function ExecuteQuery(ByVal str As String) As Object
        Dim i As Integer
        Dim cmd As New SqlClient.SqlCommand
        Dim con As New SqlConnection(ConStr)
        cmd.CommandText = str
        cmd.Connection = con
        con.Open()
        i = cmd.ExecuteNonQuery
        con.Close()
        Return i
    End Function
    Public Function checkduplicate(ByVal str) As String



        Dim con As New SqlConnection(ConStr)
        Dim cmd As New SqlCommand(str, con)
        Dim chk As String
        Dim rd As SqlDataReader
        con.Open()
        rd = cmd.ExecuteReader
        If rd.Read = True Then
            chk = "Y"
        Else
            chk = "N"
        End If
        rd.Close()
        con.Close()
        Return chk
    End Function
    Public Function readonce(ByVal str As String) As String
        Dim con As New SqlConnection(ConStr)
        Dim cmd As New SqlCommand(str, con)
        Dim ret As String = ""
        Try
            con.Open()
            ret = cmd.ExecuteScalar
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Return ret
    End Function
    Public Function gettime() As Object
        Dim srv_dt As Date
        Dim cmd As New SqlClient.SqlCommand
        Dim con As New SqlConnection(ConStr)
        Dim str As String = "   select GETDATE()"
        cmd.CommandText = str
        cmd.Connection = con
        con.Open()
        srv_dt = cmd.ExecuteScalar
        con.Close()
        Return srv_dt.ToShortTimeString
    End Function

    Public Function checknull(ByVal cl_no As String) As String
        Dim str As String = "select * from part_body where claim_no='" & cl_no & "' and a_r is null or a_r = ''"
        Dim con As New SqlConnection(ConStr)
        Dim cmd As New SqlCommand(str, con)
        Dim chk As String
        con.Open()
        Dim rd As SqlDataReader
        rd = cmd.ExecuteReader
        If rd.Read = True Then
            chk = "Y"
        Else
            chk = "N"
        End If
        rd.Close()
        con.Close()
        Return chk
    End Function
    Public Sub Gridfrm(ByVal frm As Form, ByVal txt As String, ByVal grd As DataGridView)
        With frm
            .Text = txt
        End With
        With grd
            .BorderStyle = BorderStyle.FixedSingle
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .ColumnHeadersDefaultCellStyle.BackColor = Color.LemonChiffon
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Chocolate
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            .BackgroundColor = Color.SeaShell
            .ForeColor = Color.Maroon
            .GridColor = Color.Gray
            .DefaultCellStyle.BackColor = Color.SeaShell
            .Font = (New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte)))
            .RowsDefaultCellStyle.BackColor = Color.SeaShell
            .RowsDefaultCellStyle.ForeColor = Color.Maroon
            .RowHeadersDefaultCellStyle.BackColor = Color.MistyRose
            .AlternatingRowsDefaultCellStyle.BackColor = Color.MistyRose
            .AlternatingRowsDefaultCellStyle.ForeColor = Color.Maroon
            .Dock = DockStyle.Fill
            .ScrollBars = ScrollBars.Both
            .Width = frm.Width
            .ReadOnly = True
            .AutoGenerateColumns = True
            .RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        End With
    End Sub

    Public Sub datahandle(ByVal str As String)
        Try
            Rollbacktrans = cnnAuto.BeginTransaction
            Dim cmd As New SqlCommand(str, cnnAuto)
            cmd.Transaction = Rollbacktrans
            cmd.ExecuteNonQuery()
            Rollbacktrans.Commit()
        Catch ex As Exception
            Rollbacktrans.Rollback()
            genmsg(ex.Message, 1)
            Exit Sub
        End Try
    End Sub
    Public Function IsValidEmail(ByVal strEmail As String) As Boolean
        Dim names, name, i, c
        IsValidEmail = True

        names = Split(strEmail, "@")

        If UBound(names) <> 1 Then
            IsValidEmail = False
            Exit Function
        End If

        For Each name In names

            If Len(name) <= 0 Then
                IsValidEmail = False
                Exit Function
            End If

            For i = 1 To Len(name)
                c = LCase(Mid(name, i, 1))

                If InStr("abcdefghijklmnopqrstuvwxyz_-.", c) <= 0 And Not IsNumeric(c) Then
                    IsValidEmail = False
                    Exit Function
                End If
            Next

            If Left(name, 1) = "." Or Right(name, 1) = "." Then
                IsValidEmail = False
                Exit Function
            End If

        Next

        If InStr(names(1), ".") <= 0 Then
            IsValidEmail = False
            Exit Function
        End If

        i = Len(names(1)) - InStrRev(names(1), ".")

        If i <> 2 And i <> 3 Then
            IsValidEmail = False
            Exit Function
        End If

        If InStr(strEmail, "..") > 0 Then
            IsValidEmail = False
            Exit Function
        End If

    End Function
    'Public Sub checkaccountdate(ByVal chkdt As Platinum.platinummasktext)
    '    Dim tmpdt As Date
    '    If chkdt.Text <> "  /  /" Then
    '        tmpdt = chkdt.Text
    '        If Date.Compare(startDate, tmpdt) = 1 Then
    '            MsgBox("Enter Date does not Match Between Accounting Period...", MsgBoxStyle.Information)
    '            chkdt.Focus()
    '        End If
    '        If Date.Compare(tmpdt, endDate) = 1 Then
    '            MsgBox("Enter Date does not Match Between Accounting Period...", MsgBoxStyle.Information)
    '            chkdt.Focus()
    '        End If
    '    End If
    'End Sub
    Public Sub setdate(ByVal blflgblk As Boolean, ByVal blflgfrw As Boolean, ByVal blflgprev As Boolean, ByVal blflgaccprd As Boolean)
        allowblankvalue = blflgblk
        allowforwarddate = blflgfrw
        allowpreviousdate = blflgprev
        checkaccountingperiod = blflgaccprd
    End Sub

    Public Function forwarddate(ByVal checkdate As String) As Boolean
        checkdt = checkdate
        'startDate = "01/03/2008"
        'endDate = "01/03/2008"
        Dim gdserverDt As Date
        gdserverDt = getdat()

        If allowforwarddate = True Then
            If Date.Compare(gdserverDt, checkdt) = 1 Then
                Return False
                Exit Function
            Else
                Return True
                Exit Function
            End If
        End If
        Return False
        Exit Function
    End Function

    'Public Function priviousarddate(ByVal checkdate As String) As Boolean
    '    checkdt = checkdate
    '    startDate = "01/03/2008"
    '    endDate = "31/03/2009"
    '    Dim gdserverDt As Date
    '    gdserverDt = getdat()

    '    If allowpreviousdate = True Then
    '        If Date.Compare(checkdt, gdserverDt) = 1 Then
    '            Return False
    '            Exit Function
    '        Else
    '            Return True
    '            Exit Function
    '        End If
    '    End If
    '    Return False
    '    Exit Function
    'End Function
    Public Sub onlyread(ByVal txt As TextBox)
        txt.ReadOnly = True
        txt.BackColor = System.Drawing.Color.PeachPuff
    End Sub
    Public Sub onlywrite(ByVal txt As TextBox)
        txt.ReadOnly = False
        txt.BackColor = System.Drawing.Color.White
    End Sub
    Public Sub onlyread(ByVal txt As ComboBox)
        txt.Enabled = False
        txt.BackColor = System.Drawing.Color.PeachPuff
    End Sub
    Public Sub onlyreaddate(ByVal txt As MaskedTextBox)
        txt.ReadOnly = True
        txt.BackColor = System.Drawing.Color.PeachPuff
    End Sub
    Public Sub tabkeys(ByVal k As System.Windows.Forms.Keys)
        If k = System.Windows.Forms.Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Public Sub gotf(ByVal txt As TextBox)
        txt.BackColor = Color.SeaShell
    End Sub

    Public Sub lostf(ByVal txt As TextBox)
        txt.BackColor = Color.AliceBlue
    End Sub

    Public Sub numdecimal(ByVal txt As TextBox)
        Try
            Dim cont As String = txt.Text.Length
            If cont = 0 Then
                Exit Try
            End If
            Dim FirstWord As String = Mid(txt.Text, 1, 1)
            If FirstWord = 0 Then
                result = MsgBox("CAN'T BE ZERO", MsgBoxStyle.Information + MsgBoxStyle.OkOnly + MsgBoxStyle.ApplicationModal, "Attention")
                txt.Focus()
                txt.Text = ""
                Exit Try
            End If
            Dim con As Int16 = 0
            Dim flag As Boolean = False
            Dim i As Int16
            If IsNumeric(txt.Text) Then
                For i = 0 To cont - 1
                    valn = txt.Text.Substring(i, 1)
                    con += 1
                    If valn = "." Then
                        flag = True
                        con -= 1
                        If con > 5 Then
                            txt.Text = ""
                            txt.Focus()
                            Exit For
                            Exit Sub
                        End If
                    ElseIf con >= 8 Then
                        txt.Text = ""
                        txt.Focus()
                    ElseIf con > 5 And flag = False Then
                        txt.Text = ""
                        txt.Focus()
                        Exit Try
                    End If
                Next i
                If con <= 5 And flag = False Then
                    txt.Text += ".00"
                End If
                If con <= 5 And flag = True And valn = "." Then
                    txt.Text += "00"
                End If
            Else
                txt.Text = ""
                txt.Focus()
                Exit Try
            End If
        Catch
            txt.Text = ""
            txt.Focus()
        End Try
    End Sub
    Public Sub numdecimal_Zero(ByVal txt As TextBox)
        Try
            Dim cont As String = txt.Text.Length
            If cont = 0 Then
                Exit Try
            End If
            Dim FirstWord As String = Mid(txt.Text, 1, 1)

            Dim con As Int16 = 0
            Dim flag As Boolean = False
            Dim i As Int16
            If IsNumeric(txt.Text) Then
                For i = 0 To cont - 1
                    valn = txt.Text.Substring(i, 1)
                    con += 1
                    If valn = "." Then
                        flag = True
                        con -= 1
                        If con > 5 Then
                            txt.Text = ""
                            txt.Focus()
                            Exit For
                            Exit Sub
                        End If
                    ElseIf con >= 8 Then
                        txt.Text = ""
                        txt.Focus()
                    ElseIf con > 5 And flag = False Then
                        txt.Text = ""
                        txt.Focus()
                        Exit Try
                    End If
                Next i
                If con <= 5 And flag = False Then
                    txt.Text += ".00"
                End If
                If con <= 5 And flag = True And valn = "." Then
                    txt.Text += "00"
                End If
            Else
                txt.Text = ""
                txt.Focus()
                Exit Try
            End If
        Catch
            txt.Text = ""
            txt.Focus()
        End Try
    End Sub

    Public Function GetMaxNo(ByVal strTableName As String, ByVal strFieldName As String, _
                      ByVal strFieldPrefix As String, ByVal intLength As Integer, _
                      ByVal cnnMaxNo As SqlClient.SqlConnection) As String
        Dim strSql1 As String = ""
        Dim con As New SqlConnection(ConStr)
        Dim Command As New SqlClient.SqlCommand
        If IsNothing(strFieldPrefix) = True OrElse strFieldPrefix = "" Then
            strSql1 = " Select IsNull(Max(" & strFieldName & "),0) +1 "
            strSql1 &= " From " & strTableName & " WITH (NOLOCK)"
        Else
            strSql1 = " Select IsNull(Max(Substring(" & strFieldName & ", " & Len(strFieldPrefix) + 1
            strSql1 &= ", " & intLength & " ) ),0)+1  "
            strSql1 &= " From " & strTableName & " WITH (NOLOCK) Where Substring(" & strFieldName
            strSql1 &= ",1," & Len(strFieldPrefix) & " ) = '" & strFieldPrefix & "'"

            'strSql1 = " Select IsNull(Max(Substring(" & strFieldName & ", " & Len(strFieldPrefix) + 1
            'strSql1 &= ", len (" & strFieldName & ") ) ),0)+1  "
            'strSql1 &= " From " & strTableName & " WITH (NOLOCK) Where Substring(" & strFieldName
            'strSql1 &= ",1," & Len(strFieldPrefix) & " ) = '" & strFieldPrefix & "'"

        End If
        Command.CommandText = strSql1
        Command.Connection = con
        Try
            con.Open()
            strSql = Command.ExecuteScalar()
            con.Close()
        Catch ex As Exception
            con.Close()
        Finally
            con.Close()
        End Try
        Return strSql
    End Function
    Public Function GetMaxNo(ByVal strTableName As String, ByVal strFieldName As String, _
                             ByVal strFieldPrefix As String, ByVal intLength As Integer, _
                             ByVal cnnMaxNo As SqlClient.SqlConnection, ByVal padChar As String, _
                             ByVal intPadLength As Integer) As String
        Dim strString As String = GetMaxNo(strTableName, strFieldName, _
                                  strFieldPrefix, intLength, cnnMaxNo)
        strString = strString.PadLeft(intPadLength, padChar)
        Return strString
    End Function

    Public Function GiveMeDate(ByVal strDate As String) As Date
        Dim strDt As String
        Try
            If Len(strDate) <> 10 OrElse strDate.Split("/").Length <> 3 Then
                Return Nothing
            End If
            strDt = strDate.Substring(0, 3) & MonthName(strDate.Substring(3, 2)) & strDate.Substring(5)
            Return CDate(strDt)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

    End Function
    Public Function get_dset(ByVal str As String)
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter(str, cnnAuto)
        da.Fill(ds)
        Return ds
    End Function
    Public Function get_Datatable(ByVal str As String)
        Dim dt As New DataTable
        Dim da As New SqlDataAdapter(str, cnnAuto)
        da.Fill(dt)
        Return dt
    End Function
    Public Function grd(ByVal gr As DataGridView)
        With gr
            .BorderStyle = BorderStyle.FixedSingle
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .ColumnHeadersDefaultCellStyle.BackColor = Color.LemonChiffon
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Chocolate
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            '.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            .Font = (New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte)))
            .BackgroundColor = Color.SeaShell
            .ForeColor = Color.Maroon
            .GridColor = Color.Gray
            .DefaultCellStyle.BackColor = Color.SeaShell
            .RowsDefaultCellStyle.ForeColor = Color.Maroon
            .RowHeadersDefaultCellStyle.BackColor = Color.MistyRose
            .AlternatingRowsDefaultCellStyle.ForeColor = Color.Maroon
            .ScrollBars = ScrollBars.Both
            .AutoGenerateColumns = True
            .RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        End With
    End Function
    Public Function readoncewithNull(ByVal str As String, ByVal con As SqlConnection) As String
        ' Dim con As New SqlConnection(strSql)
        Dim cmd As New SqlCommand(str, con)
        Dim ret As String = ""
        Dim rd As SqlDataReader
        Try
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            rd = cmd.ExecuteReader
            If rd.Read = True Then
                ret = rd.Item(0).ToString()
            Else
                ret = ""
            End If
            rd.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Function
        End Try
        Return ret
    End Function
    Public Function selectscalerbool(ByVal strsql As String) As Boolean
        Dim cmd As New SqlCommand(strsql, cnnAuto)
        Dim val As Boolean
        val = Convert.ToBoolean(cmd.ExecuteScalar())
        Return val
    End Function
    Public Sub ImportExcel(ByVal PrmPathExcelFile As String, ByVal flg As String)
        Dim MyConnection As System.Data.OleDb.OleDbConnection
        Dim dtset As New System.Data.DataSet
        Dim strsql, GenNo As String
        Dim RawNo As Integer = 0
        Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
        dtset.Clear()

        MyConnection = New System.Data.OleDb.OleDbConnection("provider=Microsoft.Jet.OLEDB.4.0; " & _
                               "data source='" & PrmPathExcelFile & " '; " & "Extended Properties=Excel 8.0;")

        MyCommand = New System.Data.OleDb.OleDbDataAdapter("select * from [sheet1$]", MyConnection)

        MyCommand.Fill(dtset, "ds")

        If dtset.Tables("ds").Rows.Count <> 0 Then
            Try

                If flg = "tbl_ItemMaster" Then
                    Dim avat, strVatScale, MtrFlg, ItmType As String
                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If dtset.Tables("ds").Rows(i).Item(0).ToString <> Nothing Then

                            'If dtset.Tables("ds").Rows(i).Item(8) = "4.00" Or dtset.Tables("ds").Rows(i).Item(8) = "4" Then
                            '    avat = "1.00"
                            '    strVatScale = "4+1"
                            'ElseIf dtset.Tables("ds").Rows(i).Item(8) = "12.50" Or dtset.Tables("ds").Rows(i).Item(8) = "12.5" Then
                            '    avat = "2.50"
                            '    strVatScale = "12.50+2.50"
                            'ElseIf dtset.Tables("ds").Rows(i).Item(8) = "15.00" Or dtset.Tables("ds").Rows(i).Item(8) = "15" Then
                            '    avat = "2.50"
                            '    strVatScale = "15.00+2.50"
                            'End If
                            avat = 0
                            If (dtset.Tables("ds").Rows(i).Item(8) = "5.00") Or (dtset.Tables("ds").Rows(i).Item(8) = "5") Then
                                dtset.Tables("ds").Rows(i).Item(8) = "4.00"
                                dtset.AcceptChanges()
                                avat = "1.00"
                                strVatScale = "4+1"
                            ElseIf (dtset.Tables("ds").Rows(i).Item(8) = "15.00") Or (dtset.Tables("ds").Rows(i).Item(8) = "15") Then
                                dtset.Tables("ds").Rows(i).Item(8) = "12.50"
                                dtset.AcceptChanges()
                                avat = "2.50"
                                strVatScale = "12.50+2.50"
                            ElseIf (dtset.Tables("ds").Rows(i).Item(8) = "17.50") Or (dtset.Tables("ds").Rows(i).Item(8) = "17.5") Then
                                dtset.Tables("ds").Rows(i).Item(8) = "15.00"
                                dtset.AcceptChanges()
                                avat = "2.50"
                                strVatScale = "15.00+2.50"
                            Else
                                dtset.Tables("ds").Rows(i).Item(8) = 0
                                dtset.AcceptChanges()
                                avat = 0
                                strVatScale = ""
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(5)) = False Then
                                If dtset.Tables("ds").Rows(i).Item(5) = Nothing Then
                                    dtset.Tables("ds").Rows(i).Item(5) = "PCS"
                                    dtset.AcceptChanges()
                                End If
                                dtset.Tables("ds").Rows(i).Item(5) = UCase(dtset.Tables("ds").Rows(i).Item(5))
                                dtset.AcceptChanges()
                                If dtset.Tables("ds").Rows(i).Item(5) = "MTS" Then
                                    MtrFlg = "Y"
                                Else
                                    MtrFlg = "N"
                                End If
                            Else
                                MtrFlg = "N"
                            End If



                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(6)) = False Then
                                dtset.Tables("ds").Rows(i).Item(6) = UCase(dtset.Tables("ds").Rows(i).Item(6))
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(7)) = False Then
                                dtset.Tables("ds").Rows(i).Item(7) = UCase(dtset.Tables("ds").Rows(i).Item(7))
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(9)) = True Then
                                ItmType = "Finished Goods"
                            Else
                                ItmType = dtset.Tables("ds").Rows(i).Item(9)
                            End If


                            'strsql = "insert into tbl_ItemMaster(item_number,Item,balance,Op_stock_pcs,Op_stock_cost,Op_stock_meter,bal_meter,Unit,Item_grp1,Item_grp2,VAT_RATE,IT_ADDI_VAT_RT,VatScale,multiunit_flg,labour_item_flg,item_category) "
                            'strsql &= " Values('" & dtset.Tables("ds").Rows(i).Item(0).ToString.PadLeft(6, "0") & "','" & Replace(UCase(dtset.Tables("ds").Rows(i).Item(1)), "'", "''") & "', "
                            'strsql &= " " & dtset.Tables("ds").Rows(i).Item(2) & "," & dtset.Tables("ds").Rows(i).Item(3) & "," & dtset.Tables("ds").Rows(i).Item(4) & ",0,0,"
                            'strsql &= " '" & dtset.Tables("ds").Rows(i).Item(5) & "','" & dtset.Tables("ds").Rows(i).Item(6) & "','" & dtset.Tables("ds").Rows(i).Item(7) & "', "
                            'strsql &= " " & dtset.Tables("ds").Rows(i).Item(8) & ", " & Val(avat) & ",'" & strVatScale & "','" & MtrFlg & "','N','" & UCase(ItmType) & "')"


                            strsql = "insert into tbl_ItemMaster(item_number,Item,balance,Op_stock_pcs,Op_stock_cost,Op_stock_meter,bal_meter,Unit,Item_grp1,Item_grp2,VAT_RATE,IT_ADDI_VAT_RT,VatScale,multiunit_flg,labour_item_flg,item_category) "
                            strsql &= " Values('" & dtset.Tables("ds").Rows(i).Item(0).ToString.PadLeft(6, "0") & "','" & Replace(UCase(dtset.Tables("ds").Rows(i).Item(1)), "'", "''") & "', "
                            strsql &= " 0," & dtset.Tables("ds").Rows(i).Item(3) & "," & dtset.Tables("ds").Rows(i).Item(4) & ",0,0,"
                            strsql &= " '" & dtset.Tables("ds").Rows(i).Item(5) & "','" & dtset.Tables("ds").Rows(i).Item(6) & "','" & dtset.Tables("ds").Rows(i).Item(7) & "', "
                            strsql &= " " & dtset.Tables("ds").Rows(i).Item(8) & ", " & Val(avat) & ",'" & strVatScale & "','" & MtrFlg & "','N','" & UCase(ItmType) & "')"


                            cmdMain.CommandText = strsql
                            cmdMain.ExecuteNonQuery()
                        End If
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import Successfully.", 1)
                    Exit Sub
                End If

                If flg = "ItSerial" Then
                    Dim chk As String

                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans


                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If IsDBNull(dtset.Tables("ds").Rows(i).Item(0)) = False Then
                            If IsDate(dtset.Tables("ds").Rows(i).Item(7)) = False And IsDate(dtset.Tables("ds").Rows(i).Item(5)) = True Then
                                chk = checkduplicate("select * from itserial with (nolock) where itsr_no='" & dtset.Tables("ds").Rows(i).Item(2).ToString.PadLeft(15, "0") & "'")
                                If chk = "N" Then
                                    If cnnAuto.State = ConnectionState.Closed Then
                                        cnnAuto.Open()
                                    End If
                                    If IsDBNull(dtset.Tables("ds").Rows(i).Item(17)) = True Then
                                        dtset.Tables("ds").Rows(i).Item(17) = ""
                                    End If
                                    If dtset.Tables("ds").Rows(i).Item(19).ToString.Length > 2 Then
                                        dtset.Tables("ds").Rows(i).Item(19) = 10
                                        dtset.AcceptChanges()
                                    End If
                                    strsql = "insert into ItSerial"
                                    strsql &= " (item_no, "
                                    strsql &= " tbl_GodownMaster_no,"
                                    strsql &= " itsr_no,"
                                    strsql &= " in_qty,"
                                    strsql &= " in_rate,"
                                    strsql &= " in_date,"
                                    strsql &= " in_doc,"
                                    'strsql &= " out_date,"
                                    '  strsql &= " out_doc,"
                                    strsql &= " out_qty,"
                                    strsql &= " out_rate,"
                                    strsql &= " source,"
                                    strsql &= " balance,"
                                    strsql &= " op_cost,"
                                    strsql &= " op_stock_pcs,"
                                    strsql &= " sale_rate,"
                                    strsql &= " pur_rate,"
                                    strsql &= " profitper,"
                                    strsql &= " profitrs,"
                                    strsql &= " profitround,"
                                    strsql &= " in_mtr,"
                                    strsql &= " out_mtr,"
                                    strsql &= " supplier_no,"
                                    strsql &= " eff_pur_rate,"
                                    strsql &= " MultiBalance)"
                                    strsql &= " Values( "
                                    strsql &= " '" & dtset.Tables("ds").Rows(i).Item(0).ToString.PadLeft(6, "0") & "',"
                                    strsql &= " '" & dtset.Tables("ds").Rows(i).Item(1) & "',"
                                    'strsql &= " '" & dtset.Tables("ds").Rows(i).Item(2).ToString.PadLeft(15, "0") & "',"
                                    strsql &= " '" & dtset.Tables("ds").Rows(i).Item(2) & "',"
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(3) & ","
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(4) & ","
                                    strsql &= " '" & dtset.Tables("ds").Rows(i).Item(5) & "',"
                                    strsql &= " '" & dtset.Tables("ds").Rows(i).Item(6) & "',"
                                    ' strsql &= " '" & dtset.Tables("ds").Rows(i).Item(7) & "',"
                                    ' strsql &= " '" & dtset.Tables("ds").Rows(i).Item(8) & "',"
                                    strsql &= " 0,"
                                    strsql &= " 0,"
                                    strsql &= " '" & dtset.Tables("ds").Rows(i).Item(11) & "',"
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(12) & ","
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(13) & ","
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(14) & ","
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(15) & ","
                                    strsql &= " " & dtset.Tables("ds").Rows(i).Item(16) & ","
                                    strsql &= "0,"
                                    strsql &= "0,"
                                    strsql &= "0,"
                                    strsql &= "0,"
                                    strsql &= "0,"
                                    strsql &= "'" & dtset.Tables("ds").Rows(i).Item(17) & "',"
                                    strsql &= "" & Val(dtset.Tables("ds").Rows(i).Item(18)) & " ,"
                                    strsql &= "" & Val(dtset.Tables("ds").Rows(i).Item(19)) & " ) "
                                    cmdMain.CommandText = strsql
                                    cmdMain.ExecuteNonQuery()

                                    strsql = "Update tbl_ItemMaster set balance=isnull(balance,0) + " & Val(dtset.Tables("ds").Rows(i).Item(12)) & ", "
                                    strsql &= " bal_meter=isnull(bal_meter,0) + " & Val(dtset.Tables("ds").Rows(i).Item(19)) & " where "
                                    strsql &= " item_number='" & dtset.Tables("ds").Rows(i).Item(0).ToString.PadLeft(6, "0") & "'"
                                    cmdMain.CommandText = strsql
                                    cmdMain.ExecuteNonQuery()
                                End If
                            End If
                        End If
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import Successfully.", 1)
                    Exit Sub
                End If
                If flg = "tbl_GodownMasterItem" Then
                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If dtset.Tables("ds").Rows(i).Item(0).ToString <> Nothing Then
                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(2)) = True Then
                                dtset.Tables("ds").Rows(i).Item(2) = ""
                                dtset.AcceptChanges()
                            End If
                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(3)) = True Then
                                dtset.Tables("ds").Rows(i).Item(3) = ""
                                dtset.AcceptChanges()
                            End If
                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(4)) = True Then
                                dtset.Tables("ds").Rows(i).Item(4) = ""
                                dtset.AcceptChanges()
                            End If
                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(5)) = True Then
                                dtset.Tables("ds").Rows(i).Item(5) = ""
                                dtset.AcceptChanges()
                            End If
                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(6)) = True Then
                                dtset.Tables("ds").Rows(i).Item(6) = ""
                                dtset.AcceptChanges()
                            End If
                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(7)) = True Then
                                dtset.Tables("ds").Rows(i).Item(7) = ""
                                dtset.AcceptChanges()
                            End If
                            strsql = "insert into tbl_GodownMaster(tbl_GodownMaster_no,tbl_GodownMaster,add1,add2,add3,city,phone,pincode) "
                            strsql &= " Values('" & dtset.Tables("ds").Rows(i).Item(0) & "','" & Replace(dtset.Tables("ds").Rows(i).Item(1), "'", "''") & "', "
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(2), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(3), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(4), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(5), "'", "''") & "','" & dtset.Tables("ds").Rows(i).Item(6) & "','" & dtset.Tables("ds").Rows(i).Item(7) & "')"

                            cmdMain.CommandText = strsql
                            cmdMain.ExecuteNonQuery()
                        End If
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import tbl_GodownMaster Successfully.", 1)
                    Exit Sub
                End If
                If flg = "tbl_GodownMaster_i" Then
                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If dtset.Tables("ds").Rows(i).Item(0).ToString <> Nothing Then

                            strsql = "insert into tbl_GodownMaster_item(tbl_GodownMaster_no,itemnumber,balance,op_stock,op_stock_meter,op_bal_meter) "
                            strsql &= " Values('" & dtset.Tables("ds").Rows(i).Item(0) & "','" & dtset.Tables("ds").Rows(i).Item(1).ToString.PadLeft(6, "0") & "', "
                            strsql &= " " & Val(dtset.Tables("ds").Rows(i).Item(2)) & "," & Val(dtset.Tables("ds").Rows(i).Item(3)) & ",0,0)"

                            cmdMain.CommandText = strsql
                            cmdMain.ExecuteNonQuery()
                        End If
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import tbl_GodownMaster_i Successfully.", 1)
                    Exit Sub
                End If
                If flg = "SC4Goods" Then

                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If dtset.Tables("ds").Rows(i).Item(0).ToString <> Nothing Then
                            RawNo = i + 1
                            GenNo = GetMaxNo("tbl_Ledger", "account_no", "13010101", 6, cnnAuto, "0", 6)
                            GenNo = "13010101" & GenNo

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(2)) = True Then
                                dtset.Tables("ds").Rows(i).Item(2) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(3)) = True Then
                                dtset.Tables("ds").Rows(i).Item(3) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(4)) = True Then
                                dtset.Tables("ds").Rows(i).Item(4) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(5)) = True Then
                                dtset.Tables("ds").Rows(i).Item(5) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(6)) = True Then
                                dtset.Tables("ds").Rows(i).Item(6) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(9)) = True Then
                                dtset.Tables("ds").Rows(i).Item(9) = ""
                                dtset.AcceptChanges()
                            End If

                            strsql = "insert into tbl_Ledger (account_no,account,add1,add2,"
                            strsql &= " add3,city,pin,phone_o,mobile_no,key_person,tin_no,opening_balance, "
                            strsql &= " a_l_flg,group_type,parent_no,account_type,mainaccount_type,CrDr,trialbalgroup,sale_type)"
                            strsql &= " Values ('" & GenNo & "','" & Replace(dtset.Tables("ds").Rows(i).Item(0), "'", "''") & "',"
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(1), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(2), "'", "''") & "',"
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(3), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(4), "'", "''") & "',"
                            strsql &= " '" & dtset.Tables("ds").Rows(i).Item(5) & "','" & dtset.Tables("ds").Rows(i).Item(6) & "','" & dtset.Tables("ds").Rows(i).Item(7) & "',"
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(8), "'", "''") & "','" & dtset.Tables("ds").Rows(i).Item(9) & "',"
                            strsql &= " " & Val(dtset.Tables("ds").Rows(i).Item(10)) & ",'L','ACCOUNT','13010101',"
                            strsql &= " 'SUNDRY CREDITOR FOR GOODS','SUNDRY CREDITORS','Cr','130101','RD')"

                            cmdMain.CommandText = strsql
                            cmdMain.ExecuteNonQuery()
                        End If
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import Creditor Account Successfully.", 1)
                    Exit Sub
                End If
                If flg = "SD4Goods" Then
                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If dtset.Tables("ds").Rows(i).Item(0).ToString <> Nothing Then
                            RawNo = i + 1
                            GenNo = GetMaxNo("tbl_Ledger", "account_no", "160201", 8, cnnAuto, "0", 8)
                            GenNo = "160201" & GenNo

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(2)) = True Then
                                dtset.Tables("ds").Rows(i).Item(2) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(3)) = True Then
                                dtset.Tables("ds").Rows(i).Item(3) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(4)) = True Then
                                dtset.Tables("ds").Rows(i).Item(4) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(5)) = True Then
                                dtset.Tables("ds").Rows(i).Item(5) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(6)) = True Then
                                dtset.Tables("ds").Rows(i).Item(6) = ""
                                dtset.AcceptChanges()
                            End If

                            If IsDBNull(dtset.Tables("ds").Rows(i).Item(9)) = True Then
                                dtset.Tables("ds").Rows(i).Item(9) = ""
                                dtset.AcceptChanges()
                            End If

                            strsql = "insert into tbl_Ledger (account_no,account,add1,add2,"
                            strsql &= " add3,city,pin,phone_o,mobile_no,key_person,tin_no,opening_balance, "
                            strsql &= " a_l_flg,group_type,parent_no,account_type,mainaccount_type,CrDr,trialbalgroup,sale_type)"
                            strsql &= " Values ('" & GenNo & "','" & Replace(dtset.Tables("ds").Rows(i).Item(0), "'", "''") & "',"
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(1), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(2), "'", "''") & "',"
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(3), "'", "''") & "','" & Replace(dtset.Tables("ds").Rows(i).Item(4), "'", "''") & "',"
                            strsql &= " '" & dtset.Tables("ds").Rows(i).Item(5) & "','" & dtset.Tables("ds").Rows(i).Item(6) & "','" & dtset.Tables("ds").Rows(i).Item(7) & "',"
                            strsql &= " '" & Replace(dtset.Tables("ds").Rows(i).Item(8), "'", "''") & "','" & dtset.Tables("ds").Rows(i).Item(9) & "',"
                            strsql &= " " & Val(dtset.Tables("ds").Rows(i).Item(10)) & ",'A','ACCOUNT','160201',"
                            strsql &= " 'SUNDRY DEBTOR FOR GOODS','SUNDRY DEBTORS','Dr','160201','RD')"
                            cmdMain.CommandText = strsql
                            cmdMain.ExecuteNonQuery()
                        End If
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import Debtors Account Successfully.", 1)
                    Exit Sub
                End If
                If flg = "GROUP1" Then
                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If IsDBNull(dtset.Tables("ds").Rows(i).Item(0)) = True Then
                            dtset.Tables("ds").Rows(i).Item(0) = ""
                            dtset.AcceptChanges()
                        End If


                        strsql = " INSERT INTO Group_1(group_1,add_by,add_dt) "
                        strsql &= " VALUES ('" & dtset.Tables("ds").Rows(i).Item(0) & "','" & enteredby & "','" & Glb_dt & "')"
                        cmdMain.CommandText = strsql
                        cmdMain.ExecuteNonQuery()
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import GROUP 1 Successfully.", 1)
                    Exit Sub
                End If
                If flg = "GROUP2" Then
                    cmdMain.Connection = cnnAuto
                    Rollbacktrans = cnnAuto.BeginTransaction
                    cmdMain.Transaction = Rollbacktrans
                    For i As Integer = 0 To dtset.Tables("ds").Rows.Count - 1
                        If IsDBNull(dtset.Tables("ds").Rows(i).Item(0)) = True Then
                            dtset.Tables("ds").Rows(i).Item(0) = ""
                            dtset.AcceptChanges()
                        End If
                        cmdMain.CommandText = "SET DATEFORMAT 'dmy'"
                        cmdMain.ExecuteNonQuery()

                        strsql = " INSERT INTO Group_2(group_2,add_by,add_dt) "
                        strsql &= " VALUES ('" & dtset.Tables("ds").Rows(i).Item(0) & "','" & enteredby & "','" & Glb_dt & "')"
                        cmdMain.CommandText = strsql
                        cmdMain.ExecuteNonQuery()
                    Next
                    Rollbacktrans.Commit()
                    genmsg("Import GROUP 2 Successfully.", 1)
                    Exit Sub
                End If
            Catch ex As Exception
                Rollbacktrans.Rollback()
                genmsg(ex.ToString() & "Raw No. is : " & RawNo, 1)
                Exit Sub
            End Try
        End If
    End Sub
    '*********************************      FUNCTION RUPEEWORD         ******************************************
    Public Function RupeeWord(ByVal pnamount As Double) As String


        Dim rupeewrd As String
        '*******************  First Of all build string for Rupees
        '*******************  It is assumed that Paisa for supplied amount would be < 100

        'Private rupeewrd

        rupeewrd = ""
        If pnamount = 0 Then
            Return "Zero"
        End If

        If Int(pnamount) <> 0 Then
            rupeewrd = below_abaj(Int(pnamount)) + " "
        End If

        If pnamount - Int(pnamount) <> 0 Then
            rupeewrd = rupeewrd + " Rupees and " + below_100((pnamount - Int(pnamount)) * 100) + " paise only"
        Else
            rupeewrd = rupeewrd + " rupees only"
        End If

        Return rupeewrd
    End Function

    Function formula_100(ByVal pnamount As Integer) As String

        Select Case pnamount

            Case 2
                Return "Twen"
            Case 3
                Return "Thir"
            Case 4
                Return "Four"
            Case 5
                Return "Fif"
            Case 8
                Return "Eigh"
            Case Else
                Return below_10(pnamount)

        End Select

    End Function
    Function below_100(ByVal pnamount As Integer) As String

        Select Case pnamount

            Case Is > 19
                Return Trim(formula_100(Int(pnamount / 10)) + "ty " + below_10(pnamount - Int(pnamount / 10) * 10))

            Case Is > 12
                Return formula_100(pnamount - 10) + "teen "

            Case Is = 12
                Return "Twelve"

            Case Is = 11
                Return "Eleven"

            Case Is = 10
                Return "Ten"

            Case Is < 10
                Return below_10(pnamount)

        End Select

    End Function

    Function below_10(ByVal pnamount As Integer) As String

        Select Case pnamount

            Case 0
                Return ""
            Case 1
                Return "One"
            Case 2
                Return "Two"
            Case 3
                Return "Three"
            Case 4
                Return "Four"
            Case 5
                Return "Five"
            Case 6
                Return "Six"
            Case 7
                Return "Seven"
            Case 8
                Return "Eight"
            Case 9
                Return "Nine"
                '*   case pnamount = 0
                '*       retu("Zero")
            Case Else
                Return "Error"

        End Select

    End Function
    Function below_thousand(ByVal pnamount As Long) As String
        Dim strRetVal As String = ""

        If pnamount >= 100 Then
            strRetVal = below_10(Int(pnamount / 100)) + " Hundred "
        End If
        strRetVal &= below_100(pnamount - Int(pnamount / 100) * 100)
        Return strRetVal
    End Function

    Function below_lakh(ByVal pnamount As Long) As String
        Dim strRetVal As String = ""

        If pnamount >= 1000 Then
            strRetVal = below_100(Int(pnamount / 1000)) + " Thousand "
        End If

        strRetVal &= below_thousand(pnamount - Int(pnamount / 1000) * 1000)

        Return strRetVal
    End Function

    Function below_carore(ByVal pnamount As Long) As String
        Dim strRetVal As String = ""

        If pnamount >= 100000 Then
            strRetVal = below_100(Int(pnamount / 100000)) + " Lakh "
        End If
        strRetVal &= below_lakh(pnamount - Int(pnamount / 100000) * 100000)

        Return strRetVal
    End Function

    Function below_abaj(ByVal pnamount As Long) As String
        Dim strRetVal As String = ""
        If pnamount >= 10000000 Then
            strRetVal = below_100(Int(pnamount / 10000000)) & " Carore "
        End If
        strRetVal &= below_carore(pnamount - Int(pnamount / 10000000) * 10000000)
        Return strRetVal
        '        Return IIf(pnamount >= 10000000, below_100(int(pnamount / 10000000)) + " Carore ", "") + below_carore((pnamount - int(pnamount / 10000000) * 10000000))

    End Function
    Public Function Number(ByVal keyascii As Integer) As Integer
        Try
            Select Case keyascii
                Case 48 To 57
                Case 0, 8
                Case Else

                    keyascii = 0

            End Select

            Return keyascii


        Catch ex As Exception
            Microsoft.VisualBasic.Err.Raise(Microsoft.VisualBasic.Err.Number, Microsoft.VisualBasic.Err.Source, Microsoft.VisualBasic.Err.Description)
        End Try
    End Function
    ''' <summary>
    ''' return string to encrypted to decrypt
    ''' Created By : Krunal Patel
    ''' </summary>
    ''' <param name="strEncryptedString"></param>
    ''' <returns></returns>
    Public Function Decrypt(ByVal strEncryptedString As String) As String
        Return DecryptWithKey(strEncryptedString.Replace("^^", "+").Replace("~~", "="), "STONEGATEWHOLESALE")
    End Function
    ''' <summary>
    ''' return decrypted key value
    ''' Created By : Krunal Patel
    ''' </summary>
    ''' <param name="strEncryptedString"></param>
    ''' <param name="strKey"></param>
    ''' <returns></returns>
    Public Function DecryptWithKey(ByVal strEncryptedString As String, ByVal strKey As String) As String
        Dim strDecrypted As String = String.Empty
        Dim objDES As TripleDESCryptoServiceProvider = Nothing
        Dim objBuff As Byte()
        Try
            If strKey.Length = 0 Then
                Throw New Exception("Invalid key supplied. Unable to decrypt.")
            End If
            objDES = New TripleDESCryptoServiceProvider()
            If strKey.Length > 0 Then
                objDES.Key = GetMD5Hash(strKey)
            End If
            objDES.Mode = CipherMode.ECB
            objBuff = Convert.FromBase64String(strEncryptedString)


            strDecrypted = ASCIIEncoding.ASCII.GetString(objDES.CreateDecryptor().TransformFinalBlock(objBuff, 0, objBuff.Length))
        Catch ex As Exception
            Throw New Exception("CRYPTO_ERROR Crypto.cs::DecryptWithKey() Error decrypting string.")
        Finally
            If objDES IsNot Nothing Then
                objDES.Clear()
            End If
        End Try
        Return strDecrypted
    End Function
    ''' <summary>
    ''' return byte value of MD5Hash file
    ''' Created By : Krunal Patel
    ''' </summary>
    ''' <param name="strKey"></param>
    ''' <returns></returns>
    Private Function GetMD5Hash(ByVal strKey As String) As Byte()
        Dim objHashMD5 As MD5CryptoServiceProvider = Nothing
        Dim objPwdhash As Byte()
        Try
            objHashMD5 = New MD5CryptoServiceProvider()

            objPwdhash = objHashMD5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(strKey))
        Catch ex As Exception
            Throw New Exception("MD5_ERROR Crypto.Vb::GetMD5Hash() Unable to generate MD5 hash.")
        Finally
            If objHashMD5 IsNot Nothing Then
                objHashMD5.Clear()
            End If
        End Try
        Return objPwdhash
    End Function
    Public Function StringData(ByVal keyascii As Integer) As Integer
        Try
            Select Case keyascii
                Case 48 To 57
                Case 65 To 90
                Case 97 To 122
                Case 0, 32, 8
                Case Else
                    keyascii = 0
            End Select

            Return keyascii


        Catch ex As Exception
            Microsoft.VisualBasic.Err.Raise(Microsoft.VisualBasic.Err.Number, Microsoft.VisualBasic.Err.Source, Microsoft.VisualBasic.Err.Description)
        End Try
    End Function
    Public Sub Griddesign(ByVal grd As DataGridView)
        With grd
            .BorderStyle = BorderStyle.FixedSingle
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .ColumnHeadersDefaultCellStyle.BackColor = Color.LemonChiffon
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Chocolate
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .BackgroundColor = Color.SeaShell
            .ForeColor = Color.Maroon
            .GridColor = Color.Gray
            .DefaultCellStyle.BackColor = Color.SeaShell
            .RowHeadersDefaultCellStyle.BackColor = Color.MistyRose

        End With

    End Sub
End Module