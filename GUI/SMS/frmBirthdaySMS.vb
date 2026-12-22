Imports Business
Imports Entities
Imports System.Collections.Generic
Imports System.Threading

Public Class frmBirthdaySMS
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oData As New Business.GetRecordSet
    Dim strSql As String
    Dim dtbCustomer As DataTable
    Dim myDataView As DataView

    Dim strFilter As String

    Dim oSMSData As New Business.SMSSettings
    Dim oSMSEnt As New Entities.SMSSettings

#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_ACCOUNT_SRNO As Byte = 0
    Const GRID_COLUMN_ACCOUNT_NAME As Byte = 1
    Const GRID_COLUMN_ACCOUNT_MOBILENO As Byte = 2
    Const GRID_COLUMN_ACCOUNT_CITY As Byte = 3
    Const GRID_COLUMN_ACCOUNT_GROUPCODE As Byte = 4
    Const GRID_COLUMN_ACCOUNT_SELECTED As Byte = 5

#End Region

#Region " Form_Load "

    Private Sub frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            oSMSEnt = oSMSData.SelectSingleRecord(SMSSettingFor.BirthDay)

            If oSMSEnt IsNot Nothing Then
                txtSMSMessage.Text = oSMSEnt.SMSText.ToString.Replace("<CompanyName>", ObjInfoCtl.strCompanyName)
            Else
                txtSMSMessage.Text = ""
            End If

            dtpBirthDate.Value = Date.Today
            dtpToDate.Value = Date.Today

            'Call LoadDataInGrid()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Load Data "
    Private Sub LoadDataInGrid()

        Dim strSql As String

        Try

            strSql = "SELECT Rank() OVER(ORDER BY mstCustomer.Name Asc) As Srno, " & _
                     "       mstCustomer.Name As Name, " & _
                     "       mstCustomer.MobileNo As MobileNo, " & _
                     "       ISNULL(mstCity.Name,'') As City, " & _
                     "       mstCustomer.CustomerGroupCode, " & _
                     "       0 As Selected " & _
                     "FROM   mstCustomer " & _
                     "       LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                     "WHERE  (Month(mstCustomer.BirthDate) Between " & DatePart(DateInterval.Month, dtpBirthDate.Value) & " And " & DatePart(DateInterval.Month, dtpToDate.Value) & ") And " & _
                     "       Day(mstCustomer.BirthDate) Between " & DatePart(DateInterval.Day, dtpBirthDate.Value) & " AND " & DatePart(DateInterval.Day, dtpToDate.Value) & " " & _
                     "ORDER BY mstCustomer.Name"

            dtbCustomer = oData.OpenRecordSet(strSql)

            If dtbCustomer.Rows.Count > 0 Then
                myDataView = New DataView(dtbCustomer)

                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_SRNO).DataPropertyName = dtbCustomer.Columns("SrNo").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_NAME).DataPropertyName = dtbCustomer.Columns("Name").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_MOBILENO).DataPropertyName = dtbCustomer.Columns("MobileNo").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_CITY).DataPropertyName = dtbCustomer.Columns("City").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_GROUPCODE).DataPropertyName = dtbCustomer.Columns("CustomerGroupCode").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_SELECTED).DataPropertyName = dtbCustomer.Columns("Selected").ToString

                dgAccountList.DataSource = myDataView

            Else
                dgAccountList.DataSource = myDataView
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Butoon Exit Click "
    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Select / UnSelect List "

    Private Sub chkCheckAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkCheckAll.CheckedChanged
        Dim intI As Integer

        If chkCheckAll.Checked Then
            For intI = 0 To dgAccountList.RowCount - 1
                dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intI).Value = 1
            Next
        Else
            For intI = 0 To dgAccountList.RowCount - 1
                dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intI).Value = 0
            Next
        End If
    End Sub

#End Region

    Private Sub NumTo_Validated(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim intI As Integer

        Try

            For intI = 0 To dgAccountList.RowCount - 1
                dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intI).Value = 0
            Next


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#Region " Filter Grid "

    Private Sub txtSearchName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchName.TextChanged
        myDataView.RowFilter = "Name LIKE '%" & txtSearchName.Text & "%'"
        dgAccountList.DataSource = myDataView
    End Sub

    Private Sub txtSearchMobileNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchMobileNo.TextChanged
        myDataView.RowFilter = "MobileNo LIKE '%" & txtSearchMobileNo.Text & "%'"
        dgAccountList.DataSource = myDataView
    End Sub

    Private Sub txtSearchCity_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSearchCity.TextChanged
        myDataView.RowFilter = "City LIKE '%" & txtSearchCity.Text & "%'"
        dgAccountList.DataSource = myDataView
    End Sub

#End Region

#Region " Send SMS "

    Private Sub SendingSMS()

        Dim intLoop As Integer
        Dim strMobileNo As String
        Dim strSMSText As String = String.Empty

        Try

            If txtSMSMessage.Text <> "" Then

                strSMSText = txtSMSMessage.Text.ToString.Trim()

                If MsgBox("Are You Sure To Send SMS ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then

                    Dim f As Font = dgAccountList.DefaultCellStyle.Font

                    For intLoop = 0 To dgAccountList.Rows.Count - 1
                        If Not IsDBNull(dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intLoop).Value) Then
                            If dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intLoop).Value Then
                                strMobileNo = dgAccountList.Item(GRID_COLUMN_ACCOUNT_MOBILENO, intLoop).Value
                                If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                                    If ObjInfoCtl.SendSMSViaSIM(strMobileNo, strSMSText) Then
                                        dgAccountList.Rows(intLoop).DefaultCellStyle.Font = New Font(f, FontStyle.Strikeout Or FontStyle.Italic)
                                    End If
                                Else
                                    If ObjInfoCtl.SendSMSViaInternet(strMobileNo, strSMSText, "Trans") Then
                                        dgAccountList.Rows(intLoop).DefaultCellStyle.Font = New Font(f, FontStyle.Strikeout Or FontStyle.Italic)
                                    End If
                                End If
                                
                            End If
                        End If
                    Next

                    Call MsgBox("SMS Send Successfully...!")
                    Me.Close()
                    Me.Dispose()

                End If

            Else
                Call MsgBox("Please Write SMS...!")
                txtSMSMessage.Focus()
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Button Send SMS "

    Private Sub btnSend_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSend.Click

        Try

            Dim MyThread As New Thread(AddressOf SendingSMS)

            MyThread.Start()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

    Private Sub txtSMSMessage_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtSMSMessage.KeyUp
        lblCharacter.Text = txtSMSMessage.Text.Length & "\160"
    End Sub

    Private Sub dtpBirthDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpBirthDate.ValueChanged
        Call LoadDataInGrid()
    End Sub

    Private Sub dtpToDate_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpToDate.ValueChanged
        Call LoadDataInGrid()
    End Sub

End Class