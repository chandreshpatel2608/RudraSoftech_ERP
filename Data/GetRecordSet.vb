Public Class GetRecordSet
    Inherits BaseDataComponent

    Public Function GetRecordSet(ByVal strSql As String) As System.Data.DataTable
        Return AccessHelper.ExecuteDataset(Me.ConnectionString, AccessHelper.AccessCommand.Text, strSql).Tables(0)
    End Function


End Class
