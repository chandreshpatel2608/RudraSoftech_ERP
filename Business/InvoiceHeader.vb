Imports Demo.Data
Imports Demo.Entities
Public Class InvoiceHeader
    Inherits BaseBusinessComponent
    Implements IInvoiceHeader

    Private result As Integer
    Private oData As New Data.InvoiceHeader

    Public Function DeleteRecord(ByVal PassCode As Integer) As Boolean Implements IInvoiceHeader.DeleteRecord
        Dim cmdWhere As String = "Code = " & CStr(PassCode)
        result = oData.DeleteRecord(cmdWhere)
        If result > 0 Then Return True
        Return False
    End Function

    Public Function InsertRecord(ByVal ent As Entities.InvoiceHeader) As Boolean Implements IInvoiceHeader.InsertRecord
        Dim params(12) As AccessParameter

        params(0) = New AccessParameter("InvoiceNoPrefix", AccessParameter.AccessType.Text)
        params(0).Value = ent.InvoiceNoPrefix

        params(1) = New AccessParameter("InvoiceNo", AccessParameter.AccessType.Integer)
        params(1).Value = ent.InvoiceNo

        params(2) = New AccessParameter("InvoiceNoSufix", AccessParameter.AccessType.Text)
        params(2).Value = ent.InvoiceNoSuffix

        params(3) = New AccessParameter("InvoiceDate", AccessParameter.AccessType.DateTime)
        params(3).Value = ent.InvoiceDate

        params(4) = New AccessParameter("TrialDate", AccessParameter.AccessType.DateTime)
        params(4).Value = ent.TrialDate

        params(5) = New AccessParameter("DeliveryDate", AccessParameter.AccessType.DateTime)
        params(5).Value = ent.DeliveryDate

        params(6) = New AccessParameter("CustomerCode", AccessParameter.AccessType.Integer)
        params(6).Value = ent.CustomerCode

        params(7) = New AccessParameter("GrossAmount", AccessParameter.AccessType.Double)
        params(7).Value = ent.GrossAmount

        params(8) = New AccessParameter("TotalDiscountAmount", AccessParameter.AccessType.Double)
        params(8).Value = ent.DiscountAmount

        params(9) = New AccessParameter("NetAmount", AccessParameter.AccessType.Double)
        params(9).Value = ent.NetAmount

        params(10) = New AccessParameter("Notes", AccessParameter.AccessType.Text)
        params(10).Value = ent.Notes

        params(11) = New AccessParameter("CompanyCode", AccessParameter.AccessType.Integer)
        params(11).Value = ent.CompanyCode

        params(12) = New AccessParameter("YearCode", AccessParameter.AccessType.Integer)
        params(12).Value = ent.YearCode


        result = oData.InsertRecord(params)
        If result > 0 Then Return True
        Return False

    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IInvoiceHeader.SelectAllRecord
        Dim params As New SqlSelect
        With params
            .TableName = oData.TableName
            .FieldName = "*"
            .CmdWhere = ""
            .SortBy = "InvoiceDate DESC, InvoiceNo ASC "
        End With
        Return oData.SelectRecord(params)
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.InvoiceHeader Implements IInvoiceHeader.SelectSingleRecord
        Dim params As New SqlSelect
        Dim dtb As New DataTable
        Dim ent As New Entities.InvoiceHeader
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
                .InvoiceNoPrefix = CStr(dtb.Rows(0).Item("InvoiceNoPrefix"))
                .InvoiceNo = CInt(dtb.Rows(0).Item("InvoiceNo"))
                .InvoiceNoSuffix = CStr(dtb.Rows(0).Item("InvoiceNoSufix"))
                .InvoiceDate = CDate(dtb.Rows(0).Item("InvoiceDate"))
                .TrialDate = CDate(dtb.Rows(0).Item("TrialDate"))
                .DeliveryDate = CDate(dtb.Rows(0).Item("DeliveryDate"))
                .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                .DiscountAmount = CDbl(dtb.Rows(0).Item("TotalDiscountAmount"))
                .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                .Notes = CStr(dtb.Rows(0).Item("Notes"))
                .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
            End With
            Return ent
        End If
        Return Nothing
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.InvoiceHeader) As Boolean Implements IInvoiceHeader.UpdateRecord

        Dim cmdWhere As String = "Code = " & CStr(ent.Code)

        Dim params(12) As AccessParameter

        params(0) = New AccessParameter("InvoiceNoPrefix", AccessParameter.AccessType.Text)
        params(0).Value = ent.InvoiceNoPrefix

        params(1) = New AccessParameter("InvoiceNo", AccessParameter.AccessType.Integer)
        params(1).Value = ent.InvoiceNo

        params(2) = New AccessParameter("InvoiceNoSufix", AccessParameter.AccessType.Text)
        params(2).Value = ent.InvoiceNoSuffix

        params(3) = New AccessParameter("InvoiceDate", AccessParameter.AccessType.DateTime)
        params(3).Value = ent.InvoiceDate

        params(4) = New AccessParameter("TrialDate", AccessParameter.AccessType.DateTime)
        params(4).Value = ent.TrialDate

        params(5) = New AccessParameter("DeliveryDate", AccessParameter.AccessType.DateTime)
        params(5).Value = ent.DeliveryDate

        params(6) = New AccessParameter("CustomerCode", AccessParameter.AccessType.Integer)
        params(6).Value = ent.CustomerCode

        params(7) = New AccessParameter("GrossAmount", AccessParameter.AccessType.Double)
        params(7).Value = ent.GrossAmount

        params(8) = New AccessParameter("TotalDiscountAmount", AccessParameter.AccessType.Double)
        params(8).Value = ent.DiscountAmount

        params(9) = New AccessParameter("NetAmount", AccessParameter.AccessType.Double)
        params(9).Value = ent.NetAmount

        params(10) = New AccessParameter("Notes", AccessParameter.AccessType.Text)
        params(10).Value = ent.Notes

        params(11) = New AccessParameter("CompanyCode", AccessParameter.AccessType.Integer)
        params(11).Value = ent.CompanyCode

        params(12) = New AccessParameter("YearCode", AccessParameter.AccessType.Integer)
        params(12).Value = ent.YearCode

        result = oData.UpdateRecord(params, cmdWhere)
        If result > 0 Then Return True
        Return False

    End Function

    Public Function SelectMaxCode() As Integer Implements IInvoiceHeader.SelectMaxCode
        Dim strSql As String
        Dim dtb As New DataTable

        'strSql = "SELECT MAX(tranInvoiceHeader.Code) As Code " & _
        '         "FROM   tranInvoiceHeader; "

