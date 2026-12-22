#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmPrintAddressLabel

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oPrintData As New Business.PrintAddressLabel
    Dim oPrintEnt As New Entities.PrintAddressLabel

    ''
    Dim strName1 As String = String.Empty
    Dim strCity1 As String = String.Empty
    Dim strMobileNo1 As String = String.Empty
    Dim strAddressFirst1 As String = String.Empty
    Dim strAddressSecond1 As String = String.Empty
    Dim strPincode1 As String = String.Empty
    Dim strState1 As String = String.Empty
    Dim strCountry1 As String = String.Empty
    Dim strEmailID1 As String = String.Empty
    Dim strWebSite1 As String = String.Empty


    Dim strName2 As String = String.Empty
    Dim strCity2 As String = String.Empty
    Dim strMobileNo2 As String = String.Empty
    Dim strAddressFirst2 As String = String.Empty
    Dim strAddressSecond2 As String = String.Empty
    Dim strPincode2 As String = String.Empty
    Dim strState2 As String = String.Empty
    Dim strCountry2 As String = String.Empty
    Dim strEmailID2 As String = String.Empty
    Dim strWebSite2 As String = String.Empty

    Dim strName3 As String = String.Empty
    Dim strCity3 As String = String.Empty
    Dim strMobileNo3 As String = String.Empty
    Dim strAddressFirst3 As String = String.Empty
    Dim strAddressSecond3 As String = String.Empty
    Dim strPincode3 As String = String.Empty
    Dim strState3 As String = String.Empty
    Dim strCountry3 As String = String.Empty
    Dim strEmailID3 As String = String.Empty
    Dim strWebSite3 As String = String.Empty

    Dim strName4 As String = String.Empty
    Dim strCity4 As String = String.Empty
    Dim strMobileNo4 As String = String.Empty
    Dim strAddressFirst4 As String = String.Empty
    Dim strAddressSecond4 As String = String.Empty
    Dim strPincode4 As String = String.Empty
    Dim strState4 As String = String.Empty
    Dim strCountry4 As String = String.Empty
    Dim strEmailID4 As String = String.Empty
    Dim strWebSite4 As String = String.Empty

    Dim strName5 As String = String.Empty
    Dim strCity5 As String = String.Empty
    Dim strMobileNo5 As String = String.Empty
    Dim strAddressFirst5 As String = String.Empty
    Dim strAddressSecond5 As String = String.Empty
    Dim strPincode5 As String = String.Empty
    Dim strState5 As String = String.Empty
    Dim strCountry5 As String = String.Empty
    Dim strEmailID5 As String = String.Empty
    Dim strWebSite5 As String = String.Empty

    Dim intTotalPrintCode As Integer

    Dim dtbCity As DataTable
    Dim oCityData As New Business.City


#End Region

#Region " Constants For Address Grid "

    Const GRID_COLUMN_NAME As Byte = 0
    Const GRID_COLUMN_CITY As Byte = 1
    Const GRID_COLUMN_MOBILE As Byte = 2
    Const GRID_COLUMN_ADRESS1 As Byte = 3
    Const GRID_COLUMN_ADDRESS2 As Byte = 4
    Const GRID_COLUMN_PINCODE As Byte = 5
    Const GRID_COLUMN_STATE As Byte = 6
    Const GRID_COLUMN_COUNTRY As Byte = 7
    Const GRID_COLUMN_EMAILID As Byte = 8
    Const GRID_COLUMN_WEBSITE As Byte = 9
    Const GRID_COLUMN_PRINT As Byte = 10

#End Region

    Private Sub frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            dtbCity = oCityData.SelectAllCityHelp()
            cmbAccountType.SelectedIndex = AccountType.Customer
        Catch ex As Exception

        End Try

    End Sub

