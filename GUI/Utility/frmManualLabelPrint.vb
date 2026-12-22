#Region " Imports "

Imports Business
Imports Entities
Imports Microsoft.Reporting.WinForms
Imports System.IO

#End Region

Public Class frmManualLabelPrint

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oPrintBarCodeData As New Business.PrintBarCode
    Dim oPrintBarCodeEnt As New Entities.ManualLabelPrint

    Dim strFirstLineNo1 As String = String.Empty
    Dim strSecondLineNo1 As String = String.Empty
    Dim strThirdLineNo1 As String = String.Empty
    Dim strFourthLineNo1 As String = String.Empty
    Dim strFifthLineNo1 As String = String.Empty

    Dim strFirstLineNo2 As String = String.Empty
    Dim strSecondLineNo2 As String = String.Empty
    Dim strThirdLineNo2 As String = String.Empty
    Dim strFourthLineNo2 As String = String.Empty
    Dim strFifthLineNo2 As String = String.Empty

    Dim strFirstLineNo3 As String = String.Empty
    Dim strSecondLineNo3 As String = String.Empty
    Dim strThirdLineNo3 As String = String.Empty
    Dim strFourthLineNo3 As String = String.Empty
    Dim strFifthLineNo3 As String = String.Empty

    Dim strFirstLineNo4 As String = String.Empty
    Dim strSecondLineNo4 As String = String.Empty
    Dim strThirdLineNo4 As String = String.Empty
    Dim strFourthLineNo4 As String = String.Empty
    Dim strFifthLineNo4 As String = String.Empty

    Dim strFirstLineNo5 As String = String.Empty
    Dim strSecondLineNo5 As String = String.Empty
    Dim strThirdLineNo5 As String = String.Empty
    Dim strFourthLineNo5 As String = String.Empty
    Dim strFifthLineNo5 As String = String.Empty


#End Region

#Region " Form Load "
    Private Sub frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            cmbBarCodeSize.SelectedIndex = ObjInfoCtl.DefaultBarCodeSize
            Call ResetControl()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Reset Control "
    Private Sub ResetControl()
        With Me
            .txtLineNo1.Text = ""
            .txtLineNo2.Text = ""
            .txtLineNo3.Text = ""
            .txtLineNo4.Text = ""
            .txtLineNo5.Text = ""
            .NumOfFreeLabel.Value = 0
            .numOfTotalLabel.Value = 0
            .txtLineNo1.Focus()
        End With
    End Sub
#End Region

#Region " Button Exit Click "
    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Me.Close()
        Me.Dispose()
    End Sub
#End Region

