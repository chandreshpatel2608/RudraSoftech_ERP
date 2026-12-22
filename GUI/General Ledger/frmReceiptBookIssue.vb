#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmReceiptBookIssue

    Inherits frmParent


#Region " Constants For Receipt Grid "

    Const GRID_COLUMN_RECEIPT_CODE As Byte = 0
    Const GRID_COLUMN_RECEIPT_ISSUEDATE As Byte = 1
    Const GRID_COLUMN_RECEIPT_RECEIPTNO As Byte = 2
    Const GRID_COLUMN_RECEIPT_COMPANYCODE As Byte = 3
    Const GRID_COLUMN_RECEIPT_COMPANYNAME As Byte = 4
    Const GRID_COLUMN_RECEIPT_STATUS As Byte = 5

#End Region

#Region " Private Properties & Methods "

    Dim oData As New Business.ReceiptIssue
    Dim oEnt As New Entities.ReceiptIssue

    Dim oCompanyData As New Business.Company
    Dim OUserData As New Business.User

    Dim dtbCompanyData As DataTable
    Dim dtbUserData As DataTable
    Dim dtbReceiptData As DataTable

#End Region


#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            dtbCompanyData = oCompanyData.SelectAllRecord()
            If dtbCompanyData.Rows.Count > 0 Then
                With Me
                    .cmbCompany.DataSource = dtbCompanyData
                    .cmbCompany.ValueMember = "CompanyCode"
                    .cmbCompany.DisplayMember = "CompanyName"
                    .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode
                End With
            End If

            dtbUserData = OUserData.SelectAllRecordForHelp()
            If dtbUserData.Rows.Count > 0 Then
                With Me
                    .cmbUser.DataSource = dtbUserData
                    .cmbUser.ValueMember = "UserCode"
                    .cmbUser.DisplayMember = "UserName"
                    .cmbUser.SelectedIndex = -1
                End With
            End If

            Call ResetControl()
            btnAdd.Enabled = False
            btnCancel.Enabled = False
            btnDelete.Enabled = False
            btnEdit.Enabled = False
            btnSave.Enabled = False

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ResetControl()
        With Me
            .cmbUser.SelectedIndex = -1
            .cmbCompany.SelectedValue = ObjInfoCtl.CompanyCode

            dtpIssueDate.Value = Date.Today
            txtFromReceiptNo.Text = ""
            txtToReceiptNo.Text = ""
            pnlDetail.Enabled = False
            dgReceiptDetail.RowCount = 0

        End With
    End Sub
#End Region

#Region "Toolbar Button Events"

#Region " Exit Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        platinumTextbox.platinumTextBox.cancelrequiredFieldsCheck(Me)
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#End Region

    Private Sub btnDetailAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click

        Dim objDBError As New Business.DBError

        Dim intReceiptNo As Integer
        Dim intTotalReceipt As Integer
        Dim intLoop As Integer

        If dtpIssueDate.Value < ObjInfoCtl.datYearStartDate Or dtpIssueDate.Value > ObjInfoCtl.datYearEndDate Then

            Call MsgBox("Date is Not in financial Year...!")
            dtpIssueDate.Focus()
            Exit Sub

        Else
            

            If Val(txtToReceiptNo.Text) > Val(txtFromReceiptNo.Text) Then

                intTotalReceipt = Val(txtToReceiptNo.Text) - Val(txtFromReceiptNo.Text)
                intReceiptNo = txtFromReceiptNo.Text

                For intLoop = 1 To intTotalReceipt + 1

                    With oEnt
                        .CompanyCode = cmbCompany.SelectedValue
                        .IssueByUserCode = ObjInfoCtl.UserCode
                        .IssueDate = CDate(dtpIssueDate.Value)
                        .ReceiptNo = Format(intReceiptNo, "#0000")
                        .Remarks = ""
                        .Status = 0
                        .UserCode = cmbUser.SelectedValue
                        .YearCode = ObjInfoCtl.YearCode
                    End With

                    objDBError = oData.InsertRecord(oEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Insert Receipt Issue Data Failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    intReceiptNo += 1

                Next

                Call MsgBox("Receipt Added Successfully ...!", MsgBoxStyle.Information, Me.Text)
                Call ResetControl()

            Else
                Call MsgBox("Invalid Receipt No...!", MsgBoxStyle.Critical, Me.Text)
                Exit Sub
            End If
     
        End If

    End Sub

    Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        Dim intX As Integer
        If cmbUser.SelectedIndex >= 0 Then

            dtbReceiptData = oData.SelectAllRecord(cmbUser.SelectedValue, cmbCompany.SelectedValue, ObjInfoCtl.YearCode)

            If dtbReceiptData.Rows.Count > 0 Then
                'dgReceiptDetail.Columns(GRID_COLUMN_EMPLOYEE_CODE).DataPropertyName = dtbUser.Columns("Code").ToString
                dgReceiptDetail.Rows.Add(dtbReceiptData.Rows.Count)

                For intX = 0 To dtbReceiptData.Rows.Count - 1

                    dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_CODE, intX).Value = dtbReceiptData(intX)("Code")
                    dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_COMPANYCODE, intX).Value = dtbReceiptData(intX)("CompanyCode")
                    dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_COMPANYNAME, intX).Value = dtbReceiptData(intX)("CompanyName")
                    dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_ISSUEDATE, intX).Value = Format(dtbReceiptData(intX)("IssueDate"), "dd-MM-yyyy")
                    dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_RECEIPTNO, intX).Value = dtbReceiptData(intX)("ReceiptNo")

                    Select Case CByte(dtbReceiptData(intX)("Status"))
                        Case 0
                            dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_STATUS, intX).Value = "Un Used"
                        Case 1
                            dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_STATUS, intX).Value = "Used"
                        Case 2
                            dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_STATUS, intX).Value = "Reject"
                    End Select


                Next
            End If

            pnlDetail.Enabled = True

        Else
            Call MsgBox("Please Select User...!", MsgBoxStyle.Information, Me.Text)
            cmbUser.Focus()
        End If
    End Sub

    Private Sub dgReceiptDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgReceiptDetail.KeyDown

        Dim intSelectedCode As Integer
        Dim ObjRetErr As New Business.DBError

        If e.KeyCode = Keys.Delete Then

            intSelectedCode = CInt(Me.dgReceiptDetail.Item(GRID_COLUMN_RECEIPT_CODE, dgReceiptDetail.CurrentRow.Index).Value)

            If MsgBox("Do You Want To Delete Selected Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                dgReceiptDetail.Rows.Remove(dgReceiptDetail.CurrentRow)

                ObjRetErr = oData.DeleteRecord(intSelectedCode)
                If ObjRetErr.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    Call MsgBox("Delete Failed")
                End If

            End If

        End If
    End Sub
End Class