TRY_AGAIN:

        strSql = "SELECT tranInvoiceHeader.Code " & _
                 "FROM   tranInvoiceHeader Order By tranInvoiceHeader.Code Desc; "

        dtb = oData.GetRecordSet(strSql)

        If dtb IsNot Nothing Then

            If dtb.Rows.Count > 0 Then
                If IsDBNull(dtb.Rows(0)("Code")) Then
                    GoTo TRY_AGAIN
                End If
                Return dtb.Rows(0)("Code")
            Else
                Return 0
            End If
        Else
            GoTo TRY_AGAIN
        End If

    End Function
    Public Function GetRecordSet(Optional ByVal strWhere As String = "") As System.Data.DataTable Implements IInvoiceHeader.GetRecordSet
        Dim strSql As String

        strSql = "SELECT tranInvoiceHeader.Code, " & _
                 "       tranInvoiceHeader.InvoiceNoPrefix, " & _
                 "       tranInvoiceHeader.InvoiceNo, " & _
                 "       tranInvoiceHeader.InvoiceNoSufix, " & _
                 "       tranInvoiceHeader.InvoiceDate, " & _
                 "       tranInvoiceHeader.NetAmount, " & _
                 "       mstCustomer.CustomerName " & _
                 "FROM   mstCustomer " & _
                 "       RIGHT JOIN tranInvoiceHeader ON mstCustomer.Code = tranInvoiceHeader.CustomerCode "

        If Trim(strWhere) <> "" Then
            strSql = strSql & strWhere
        End If

        strSql = strSql & " ORDER BY tranInvoiceHeader.InvoiceNo DESC;"


        Return oData.GetRecordSet(strSql)


    End Function

    Public Function SelectMaxInvoiceNo(ByVal ent As Entities.InvoiceHeader, ByVal intYearCode As Integer) As Integer Implements IInvoiceHeader.SelectMaxInvoiceNo
        Dim params As New SqlSelect

        With params
            .TableName = oData.TableName
            .FieldName = "Max(InvoiceNo) As Code"
            .CmdWhere = " YearCode = " & intYearCode
            .SortBy = ""
        End With

        Dim dtb As New DataTable
        dtb = oData.SelectRecord(params)

        If dtb IsNot Nothing Then

            If dtb.Rows.Count > 0 Then
                If IsDBNull(dtb.Rows(0)("Code")) Then
                    Return 0
                End If
                Return dtb.Rows(0)("Code")
            Else
                Return 0
            End If

        Else
            Return 0
        End If

    End Function

    Public Function OpenRecordSet(ByVal strSql As String) As System.Data.DataTable Implements IInvoiceHeader.OpenRecordSet
        If strSql <> "" Then
            Return oData.GetRecordSet(strSql)
        Else
            Return Nothing
        End If
    End Function

End Class
