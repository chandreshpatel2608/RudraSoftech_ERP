Imports Entities
Public Class TagItemSale
    Inherits BaseBusinessComponent
    Implements ITagItemSale


    'Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ITagItemSale.DeleteRecord
    '    'Dim cmdWhere As String = "Code = " & CStr(PassCode)
    '    'result = oData.DeleteRecord(cmdWhere)
    '    'If result > 0 Then Return True
    '    'Return False
    'End Function


    'Public Function TruncateTable(ByVal strTableName As String) As DBError Implements ITagItemSale.TruncateTable
    '    'result = oData.TruncateTable(strTableName)
    '    'Return True
    'End Function


    'Public Function InsertRecord(ByVal ent As Entities.TagItemSale) As DBError Implements ITagItemSale.InsertRecord
    '    'Dim params(3) As AccessParameter

    '    'params(0) = New AccessParameter("TagItemCode", AccessParameter.AccessType.Integer)
    '    'params(0).Value = ent.TagItemCode

    '    'params(1) = New AccessParameter("SalesCode", AccessParameter.AccessType.Integer)
    '    'params(1).Value = ent.SalesCode

    '    'params(2) = New AccessParameter("SalesDate", AccessParameter.AccessType.DateTime)
    '    'params(2).Value = ent.SalesDate

    '    'params(3) = New AccessParameter("SalesQuantity", AccessParameter.AccessType.Double)
    '    'params(3).Value = ent.SalesQuantity

    '    'result = oData.InsertRecord(params)
    '    'If result > 0 Then Return True
    '    'Return False

    'End Function

    'Public Function SelectAllRecord() As System.Data.DataTable Implements ITagItemSale.SelectAllRecord
    '    'Dim params As New SqlSelect
    '    'With params
    '    '    .TableName = oData.TableName
    '    '    .FieldName = "*"
    '    '    .CmdWhere = ""
    '    '    .SortBy = ""
    '    'End With
    '    'Return oData.SelectRecord(params)
    'End Function

    'Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.TagItemSale Implements ITagItemSale.SelectSingleRecord
    '    'Dim params As New SqlSelect
    '    'Dim dtb As New DataTable
    '    'Dim ent As New Entities.TagItemSale

    '    'With params
    '    '    .TableName = oData.TableName
    '    '    .FieldName = "*"
    '    '    .CmdWhere = "Code = " & CStr(PassCode)
    '    '    .SortBy = ""
    '    'End With
    '    'dtb = oData.SelectRecord(params)

    '    'If dtb.Rows.Count > 0 Then
    '    '    With ent
    '    '        .Code = CInt(dtb.Rows(0).Item("Code"))
    '    '        .TagItemCode = CStr(dtb.Rows(0).Item("TagItemCode"))
    '    '        .SalesCode = CStr(dtb.Rows(0).Item("SalesCode"))
    '    '        .SalesDate = CStr(dtb.Rows(0).Item("SalesDate"))
    '    '        .SalesQuantity = CInt(dtb.Rows(0).Item("SalesQuantity"))
    '    '    End With
    '    '    Return ent
    '    'End If
    '    'Return Nothing
    'End Function

    'Public Function UpdateRecord(ByVal ent As Entities.TagItemSale) As DBError Implements ITagItemSale.UpdateRecord
    '    'Dim cmdWhere As String = "Code = " & CStr(ent.Code)

    '    'Dim params(3) As AccessParameter

    '    'params(0) = New AccessParameter("TagItemCode", AccessParameter.AccessType.Integer)
    '    'params(0).Value = ent.TagItemCode

    '    'params(1) = New AccessParameter("SalesCode", AccessParameter.AccessType.Integer)
    '    'params(1).Value = ent.SalesCode

    '    'params(2) = New AccessParameter("SalesDate", AccessParameter.AccessType.DateTime)
    '    'params(2).Value = ent.SalesDate

    '    'params(3) = New AccessParameter("SalesQuantity", AccessParameter.AccessType.Double)
    '    'params(3).Value = ent.SalesQuantity

    '    'result = oData.UpdateRecord(params, cmdWhere)
    '    'If result > 0 Then Return True
    '    'Return False

    'End Function

    'Public Function SelectMaxCode() As Integer Implements ITagItemSale.SelectMaxCode
    '    'Dim strSql As String
    '    'Dim dtbGetData As New DataTable

    '    'Try
    '    '    strSql = "SELECT ISNULL(Max(Code), 0) + 1 As MaxCode " & _
    '    '             "FROM   mstTagItemSales "

    '    '    dtbGetData = oData.GetRecordSet(strSql)

    '    '    If dtbGetData IsNot Nothing Then
    '    '        Return dtbGetData.Rows(0)("MaxCode")
    '    '    Else
    '    '        Return 1
    '    '    End If

    '    'Catch ex As Exception
    '    '    Call MsgBox(ex.Message)
    '    'Finally
    '    '    If dtbGetData IsNot Nothing Then
    '    '        dtbGetData = Nothing
    '    '    End If
    '    'End Try
    'End Function
End Class