#Region " Button Process Click "

    Private Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click

        Dim strSql As String = String.Empty
        Dim dtb As New DataTable
        Dim intI As Integer

        Dim OGetRecordSet As New Business.GetRecordSet

        If cmbAccountType.SelectedIndex = AccountType.Customer Then

            strSql = "SELECT    mstCustomer.Name, " & _
                     "          mstCustomer.Address1, " & _
                     "          mstCustomer.Address2, " & _
                     "          ISNULL(mstCity.Name,'') As City, " & _
                     "          mstCustomer.PinCode, " & _
                     "          ISNULL(mstState.Name,'') As State, " & _
                     "          ISNULL(mstCountry.Name,'') As Country, " & _
                     "          ISNULL(mstCustomer.MobileNo,'') + ' ' + ISNULL(mstCustomer.PhoneNo,'') As MobileNo, " & _
                     "          ISNULL(mstCustomer.EmailID,'') As EmailID, " & _
                     "          ISNULL(mstCustomer.WebSite,'') As WebSite, " & _
                     "          1 As PrintLable " & _
                     "FROM      mstCustomer " & _
                     "          LEFT JOIN mstCity ON mstCustomer.CityCode = mstCity.Code " & _
                     "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                     "          LEFT JOIN mstCountry ON mstState.CountryCode = mstCountry.Code"


            strSql = strSql & " WHERE mstCustomer.CompanyCode =  " & ObjInfoCtl.CompanyCode

            strSql = strSql & " ORDER BY mstCustomer.Name"


        ElseIf cmbAccountType.SelectedIndex = AccountType.Supplier Then
            strSql = "SELECT    mstSupplier.Name, " & _
                    "          mstSupplier.Address1, " & _
                    "          mstSupplier.Address2, " & _
                    "          ISNULL(mstCity.Name,'') As City, " & _
                    "          mstSupplier.PinCode, " & _
                    "          ISNULL(mstState.Name,'') As State, " & _
                    "          ISNULL(mstCountry.Name,'') As Country, " & _
                    "          ISNULL(mstSupplier.MobileNo,'')   As MobileNo, " & _
                    "          ISNULL(mstSupplier.EmailID,'') As EmailID, " & _
                    "          ISNULL(mstSupplier.WebSite,'') As WebSite, " & _
                    "          1 As PrintLable " & _
                    "FROM      mstSupplier " & _
                    "          LEFT JOIN mstCity ON mstSupplier.CityCode = mstCity.Code " & _
                    "          LEFT JOIN mstState ON mstCity.StateCode = mstState.Code " & _
                    "          LEFT JOIN mstCountry ON mstState.CountryCode = mstCountry.Code"

            If txtCity.Tag > 0 Then
                strSql = strSql & " WHERE mstSupplier.CityCode = " & txtCity.Tag
            End If

            strSql = strSql & " ORDER BY mstSupplier.Name"
        End If



        dtb = OGetRecordSet.OpenRecordSet(strSql)

        If dtb.Rows.Count > 0 Then

            dgAddressDetail.Rows.Clear()
            dgAddressDetail.RowCount = 0

            dgAddressDetail.Columns(GRID_COLUMN_NAME).DataPropertyName = dtb.Columns("Name").ToString
            dgAddressDetail.Columns(GRID_COLUMN_ADDRESS2).DataPropertyName = dtb.Columns("Address1").ToString
            dgAddressDetail.Columns(GRID_COLUMN_ADRESS1).DataPropertyName = dtb.Columns("Address2").ToString
            dgAddressDetail.Columns(GRID_COLUMN_CITY).DataPropertyName = dtb.Columns("City").ToString
            dgAddressDetail.Columns(GRID_COLUMN_PINCODE).DataPropertyName = dtb.Columns("PinCode").ToString
            dgAddressDetail.Columns(GRID_COLUMN_STATE).DataPropertyName = dtb.Columns("State").ToString
            dgAddressDetail.Columns(GRID_COLUMN_COUNTRY).DataPropertyName = dtb.Columns("Country").ToString
            dgAddressDetail.Columns(GRID_COLUMN_MOBILE).DataPropertyName = dtb.Columns("MobileNo").ToString
            dgAddressDetail.Columns(GRID_COLUMN_EMAILID).DataPropertyName = dtb.Columns("EmailID").ToString
            dgAddressDetail.Columns(GRID_COLUMN_WEBSITE).DataPropertyName = dtb.Columns("WebSite").ToString
            dgAddressDetail.Columns(GRID_COLUMN_PRINT).DataPropertyName = dtb.Columns("PrintLable").ToString


            For intI = 0 To dtb.Rows.Count - 1

                dgAddressDetail.Rows.Add(dtb.Rows(intI)("Name"), _
                                         dtb.Rows(intI)("City"), _
                                         dtb.Rows(intI)("MobileNo"), _
                                   dtb.Rows(intI)("Address1"), _
                                   dtb.Rows(intI)("Address2"), _
                                   dtb.Rows(intI)("PinCode"), _
                                   dtb.Rows(intI)("State"), _
                                   dtb.Rows(intI)("Country"), _
                                   dtb.Rows(intI)("EmailID"), _
                                   dtb.Rows(intI)("WebSite"), _
                                   dtb.Rows(intI)("PrintLable") _
                                   )

            Next


            chkSelectAll.Checked = True
        Else
            dgAddressDetail.Rows.Clear()
            Call MsgBox("No Records Found For Given Criteria...!!!")
            Exit Sub
        End If

    End Sub
#End Region