#Region " Button Print Click "

    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim dtb As New DataTable
        Dim oTagItemData As New Business.TagItem

        Try
            oTagItemData.TruncateTable("mstManualLabelPrint")

            Call InsertRecordInPrintTable()

            dtb = oPrintBarCodeData.SelectAllManualLabelRecord()

            If dtb.Rows.Count > 0 Then
                Dim ShowViewer As New frmReportViewer

                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers8 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel8StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel8Sticker.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel8Sticker.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel8Sticker.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers12 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel12StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel48StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel48StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel48StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers24 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel24StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel24StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel24StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel24StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If


                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers30 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel30StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel30StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel30StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel30StickerNova.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If


                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers48 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel48StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel48StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel48StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel48StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers40 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel40StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel40StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel40StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel40StickerNova.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers65 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel65StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel65StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel65StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel65StickerNova.rdlc"
                    End If

                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If

                If cmbBarCodeSize.SelectedIndex = BarCodeSize.Stickers84 Then
                    ShowViewer.RViewer.ProcessingMode = ProcessingMode.Local
                    'ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel84StickerNova.rdlc"
                    If File.Exists(Application.StartupPath & "\" & ObjInfoCtl.ReportPath & "PrintLabel84StickerNova.rdlc") Then
                        ShowViewer.RViewer.LocalReport.ReportPath = ObjInfoCtl.ReportPath & "PrintLabel84StickerNova.rdlc"
                    Else
                        ShowViewer.RViewer.LocalReport.ReportPath = "Reports\" & "PrintLabel84StickerNova.rdlc"
                    End If
                    ShowViewer.RViewer.LocalReport.DataSources.Add(New ReportDataSource("ReportDataSet_mstManualLabelPrint_All", dtb))
                    ShowViewer.Show()
                    Exit Sub
                End If



            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Insert Records In Print Table "
    Private Sub InsertRecordInPrintTable()
        Select Case CByte(cmbBarCodeSize.SelectedIndex)

            Case BarCodeSize.Stickers8
                Call Insert12StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers12
                Call Insert12StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers16
                Call Insert12StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers24
                Call Insert24StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers30
                Call Insert30StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers40
                Call Insert40StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers48
                Call Insert48StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers65
                Call Insert65StrikersRecord()
                Exit Sub
            Case BarCodeSize.Stickers84
                Call Insert84StrikersRecord()
                Exit Sub
        End Select

    End Sub
#End Region

#Region " Insert 12 Stickers "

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

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

            End Select

            If intCount = 2 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                End Select

                If intCount = 2 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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


        Next
    End Sub

#End Region

#Region " Insert 24 Stickers "

    Private Sub Insert24StrikersRecord()
        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strThirdLineNo1 = ""
                    strThirdLineNo2 = ""
                    strThirdLineNo3 = ""
                    strThirdLineNo4 = ""
                    strThirdLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ThirdLineNo1 = strThirdLineNo1
                        .ThirdLineNo2 = strThirdLineNo2
                        .ThirdLineNo3 = strThirdLineNo3
                        .ThirdLineNo4 = strThirdLineNo4
                        .ThirdLineNo5 = strThirdLineNo5

                        SetEntityForOtherRecord(3)
                    End With


            End Select

            If intCount = 3 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                    Case 3

                        strThirdLineNo1 = txtLineNo1.Text
                        strThirdLineNo2 = txtLineNo2.Text
                        strThirdLineNo3 = txtLineNo3.Text
                        strThirdLineNo4 = txtLineNo4.Text
                        strThirdLineNo5 = txtLineNo5.Text


                End Select

                If intCount = 3 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                        If intCount >= 3 Then
                            .ThirdLineNo1 = strThirdLineNo1
                            .ThirdLineNo2 = strThirdLineNo2
                            .ThirdLineNo3 = strThirdLineNo3
                            .ThirdLineNo4 = strThirdLineNo4
                            .ThirdLineNo5 = strThirdLineNo5

                            SetEntityForOtherRecord(3)
                        End If

                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

        Next
    End Sub
#End Region

#Region " Insert 30 Stickers "

    Private Sub Insert30StrikersRecord()
        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strThirdLineNo1 = ""
                    strThirdLineNo2 = ""
                    strThirdLineNo3 = ""
                    strThirdLineNo4 = ""
                    strThirdLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ThirdLineNo1 = strThirdLineNo1
                        .ThirdLineNo2 = strThirdLineNo2
                        .ThirdLineNo3 = strThirdLineNo3
                        .ThirdLineNo4 = strThirdLineNo4
                        .ThirdLineNo5 = strThirdLineNo5

                        SetEntityForOtherRecord(3)
                    End With


                Case 4
                    strFourthLineNo1 = ""
                    strFourthLineNo2 = ""
                    strFourthLineNo3 = ""
                    strFourthLineNo4 = ""
                    strFourthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ForthLineNo1 = strFourthLineNo1
                        .ForthLineNo2 = strFourthLineNo2
                        .ForthLineNo3 = strFourthLineNo3
                        .ForthLineNo4 = strFourthLineNo4
                        .ForthLineNo5 = strFourthLineNo5

                        SetEntityForOtherRecord(4)
                    End With


                Case 5
                    strFifthLineNo1 = ""
                    strFifthLineNo2 = ""
                    strFifthLineNo3 = ""
                    strFifthLineNo4 = ""
                    strFifthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FifthLineNo1 = strFifthLineNo1
                        .FifthLineNo2 = strFifthLineNo2
                        .FifthLineNo3 = strFifthLineNo3
                        .FifthLineNo4 = strFifthLineNo4
                        .FifthLineNo5 = strFifthLineNo5

                        SetEntityForOtherRecord(5)
                    End With




            End Select

            If intCount = 5 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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
                SetOtherRecordNull(4)
                SetOtherRecordNull(5)

                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)
                ClearEntity(5)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                    Case 3

                        strThirdLineNo1 = txtLineNo1.Text
                        strThirdLineNo2 = txtLineNo2.Text
                        strThirdLineNo3 = txtLineNo3.Text
                        strThirdLineNo4 = txtLineNo4.Text
                        strThirdLineNo5 = txtLineNo5.Text


                    Case 4

                        strFourthLineNo1 = txtLineNo1.Text
                        strFourthLineNo2 = txtLineNo2.Text
                        strFourthLineNo3 = txtLineNo3.Text
                        strFourthLineNo4 = txtLineNo4.Text
                        strFourthLineNo5 = txtLineNo5.Text

                    Case 5

                        strFifthLineNo1 = txtLineNo1.Text
                        strFifthLineNo2 = txtLineNo2.Text
                        strFifthLineNo3 = txtLineNo3.Text
                        strFifthLineNo4 = txtLineNo4.Text
                        strFifthLineNo5 = txtLineNo5.Text




                End Select

                If intCount = 5 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                        If intCount >= 3 Then
                            .ThirdLineNo1 = strThirdLineNo1
                            .ThirdLineNo2 = strThirdLineNo2
                            .ThirdLineNo3 = strThirdLineNo3
                            .ThirdLineNo4 = strThirdLineNo4
                            .ThirdLineNo5 = strThirdLineNo5

                            SetEntityForOtherRecord(3)
                        End If

                        If intCount >= 4 Then
                            .ForthLineNo1 = strFourthLineNo1
                            .ForthLineNo2 = strFourthLineNo2
                            .ForthLineNo3 = strFourthLineNo3
                            .ForthLineNo4 = strFourthLineNo4
                            .ForthLineNo5 = strFourthLineNo5

                            SetEntityForOtherRecord(4)
                        End If

                        If intCount >= 5 Then
                            .FifthLineNo1 = strFifthLineNo1
                            .FifthLineNo2 = strFifthLineNo2
                            .FifthLineNo3 = strFifthLineNo3
                            .FifthLineNo4 = strFifthLineNo4
                            .FifthLineNo5 = strFifthLineNo5

                            SetEntityForOtherRecord(5)
                        End If



                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                        intCount = 0
                        SetOtherRecordNull(1)
                        SetOtherRecordNull(2)
                        SetOtherRecordNull(3)
                        SetOtherRecordNull(4)
                        SetOtherRecordNull(5)

                        ClearEntity(1)
                        ClearEntity(2)
                        ClearEntity(3)
                        ClearEntity(4)
                        ClearEntity(5)

                    End If
                End If

            Next

        Next
    End Sub
