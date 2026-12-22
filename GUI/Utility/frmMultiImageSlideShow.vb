Imports System
Imports System.Drawing
Imports System.Collections
Imports System.ComponentModel
Imports System.Data
Imports System.IO

Public Class frmMultiImageSlideShow
    Dim strImagePath As String
    Dim folderFile() As String = Nothing
    Dim selected As Integer = 0
    Dim beginStart As Integer = 0
    Dim endStart As Integer = 0


    Private Sub frmMultiImageSlideShow_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            strImagePath = Application.StartupPath & "\" & ObjInfoCtl.StockImagePath

            Dim part1() As String = Nothing
            Dim part2() As String = Nothing
            Dim part3() As String = Nothing

            part1 = Directory.GetFiles(strImagePath, "*.jpg")
            part2 = Directory.GetFiles(strImagePath, "*.jpeg")
            part3 = Directory.GetFiles(strImagePath, "*.bmp")

            folderFile = New String(((part1.Length _
                        + (part2.Length + part3.Length))) - 1) {}
            Array.Copy(part1, 0, folderFile, 0, part1.Length)
            Array.Copy(part2, 0, folderFile, part1.Length, part2.Length)
            Array.Copy(part3, 0, folderFile, (part1.Length + part2.Length), part3.Length)
            selected = 0
            beginStart = 0
            endStart = folderFile.Length

            showImagePictureBox1(folderFile(selected))
            showImagePictureBox2(folderFile(selected))
            showImagePictureBox3(folderFile(selected))
        Catch ex As Exception

        End Try
    End Sub

#Region " Picture Box 1"

    Private Sub showImagePictureBox1(ByVal path As String)
        Dim imgtemp As Image = Image.FromFile(path)

        picBox1.BackgroundImage = imgtemp
        picBox1.BackgroundImageLayout = ImageLayout.Tile

    End Sub

    Private Sub prevImagePicture1()
        If (selected = 0) Then
            selected = (folderFile.Length - 1)
            showImagePictureBox1(folderFile(selected))
        Else
            selected = (selected - 1)
            showImagePictureBox1(folderFile(selected))
        End If
    End Sub

    Private Sub nextImagePicture1()
        If (selected _
                    = (folderFile.Length - 1)) Then
            selected = 0
            showImagePictureBox1(folderFile(selected))
        Else
            selected = (selected + 1)
            showImagePictureBox1(folderFile(selected))
        End If
    End Sub

    Private Sub btnPic1Back_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPic1Back.Click
        prevImagePicture1()
    End Sub

    Private Sub btnPic1Next_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPic1Next.Click
        nextImagePicture1()
    End Sub

#End Region

#Region " Picture Box 2"

    Private Sub showImagePictureBox2(ByVal path As String)
        Dim imgtemp As Image = Image.FromFile(path)

        PicBox2.BackgroundImage = imgtemp
        PicBox2.BackgroundImageLayout = ImageLayout.Tile

    End Sub

    Private Sub prevImagePicture2()
        If (selected = 0) Then
            selected = (folderFile.Length - 1)
            showImagePictureBox2(folderFile(selected))
        Else
            selected = (selected - 1)
            showImagePictureBox2(folderFile(selected))
        End If
    End Sub

    Private Sub nextImagePicture2()
        If (selected _
                    = (folderFile.Length - 1)) Then
            selected = 0
            showImagePictureBox2(folderFile(selected))
        Else
            selected = (selected + 1)
            showImagePictureBox2(folderFile(selected))
        End If
    End Sub

    Private Sub btnPic2Back_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPic2Back.Click
        prevImagePicture2()
    End Sub

    Private Sub btnPic2Next_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPic2Next.Click
        nextImagePicture2()
    End Sub

#End Region

#Region " Picture Box 3"

    Private Sub showImagePictureBox3(ByVal path As String)
        Dim imgtemp As Image = Image.FromFile(path)

        picBox3.BackgroundImage = imgtemp
        picBox3.BackgroundImageLayout = ImageLayout.Tile

    End Sub

    Private Sub prevImagePicture3()
        If (selected = 0) Then
            selected = (folderFile.Length - 1)
            showImagePictureBox3(folderFile(selected))
        Else
            selected = (selected - 1)
            showImagePictureBox3(folderFile(selected))
        End If
    End Sub

    Private Sub nextImagePicture3()
        If (selected _
                    = (folderFile.Length - 1)) Then
            selected = 0
            showImagePictureBox3(folderFile(selected))
        Else
            selected = (selected + 1)
            showImagePictureBox3(folderFile(selected))
        End If
    End Sub

    Private Sub btnPic3Back_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPic3Back.Click
        prevImagePicture3()
    End Sub

    Private Sub btnPic3Next_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPic3Next.Click
        nextImagePicture3()
    End Sub

#End Region


End Class