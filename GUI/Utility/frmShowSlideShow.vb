
#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic

#End Region

Public Class frmShowSlideShow

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oSlideShowItemsData As New Business.SlideShowItem
    Dim oSlideShowItemsEnt As New Entities.SlideShowItems

    Dim dtbSlideShowItems As DataTable
    Dim intCount As Integer
    Dim bolFirst As Boolean = True

#End Region

#Region " Form_Load "

    'Private Sub frmShowSlideShow_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
    '    If e.KeyCode = Keys.Escape Then
    '        Me.Close()
    '        Me.Dispose()
    '    End If
    'End Sub



    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            dtbSlideShowItems = oSlideShowItemsData.SelectAllRecord()

            tmSlideTiming.Start()
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub
#End Region

    Private Sub tmSlideTiming_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles tmSlideTiming.Tick
        If bolFirst Then
            Using ms As New IO.MemoryStream(CType(dtbSlideShowItems.Rows(0)("ItemImage"), Byte()))
                Dim img As System.Drawing.Bitmap = System.Drawing.Bitmap.FromStream(ms)
                picSlideShow.BackgroundImage = img
                picSlideShow.BackgroundImageLayout = ImageLayout.Stretch
            End Using
            lblItemName.Text = dtbSlideShowItems.Rows(0)("Name")
            lblMRP.Text = "Rs. : " & Format(CDbl(dtbSlideShowItems.Rows(0)("TagPrice")), "#0.00")
            lblSize.Text = IIf(dtbSlideShowItems.Rows(0)("SizeName") <> "", "Size : " & dtbSlideShowItems.Rows(0)("SizeName"), "")

            intCount = 1
            bolFirst = False

        Else

            Using ms As New IO.MemoryStream(CType(dtbSlideShowItems.Rows(intCount)("ItemImage"), Byte()))
                Dim img As System.Drawing.Bitmap = System.Drawing.Bitmap.FromStream(ms)
                picSlideShow.BackgroundImage = img
                picSlideShow.BackgroundImageLayout = ImageLayout.Stretch
            End Using
            lblItemName.Text = dtbSlideShowItems.Rows(intCount)("Name")
            lblMRP.Text = "Rs. : " & Format(CDbl(dtbSlideShowItems.Rows(intCount)("TagPrice")), "#0.00")
            lblSize.Text = IIf(dtbSlideShowItems.Rows(intCount)("SizeName") <> "", "Size : " & dtbSlideShowItems.Rows(intCount)("SizeName"), "")

            If intCount = dtbSlideShowItems.Rows.Count - 1 Then
                bolFirst = True
                intCount = 0
            Else
                intCount += 1
            End If
            
        End If


    End Sub
End Class