#End Region

#Region " Insert 65 Stickers "

    Private Sub Insert65StrikersRecord()
        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strThirdLineNo1 = ""
                    strThirdLineNo2 = ""
                    strThirdLineNo3 = ""
                    strThirdLineNo4 = ""
                    strThirdLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ThirdLineNo1 = strThirdLineNo1
                        .ThirdLineNo2 = strThirdLineNo2
                        .ThirdLineNo3 = strThirdLineNo3
                        .ThirdLineNo4 = strThirdLineNo4
                        .ThirdLineNo5 = strThirdLineNo5

                        SetEntityForOtherRecord(3)
                    End With


                Case 4
                    strFourthLineNo1 = ""
                    strFourthLineNo2 = ""
                    strFourthLineNo3 = ""
                    strFourthLineNo4 = ""
                    strFourthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ForthLineNo1 = strFourthLineNo1
                        .ForthLineNo2 = strFourthLineNo2
                        .ForthLineNo3 = strFourthLineNo3
                        .ForthLineNo4 = strFourthLineNo4
                        .ForthLineNo5 = strFourthLineNo5

                        SetEntityForOtherRecord(4)
                    End With


                Case 5
                    strFifthLineNo1 = ""
                    strFifthLineNo2 = ""
                    strFifthLineNo3 = ""
                    strFifthLineNo4 = ""
                    strFifthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FifthLineNo1 = strFifthLineNo1
                        .FifthLineNo2 = strFifthLineNo2
                        .FifthLineNo3 = strFifthLineNo3
                        .FifthLineNo4 = strFifthLineNo4
                        .FifthLineNo5 = strFifthLineNo5

                        SetEntityForOtherRecord(5)
                    End With




            End Select

            If intCount = 5 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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
                SetOtherRecordNull(4)
                SetOtherRecordNull(5)

                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)
                ClearEntity(5)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                    Case 3

                        strThirdLineNo1 = txtLineNo1.Text
                        strThirdLineNo2 = txtLineNo2.Text
                        strThirdLineNo3 = txtLineNo3.Text
                        strThirdLineNo4 = txtLineNo4.Text
                        strThirdLineNo5 = txtLineNo5.Text


                    Case 4

                        strFourthLineNo1 = txtLineNo1.Text
                        strFourthLineNo2 = txtLineNo2.Text
                        strFourthLineNo3 = txtLineNo3.Text
                        strFourthLineNo4 = txtLineNo4.Text
                        strFourthLineNo5 = txtLineNo5.Text

                    Case 5

                        strFifthLineNo1 = txtLineNo1.Text
                        strFifthLineNo2 = txtLineNo2.Text
                        strFifthLineNo3 = txtLineNo3.Text
                        strFifthLineNo4 = txtLineNo4.Text
                        strFifthLineNo5 = txtLineNo5.Text




                End Select

                If intCount = 5 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                        If intCount >= 3 Then
                            .ThirdLineNo1 = strThirdLineNo1
                            .ThirdLineNo2 = strThirdLineNo2
                            .ThirdLineNo3 = strThirdLineNo3
                            .ThirdLineNo4 = strThirdLineNo4
                            .ThirdLineNo5 = strThirdLineNo5

                            SetEntityForOtherRecord(3)
                        End If

                        If intCount >= 4 Then
                            .ForthLineNo1 = strFourthLineNo1
                            .ForthLineNo2 = strFourthLineNo2
                            .ForthLineNo3 = strFourthLineNo3
                            .ForthLineNo4 = strFourthLineNo4
                            .ForthLineNo5 = strFourthLineNo5

                            SetEntityForOtherRecord(4)
                        End If

                        If intCount >= 5 Then
                            .FifthLineNo1 = strFifthLineNo1
                            .FifthLineNo2 = strFifthLineNo2
                            .FifthLineNo3 = strFifthLineNo3
                            .FifthLineNo4 = strFifthLineNo4
                            .FifthLineNo5 = strFifthLineNo5

                            SetEntityForOtherRecord(5)
                        End If



                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                        intCount = 0
                        SetOtherRecordNull(1)
                        SetOtherRecordNull(2)
                        SetOtherRecordNull(3)
                        SetOtherRecordNull(4)
                        SetOtherRecordNull(5)

                        ClearEntity(1)
                        ClearEntity(2)
                        ClearEntity(3)
                        ClearEntity(4)
                        ClearEntity(5)

                    End If
                End If

            Next

        Next
    End Sub
