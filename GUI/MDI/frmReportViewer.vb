#Region " Imports "
Imports System.IO
Imports System.ComponentModel
Imports Microsoft.Reporting.WinForms
Imports Microsoft.Office.Interop.Outlook 
#End Region

Public Class frmReportViewer
    Dim strDocNo As String = String.Empty
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New(ByVal strName As String)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()
        strDocNo = strName
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RViewer.RefreshReport()
        RViewer.Size = Me.Size
    End Sub

    Private Sub btnToolEmail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolEmail.Click
        Try
            Dim oData As New Business.GetRecordSet
            Dim strBuilder As String
            Me.SendToBack()
            ' Export the report and get the file name.
            Dim reportFilename As String = ExportReport()
            Dim dt As New DataTable
            ' Dim ImgName As String = 
            ' Create an Outlook application object. 
            Dim outlookApp As New ApplicationClass()
            If Not strDocNo = String.Empty Then
                dt = oData.OpenRecordSet("SELECT  tranSalesHeader.UploadPic,tranSalesHeader.CustomerName, tranSalesHeader.LRNo, tranSalesHeader.LRDate, tranSalesHeader.TransportCode as Name, mstCustomer.EmailID,tranSalesHeader.DocumentDate, tranSalesHeader.NoParcel, tranSalesHeader.DocumentNo, tranSalesHeader.NetAmount FROM         tranSalesHeader INNER JOIN mstCustomer ON tranSalesHeader.CustomerCode = mstCustomer.Code WHERE tranSalesHeader.Code ='" & strDocNo & "'")
                ' Create a new MailItem.
                Dim mailItem As MailItem = DirectCast(outlookApp.CreateItem(OlItemType.olMailItem), MailItem)
                mailItem.Attachments.Add(reportFilename, CInt(OlAttachmentType.olByValue), 1, reportFilename)
                If dt.Rows(0)(0).ToString <> "" Then
                    Dim ImgPath As String = ObjInfoCtl.StockImagePath & "\" & Convert.ToString(dt.Rows(0)(0).ToString)

                    ' Add attachment.
                    mailItem.Attachments.Add(ImgPath, CInt(OlAttachmentType.olByValue), 2, reportFilename)
                    mailItem.Subject = "Dispatch Detail"
                    mailItem.To = dt.Rows(0)(5).ToString
                    strBuilder = "<html xmlns='http://www.w3.org/1999/xhtml'> <head> <title></title> </head> <body style='font-family:Verdana;font-size:smaller;font-weight:bold'><p style='color: #0000FF; font-style: normal; font-family: Verdana; font-size: smaller'>DEAR #name#,<br /><br /> Please acknowledge the Invoice, & POD attachments along with the below mentioned dispatch details.</p><table style='width: 100%;' bgcolor='#FFCCCC' border='1'> <tr> <td> INVOICE No. </td><td> INVOICE DATE </td>  <td> INVOICE AMT </td> <td> COURIER Co. </td> <td> DOCKET NO.</td><td>No Of Parcel </td> <td>DISPATCH DT.</td></tr><tr><td> #Invoice#</td> <td>#InvoiceDt#</td><td> #InvoiceAmt#</td><td>#Cour# </td><td>#Docket#</td><td>#Parcel# </td> <td>#DisDt# </td> </tr></table> <br /> <br /> Thanks&Regards,</body></html>"
                    strBuilder = strBuilder.Replace("#name#", dt.Rows(0)(1).ToString)
                    strBuilder = strBuilder.Replace("#Invoice#", dt.Rows(0)(8).ToString)
                    strBuilder = strBuilder.Replace("#Parcel#", dt.Rows(0)(7).ToString)
                    strBuilder = strBuilder.Replace("#InvoiceDt#", Format(dt.Rows(0)(6), "dd/MM/yyyy"))
                    strBuilder = strBuilder.Replace("#InvoiceAmt#", dt.Rows(0)(9).ToString)
                    strBuilder = strBuilder.Replace("#Cour#", dt.Rows(0)(4).ToString)
                    strBuilder = strBuilder.Replace("#Docket#", dt.Rows(0)(2).ToString)
                    strBuilder = strBuilder.Replace("#DisDt#", Format(dt.Rows(0)(3), "dd/MM/yyyy"))
                    mailItem.HTMLBody = strBuilder
                End If
                'mailItem.HTMLBody = "Hi" & "dt.Rows(0)(1).ToString & "," & vbCrLf & "Here with attached file For your Reference " & vbCrLf & vbCrLf & " Docket No :" & dt.Rows(0)(2).ToString & vbCrLf & " Docket Date :" & Format(dt.Rows(0)(3), "dd/MM/yyyy") & vbCrLf & vbCrLf & "Thanks," & vbCrLf & "Dynamic"
                ' Display the window.
                MailItem.Display(False)
            Else
                Dim mailItem As MailItem = DirectCast(outlookApp.CreateItem(OlItemType.olMailItem), MailItem)
                ' Add attachment.
                mailItem.Attachments.Add(reportFilename, CInt(OlAttachmentType.olByValue), 1, reportFilename)
                ' Display the window.
                mailItem.Display(False)
            End If


        Catch ex As System.Exception
            MessageBox.Show(ex.Message, "Send email", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

    Private Sub btnToolExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnToolExit.Click
        Me.Close()
        Me.Dispose()
    End Sub

    Private Function ExportReport() As String
        Dim warnings As Warning()
        Dim streamids As String()
        Dim mimeType As String
        Dim encoding As String
        Dim filenameExtension As String
        Dim fs As FileStream
        Dim bytes As Byte() = RViewer.LocalReport.Render("PDF", Nothing, mimeType, encoding, filenameExtension, streamids, warnings)

        Dim filename As String = Path.Combine(Path.GetTempPath(), Me.Text & ".pdf")
        fs = New FileStream(filename, FileMode.Create)
        fs.Write(bytes, 0, bytes.Length)
        fs.Close()

        Return filename
    End Function

End Class