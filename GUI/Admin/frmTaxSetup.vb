#Region " Imports "

Imports Business
Imports Entities

#End Region

Public Class frmTaxSetup

    Inherits frmParent

#Region " Constants For Tax Header Grid "

    Const GRID_TAX_HEADER_CODE As Byte = 0
    Const GRID_TAX_HEADER_NAME As Byte = 1

#End Region

#Region " Constants For Tax Detail Grid "

    Const GRID_TAX_DETAIL_CODE As Byte = 0
    Const GRID_TAX_DETAIL_HEADERCODE As Byte = 1
    Const GRID_TAX_DETAIL_VALUE As Byte = 2
    Const GRID_TAX_DETAIL_EFFECTIVEDATE As Byte = 3
    Const GRID_TAX_DETAIL_ISDEFAULT As Byte = 4

#End Region

#Region " Private Properties & Methods "

    Dim intSelectedTaxCode As Integer

    Dim oData As New Business.TaxDetail
    Dim oEnt As New Entities.TaxDetail

    Dim dtbTaxHeader As DataTable
    Dim bolFormLoad As Boolean = True
#End Region

#Region " Form_Load "
    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim intI As Integer
        Try

            dtbTaxHeader = oData.SelectAllTaxRecords()

            If dtbTaxHeader.Rows.Count > 0 Then
                dgTaxHeader.Rows.Clear()
                dgTaxHeader.Columns(GRID_TAX_HEADER_CODE).DataPropertyName = dtbTaxHeader.Columns("TaxCode").ToString
                dgTaxHeader.Columns(GRID_TAX_HEADER_NAME).DataPropertyName = dtbTaxHeader.Columns("TaxName").ToString



                For intI = 0 To dtbTaxHeader.Rows.Count - 1
                    dgTaxHeader.Rows.Add(dtbTaxHeader.Rows(intI)("TaxCode"), _
                                         dtbTaxHeader.Rows(intI)("TaxName") _
                                       )

                Next

                dgTaxHeader.Rows(0).Selected = False

            End If

            dtpEffectiveDate.Value = ObjInfoCtl.datYearStartDate

            bolFormLoad = False

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region


    Private Sub dgTaxHeader_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgTaxHeader.SelectionChanged

        Try
            If Not bolFormLoad Then

                lblTaxName.Text = CStr(dgTaxHeader.Item(GRID_TAX_HEADER_NAME, dgTaxHeader.CurrentRow.Index).Value)
                intSelectedTaxCode = CInt(dgTaxHeader.Item(GRID_TAX_HEADER_CODE, dgTaxHeader.CurrentRow.Index).Value)

                Call LoadTaxDetail()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub LoadTaxDetail()

        Dim dtbTaxDetail As New DataTable
        Dim intI As Integer

        Try
            dtbTaxDetail = oData.SelectAllRecordByTaxType(intSelectedTaxCode, ObjInfoCtl.CompanyCode)

            If dtbTaxDetail.Rows.Count > 0 Then

                dgTaxDetail.Rows.Clear()

                dgTaxDetail.Columns(GRID_TAX_DETAIL_CODE).DataPropertyName = dtbTaxDetail.Columns("TaxDetailCode").ToString
                dgTaxDetail.Columns(GRID_TAX_DETAIL_HEADERCODE).DataPropertyName = dtbTaxDetail.Columns("TaxDetailHeaderCode").ToString
                dgTaxDetail.Columns(GRID_TAX_DETAIL_VALUE).DataPropertyName = dtbTaxDetail.Columns("TaxValue").ToString
                dgTaxDetail.Columns(GRID_TAX_DETAIL_EFFECTIVEDATE).DataPropertyName = dtbTaxDetail.Columns("EffectiveDate").ToString
                dgTaxDetail.Columns(GRID_TAX_DETAIL_EFFECTIVEDATE).DataPropertyName = dtbTaxDetail.Columns("IsDefaultTax").ToString


                For intI = 0 To dtbTaxDetail.Rows.Count - 1
                    dgTaxDetail.Rows.Add(dtbTaxDetail.Rows(intI)("TaxDetailCode"), _
                                         dtbTaxDetail.Rows(intI)("TaxDetailHeaderCode"), _
                                         Format(CDbl(dtbTaxDetail.Rows(intI)("TaxValue")), "#0.00"), _
                                         dtbTaxDetail.Rows(intI)("EffectiveDate"), _
                                         dtbTaxDetail.Rows(intI)("IsDefaultTax") _
                                       )

                Next
            Else
                dgTaxDetail.Rows.Clear()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDetailAdd.Click
        Dim objDBError As New DBError
        Try

        
            If IsNumeric(txtTaxPercentage.Text) Then
                With oEnt
                    .HeaderCode = intSelectedTaxCode
                    .Value = CDbl(txtTaxPercentage.Text)
                    .EffectiveDate = dtpEffectiveDate.Value
                    .CompanyCode = ObjInfoCtl.CompanyCode
                    .IsDefaultTax = IIf(chkIsDefault.Checked, CONST_YES, CONST_NO)
                End With

                objDBError = oData.InsertRecord(oEnt)

                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    txtTaxPercentage.Text = ""
                    Call LoadTaxDetail()
                End If

            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    
    Private Sub dgTaxDetail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgTaxDetail.KeyDown
        Dim objDBError As New Business.DBError
        Try

            If e.KeyCode = Keys.Delete Then

                If MsgBox("Do You Want To Delete Record ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then


                    objDBError = oData.DeleteRecord(dgTaxDetail.Item(GRID_TAX_DETAIL_CODE, dgTaxDetail.CurrentRow.Index).Value)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        Call MsgBox(objDBError.ErrorDesc)
                    Else
                        dgTaxDetail.Rows.Remove(dgTaxDetail.CurrentRow)
                    End If

                End If

            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
End Class