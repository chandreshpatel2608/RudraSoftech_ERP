#Region " Imports "

Imports Business
Imports Entities

Imports System
Imports System.Threading
Imports System.ComponentModel
Imports System.IO.Ports

Imports System.IO
Imports System.Windows.Forms
Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Net

#End Region

Public Class frmSMSSettings

    Inherits frmParent


#Region " Private Properties & Methods "

    Dim intSelectedCode As Integer

    Dim oData As New Business.SMSSettings
    Dim oEnt As New Entities.SMSSettings
    Dim dtbSMSData As DataTable

    Dim oParameterData As New Business.ParameterSetup
    Dim oParameterEnt As New Entities.ParameterSetup
    Dim dtbParameterSetup As DataTable

    Dim myDataView As DataView

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim btyLoop As Byte
        Try
            txtTestMessage.Text = "Test Message"

            If ObjInfoCtl.UserCode <> 1 Then
                txtSMSURL.Visible = False
            End If

            dtbSMSData = oData.SelectAllRecord()
            For btyLoop = 0 To dtbSMSData.Rows.Count - 1
                Select Case CByte(dtbSMSData.Rows(btyLoop)("Code"))
                    Case SMSSettingFor.Sales
                        Me.txtSalesBill.Text = dtbSMSData.Rows(btyLoop)("SMSText")
                        Me.chkSalesBillSMSEnable.Checked = IIf(dtbSMSData.Rows(btyLoop)("Active") = 1, True, False)

                    Case SMSSettingFor.SalesOwner
                        Me.txtSalesBillOwnerSMS.Text = dtbSMSData.Rows(btyLoop)("SMSText")
                        Me.chkSalesBillOwnerSMS.Checked = IIf(dtbSMSData.Rows(btyLoop)("Active") = 1, True, False)

                    Case SMSSettingFor.OutStanding
                        Me.txtOutStandingSms.Text = dtbSMSData.Rows(btyLoop)("SMSText")

                    Case SMSSettingFor.Customized
                        Me.txtCustomizedSMS.Text = dtbSMSData.Rows(btyLoop)("SMSText")

                    Case SMSSettingFor.TrialDate
                        Me.txtTrialDateSMS.Text = dtbSMSData.Rows(btyLoop)("SMSText")

                    Case SMSSettingFor.DeliveryDate
                        Me.txtDeliveryDateSMS.Text = dtbSMSData.Rows(btyLoop)("SMSText")

                    Case SMSSettingFor.WholeSales
                        Me.txtWholeSalesBill.Text = dtbSMSData.Rows(btyLoop)("SMSText")
                        Me.chkWholeSalesSMSEnable.Checked = IIf(dtbSMSData.Rows(btyLoop)("Active") = 1, True, False)

                    Case SMSSettingFor.BirthDay
                        Me.txtBirthDaySMS.Text = dtbSMSData.Rows(btyLoop)("SMSText")


                    Case SMSSettingFor.ItemDelivery
                        Me.txtItemDeliverySMS.Text = dtbSMSData.Rows(btyLoop)("SMSText")


                End Select
            Next

            dtbParameterSetup = oParameterData.SelectAllRecord()
            myDataView = New DataView(dtbParameterSetup)

            myDataView.RowFilter = "Code = " & ParameterSetup.PortName
            txtPortName.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSVia
            If CStr(myDataView.Item(0)("Value")) = "0" Then
                rdoBySIM.Checked = True
                grpSMSBySIM.Enabled = True
                grpSMSByInternet.Enabled = False

            Else
                rdoInternet.Checked = True
                grpSMSBySIM.Enabled = False
                grpSMSByInternet.Enabled = True
            End If

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebURL
            txtSMSURL.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebUserID
            txtSMSUserId.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebPassword
            txtSMSPassword.Text = CStr(myDataView.Item(0)("Value"))

            myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebSenderID
            txtSMSSenderID.Text = CStr(myDataView.Item(0)("Value"))

            For i As Integer = 0 To My.Computer.Ports.SerialPortNames.Count - 1
                cmbPort.Items.Add(My.Computer.Ports.SerialPortNames(i))
            Next


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Methods"

    Public Function SaveData() As Boolean
        Dim objDBError As New DBError
        Dim btyLoop As Byte
        Try
            For btyLoop = 0 To dtbSMSData.Rows.Count - 1
                Select Case CInt(dtbSMSData.Rows(btyLoop)("Code"))
                    Case SMSSettingFor.Sales
                        With oEnt
                            .SMSText = Me.txtSalesBill.Text
                            .Active = IIf(Me.chkSalesBillSMSEnable.Checked, 1, 0)
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With

                    Case SMSSettingFor.SalesOwner
                        With oEnt
                            .SMSText = Me.txtSalesBillOwnerSMS.Text
                            .Active = IIf(Me.chkSalesBillOwnerSMS.Checked, 1, 0)
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With

                    Case SMSSettingFor.OutStanding
                        With oEnt
                            .SMSText = Me.txtOutStandingSms.Text
                            .Active = 1
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With


                    Case SMSSettingFor.Customized
                        With oEnt
                            .SMSText = Me.txtCustomizedSMS.Text
                            .Active = 1
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With

                    Case SMSSettingFor.TrialDate
                        With oEnt
                            .SMSText = Me.txtTrialDateSMS.Text
                            .Active = 1
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With

                    Case SMSSettingFor.DeliveryDate
                        With oEnt
                            .SMSText = Me.txtDeliveryDateSMS.Text
                            .Active = 1
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With

                    Case SMSSettingFor.WholeSales
                        With oEnt
                            .SMSText = Me.txtWholeSalesBill.Text
                            .Active = IIf(Me.chkWholeSalesSMSEnable.Checked, 1, 0)
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With

                    Case SMSSettingFor.BirthDay
                        With oEnt
                            .SMSText = Me.txtBirthDaySMS.Text
                            .Active = 1
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With


                    Case SMSSettingFor.ItemDelivery
                        With oEnt
                            .SMSText = Me.txtItemDeliverySMS.Text
                            .Active = 1
                            .Code = dtbSMSData.Rows(btyLoop)("Code")
                        End With


                End Select

                objDBError = oData.UpdateRecord(oEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End If

            Next

            With oParameterEnt
                .Code = ParameterSetup.PortName
                .Value = UCase(txtPortName.Text)
            End With

            objDBError = oParameterData.UpdateRecord(oParameterEnt)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc SMS Port : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            'Set SMS Via
            With oParameterEnt
                .Code = ParameterSetup.SMSVia
                .Value = IIf(rdoBySIM.Checked, 0, 1)
            End With

            objDBError = oParameterData.UpdateRecord(oParameterEnt)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc SMS Port : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            End If

            If rdoInternet.Checked Then

                'Set SMS URL
                With oParameterEnt
                    .Code = ParameterSetup.SMSWebURL
                    .Value = txtSMSURL.Text
                End With

                objDBError = oParameterData.UpdateRecord(oParameterEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc SMS Port : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End If


                'Set SMS USER ID
                With oParameterEnt
                    .Code = ParameterSetup.SMSWebUserID
                    .Value = txtSMSUserId.Text
                End With

                objDBError = oParameterData.UpdateRecord(oParameterEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc SMS Port : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End If

                'Set SMS USER ID
                With oParameterEnt
                    .Code = ParameterSetup.SMSWebPassword
                    .Value = txtSMSPassword.Text
                End With

                objDBError = oParameterData.UpdateRecord(oParameterEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc SMS Port : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End If

                'Set SMS USER ID
                With oParameterEnt
                    .Code = ParameterSetup.SMSWebSenderID
                    .Value = txtSMSSenderID.Text
                End With

                objDBError = oParameterData.UpdateRecord(oParameterEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc SMS Port : " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function
                End If

                dtbParameterSetup = oParameterData.SelectAllRecord()
                myDataView = New DataView(dtbParameterSetup)

                myDataView.RowFilter = "Code = " & ParameterSetup.SMSVia
                ObjInfoCtl.SMSVia = myDataView.Item(0)("Value")

                myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebURL
                ObjInfoCtl.SMSWebURL = myDataView.Item(0)("Value")

                myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebUserID
                ObjInfoCtl.SMSWebUserID = myDataView.Item(0)("Value")

                myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebPassword
                ObjInfoCtl.SMSWebPassword = myDataView.Item(0)("Value")

                myDataView.RowFilter = "Code = " & ParameterSetup.SMSWebSenderID
                ObjInfoCtl.SMSWebsSenderID = myDataView.Item(0)("Value")


            End If


            Call MsgBox("SMS Settings Updated Successfully...!!", MsgBoxStyle.Information, Me.Text)

            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Function

#End Region

#Region "Toolbar Button Events"

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Click"
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Call SaveData()
    End Sub
#End Region

#End Region

    Private Sub btnSMSCheck_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSMSCheck.Click

        Dim Incoming, SubStr As String
        Dim MessageNo, N As Integer

        Try

            Using comm As IO.Ports.SerialPort = My.Computer.Ports.OpenSerialPort(cmbPort.Text, 9600)

                comm.DtrEnable = True

                comm.Write("AT" & vbCrLf)
                Thread.Sleep(1000)
                comm.Write("AT+CMGF=1" & vbCrLf)
                Thread.Sleep(1000)
                comm.Write("AT+CMGS=" & Chr(34) & txtMobileNo.Text & Chr(34) & vbCrLf)
                Thread.Sleep(1000)
                comm.Write("Test SMS By Rudra softech." & Chr(26)) ' Ctrl-Z Character
                Thread.Sleep(1000)


                'Find the Message No. in Mobile Memory
                Incoming = comm.ReadExisting
                Call MsgBox(Incoming)

                N = Incoming.IndexOf("+CMGW:")
                N = N + 6
                SubStr = Incoming.Substring(N)
                MessageNo = Val(SubStr)
                comm.WriteLine("AT+CMSS=" & MessageNo & vbCrLf)
                Thread.Sleep(2000)

                comm.Close()

            End Using

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub rdoBySIM_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoBySIM.CheckedChanged
        If rdoBySIM.Checked Then
            grpSMSBySIM.Enabled = True
            grpSMSByInternet.Enabled = False
        End If
    End Sub

    Private Sub rdoInternet_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoInternet.CheckedChanged
        If rdoInternet.Checked Then
            grpSMSBySIM.Enabled = False
            grpSMSByInternet.Enabled = True
        End If
    End Sub

    Private Sub btnCheckInternetBalance_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCheckInternetBalance.Click

        Dim strSMSString As New System.Text.StringBuilder
        Try
            Dim client As New WebClient()
            strSMSString.Append("https://1.rapidsms.co.in/api/creditstatus?apikey=" & txtSMSPassword.Text & "")

            Dim data As Stream = client.OpenRead(strSMSString.ToString)
            Dim reader As New StreamReader(data)
            Dim s As String = reader.ReadToEnd()

            txtInternetSMSBalance.Text = s.Substring(6, Len(s) - 6)
            data.Close()
            reader.Close()
        Catch ex As Exception

        End Try
      
    End Sub

    Private Sub btnInternetSMSCheck_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInternetSMSCheck.Click
        Dim strSMSString As New System.Text.StringBuilder

        Dim client As New WebClient()
        strSMSString.Append(ObjInfoCtl.SMSWebURL)
        strSMSString.Replace("<UserID>", ObjInfoCtl.SMSWebUserID)
        strSMSString.Replace("<Password>", ObjInfoCtl.SMSWebPassword)
        strSMSString.Replace("<SenderID>", ObjInfoCtl.SMSWebsSenderID)
        strSMSString.Replace("<MobileNos>", txtInternetSMSCheck.Text)
        strSMSString.Replace("<MessageString>", txtTestMessage.Text)

        Dim data As Stream = client.OpenRead(strSMSString.ToString)
        Dim reader As New StreamReader(data)
        Dim s As String = reader.ReadToEnd()

        data.Close()
        reader.Close()

        Call MsgBox("SMS Sent...!", MsgBoxStyle.Information, Me.Text)

    End Sub
End Class