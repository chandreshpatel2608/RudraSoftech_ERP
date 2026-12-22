Imports System.Runtime.InteropServices

Public Class frmStockImageUpdates

#Region " Private Properties & Variables "


    Dim btyEntryType As Byte
    Dim intSelectedItemCode As Integer
    Dim dtbStock As DataTable
    Dim myDataView As DataView

    Const WM_CAP As Short = &H400S

    Const WM_CAP_DRIVER_CONNECT As Integer = WM_CAP + 10
    Const WM_CAP_DRIVER_DISCONNECT As Integer = WM_CAP + 11
    Const WM_CAP_EDIT_COPY As Integer = WM_CAP + 30

    Const WM_CAP_SET_PREVIEW As Integer = WM_CAP + 50
    Const WM_CAP_SET_PREVIEWRATE As Integer = WM_CAP + 52
    Const WM_CAP_SET_SCALE As Integer = WM_CAP + 53
    Const WS_CHILD As Integer = &H40000000
    Const WS_VISIBLE As Integer = &H10000000
    Const SWP_NOMOVE As Short = &H2S
    Const SWP_NOSIZE As Short = 1
    Const SWP_NOZORDER As Short = &H4S
    Const HWND_BOTTOM As Short = 1

    Dim iDevice As Integer = 0 ' Current device ID
    Dim hHwnd As Integer ' Handle to preview window

    Declare Function SendMessage Lib "user32" Alias "SendMessageA" _
        (ByVal hwnd As Integer, ByVal wMsg As Integer, ByVal wParam As Integer, _
        <MarshalAs(UnmanagedType.AsAny)> ByVal lParam As Object) As Integer

    Declare Function SetWindowPos Lib "user32" Alias "SetWindowPos" (ByVal hwnd As Integer, _
        ByVal hWndInsertAfter As Integer, ByVal x As Integer, ByVal y As Integer, _
        ByVal cx As Integer, ByVal cy As Integer, ByVal wFlags As Integer) As Integer

    Declare Function DestroyWindow Lib "user32" (ByVal hndw As Integer) As Boolean

    Declare Function capCreateCaptureWindowA Lib "avicap32.dll" _
        (ByVal lpszWindowName As String, ByVal dwStyle As Integer, _
        ByVal x As Integer, ByVal y As Integer, ByVal nWidth As Integer, _
        ByVal nHeight As Short, ByVal hWndParent As Integer, _
        ByVal nID As Integer) As Integer

    Declare Function capGetDriverDescriptionA Lib "avicap32.dll" (ByVal wDriver As Short, _
        ByVal lpszName As String, ByVal cbName As Integer, ByVal lpszVer As String, _
        ByVal cbVer As Integer) As Boolean

    Dim strImageName As String = String.Empty

#End Region

#Region " Constants For Item Grid "

    Private Const Cons_Grid_TagItem_Code As Byte = 0
    Private Const Cons_Grid_TagItem_BarCode As Byte = 1
    Private Const Cons_Grid_TagItem_ItemCategory As Byte = 2
    Private Const Cons_Grid_TagItem_ItemName As Byte = 3
    Private Const Cons_Grid_TagItem_Brand As Byte = 4
    Private Const Cons_Grid_TagItem_ReferenceNo As Byte = 5
    Private Const Cons_Grid_TagItem_Size As Byte = 6
    Private Const Cons_Grid_TagItem_Color As Byte = 7
    Private Const Cons_Grid_TagItem_Stock As Byte = 8
    Private Const Cons_Grid_TagItem_SellRate As Byte = 9
    Private Const Cons_Grid_TagItem_TakePhoto As Byte = 10

#End Region

#Region " Form Load Event "

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            btyEntryType = CONST_ENTRYTYPE_LEGAL
            SetEntryType(btyEntryType)

            'LoadDeviceList()
            btnTakePhoto.Enabled = True

            picImage.SizeMode = PictureBoxSizeMode.StretchImage

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#End Region

#Region " Set Entry Type "

    Private Sub SetEntryType(ByVal btyPassEntryType As Byte)

        If btyPassEntryType = CONST_ENTRYTYPE_LEGAL Then
            Me.BackColor = Drawing.Color.LightGray
            Me.Panel1.BackColor = Drawing.Color.LightGray

            btyEntryType = btyPassEntryType
        Else
            Me.BackColor = Drawing.Color.RosyBrown
            Me.Panel1.BackColor = Drawing.Color.RosyBrown

            btyEntryType = btyPassEntryType
        End If

        Call LoadItemData()

    End Sub

#End Region