#End Region

#Region " Insert 40 Stickers "

    Private Sub Insert40StrikersRecord()
        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strThirdLineNo1 = ""
                    strThirdLineNo2 = ""
                    strThirdLineNo3 = ""
                    strThirdLineNo4 = ""
                    strThirdLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ThirdLineNo1 = strThirdLineNo1
                        .ThirdLineNo2 = strThirdLineNo2
                        .ThirdLineNo3 = strThirdLineNo3
                        .ThirdLineNo4 = strThirdLineNo4
                        .ThirdLineNo5 = strThirdLineNo5

                        SetEntityForOtherRecord(3)
                    End With


                Case 4
                    strFourthLineNo1 = ""
                    strFourthLineNo2 = ""
                    strFourthLineNo3 = ""
                    strFourthLineNo4 = ""
                    strFourthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ForthLineNo1 = strFourthLineNo1
                        .ForthLineNo2 = strFourthLineNo2
                        .ForthLineNo3 = strFourthLineNo3
                        .ForthLineNo4 = strFourthLineNo4
                        .ForthLineNo5 = strFourthLineNo5

                        SetEntityForOtherRecord(4)
                    End With


                Case 5
                    strFifthLineNo1 = ""
                    strFifthLineNo2 = ""
                    strFifthLineNo3 = ""
                    strFifthLineNo4 = ""
                    strFifthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FifthLineNo1 = strFifthLineNo1
                        .FifthLineNo2 = strFifthLineNo2
                        .FifthLineNo3 = strFifthLineNo3
                        .FifthLineNo4 = strFifthLineNo4
                        .FifthLineNo5 = strFifthLineNo5

                        SetEntityForOtherRecord(5)
                    End With




            End Select

            If intCount = 5 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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
                SetOtherRecordNull(4)
                SetOtherRecordNull(5)

                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)
                ClearEntity(5)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                    Case 3

                        strThirdLineNo1 = txtLineNo1.Text
                        strThirdLineNo2 = txtLineNo2.Text
                        strThirdLineNo3 = txtLineNo3.Text
                        strThirdLineNo4 = txtLineNo4.Text
                        strThirdLineNo5 = txtLineNo5.Text


                    Case 4

                        strFourthLineNo1 = txtLineNo1.Text
                        strFourthLineNo2 = txtLineNo2.Text
                        strFourthLineNo3 = txtLineNo3.Text
                        strFourthLineNo4 = txtLineNo4.Text
                        strFourthLineNo5 = txtLineNo5.Text

                    Case 5

                        strFifthLineNo1 = txtLineNo1.Text
                        strFifthLineNo2 = txtLineNo2.Text
                        strFifthLineNo3 = txtLineNo3.Text
                        strFifthLineNo4 = txtLineNo4.Text
                        strFifthLineNo5 = txtLineNo5.Text




                End Select

                If intCount = 5 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                        If intCount >= 3 Then
                            .ThirdLineNo1 = strThirdLineNo1
                            .ThirdLineNo2 = strThirdLineNo2
                            .ThirdLineNo3 = strThirdLineNo3
                            .ThirdLineNo4 = strThirdLineNo4
                            .ThirdLineNo5 = strThirdLineNo5

                            SetEntityForOtherRecord(3)
                        End If

                        If intCount >= 4 Then
                            .ForthLineNo1 = strFourthLineNo1
                            .ForthLineNo2 = strFourthLineNo2
                            .ForthLineNo3 = strFourthLineNo3
                            .ForthLineNo4 = strFourthLineNo4
                            .ForthLineNo5 = strFourthLineNo5

                            SetEntityForOtherRecord(4)
                        End If

                        If intCount >= 5 Then
                            .FifthLineNo1 = strFifthLineNo1
                            .FifthLineNo2 = strFifthLineNo2
                            .FifthLineNo3 = strFifthLineNo3
                            .FifthLineNo4 = strFifthLineNo4
                            .FifthLineNo5 = strFifthLineNo5

                            SetEntityForOtherRecord(5)
                        End If



                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                        intCount = 0
                        SetOtherRecordNull(1)
                        SetOtherRecordNull(2)
                        SetOtherRecordNull(3)
                        SetOtherRecordNull(4)
                        SetOtherRecordNull(5)

                        ClearEntity(1)
                        ClearEntity(2)
                        ClearEntity(3)
                        ClearEntity(4)
                        ClearEntity(5)

                    End If
                End If

            Next

        Next
    End Sub
