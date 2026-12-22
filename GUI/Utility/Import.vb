Imports System.Data.OleDb

Public Class Import

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim conn As OleDbConnection
        Dim dta As OleDbDataAdapter
        Dim dts As DataSet
        Dim excel As String
        Dim intColCount As Integer

        Try
              
            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties=Excel 12.0;")
            dta = New OleDbDataAdapter("Select * From ItemMain", conn)
            dts = New DataSet
            dta.Fill(dts, "[Sheet1$]")

            For Each column As DataColumn In dts.Tables(0).Columns
                intColCount += 1
            Next



            conn.Close()


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
End Class