#Region " Load Item Data "
    Private Sub LoadItemData()
        Dim strSql As String
        Dim oGetData As New Business.GetRecordSet
        Dim intColCount As Integer

        Try

            strSql = "SELECT  mstTagItem.Code, " & _
                     "        mstTagItem.BarCode, " & _
                     "        ISNULL(mstItemCategory.Name,'') As ItemCategoryName, " & _
                     "        mstTagItem.Name As ItemName, " & _
                     "        ISNULL(mstBrand.Name,'') As BrandName, " & _
                     "        ISNULL(mstTagItem.ReferenceNo,'') As ReferenceNo, " & _
                     "        ISNULL(mstSize.Name,'') As SizeName, " & _
                     "        ISNULL(mstColor.Name,'') As ColorName, " & _
                     "        mstTagItem.CurrentStock As Stock, " & _
                     "        mstTagItem.SellRate, " & _
                     "        0 As Photo " & _
                     "FROM    mstTagItem " & _
                     "        LEFT JOIN mstItem On mstTagItem.ItemCode = mstItem.Code " & _
                     "        LEFT JOIN mstItemCategory ON mstItem.ItemCategoryCode = mstItemCategory.Code " & _
                     "        LEFT JOIN mstBrand ON mstItem.BrandCode = mstBrand.Code " & _
                     "        LEFT JOIN mstStyle ON mstItem.StyleCode = mstStyle.Code " & _
                     "        LEFT JOIN mstPattern ON mstItem.PatternCode = mstPattern.Code " & _
                     "        LEFT JOIN mstSize ON mstTagItem.SizeCode = mstSize.Code " & _
                     "        LEFT JOIN mstColor ON mstTagItem.ColorCode = mstColor.Code " & _
                     "WHERE   mstTagItem.CurrentStock > 0 AND " & _
                     "        mstTagItem.IsDeleted = " & CONST_NO

            If btyEntryType = CONST_ENTRYTYPE_LEGAL Then
                strSql = strSql & " And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_LEGAL
            Else
                strSql = strSql & " And mstTagItem.StockEntryType = " & CONST_ENTRYTYPE_ILLEGAL
            End If

            strSql = strSql & " ORDER BY mstTagItem.BarCode"


            dtbStock = oGetData.OpenRecordSet(strSql)

            myDataView = New DataView(dtbStock)
            For Each column As DataColumn In dtbStock.Columns
                dgStock.Columns(intColCount).DataPropertyName = dtbStock.Columns(intColCount).ToString
                intColCount += 1
            Next

            Call FilterGrid()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region " Load Device List "

    Private Sub LoadDeviceList()

        Dim strName As String = Space(100)
        Dim strVer As String = Space(100)
        Dim bReturn As Boolean
        Dim x As Integer = 0
        Do
            bReturn = capGetDriverDescriptionA(x, strName, 100, strVer, 100)
            If bReturn Then cmbDevice.Items.Add(strName.Trim)
            x += 1

        Loop Until bReturn = False

      

    End Sub

#End Region

#Region " Button Take Photo Click "

    Private Sub btnTakePhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTakePhoto.Click
        'grpCamera.Visible = True

        'iDevice = cmbDevice.SelectedIndex
        'OpenPreviewWindow()

        dlgOpenFile.Filter = "Image Files|*.jpg"

        dlgOpenFile.InitialDirectory = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

        dlgOpenFile.FileName = ""


        If dlgOpenFile.ShowDialog() = Windows.Forms.DialogResult.OK Then
            picImage.BackgroundImage = Image.FromFile(dlgOpenFile.FileName)
            picImage.BackgroundImageLayout = ImageLayout.Stretch
            strImageName = dlgOpenFile.SafeFileName
        Else
            picImage.BackgroundImage = Nothing
            strImageName = ""
        End If

    End Sub

#End Region

#Region " Open Previce Window "

    Private Sub OpenPreviewWindow()

        Try

        
            Dim iHeight As Integer = picImage.Height
            Dim iWidth As Integer = picImage.Width

            '
            ' Open Preview window in picturebox
            '
            hHwnd = capCreateCaptureWindowA(iDevice, WS_VISIBLE Or WS_CHILD, 0, 0, 640, _
                480, picImage.Handle.ToInt32, 0)

            '
            ' Connect to device
            '
            If SendMessage(hHwnd, WM_CAP_DRIVER_CONNECT, iDevice, 0) Then
                '
                'Set the preview scale
                '
                SendMessage(hHwnd, WM_CAP_SET_SCALE, True, 0)

                '
                'Set the preview rate in milliseconds
                '
                SendMessage(hHwnd, WM_CAP_SET_PREVIEWRATE, 66, 0)

                '
                'Start previewing the image from the camera
                '
                SendMessage(hHwnd, WM_CAP_SET_PREVIEW, True, 0)

                '
                ' Resize window to fit in picturebox
                '
                SetWindowPos(hHwnd, HWND_BOTTOM, 0, 0, picImage.Width, picImage.Height, _
                        SWP_NOMOVE Or SWP_NOZORDER)


                
                btnSavePhoto.Enabled = True
                btnTakePhoto.Enabled = False
            Else
                '
                ' Error connecting to device close window
                ' 
                
                DestroyWindow(hHwnd)

                btnSavePhoto.Enabled = False
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Close Preview Windows "

    Private Sub ClosePreviewWindow()
        '
        ' Disconnect from device
        '
        SendMessage(hHwnd, WM_CAP_DRIVER_DISCONNECT, iDevice, 0)

        '
        ' close window
        '

        DestroyWindow(hHwnd)
    End Sub