#End Region

#Region " Insert 48 Stickers "

    Private Sub Insert48StrikersRecord()
        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strThirdLineNo1 = ""
                    strThirdLineNo2 = ""
                    strThirdLineNo3 = ""
                    strThirdLineNo4 = ""
                    strThirdLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ThirdLineNo1 = strThirdLineNo1
                        .ThirdLineNo2 = strThirdLineNo2
                        .ThirdLineNo3 = strThirdLineNo3
                        .ThirdLineNo4 = strThirdLineNo4
                        .ThirdLineNo5 = strThirdLineNo5

                        SetEntityForOtherRecord(3)
                    End With


                Case 4
                    strFourthLineNo1 = ""
                    strFourthLineNo2 = ""
                    strFourthLineNo3 = ""
                    strFourthLineNo4 = ""
                    strFourthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ForthLineNo1 = strFourthLineNo1
                        .ForthLineNo2 = strFourthLineNo2
                        .ForthLineNo3 = strFourthLineNo3
                        .ForthLineNo4 = strFourthLineNo4
                        .ForthLineNo5 = strFourthLineNo5

                        SetEntityForOtherRecord(4)
                    End With


            End Select

            If intCount = 4 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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
                SetOtherRecordNull(4)


                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                    Case 3

                        strThirdLineNo1 = txtLineNo1.Text
                        strThirdLineNo2 = txtLineNo2.Text
                        strThirdLineNo3 = txtLineNo3.Text
                        strThirdLineNo4 = txtLineNo4.Text
                        strThirdLineNo5 = txtLineNo5.Text


                    Case 4

                        strFourthLineNo1 = txtLineNo1.Text
                        strFourthLineNo2 = txtLineNo2.Text
                        strFourthLineNo3 = txtLineNo3.Text
                        strFourthLineNo4 = txtLineNo4.Text
                        strFourthLineNo5 = txtLineNo5.Text


                End Select

                If intCount = 4 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                        If intCount >= 3 Then
                            .ThirdLineNo1 = strThirdLineNo1
                            .ThirdLineNo2 = strThirdLineNo2
                            .ThirdLineNo3 = strThirdLineNo3
                            .ThirdLineNo4 = strThirdLineNo4
                            .ThirdLineNo5 = strThirdLineNo5

                            SetEntityForOtherRecord(3)
                        End If

                        If intCount >= 4 Then
                            .ForthLineNo1 = strFourthLineNo1
                            .ForthLineNo2 = strFourthLineNo2
                            .ForthLineNo3 = strFourthLineNo3
                            .ForthLineNo4 = strFourthLineNo4
                            .ForthLineNo5 = strFourthLineNo5

                            SetEntityForOtherRecord(4)
                        End If



                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    If intCount = 5 Or (intTotalCount = intTotalItemQuantity - 1) Then
                        intCount = 0
                        SetOtherRecordNull(1)
                        SetOtherRecordNull(2)
                        SetOtherRecordNull(3)
                        SetOtherRecordNull(4)


                        ClearEntity(1)
                        ClearEntity(2)
                        ClearEntity(3)
                        ClearEntity(4)


                    End If
                End If

            Next

        Next
    End Sub
#End Region