#Region " Button Cancle Click "
    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Button Print Click "

    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click

        Dim dtb As New DataTable
        Try
            oPrintData.TruncateTable("mstPrintAddress")

            Call InsertRecordInPrintTable()
            dtb = oPrintData.SelectAllRecord()

            If dtb.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer


                If rdo8StickerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable8StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLable12StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable12StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLable12StickerNova.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstPrintAddress_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If rdo12StickerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable12StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLable12StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable12StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLable12StickerNova.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstPrintAddress_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If


                If rdo24StikerNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable24StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLable24StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable24StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLable24StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstPrintAddress_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If


                If rdo30StikersNova.Checked Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable30StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLable30StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLable30StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLable30StickerNova.rdlc"
                    End If


                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstPrintAddress_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Insert Record IN Print Table "


    Private Sub InsertRecordInPrintTable()

        If rdo8StickerNova.Checked Then
            Call Insert12StrikersRecord()
            Exit Sub
        End If

        If rdo12StickerNova.Checked Then
            Call Insert12StrikersRecord()
            Exit Sub
        End If

        If rdo24StikerNova.Checked Then
            Call Insert24StickersRecord()
            Exit Sub
        End If

        'If rdo30StikersNova.Checked Then
        '    Call Insert30StrikersRecord()
        '    Exit Sub
        'End If

    End Sub

