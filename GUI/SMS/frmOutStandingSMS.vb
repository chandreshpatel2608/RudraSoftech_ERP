Imports Business
Imports Entities

Imports System.Collections.Generic

Public Class frmOutStandingSMS
    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oData As New Business.GetRecordSet
    Dim dtbCustomer As DataTable
    Dim myDataView As DataView

    Dim oSMSData As New Business.SMSSettings
    Dim oSMSEnt As New Entities.SMSSettings

#End Region

#Region " Constants For Grid "

    Const GRID_COLUMN_ACCOUNT_SRNO As Byte = 0
    Const GRID_COLUMN_ACCOUNT_NAME As Byte = 1
    Const GRID_COLUMN_ACCOUNT_MOBILENO As Byte = 2
    Const GRID_COLUMN_ACCOUNT_AMOUNT As Byte = 3
    Const GRID_COLUMN_ACCOUNT_SELECTED As Byte = 4
#End Region

#Region " Form_Load "

    Private Sub frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Call LoadDataInGrid()

            oSMSEnt = oSMSData.SelectSingleRecord(SMSSettingFor.OutStanding)

            If oSMSEnt IsNot Nothing Then
                txtSMSMessage.Text = oSMSEnt.SMSText.ToString.Replace("<CompanyName>", ObjInfoCtl.strCompanyName)
            Else
                txtSMSMessage.Text = ""
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Load Data "
    Private Sub LoadDataInGrid()

        Dim strSql As String

        Try
            strSql = "SELECT    Rank() OVER(ORDER BY SUM(FinalSource.Amount) DESC) As Srno, " & _
                     "          FinalSource.Name, " & _
                     "          FinalSource.MobileNo, " & _
                     "          Convert(Decimal(10,2), ABS(SUM(FinalSource.Amount))) As Amount, " & _
                     "          0 As Selected " & _
                     "FROM      ( " & _
                     "          SELECT      mstCustomer.Name, " & _
                     "                      mstCustomer.MobileNo, " & _
                     "                      SUM((CASE WHEN stmLedger.NTType = 1 THEN Amount ELSE Amount*-1 END)) As Amount " & _
                     "          FROM        stmLedger " & _
                     "                      INNER JOIN mstcustomer on stmLedger.Accountcode = mstCustomer.Code " & _
                     "          WHERE       stmLedger.Yearcode = " & ObjInfoCtl.YearCode & " " & _
                     "          GROUP BY    mstCustomer.Name, " & _
                     "                      mstCustomer.MobileNo " & _
                     "          UNION ALL " & _
                     "          SELECT      mstCustomer.Name, mstCustomer.MobileNo, " & _
                     "                      SUM((CASE WHEN stmledgerDuplicate.NTType = 1 THEN stmledgerDuplicate.Amount ELSE stmledgerDuplicate.Amount*-1 END)) As Amount " & _
                     "          FROM        stmledgerDuplicate " & _
                     "                      INNER JOIN mstcustomer on stmledgerDuplicate.Accountcode = mstCustomer.Code " & _
                     "          WHERE       stmledgerDuplicate.Yearcode = " & ObjInfoCtl.YearCode & " " & _
                     "          GROUP BY    mstCustomer.Name, " & _
                     "                      mstCustomer.MobileNo " & _
                     "          ) As FinalSource " & _
                     "GROUP BY FinalSource.Name,  " & _
                     "          FinalSource.MobileNo " & _
                     "HAVING   SUM(FinalSource.Amount) < 0 " & _
                     "ORDER BY [Amount] DESC, FinalSource.Name ASC"

            dtbCustomer = oData.OpenRecordSet(strSql)

            If dtbCustomer.Rows.Count > 0 Then
                myDataView = New DataView(dtbCustomer)

                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_SRNO).DataPropertyName = dtbCustomer.Columns("SrNo").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_NAME).DataPropertyName = dtbCustomer.Columns("Name").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_MOBILENO).DataPropertyName = dtbCustomer.Columns("MobileNo").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_AMOUNT).DataPropertyName = dtbCustomer.Columns("Amount").ToString
                dgAccountList.Columns(GRID_COLUMN_ACCOUNT_SELECTED).DataPropertyName = dtbCustomer.Columns("Selected").ToString

                dgAccountList.DataSource = myDataView

            Else
                Call MsgBox("Customer Data Not Found...!", MsgBoxStyle.Information, Me.Text)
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

    Private Sub NumTo_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles NumTo.Validated
        Dim intI As Integer

        For intI = 0 To dgAccountList.RowCount - 1
            dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intI).Value = 0
        Next

        For intI = NumFrom.Value - 1 To NumTo.Value - 1
            dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intI).Value = 1
        Next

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

#End Region

#Region " Send SMS "

    Private Sub SendingSMS()

        Dim intLoop As Integer
        Dim strMobileNo As String
        Dim strSMSText As String = String.Empty

        Try

            If txtSMSMessage.Text <> "" Then

                strSMSText = txtSMSMessage.Text.ToString.Trim()

                Dim f As Font = dgAccountList.DefaultCellStyle.Font

                For intLoop = 0 To dgAccountList.Rows.Count - 1
                    If Not IsDBNull(dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intLoop).Value) Then
                        If dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, intLoop).Value Then
                            strMobileNo = dgAccountList.Item(GRID_COLUMN_ACCOUNT_MOBILENO, intLoop).Value
                            If ObjInfoCtl.SMSVia = CONST_SMS_VIA_SIM Then
                                If ObjInfoCtl.SendSMSViaSIM(strMobileNo, strSMSText.Replace("<NetAmount>", dgAccountList.Item(GRID_COLUMN_ACCOUNT_AMOUNT, intLoop).Value)) Then
                                    dgAccountList.Rows(intLoop).DefaultCellStyle.Font = New Font(f, FontStyle.Strikeout Or FontStyle.Italic)
                                End If
                            Else
                                If ObjInfoCtl.SendSMSViaInternet(strMobileNo, strSMSText.Replace("<NetAmount>", dgAccountList.Item(GRID_COLUMN_ACCOUNT_AMOUNT, intLoop).Value), "Trans") Then
                                    dgAccountList.Rows(intLoop).DefaultCellStyle.Font = New Font(f, FontStyle.Strikeout Or FontStyle.Italic)
                                End If
                            End If
                            
                        End If
                    End If

                Next

                Call MsgBox("SMS Send Successfully...!")
                Me.Close()
                Me.Dispose()

            Else
                Call MsgBox("Please Write SMS...!")
                txtSMSMessage.Focus()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Send SMS "
    Private Sub btnSend_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSend.Click
        Try

            Call SendingSMS()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

    Private Sub dgAccountList_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgAccountList.CellClick
        If e.RowIndex >= 0 Then
            dgAccountList.Item(GRID_COLUMN_ACCOUNT_SELECTED, e.RowIndex).Value = 1
        End If
    End Sub
End Class