#Region " Insert 84 Stickers "

    Private Sub Insert84StrikersRecord()

        Dim objDBError As New DBError

        Dim intI As Integer
        Dim intLoop As Integer
        Dim intItemQuantity As Integer
        Dim intTotalItemQuantity As Integer
        Dim intCount As Integer
        Dim intTotalCount As Integer

        Dim btyBarCodePrintPosition As Byte = 0

        'START INSERT BLANK BARCODE RECORD

        intTotalItemQuantity = NumOfFreeLabel.Value

        For intLoop = 0 To CByte(NumOfFreeLabel.Value) - 1

            intCount += 1
            intTotalCount += 1

            Select Case intCount

                Case 1

                    strFirstLineNo1 = ""
                    strFirstLineNo2 = ""
                    strFirstLineNo3 = ""
                    strFirstLineNo4 = ""
                    strFirstLineNo5 = ""

                    With oPrintBarCodeEnt
                        .FirstLineNo1 = strFirstLineNo1
                        .FirstLineNo2 = strFirstLineNo2
                        .FirstLineNo3 = strFirstLineNo3
                        .FirstLineNo4 = strFirstLineNo4
                        .FirstLineNo5 = strFirstLineNo5

                        SetEntityForOtherRecord(1)
                    End With

                Case 2
                    strSecondLineNo1 = ""
                    strSecondLineNo2 = ""
                    strSecondLineNo3 = ""
                    strSecondLineNo4 = ""
                    strSecondLineNo5 = ""

                    With oPrintBarCodeEnt
                        .SecondLineNo1 = strSecondLineNo1
                        .SecondLineNo2 = strSecondLineNo2
                        .SecondLineNo3 = strSecondLineNo3
                        .SecondLineNo4 = strSecondLineNo4
                        .SecondLineNo5 = strSecondLineNo5

                        SetEntityForOtherRecord(2)
                    End With

                Case 3
                    strThirdLineNo1 = ""
                    strThirdLineNo2 = ""
                    strThirdLineNo3 = ""
                    strThirdLineNo4 = ""
                    strThirdLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ThirdLineNo1 = strThirdLineNo1
                        .ThirdLineNo2 = strThirdLineNo2
                        .ThirdLineNo3 = strThirdLineNo3
                        .ThirdLineNo4 = strThirdLineNo4
                        .ThirdLineNo5 = strThirdLineNo5

                        SetEntityForOtherRecord(3)
                    End With


                Case 4
                    strFourthLineNo1 = ""
                    strFourthLineNo2 = ""
                    strFourthLineNo3 = ""
                    strFourthLineNo4 = ""
                    strFourthLineNo5 = ""

                    With oPrintBarCodeEnt
                        .ForthLineNo1 = strFourthLineNo1
                        .ForthLineNo2 = strFourthLineNo2
                        .ForthLineNo3 = strFourthLineNo3
                        .ForthLineNo4 = strFourthLineNo4
                        .ForthLineNo5 = strFourthLineNo5

                        SetEntityForOtherRecord(4)
                    End With


            End Select

            If intCount = 4 Then

                objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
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
                SetOtherRecordNull(4)


                ClearEntity(1)
                ClearEntity(2)
                ClearEntity(3)
                ClearEntity(4)


                btyBarCodePrintPosition = 0
            Else

                'btyBarCodePrintPosition = intTotalCount
                btyBarCodePrintPosition = intCount

            End If

        Next

        intCount = btyBarCodePrintPosition
        intTotalItemQuantity = 0
        intTotalCount = 0
        'END INSERT BLANK BARCODE

        intTotalItemQuantity = numOfTotalLabel.Value

        For intI = 0 To intTotalItemQuantity

            intItemQuantity = 1

            For intLoop = btyBarCodePrintPosition To intItemQuantity + btyBarCodePrintPosition - 1

                intCount += 1
                intTotalCount += 1

                Select Case intCount

                    Case 1

                        strFirstLineNo1 = txtLineNo1.Text
                        strFirstLineNo2 = txtLineNo2.Text
                        strFirstLineNo3 = txtLineNo3.Text
                        strFirstLineNo4 = txtLineNo4.Text
                        strFirstLineNo5 = txtLineNo5.Text

                    Case 2

                        strSecondLineNo1 = txtLineNo1.Text
                        strSecondLineNo2 = txtLineNo2.Text
                        strSecondLineNo3 = txtLineNo3.Text
                        strSecondLineNo4 = txtLineNo4.Text
                        strSecondLineNo5 = txtLineNo5.Text

                    Case 3

                        strThirdLineNo1 = txtLineNo1.Text
                        strThirdLineNo2 = txtLineNo2.Text
                        strThirdLineNo3 = txtLineNo3.Text
                        strThirdLineNo4 = txtLineNo4.Text
                        strThirdLineNo5 = txtLineNo5.Text


                    Case 4

                        strFourthLineNo1 = txtLineNo1.Text
                        strFourthLineNo2 = txtLineNo2.Text
                        strFourthLineNo3 = txtLineNo3.Text
                        strFourthLineNo4 = txtLineNo4.Text
                        strFourthLineNo5 = txtLineNo5.Text


                End Select

                If intCount = 4 Or (intTotalCount = intTotalItemQuantity) Then

                    With oPrintBarCodeEnt

                        If intCount >= 1 Then
                            .FirstLineNo1 = strFirstLineNo1
                            .FirstLineNo2 = strFirstLineNo2
                            .FirstLineNo3 = strFirstLineNo3
                            .FirstLineNo4 = strFirstLineNo4
                            .FirstLineNo5 = strFirstLineNo5
                        End If

                        If intCount >= 2 Then
                            .SecondLineNo1 = strSecondLineNo1
                            .SecondLineNo2 = strSecondLineNo2
                            .SecondLineNo3 = strSecondLineNo3
                            .SecondLineNo4 = strSecondLineNo4
                            .SecondLineNo5 = strSecondLineNo5

                            SetEntityForOtherRecord(2)
                        End If

                        If intCount >= 3 Then
                            .ThirdLineNo1 = strThirdLineNo1
                            .ThirdLineNo2 = strThirdLineNo2
                            .ThirdLineNo3 = strThirdLineNo3
                            .ThirdLineNo4 = strThirdLineNo4
                            .ThirdLineNo5 = strThirdLineNo5

                            SetEntityForOtherRecord(3)
                        End If

                        If intCount >= 4 Then
                            .ForthLineNo1 = strFourthLineNo1
                            .ForthLineNo2 = strFourthLineNo2
                            .ForthLineNo3 = strFourthLineNo3
                            .ForthLineNo4 = strFourthLineNo4
                            .ForthLineNo5 = strFourthLineNo5

                            SetEntityForOtherRecord(4)
                        End If



                    End With

                    objDBError = oPrintBarCodeData.InsertManualLabelRecord(oPrintBarCodeEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("Add new record has failed" & vbNewLine & _
                                        "ErrorCode: " & objDBError.ErrorCode & vbNewLine & _
                                        "ErrorDesc: " & objDBError.ErrorDesc, "Print Barcode", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If intCount = 4 Or (intTotalCount = intTotalItemQuantity - 1) Then
                        intCount = 0
                        SetOtherRecordNull(1)
                        SetOtherRecordNull(2)
                        SetOtherRecordNull(3)
                        SetOtherRecordNull(4)


                        ClearEntity(1)
                        ClearEntity(2)
                        ClearEntity(3)
                        ClearEntity(4)


                    End If
                End If

            Next

        Next

    End Sub
#End Region

#Region " Set Other Detail Blanck For Print "

    Private Sub ClearEntity(ByVal intCount As Integer)

        Select Case intCount
            Case 1

                strFirstLineNo1 = String.Empty
                strFirstLineNo2 = String.Empty
                strFirstLineNo3 = String.Empty
                strFirstLineNo4 = String.Empty
                strFirstLineNo5 = String.Empty

            Case 2
                strSecondLineNo1 = String.Empty
                strSecondLineNo2 = String.Empty
                strSecondLineNo3 = String.Empty
                strSecondLineNo4 = String.Empty
                strSecondLineNo5 = String.Empty
            Case 3
                strThirdLineNo1 = String.Empty
                strThirdLineNo2 = String.Empty
                strThirdLineNo3 = String.Empty
                strThirdLineNo4 = String.Empty
                strThirdLineNo5 = String.Empty

            Case 4
                strFourthLineNo1 = String.Empty
                strFourthLineNo2 = String.Empty
                strFourthLineNo3 = String.Empty
                strFourthLineNo4 = String.Empty
                strFourthLineNo5 = String.Empty

            Case 5
                strFifthLineNo1 = String.Empty
                strFifthLineNo2 = String.Empty
                strFifthLineNo3 = String.Empty
                strFifthLineNo4 = String.Empty
                strFifthLineNo5 = String.Empty
        End Select


    End Sub

    Private Sub SetOtherRecordNull(ByVal btyPassCode As Byte)

        Select Case btyPassCode
            Case 1

                strSecondLineNo1 = String.Empty
                strSecondLineNo2 = String.Empty
                strSecondLineNo3 = String.Empty
                strSecondLineNo4 = String.Empty
                strSecondLineNo5 = String.Empty
                '************
                strThirdLineNo1 = String.Empty
                strThirdLineNo2 = String.Empty
                strThirdLineNo3 = String.Empty
                strThirdLineNo4 = String.Empty
                strThirdLineNo5 = String.Empty

                strFourthLineNo1 = String.Empty
                strFourthLineNo2 = String.Empty
                strFourthLineNo3 = String.Empty
                strFourthLineNo4 = String.Empty
                strFourthLineNo5 = String.Empty

                strFifthLineNo1 = String.Empty
                strFifthLineNo2 = String.Empty
                strFifthLineNo3 = String.Empty
                strFifthLineNo4 = String.Empty
                strFifthLineNo5 = String.Empty


            Case 2

                strThirdLineNo1 = String.Empty
                strThirdLineNo2 = String.Empty
                strThirdLineNo3 = String.Empty
                strThirdLineNo4 = String.Empty
                strThirdLineNo5 = String.Empty

                strFourthLineNo1 = String.Empty
                strFourthLineNo2 = String.Empty
                strFourthLineNo3 = String.Empty
                strFourthLineNo4 = String.Empty
                strFourthLineNo5 = String.Empty

                strFifthLineNo1 = String.Empty
                strFifthLineNo2 = String.Empty
                strFifthLineNo3 = String.Empty
                strFifthLineNo4 = String.Empty
                strFifthLineNo5 = String.Empty

            Case 3

                strFourthLineNo1 = String.Empty
                strFourthLineNo2 = String.Empty
                strFourthLineNo3 = String.Empty
                strFourthLineNo4 = String.Empty
                strFourthLineNo5 = String.Empty

                strFifthLineNo1 = String.Empty
                strFifthLineNo2 = String.Empty
                strFifthLineNo3 = String.Empty
                strFifthLineNo4 = String.Empty
                strFifthLineNo5 = String.Empty

            Case 4

                strFifthLineNo1 = String.Empty
                strFifthLineNo2 = String.Empty
                strFifthLineNo3 = String.Empty
                strFifthLineNo4 = String.Empty
                strFifthLineNo5 = String.Empty

        End Select

    End Sub

    Private Sub SetEntityForOtherRecord(ByVal btyPassCode As Byte)
        With oPrintBarCodeEnt
            Select Case btyPassCode
                Case 1

                    .SecondLineNo1 = String.Empty
                    .SecondLineNo2 = String.Empty
                    .SecondLineNo3 = String.Empty
                    .SecondLineNo4 = String.Empty
                    .SecondLineNo5 = String.Empty

                    .ThirdLineNo1 = String.Empty
                    .ThirdLineNo2 = String.Empty
                    .ThirdLineNo3 = String.Empty
                    .ThirdLineNo4 = String.Empty
                    .ThirdLineNo5 = String.Empty

                    .ForthLineNo1 = String.Empty
                    .ForthLineNo2 = String.Empty
                    .ForthLineNo3 = String.Empty
                    .ForthLineNo4 = String.Empty
                    .ForthLineNo5 = String.Empty

                    .FifthLineNo1 = String.Empty
                    .FifthLineNo2 = String.Empty
                    .FifthLineNo3 = String.Empty
                    .FifthLineNo4 = String.Empty
                    .FifthLineNo5 = String.Empty

                Case 2


                    .ThirdLineNo1 = String.Empty
                    .ThirdLineNo2 = String.Empty
                    .ThirdLineNo3 = String.Empty
                    .ThirdLineNo4 = String.Empty
                    .ThirdLineNo5 = String.Empty

                    .ForthLineNo1 = String.Empty
                    .ForthLineNo2 = String.Empty
                    .ForthLineNo3 = String.Empty
                    .ForthLineNo4 = String.Empty
                    .ForthLineNo5 = String.Empty

                    .FifthLineNo1 = String.Empty
                    .FifthLineNo2 = String.Empty
                    .FifthLineNo3 = String.Empty
                    .FifthLineNo4 = String.Empty
                    .FifthLineNo5 = String.Empty

                Case 3

                    .ForthLineNo1 = String.Empty
                    .ForthLineNo2 = String.Empty
                    .ForthLineNo3 = String.Empty
                    .ForthLineNo4 = String.Empty
                    .ForthLineNo5 = String.Empty

                    .FifthLineNo1 = String.Empty
                    .FifthLineNo2 = String.Empty
                    .FifthLineNo3 = String.Empty
                    .FifthLineNo4 = String.Empty
                    .FifthLineNo5 = String.Empty

                Case 4

                    .FifthLineNo1 = String.Empty
                    .FifthLineNo2 = String.Empty
                    .FifthLineNo3 = String.Empty
                    .FifthLineNo4 = String.Empty
                    .FifthLineNo5 = String.Empty

            End Select
        End With
    End Sub

#End Region

End Class