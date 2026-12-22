#Region " Imports "

Imports Business
Imports Entities
Imports System.IO
Imports System.Data.OleDb

#End Region

Public Class frmUpdateDNDList
    Inherits frmParent

    Dim dtbCustomer As New DataTable
    Dim oCustomerData As New Business.Customer
    Dim oCustomerEnt As New Entities.Customer

    Dim myDataView As DataView

#Region " Constants For Excel Columns "
    Private Const Const_Grid_Column_CustomerCode As Byte = 0
    Private Const Const_Grid_Column_SrNo As Byte = 1
    Private Const Const_Grid_Column_Name As Byte = 2
    Private Const Const_Grid_Column_MobileNo As Byte = 3
#End Region

#Region " Form Load Event "
    Private Sub frmImportMasters_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            dtbCustomer = oCustomerData.SelectRecordForHelp(ObjInfoCtl.ShowCompanyWiseMasters, ObjInfoCtl.CompanyCode)

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Import Button Click "
    Private Sub btnImport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnImport.Click
        Dim conn As OleDbConnection
        Dim dta As OleDbDataAdapter
        Dim dts As DataSet
        Dim excel As String
        Dim intColCount As Integer

        Try
            lblSuccesfullyImported.Text = ""
            lblFailImported.Text = ""

            Dim fi As New FileInfo(dlgOpenFile.FileName)
            Dim FileName As String = dlgOpenFile.FileName

            excel = fi.FullName
            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties=Excel 12.0;")
            dta = New OleDbDataAdapter("Select * From [Sheet1$]", conn)
            dts = New DataSet
            dta.Fill(dts, "[Sheet1$]")

            For Each column As DataColumn In dts.Tables(0).Columns
                dgPayrollData.Columns(intColCount).DataPropertyName = dts.Tables(0).Columns(intColCount).ToString
                intColCount += 1
            Next

            dgPayrollData.Columns(Const_Grid_Column_CustomerCode).DataPropertyName = dtbCustomer.Columns("CustomerCode").ToString
            dgPayrollData.Columns(Const_Grid_Column_SrNo).DataPropertyName = dtbCustomer.Columns("CustomerCode").ToString
            dgPayrollData.Columns(Const_Grid_Column_Name).DataPropertyName = dtbCustomer.Columns("CustomerName").ToString
            dgPayrollData.Columns(Const_Grid_Column_MobileNo).DataPropertyName = dtbCustomer.Columns("MobileNo").ToString

            If dts.Tables(0).Rows.Count > 0 Then

                myDataView = New DataView(dtbCustomer)

                For IntX As Integer = 0 To dts.Tables(0).Rows.Count - 1
                    myDataView.RowFilter = "MobileNo Like '%" & dts.Tables(0)(IntX)("MobileNo") & "'"

                    If myDataView.Count > 0 Then
                        dgPayrollData.Rows.Add(myDataView(0)("CustomerCode"), _
                                               dgPayrollData.Rows.Count, _
                                                myDataView(0)("CustomerName"), _
                                                myDataView(0)("MobileNo") _
                                            )

                    End If
                Next
            End If

            conn.Close()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region
    

#Region " Open Dialog Box "


    Private Sub btnOpenPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpenPath.Click
        dlgOpenFile.Filter = "All Files (*.*)|*.*|Excel files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|XLS Files (*.xls)|*xls"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            txtFilePath.Text = dlgOpenFile.FileName
        Else
            txtFilePath.Text = dlgOpenFile.FileName
        End If
    End Sub

#End Region

#Region " Exit Button Click "

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

#End Region

#Region " Save Data "
    Private Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim objDBError As New Business.DBError
        Try

            If MsgBox("Are You Sure To Update Data ?", MsgBoxStyle.YesNo, Me.Text) = MsgBoxResult.Yes Then
                Call SaveCustomerData()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region " Save Customer Data "
    Private Sub SaveCustomerData()
     
        Dim objDBError As New Business.DBError
        Dim f As Font = dgPayrollData.DefaultCellStyle.Font

        Dim intSuccessfullyImported As Integer
        Dim intFailImported As Integer
        Dim intCustomerCode As Integer

        Try


            For intLoop As Integer = 0 To dgPayrollData.RowCount - 1

                intCustomerCode = dgPayrollData.Item(Const_Grid_Column_CustomerCode, intLoop).Value

                oCustomerEnt = oCustomerData.SelectSingleRecord(intCustomerCode)

                With oCustomerEnt
                    .IsDebtor = CONST_YES
                End With

                objDBError = oCustomerData.UpdateRecord(oCustomerEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Red
                    intFailImported += 1
                Else
                    dgPayrollData.Rows(intLoop).DefaultCellStyle.ForeColor = Drawing.Color.Green
                    intSuccessfullyImported += 1
                End If

            Next

            lblSuccesfullyImported.Text = "Successfully Customer Data Updated : " & intSuccessfullyImported
            lblFailImported.Text = "Failed Customer Data Imported : " & intFailImported

            Call MsgBox("Data Imported Completed...!")

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

End Class