Imports System.Data
Imports System.Data.SqlClient
Imports System.Exception
Imports System.Xml

Public Class AppConfigFileSettings
    ''' <span class="code-SummaryComment"><summary></span>
    ''' UpdateAppSettings: It will update the app.Config file AppConfig key values
    ''' <span class="code-SummaryComment"></summary></span>
    ''' <span class="code-SummaryComment"><param name="KeyName">AppConfigs KeyName</param></span>
    ''' <span class="code-SummaryComment"><param name="KeyValue">AppConfigs KeyValue</param></span>
    ''' <span class="code-SummaryComment"><remarks></remarks></span>
    Public Shared Sub UpdateAppSettings(ByVal KeyName As String, ByVal KeyValue As String)
        '  AppDomain.CurrentDomain.SetupInformation.ConfigurationFile 
        ' This will get the app.config file path from Current application Domain
        Dim XmlDoc As New XmlDocument()
        ' Load XML Document
        XmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
        ' Navigate Each XML Element of app.Config file
        For Each xElement As XmlElement In XmlDoc.DocumentElement
            If xElement.Name = "appSettings" Then
                ' Loop each node of appSettings Element 
                ' xNode.Attributes(0).Value , Mean First Attributes of Node , 
                ' KeyName Portion
                ' xNode.Attributes(1).Value , Mean Second Attributes of Node,
                ' KeyValue Portion
                For Each xNode As XmlNode In xElement.ChildNodes
                    If xNode.Attributes(0).Value = KeyName Then
                        xNode.Attributes(1).Value = KeyValue
                    End If
                Next
            End If
        Next
        ' Save app.config file
        XmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
    End Sub
End Class
Public Class MyDataClass
    Dim cn As SqlConnection
    Dim ds As New DataSet
    Sub New()
 
        cn = New SqlConnection(ConStr)
    End Sub

    Public Function ADD_UPDATE_DELETE(ByVal sql As String)
        cn.Open()
        Dim cmd As New SqlCommand
        cmd = New SqlCommand(sql, cn)
        cmd.ExecuteNonQuery()
        cn.Close()
    End Function

    Public Function SPExecute(ByVal SP_Name As String, ByVal SP_Param_key As ArrayList, ByVal SP_Param_Value As ArrayList) As Integer
        Try
            Dim cmd As New SqlCommand(SP_Name, cn)
            Dim param As SqlParameter
            Dim i As Integer
            If cn.State = ConnectionState.Open Then
                cn.Close()
            End If
            cn.Open()
            cmd.CommandType = CommandType.StoredProcedure
            While i < SP_Param_key.Count
                param = New SqlParameter
                param.ParameterName = SP_Param_key.Item(i)
                param.Value = SP_Param_Value.Item(i)
                cmd.Parameters.Add(param)
                i += 1
            End While

            param = cmd.Parameters.Add(New SqlParameter("@Return", SqlDbType.Int, 4))
            param.Direction = ParameterDirection.ReturnValue
            cmd.ExecuteNonQuery()
            cn.Close()
            Return cmd.Parameters("@Return").Value
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Function
    
    Public Function Get_Result(ByVal SP_Name As String, ByVal SP_Param_key As ArrayList, ByVal SP_Param_Value As ArrayList) As DataTable
        If cn.State = ConnectionState.Open Then
            cn.Close()
        End If
        cn.Open()
        Try
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim adpt As SqlDataAdapter
            Dim param As SqlParameter
            Dim cmd As New SqlCommand(SP_Name, cn)
            Dim i As Integer

            cmd.CommandType = CommandType.StoredProcedure
            While i < SP_Param_key.Count
                param = New SqlParameter
                param.ParameterName = SP_Param_key.Item(i)
                param.Value = SP_Param_Value.Item(i)
                cmd.Parameters.Add(param)
                i += 1
            End While
            cmd.ExecuteNonQuery()
            adpt = New SqlDataAdapter(cmd)
            adpt.Fill(ds)
            dt = ds.Tables(0)
            cn.Close()
            Return dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Function
    Public Function Bind_ComboBox(ByRef sql As String, ByRef Cmb_Name As ComboBox)

        Dim cmd As SqlCommand
        Dim dr As SqlDataReader

        cmd = New SqlClient.SqlCommand(sql, cn)

        If cn.State = ConnectionState.Open Then
            cn.Close()
        End If
        cn.Open()
        Try
            cmd.ExecuteNonQuery()
            dr = cmd.ExecuteReader
            While dr.Read
                Cmb_Name.Items.Add(dr(0))
            End While
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If cn.State = ConnectionState.Open Then
                cn.Close()
            End If
        End Try

    End Function

End Class