#End Region
    Private Sub Insert24StickersRecord()
        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strAddressFirst1 = ""
                    strAddressSecond1 = ""
                    strCity1 = ""
                    strCountry1 = ""
                    strEmailID1 = ""
                    strMobileNo1 = ""
                    strName1 = ""
                    strPincode1 = ""
                    strState1 = ""
                    strWebSite1 = ""

                    With oPrintEnt
                        .AddressFirst1 = strAddressFirst1
                        .AddressSecond1 = strAddressSecond1
                        .City1 = strCity1
                        .Country1 = strCountry1
                        .EmailID1 = strEmailID1
                        .MobileNo1 = strMobileNo1
                        .Name1 = strName1
                        .PinCode1 = strPincode1
                        .State1 = strState1
                        .WebSite1 = strWebSite1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strAddressFirst2 = ""
                    strAddressSecond2 = ""
                    strCity2 = ""
                    strCountry2 = ""
                    strEmailID2 = ""
                    strMobileNo2 = ""
                    strName2 = ""
                    strPincode2 = ""
                    strState2 = ""
                    strWebSite2 = ""

                    With oPrintEnt
                        .AddressFirst2 = strAddressFirst2
                        .AddressSecond2 = strAddressSecond2
                        .City2 = strCity2
                        .Country2 = strCountry2
                        .EmailID2 = strEmailID2
                        .MobileNo2 = strMobileNo2
                        .Name2 = strName2
                        .PinCode2 = strPincode2
                        .State2 = strState2
                        .WebSite2 = strWebSite2

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strAddressFirst3 = ""
                    strAddressSecond3 = ""
                    strCity3 = ""
                    strCountry3 = ""
                    strEmailID3 = ""
                    strMobileNo3 = ""
                    strName3 = ""
                    strPincode3 = ""
                    strState3 = ""
                    strWebSite3 = ""

                    With oPrintEnt
                        .AddressFirst3 = strAddressFirst3
                        .AddressSecond3 = strAddressSecond3
                        .City3 = strCity3
                        .Country3 = strCountry3
                        .EmailID3 = strEmailID3
                        .MobileNo3 = strMobileNo3
                        .Name3 = strName3
                        .PinCode3 = strPincode3
                        .State3 = strState3
                        .WebSite3 = strWebSite3

                        SetEntityForOtherRecord(3)
                    End With

            End Select

            If intCount = 3 Then

                objDBError = oPrintData.InsertRecord(oPrintEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)
                SetOtherRecordNull(3)

                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)

                btyBarCodePrintPosition = 0
            Else
                btyBarCodePrintPosition = intCount
            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        For intI = 0 To dgAddressDetail.RowCount - 1
            If dgAddressDetail.Item(GRID_COLUMN_PRINT, intI).Value Then
                intTotalItemQuantity += 1
            End If
        Next

        For intI = 0 To dgAddressDetail.RowCount - 1

            If dgAddressDetail.Item(GRID_COLUMN_PRINT, intI).Value Then

                intItemQuantity = 1

                For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                    intCount += 1
                    intTotalCount += 1

                    Select Case intCount

                        Case 1

                            strAddressFirst1 = dgAddressDetail.Item(GRID_COLUMN_ADRESS1, intI).Value
                            strAddressSecond1 = dgAddressDetail.Item(GRID_COLUMN_ADDRESS2, intI).Value
                            strCity1 = dgAddressDetail.Item(GRID_COLUMN_CITY, intI).Value
                            strCountry1 = dgAddressDetail.Item(GRID_COLUMN_COUNTRY, intI).Value
                            strEmailID1 = dgAddressDetail.Item(GRID_COLUMN_EMAILID, intI).Value
                            strMobileNo1 = dgAddressDetail.Item(GRID_COLUMN_MOBILE, intI).Value
                            strName1 = dgAddressDetail.Item(GRID_COLUMN_NAME, intI).Value
                            strPincode1 = dgAddressDetail.Item(GRID_COLUMN_PINCODE, intI).Value
                            strState1 = dgAddressDetail.Item(GRID_COLUMN_STATE, intI).Value
                            strWebSite1 = dgAddressDetail.Item(GRID_COLUMN_WEBSITE, intI).Value


                        Case 2

                            strAddressFirst2 = dgAddressDetail.Item(GRID_COLUMN_ADRESS1, intI).Value
                            strAddressSecond2 = dgAddressDetail.Item(GRID_COLUMN_ADDRESS2, intI).Value
                            strCity2 = dgAddressDetail.Item(GRID_COLUMN_CITY, intI).Value
                            strCountry2 = dgAddressDetail.Item(GRID_COLUMN_COUNTRY, intI).Value
                            strEmailID2 = dgAddressDetail.Item(GRID_COLUMN_EMAILID, intI).Value
                            strMobileNo2 = dgAddressDetail.Item(GRID_COLUMN_MOBILE, intI).Value
                            strName2 = dgAddressDetail.Item(GRID_COLUMN_NAME, intI).Value
                            strPincode2 = dgAddressDetail.Item(GRID_COLUMN_PINCODE, intI).Value
                            strState2 = dgAddressDetail.Item(GRID_COLUMN_STATE, intI).Value
                            strWebSite2 = dgAddressDetail.Item(GRID_COLUMN_WEBSITE, intI).Value


                        Case 3

                            strAddressFirst3 = dgAddressDetail.Item(GRID_COLUMN_ADRESS1, intI).Value
                            strAddressSecond3 = dgAddressDetail.Item(GRID_COLUMN_ADDRESS2, intI).Value
                            strCity3 = dgAddressDetail.Item(GRID_COLUMN_CITY, intI).Value
                            strCountry3 = dgAddressDetail.Item(GRID_COLUMN_COUNTRY, intI).Value
                            strEmailID3 = dgAddressDetail.Item(GRID_COLUMN_EMAILID, intI).Value
                            strMobileNo3 = dgAddressDetail.Item(GRID_COLUMN_MOBILE, intI).Value
                            strName3 = dgAddressDetail.Item(GRID_COLUMN_NAME, intI).Value
                            strPincode3 = dgAddressDetail.Item(GRID_COLUMN_PINCODE, intI).Value
                            strState3 = dgAddressDetail.Item(GRID_COLUMN_STATE, intI).Value
                            strWebSite3 = dgAddressDetail.Item(GRID_COLUMN_WEBSITE, intI).Value



                    End Select

                    If intCount = 3 Or (intTotalCount = intTotalItemQuantity) Then

                        With oPrintEnt

                            If intCount >= 1 Then
                                .AddressFirst1 = strAddressFirst1
                                .AddressSecond1 = strAddressSecond1
                                .City1 = strCity1
                                .Country1 = strCountry1
                                .EmailID1 = strEmailID1
                                .MobileNo1 = strMobileNo1
                                .Name1 = strName1
                                .PinCode1 = strPincode1
                                .State1 = strState1
                                .WebSite1 = strWebSite1


                                SetEntityForOtherRecord(1)
                            End If

                            If intCount >= 2 Then
                                .AddressFirst2 = strAddressFirst2
                                .AddressSecond2 = strAddressSecond2
                                .City2 = strCity2
                                .Country2 = strCountry2
                                .EmailID2 = strEmailID2
                                .MobileNo2 = strMobileNo2
                                .Name2 = strName2
                                .PinCode2 = strPincode2
                                .State2 = strState2
                                .WebSite2 = strWebSite2

                                SetEntityForOtherRecord(2)
                            End If

                            If intCount >= 3 Then
                                .AddressFirst3 = strAddressFirst3
                                .AddressSecond3 = strAddressSecond3
                                .City3 = strCity3
                                .Country3 = strCountry3
                                .EmailID3 = strEmailID3
                                .MobileNo3 = strMobileNo3
                                .Name3 = strName3
                                .PinCode3 = strPincode3
                                .State3 = strState3
                                .WebSite3 = strWebSite3

                                SetEntityForOtherRecord(3)
                            End If


                        End With

                        objDBError = oPrintData.InsertRecord(oPrintEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("Add new record has failed" & vbNewLine & _
                                            "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                            "ErrorDesc: " & objDBError.ErrorDesc, "Print Lable", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                        If intCount = 3 Or (intTotalCount = intTotalItemQuantity - 1) Then
                            intCount = 0
                            SetOtherRecordNull(1)
                            SetOtherRecordNull(2)
                            SetOtherRecordNull(3)

                            ClearEntity(1)
                            ClearEntity(2)
                            ClearEntity(3)

                        End If
                    End If

                Next


            End If
        Next
    End Sub

#Region " Insert 12 Stickers English "

    Private Sub Insert12StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeBarCode.Value

        For intLoop = 0 To CByte(NumOfFreeBarCode.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strAddressFirst1 = ""
                    strAddressSecond1 = ""
                    strCity1 = ""
                    strCountry1 = ""
                    strEmailID1 = ""
                    strMobileNo1 = ""
                    strName1 = ""
                    strPincode1 = ""
                    strState1 = ""
                    strWebSite1 = ""

                    With oPrintEnt
                        .AddressFirst1 = strAddressFirst1
                        .AddressSecond1 = strAddressSecond1
                        .City1 = strCity1
                        .Country1 = strCountry1
                        .EmailID1 = strEmailID1
                        .MobileNo1 = strMobileNo1
                        .Name1 = strName1
                        .PinCode1 = strPincode1
                        .State1 = strState1
                        .WebSite1 = strWebSite1

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strAddressFirst2 = ""
                    strAddressSecond2 = ""
                    strCity2 = ""
                    strCountry2 = ""
                    strEmailID2 = ""
                    strMobileNo2 = ""
                    strName2 = ""
                    strPincode2 = ""
                    strState2 = ""
                    strWebSite2 = ""

                    With oPrintEnt
                        .AddressFirst2 = strAddressFirst2
                        .AddressSecond2 = strAddressSecond2
                        .City2 = strCity2
                        .Country2 = strCountry2
                        .EmailID2 = strEmailID2
                        .MobileNo2 = strMobileNo2
                        .Name2 = strName2
                        .PinCode2 = strPincode2
                        .State2 = strState2
                        .WebSite2 = strWebSite2

                        SetEntityForOtherRecord(2)
                    End With

            End Select

            If intCount = 2 Then

                objDBError = oPrintData.InsertRecord(oPrintEnt)
                If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                    MessageBox.Show("Add new record has failed" & vbNewLine & _
                                    "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                    "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                intCount = 0
                SetOtherRecordNull(1)
                SetOtherRecordNull(2)

                ClearEntity(1)
                ClearEntity(2)

                btyBarCodePrintPosition = 0
            Else
                btyBarCodePrintPosition = intCount
            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        For intI = 0 To dgAddressDetail.RowCount - 1
            If dgAddressDetail.Item(GRID_COLUMN_PRINT, intI).Value Then
                intTotalItemQuantity += 1
            End If
        Next

        For intI = 0 To dgAddressDetail.RowCount - 1

            If dgAddressDetail.Item(GRID_COLUMN_PRINT, intI).Value Then

                intItemQuantity = 1

                For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                    intCount += 1
                    intTotalCount += 1

                    Select Case intCount

                        Case 1

                            strAddressFirst1 = dgAddressDetail.Item(GRID_COLUMN_ADRESS1, intI).Value
                            strAddressSecond1 = dgAddressDetail.Item(GRID_COLUMN_ADDRESS2, intI).Value
                            strCity1 = dgAddressDetail.Item(GRID_COLUMN_CITY, intI).Value
                            strCountry1 = dgAddressDetail.Item(GRID_COLUMN_COUNTRY, intI).Value
                            strEmailID1 = dgAddressDetail.Item(GRID_COLUMN_EMAILID, intI).Value
                            strMobileNo1 = dgAddressDetail.Item(GRID_COLUMN_MOBILE, intI).Value
                            strName1 = dgAddressDetail.Item(GRID_COLUMN_NAME, intI).Value
                            strPincode1 = dgAddressDetail.Item(GRID_COLUMN_PINCODE, intI).Value
                            strState1 = dgAddressDetail.Item(GRID_COLUMN_STATE, intI).Value
                            strWebSite1 = dgAddressDetail.Item(GRID_COLUMN_WEBSITE, intI).Value


                        Case 2

                            strAddressFirst2 = dgAddressDetail.Item(GRID_COLUMN_ADRESS1, intI).Value
                            strAddressSecond2 = dgAddressDetail.Item(GRID_COLUMN_ADDRESS2, intI).Value
                            strCity2 = dgAddressDetail.Item(GRID_COLUMN_CITY, intI).Value
                            strCountry2 = dgAddressDetail.Item(GRID_COLUMN_COUNTRY, intI).Value
                            strEmailID2 = dgAddressDetail.Item(GRID_COLUMN_EMAILID, intI).Value
                            strMobileNo2 = dgAddressDetail.Item(GRID_COLUMN_MOBILE, intI).Value
                            strName2 = dgAddressDetail.Item(GRID_COLUMN_NAME, intI).Value
                            strPincode2 = dgAddressDetail.Item(GRID_COLUMN_PINCODE, intI).Value
                            strState2 = dgAddressDetail.Item(GRID_COLUMN_STATE, intI).Value
                            strWebSite2 = dgAddressDetail.Item(GRID_COLUMN_WEBSITE, intI).Value


                    End Select

                    If intCount = 2 Or (intTotalCount = intTotalItemQuantity) Then

                        With oPrintEnt

                            If intCount >= 1 Then
                                .AddressFirst1 = strAddressFirst1
                                .AddressSecond1 = strAddressSecond1
                                .City1 = strCity1
                                .Country1 = strCountry1
                                .EmailID1 = strEmailID1
                                .MobileNo1 = strMobileNo1
                                .Name1 = strName1
                                .PinCode1 = strPincode1
                                .State1 = strState1
                                .WebSite1 = strWebSite1


                                SetEntityForOtherRecord(1)
                            End If

                            If intCount >= 2 Then
                                .AddressFirst2 = strAddressFirst2
                                .AddressSecond2 = strAddressSecond2
                                .City2 = strCity2
                                .Country2 = strCountry2
                                .EmailID2 = strEmailID2
                                .MobileNo2 = strMobileNo2
                                .Name2 = strName2
                                .PinCode2 = strPincode2
                                .State2 = strState2
                                .WebSite2 = strWebSite2

                                SetEntityForOtherRecord(2)
                            End If

                        End With

                        objDBError = oPrintData.InsertRecord(oPrintEnt)
                        If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                            MessageBox.Show("Add new record has failed" & vbNewLine & _
                                            "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                            "ErrorDesc: " & objDBError.ErrorDesc, "Print Lable", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                        If intCount = 2 Or (intTotalCount = intTotalItemQuantity - 1) Then
                            intCount = 0
                            SetOtherRecordNull(1)
                            SetOtherRecordNull(2)

                            ClearEntity(1)
                            ClearEntity(2)

                        End If
                    End If

                Next


            End If
        Next
    End Sub

#End Region

#Region " Set Other Records Null "

    Private Sub SetEntityForOtherRecord(ByVal btyPassCode As Byte)
        With oPrintEnt
            Select Case btyPassCode
                Case 1

                    .AddressFirst2 = String.Empty
                    .AddressSecond2 = String.Empty
                    .City2 = String.Empty
                    .Country2 = String.Empty
                    .EmailID2 = String.Empty
                    .MobileNo2 = String.Empty
                    .Name2 = String.Empty
                    .PinCode2 = String.Empty
                    .State2 = String.Empty
                    .WebSite2 = String.Empty

                    .AddressFirst3 = String.Empty
                    .AddressSecond3 = String.Empty
                    .City3 = String.Empty
                    .Country3 = String.Empty
                    .EmailID3 = String.Empty
                    .MobileNo3 = String.Empty
                    .Name3 = String.Empty
                    .PinCode3 = String.Empty
                    .State3 = String.Empty
                    .WebSite3 = String.Empty


                    .AddressFirst4 = String.Empty
                    .AddressSecond4 = String.Empty
                    .City4 = String.Empty
                    .Country4 = String.Empty
                    .EmailID4 = String.Empty
                    .MobileNo4 = String.Empty
                    .Name4 = String.Empty
                    .PinCode4 = String.Empty
                    .State4 = String.Empty
                    .WebSite4 = String.Empty


                    .AddressFirst5 = String.Empty
                    .AddressSecond5 = String.Empty
                    .City5 = String.Empty
                    .Country5 = String.Empty
                    .EmailID5 = String.Empty
                    .MobileNo5 = String.Empty
                    .Name5 = String.Empty
                    .PinCode5 = String.Empty
                    .State5 = String.Empty
                    .WebSite5 = String.Empty

                Case 2


                    .AddressFirst3 = String.Empty
                    .AddressSecond3 = String.Empty
                    .City3 = String.Empty
                    .Country3 = String.Empty
                    .EmailID3 = String.Empty
                    .MobileNo3 = String.Empty
                    .Name3 = String.Empty
                    .PinCode3 = String.Empty
                    .State3 = String.Empty
                    .WebSite3 = String.Empty


                    .AddressFirst4 = String.Empty
                    .AddressSecond4 = String.Empty
                    .City4 = String.Empty
                    .Country4 = String.Empty
                    .EmailID4 = String.Empty
                    .MobileNo4 = String.Empty
                    .Name4 = String.Empty
                    .PinCode4 = String.Empty
                    .State4 = String.Empty
                    .WebSite4 = String.Empty


                    .AddressFirst5 = String.Empty
                    .AddressSecond5 = String.Empty
                    .City5 = String.Empty
                    .Country5 = String.Empty
                    .EmailID5 = String.Empty
                    .MobileNo5 = String.Empty
                    .Name5 = String.Empty
                    .PinCode5 = String.Empty
                    .State5 = String.Empty
                    .WebSite5 = String.Empty
                Case 3

                    .AddressFirst4 = String.Empty
                    .AddressSecond4 = String.Empty
                    .City4 = String.Empty
                    .Country4 = String.Empty
                    .EmailID4 = String.Empty
                    .MobileNo4 = String.Empty
                    .Name4 = String.Empty
                    .PinCode4 = String.Empty
                    .State4 = String.Empty
                    .WebSite4 = String.Empty


                    .AddressFirst5 = String.Empty
                    .AddressSecond5 = String.Empty
                    .City5 = String.Empty
                    .Country5 = String.Empty
                    .EmailID5 = String.Empty
                    .MobileNo5 = String.Empty
                    .Name5 = String.Empty
                    .PinCode5 = String.Empty
                    .State5 = String.Empty
                    .WebSite5 = String.Empty

                Case 4

                    .AddressFirst5 = String.Empty
                    .AddressSecond5 = String.Empty
                    .City5 = String.Empty
                    .Country5 = String.Empty
                    .EmailID5 = String.Empty
                    .MobileNo5 = String.Empty
                    .Name5 = String.Empty
                    .PinCode5 = String.Empty
                    .State5 = String.Empty
                    .WebSite5 = String.Empty

            End Select
        End With
    End Sub

    Private Sub SetOtherRecordNull(ByVal btyPassCode As Byte)

        Select Case btyPassCode
            Case 1



                strAddressFirst2 = String.Empty
                strAddressSecond2 = String.Empty
                strCity2 = String.Empty
                strCountry2 = String.Empty
                strEmailID2 = String.Empty
                strMobileNo2 = String.Empty
                strName2 = String.Empty
                strPincode2 = String.Empty
                strState2 = String.Empty
                strWebSite2 = String.Empty

                '************

                strAddressFirst3 = String.Empty
                strAddressSecond3 = String.Empty
                strCity3 = String.Empty
                strCountry3 = String.Empty
                strEmailID3 = String.Empty
                strMobileNo3 = String.Empty
                strName3 = String.Empty
                strPincode3 = String.Empty
                strState3 = String.Empty
                strWebSite3 = String.Empty



                strAddressFirst4 = String.Empty
                strAddressSecond4 = String.Empty
                strCity4 = String.Empty
                strCountry4 = String.Empty
                strEmailID4 = String.Empty
                strMobileNo4 = String.Empty
                strName4 = String.Empty
                strPincode4 = String.Empty
                strState4 = String.Empty
                strWebSite4 = String.Empty


                strAddressFirst5 = String.Empty
                strAddressSecond5 = String.Empty
                strCity5 = String.Empty
                strCountry5 = String.Empty
                strEmailID5 = String.Empty
                strMobileNo5 = String.Empty
                strName5 = String.Empty
                strPincode5 = String.Empty
                strState5 = String.Empty
                strWebSite5 = String.Empty



            Case 2

                strAddressFirst3 = String.Empty
                strAddressSecond3 = String.Empty
                strCity3 = String.Empty
                strCountry3 = String.Empty
                strEmailID3 = String.Empty
                strMobileNo3 = String.Empty
                strName3 = String.Empty
                strPincode3 = String.Empty
                strState3 = String.Empty
                strWebSite3 = String.Empty



                strAddressFirst4 = String.Empty
                strAddressSecond4 = String.Empty
                strCity4 = String.Empty
                strCountry4 = String.Empty
                strEmailID4 = String.Empty
                strMobileNo4 = String.Empty
                strName4 = String.Empty
                strPincode4 = String.Empty
                strState4 = String.Empty
                strWebSite4 = String.Empty


                strAddressFirst5 = String.Empty
                strAddressSecond5 = String.Empty
                strCity5 = String.Empty
                strCountry5 = String.Empty
                strEmailID5 = String.Empty
                strMobileNo5 = String.Empty
                strName5 = String.Empty
                strPincode5 = String.Empty
                strState5 = String.Empty
                strWebSite5 = String.Empty


            Case 3



                strAddressFirst4 = String.Empty
                strAddressSecond4 = String.Empty
                strCity4 = String.Empty
                strCountry4 = String.Empty
                strEmailID4 = String.Empty
                strMobileNo4 = String.Empty
                strName4 = String.Empty
                strPincode4 = String.Empty
                strState4 = String.Empty
                strWebSite4 = String.Empty


                strAddressFirst5 = String.Empty
                strAddressSecond5 = String.Empty
                strCity5 = String.Empty
                strCountry5 = String.Empty
                strEmailID5 = String.Empty
                strMobileNo5 = String.Empty
                strName5 = String.Empty
                strPincode5 = String.Empty
                strState5 = String.Empty
                strWebSite5 = String.Empty

            Case 4

                strAddressFirst5 = String.Empty
                strAddressSecond5 = String.Empty
                strCity5 = String.Empty
                strCountry5 = String.Empty
                strEmailID5 = String.Empty
                strMobileNo5 = String.Empty
                strName5 = String.Empty
                strPincode5 = String.Empty
                strState5 = String.Empty
                strWebSite5 = String.Empty

        End Select

    End Sub

    Private Sub ClearEntity(ByVal intCount As Integer)

        Select Case intCount
            Case 1
                strAddressFirst1 = String.Empty
                strAddressSecond1 = String.Empty
                strCity1 = String.Empty
                strCountry1 = String.Empty
                strEmailID1 = String.Empty
                strMobileNo1 = String.Empty
                strName1 = String.Empty
                strPincode1 = String.Empty
                strState1 = String.Empty
                strWebSite1 = String.Empty
            Case 2
                strAddressFirst2 = String.Empty
                strAddressSecond2 = String.Empty
                strCity2 = String.Empty
                strCountry2 = String.Empty
                strEmailID2 = String.Empty
                strMobileNo2 = String.Empty
                strName2 = String.Empty
                strPincode2 = String.Empty
                strState2 = String.Empty
                strWebSite2 = String.Empty
            Case 3
                strAddressFirst3 = String.Empty
                strAddressSecond3 = String.Empty
                strCity3 = String.Empty
                strCountry3 = String.Empty
                strEmailID3 = String.Empty
                strMobileNo3 = String.Empty
                strName3 = String.Empty
                strPincode3 = String.Empty
                strState3 = String.Empty
                strWebSite3 = String.Empty
            Case 4
                strAddressFirst4 = String.Empty
                strAddressSecond4 = String.Empty
                strCity4 = String.Empty
                strCountry4 = String.Empty
                strEmailID4 = String.Empty
                strMobileNo4 = String.Empty
                strName4 = String.Empty
                strPincode4 = String.Empty
                strState4 = String.Empty
                strWebSite4 = String.Empty
            Case 5
                strAddressFirst5 = String.Empty
                strAddressSecond5 = String.Empty
                strCity5 = String.Empty
                strCountry5 = String.Empty
                strEmailID5 = String.Empty
                strMobileNo5 = String.Empty
                strName5 = String.Empty
                strPincode5 = String.Empty
                strState5 = String.Empty
                strWebSite5 = String.Empty
        End Select


    End Sub

#End Region


#Region " Help Button Click "

#Region " City Help "

    Private Sub btnCityHelp_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCityHelp.Click

        pnlHelpGrid.Visible = True
        pnlHelpGrid.BringToFront()

        SearchControl1.dtTable = ObjInfoCtl.dtbCityHelp
        SearchControl1.HelpField = "CityName"
        SearchControl1.LoadDataTableData = True
        SearchControl1.SearchGridNew.Columns(0).Visible = False

        SearchControl1.txtSearch.Text = ""
        SearchControl1.txtSearch.Focus()
        lblHelpName.Text = "City Help"


    End Sub

#End Region

#End Region

#Region " Search Grid Click Event "
    Private Sub SearchGrid_grid_click(ByVal r() As String) Handles SearchControl1.SearchGridNew_Click
        txtCity.Tag = r(0)
        txtCity.Text = r(1)
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub
#End Region

    Private Sub chkSelectAll_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkSelectAll.CheckedChanged
        Dim intI As Integer

        If chkSelectAll.Checked Then
            For intI = 0 To dgAddressDetail.RowCount - 1
                dgAddressDetail.Item(GRID_COLUMN_PRINT, intI).Value = 1
            Next
        Else
            For intI = 0 To dgAddressDetail.RowCount - 1
                dgAddressDetail.Item(GRID_COLUMN_PRINT, intI).Value = 0
            Next
        End If
    End Sub

    Private Sub btnHelpExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHelpExit.Click
        pnlHelpGrid.Visible = False
        pnlHelpGrid.SendToBack()
    End Sub

    Private Sub btnGroupHelp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGroupHelp.Click

    End Sub
End Class