Imports Demo.Data
Imports Demo.Entities
Public Class InvoiceDetail
    Inherits BaseBusinessComponent
    Implements IInvoiceDetail

    Private result As Integer
    Private oData As New Data.InvoiceDetail
    Public Function DeleteRecord(ByVal PassCode As Integer) As Boolean Implements IInvoiceDetail.DeleteRecord
        Dim cmdWhere As String = "HeaderCode = " & CStr(PassCode)
        result = oData.DeleteRecord(cmdWhere)
        If result > 0 Then Return True
        Return False
    End Function

    Public Function InsertRecord(ByVal ent As Entities.InvoiceDetail) As Boolean Implements IInvoiceDetail.InsertRecord
        Dim params(9) As AccessParameter

        params(0) = New AccessParameter("HeaderCode", AccessParameter.AccessType.Integer)
        params(0).Value = ent.HeaderCode

        params(1) = New AccessParameter("ItemCode", AccessParameter.AccessType.Integer)
        params(1).Value = ent.ItemCode

        params(2) = New AccessParameter("Rate", AccessParameter.AccessType.Double)
        params(2).Value = ent.Rate

        params(3) = New AccessParameter("Quantity", AccessParameter.AccessType.Double)
        params(3).Value = ent.Quantity

        params(4) = New AccessParameter("VATPercentage", AccessParameter.AccessType.Integer)
        params(4).Value = ent.VATPercentage

        params(5) = New AccessParameter("VATAmount", AccessParameter.AccessType.Double)
        params(5).Value = ent.VATAmount

        params(6) = New AccessParameter("DiscountPercentage", AccessParameter.AccessType.Integer)
        params(6).Value = ent.DiscountPercentage

        params(7) = New AccessParameter("DiscountAmount", AccessParameter.AccessType.Double)
        params(7).Value = ent.DiscountAmount

        params(8) = New AccessParameter("NetRate", AccessParameter.AccessType.Double)
        params(8).Value = ent.NetRate

        params(9) = New AccessParameter("NetAmount", AccessParameter.AccessType.Double)
        params(9).Value = ent.NetAmount

        result = oData.InsertRecord(params)
        If result > 0 Then Return True
        Return False

    End Function

    Public Function SelectAllRecord(Optional ByVal strWhere As String = "") As System.Data.DataTable Implements IInvoiceDetail.SelectAllRecord
        Dim params As New SqlSelect
        With params
            .TableName = oData.TableName
            .FieldName = "tranInvoiceDetail.Code, " & _
                         "tranInvoiceDetail.HeaderCode, " & _
                         "tranInvoiceDetail.ItemCode, " & _
                         "mstItem.ItemName As ItemName, " & _
                         "tranInvoiceDetail.Rate, " & _
                         "tranInvoiceDetail.Quantity, " & _
                         "tranInvoiceDetail.VATPercentage, " & _
                         "tranInvoiceDetail.VATAmount, " & _
                         "tranInvoiceDetail.DiscountPercentage, " & _
                         "tranInvoiceDetail.DiscountAmount, " & _
                         "tranInvoiceDetail.NetRate, " & _
                         "tranInvoiceDetail.NetAmount "
            .Join = " INNER JOIN mstItem ON tranInvoiceDetail.ItemCode = mstItem.Code "
            .CmdWhere = strWhere
            .SortBy = " tranInvoiceDetail.Code ASC "
        End With
        Return oData.SelectRecord(params)
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.InvoiceDetail Implements IInvoiceDetail.SelectSingleRecord
        Dim params As New SqlSelect
        Dim dtb As New DataTable
        Dim ent As New Entities.InvoiceDetail
        With params
            .TableName = oData.TableName
            .FieldName = "*"
            .CmdWhere = "Code = " & CStr(PassCode)
            .SortBy = ""
        End With
        dtb = oData.SelectRecord(params)
        If dtb.Rows.Count > 0 Then
            With ent
                .Code = CInt(dtb.Rows(0).Item("Code"))
                .HeaderCode = CInt(dtb.Rows(0).Item("Code"))
                .ItemCode = CInt(dtb.Rows(0).Item("ItemCode"))
                .Rate = CDbl(dtb.Rows(0).Item("Rate"))
                .VATPercentage = CInt(dtb.Rows(0).Item("VATPercentage"))
                .VATAmount = CDbl(dtb.Rows(0).Item("VATAmount"))
                .DiscountPercentage = CInt(dtb.Rows(0).Item("DiscountPercentage"))
                .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                .NetRate = CDbl(dtb.Rows(0).Item("NetRate"))
                .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
            End With
            Return ent
        End If
        Return Nothing
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.InvoiceDetail) As Boolean Implements IInvoiceDetail.UpdateRecord
        Dim cmdWhere As String = "Code = " & CStr(ent.Code)

        Dim params(9) As AccessParameter

        params(0) = New AccessParameter("HeaderCode", AccessParameter.AccessType.Integer)
        params(0).Value = ent.HeaderCode

        params(1) = New AccessParameter("ItemCode", AccessParameter.AccessType.Integer)
        params(1).Value = ent.ItemCode

        params(2) = New AccessParameter("Rate", AccessParameter.AccessType.Double)
        params(2).Value = ent.Rate

        params(3) = New AccessParameter("Quantity", AccessParameter.AccessType.Double)
        params(3).Value = ent.Quantity

        params(4) = New AccessParameter("VATPercentage", AccessParameter.AccessType.Integer)
        params(4).Value = ent.VATPercentage

        params(5) = New AccessParameter("VATAmount", AccessParameter.AccessType.Double)
        params(5).Value = ent.VATAmount

        params(6) = New AccessParameter("DiscountPercentage", AccessParameter.AccessType.Integer)
        params(6).Value = ent.DiscountPercentage

        params(7) = New AccessParameter("DiscountAmount", AccessParameter.AccessType.Double)
        params(7).Value = ent.DiscountAmount

        params(8) = New AccessParameter("NetRate", AccessParameter.AccessType.Double)
        params(8).Value = ent.NetRate

        params(9) = New AccessParameter("NetAmount", AccessParameter.AccessType.Double)
        params(9).Value = ent.NetAmount


        result = oData.UpdateRecord(params, cmdWhere)
        If result > 0 Then Return True
        Return False

    End Function
End Class