#End Region

#Region " Save Photo "

    Private Sub btnSavePhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSavePhoto.Click
        Dim oTagItemEnt As New Entities.TagItem
        Dim oTagItemData As New Business.TagItem
        Dim objDBError As New Business.DBError

        Try

            For intLoop As Integer = 0 To dgStock.RowCount - 1
                If Not IsDBNull(dgStock.Item(Cons_Grid_TagItem_TakePhoto, intLoop).Value) Then
                    If dgStock.Item(Cons_Grid_TagItem_TakePhoto, intLoop).Value Then
                        oTagItemEnt = oTagItemData.SelectSingleRecord(CInt(dgStock.Item(Cons_Grid_TagItem_Code, intLoop).Value))
                        If oTagItemEnt IsNot Nothing Then
                            oTagItemEnt.ImageName = strImageName
                            objDBError = oTagItemData.UpdateRecord(oTagItemEnt)
                        End If

                    End If
                End If
            Next

            Call MsgBox("Image Saved Successfully...!")

            Me.Close()
            Me.Dispose()
            'Dim data As IDataObject
            'Dim bmap As Image

            ''
            '' Copy image to clipboard
            ''
            'SendMessage(hHwnd, WM_CAP_EDIT_COPY, 0, 0)

            ''
            '' Get image from clipboard and convert it to a bitmap
            ''
            'data = Clipboard.GetDataObject()
            'If data.GetDataPresent(GetType(System.Drawing.Bitmap)) Then
            '    bmap = CType(data.GetData(GetType(System.Drawing.Bitmap)), Image)
            '    picImage.Image = bmap
            '    ClosePreviewWindow()
            '    btnSavePhoto.Enabled = False
            '    btnTakePhoto.Enabled = True
            '    'Application.start

            '    'End If

            'End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Form Close "

    Private Sub Frm_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        ClosePreviewWindow()
    End Sub

#End Region

#Region " Filter Grid "

    Private Sub FilterGrid()
        Dim strFilter As New System.Text.StringBuilder

        Try

            If txtBarCode.Text <> "" Then
                strFilter.Append(" AND BarCode Like '%" & txtBarCode.Text & "%'")
            End If

            If txtItemCategory.Text <> "" Then
                strFilter.Append(" AND ItemCategoryName Like '%" & txtItemCategory.Text & "%'")
            End If

            If txtItemName.Text <> "" Then
                strFilter.Append(" AND ItemName Like '%" & txtItemName.Text & "%'")
            End If

            If txtBrand.Text <> "" Then
                strFilter.Append(" AND BrandName Like '%" & txtBrand.Text & "%'")
            End If

            If txtReferenceNo.Text <> "" Then
                strFilter.Append(" AND ReferenceNo Like '%" & txtReferenceNo.Text & "%'")
            End If

            If txtSize.Text <> "" Then
                strFilter.Append(" AND SizeName Like '%" & txtSize.Text & "%'")
            End If

            If txtColor.Text <> "" Then
                strFilter.Append(" AND ColorName Like '%" & txtColor.Text & "%'")
            End If


          

            If strFilter.Length > 5 Then
                strFilter.Remove(0, 4)
            End If

            myDataView.RowFilter = strFilter.ToString
            dgStock.DataSource = myDataView

            If dtbStock.Rows.Count > 0 Then
                dgStock.Rows(0).Selected = False
            End If


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Stock Grid Cell Click "

#End Region

#Region " Exit Camera "

    Private Sub btnExitCamera_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExitCamera.Click
        Try
            ClosePreviewWindow()
            grpCamera.Visible = False
            grpCamera.SendToBack()
        Catch ex As Exception

        End Try
    End Sub

#End Region

    Private Sub btnPhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPhoto.Click
        grpCamera.Visible = True
        grpCamera.BringToFront()
    End Sub

End Class