
#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic
Imports System.Threading

#End Region

Public Class frmSlideShowItems

    Inherits frmParent

#Region " Constants For Item Grid "

    Const GRID_COLUMN_TAG_ITEM_CODE As Byte = 0
    Const GRID_COLUMN_TAG_ITEM_NAME As Byte = 1
    Const GRID_COLUMN_TAG_ITEM_CATEGORY As Byte = 2
    Const GRID_COLUMN_TAG_ITEM_BRAND As Byte = 3
    Const GRID_COLUMN_TAG_ITEM_STYLE As Byte = 4
    Const GRID_COLUMN_TAG_ITEM_PATTERN As Byte = 5
    Const GRID_COLUMN_TAG_ITEM_SIZE As Byte = 6
    Const GRID_COLUMN_TAG_ITEM_COLOR As Byte = 7
    Const GRID_COLUMN_TAG_ITEM_DESIGNNO As Byte = 8
    Const GRID_COLUMN_TAG_ITEM_IMAGE As Byte = 9
    Const GRID_COLUMN_TAG_ITEM_SELECT As Byte = 10

#End Region

#Region " Private Properties & Methods "

    Dim OTagItemData As New Business.TagItem
    Dim oTagItemEnt As New Entities.TagItem

    Dim oSlideShowItemsData As New Business.SlideShowItem
    Dim oSlideShowItemsEnt As New Entities.SlideShowItems

    Dim dtbTagItem As DataTable

    Dim myDataView As DataView
    Dim pb1 As New PictureBox

#End Region

#Region " Form_Load "

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            Call LoadDataInItemGrid()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub LoadDataInItemGrid()
        Try

        
            dtbTagItem = OTagItemData.SelectAllRecordsWithImage()

            myDataView = New DataView(dtbTagItem)
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_CODE).DataPropertyName = dtbTagItem.Columns("Code").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_NAME).DataPropertyName = dtbTagItem.Columns("Name").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_CATEGORY).DataPropertyName = dtbTagItem.Columns("ItemCategoryName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_BRAND).DataPropertyName = dtbTagItem.Columns("BrandName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_STYLE).DataPropertyName = dtbTagItem.Columns("StyleName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_PATTERN).DataPropertyName = dtbTagItem.Columns("PatternName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_SIZE).DataPropertyName = dtbTagItem.Columns("SizeName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_COLOR).DataPropertyName = dtbTagItem.Columns("ColorName").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_COLOR).DataPropertyName = dtbTagItem.Columns("DesignNo").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_IMAGE).DataPropertyName = dtbTagItem.Columns("ItemImage").ToString
            dgSearch.Columns(GRID_COLUMN_TAG_ITEM_SELECT).DataPropertyName = dtbTagItem.Columns("SelectItem").ToString

            dgSearch.DataSource = myDataView

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btnViewSlideShow_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If dgSearch.RowCount > 0 Then

            Dim crux As New Form

            crux.WindowState = FormWindowState.Maximized
            crux.Size = New System.Drawing.Size(20, 20)
            crux.MaximizeBox = False
            crux.MinimizeBox = False
            crux.BackColor = System.Drawing.Color.Black
            crux.Text = "Rudra softech"
            pb1.Dock = DockStyle.Fill
            pb1.BackColor = System.Drawing.Color.Black
            pb1.Size = New System.Drawing.Size(30, 30)
            pb1.SizeMode = PictureBoxSizeMode.StretchImage
            pb1.BorderStyle = BorderStyle.Fixed3D
            crux.Controls.Add(pb1)
            crux.Show()
            Me.Hide()
            Dim cbz As New Thread(AddressOf shows)
            cbz.Start()
        End If

    End Sub

    Private Sub shows()

        Dim i As Integer

        For i = 0 To dgSearch.RowCount - 1

            'oTagItemEnt = OTagItemData.SelectSingleRecord(dgSearch.Item(GRID_COLUMN_TAG_ITEM_CODE, i).Value)

            'Using ms As New IO.MemoryStream(CType(oTagItemEnt.ItemImage, Byte()))
            '    Dim img As System.Drawing.Bitmap = System.Drawing.Bitmap.FromStream(ms)
            '    pb1.BackgroundImage = img
            '    pb1.BackgroundImageLayout = ImageLayout.Stretch
            'End Using

            'Thread.Sleep(3000)
            
        Next

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim intI As Integer
        Dim objDBError As New Business.DBError
        Try

            objDBError = oSlideShowItemsData.DeleteRecord(0)
            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            For intI = 0 To dgSearch.RowCount - 1
                If dgSearch.Item(GRID_COLUMN_TAG_ITEM_SELECT, intI).Value Then
                    With oSlideShowItemsEnt
                        .TagItemCode = dgSearch.Item(GRID_COLUMN_TAG_ITEM_CODE, intI).Value
                        .UserCode = ObjInfoCtl.UserCode
                    End With

                    objDBError = oSlideShowItemsData.InsertRecord(oSlideShowItemsEnt)
                    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                        MessageBox.Show("ErrorDesc: " & objDBError.ErrorDesc, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If
            Next

            Call MsgBox("Records Updates Successfully...!")
            Me.Close()
            Me.Dispose()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub
End Class