Imports Entities
Public Class Item
    Inherits BaseBusinessComponent
    Implements IItem

    Dim OData As New Business.GetRecordSet

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IItem.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstItem_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Item) As DBError Implements IItem.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@DepartmentCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BrandCode", SqlDbType.Int, ent.BrandCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCategoryCode", SqlDbType.Int, ent.ItemCategoryCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@StyleCode", SqlDbType.Int, ent.StyleCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PatternCode", SqlDbType.Int, ent.PatternCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@MinSellQuantity", SqlDbType.Float, ent.MinSellQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@DefaultMRP", SqlDbType.Float, ent.DefaultMRP, ParameterDirection.Input)
            objSQLDal.AddParameter("@PartyCode", SqlDbType.Int, ent.BrandCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstItem_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IItem.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstItem_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Item Implements IItem.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Item
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstItem_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))

                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))

                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .ItemNameGujarati = CStr(dtb.Rows(0).Item("ItemNameGujarati"))
                    If Not IsDBNull(dtb.Rows(0).Item("BillImage")) Then
                        .BillImage = dtb.Rows(0).Item("BillImage")
                    End If
                    .DepartmentCode = CInt(dtb.Rows(0).Item("DepartmentCode"))
                    If Not IsDBNull(dtb.Rows(0).Item("PartyCode")) Then
                        .BrandCode = CInt(dtb.Rows(0).Item("PartyCode"))
                    End If

                    .ItemCategoryCode = CInt(dtb.Rows(0).Item("ItemCategoryCode"))
                    .StyleCode = CInt(dtb.Rows(0).Item("StyleCode"))
                    .PatternCode = CInt(dtb.Rows(0).Item("PatternCode"))

                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .MinSellQuantity = CDbl(dtb.Rows(0).Item("MinSellQuantity"))
                    .DefaultMRP = CDbl(dtb.Rows(0).Item("DefaultMRP"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                End With
                Return ent
            End If

            Return Nothing
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function UpdateBillImage(ByVal ent As Entities.Item) As DBError Implements IItem.UpdateBillImage
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@BillImage", SqlDbType.Image, ent.BillImage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input) 
            objDBError = objSQLDal.ExecuteNonQuery("Item_UpdateBillImage", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function UpdateRecord(ByVal ent As Entities.Item, Optional ByVal blnCustomItem As Boolean = False) As DBError Implements IItem.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            If blnCustomItem = True Then
                objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.Code, ParameterDirection.Input)
                objSQLDal.AddParameter("@Price", SqlDbType.Float, ent.DefaultMRP, ParameterDirection.Input)
                objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
                objSQLDal.AddParameter("@PartyCode", SqlDbType.Int, ent.BrandCode, ParameterDirection.Input) 
                objDBError = objSQLDal.ExecuteNonQuery("mstPartyItem_Insert", CommandType.StoredProcedure, False) 
            Else
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PartyCode", SqlDbType.Int, ent.BrandCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DepartmentCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@BrandCode", SqlDbType.Int, ent.BrandCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCategoryCode", SqlDbType.Int, ent.ItemCategoryCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@StyleCode", SqlDbType.Int, ent.StyleCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PatternCode", SqlDbType.Int, ent.PatternCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@MinSellQuantity", SqlDbType.Float, ent.MinSellQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@DefaultMRP", SqlDbType.Float, ent.DefaultMRP, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemNameGujarati", SqlDbType.NVarChar, ent.ItemNameGujarati, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstItem_Update", CommandType.StoredProcedure, False)
            End If

            Return objDBError
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function CheckItemExist(ByVal intItemCategoryCode As Integer, _
                                   ByVal intBrandCode As Integer, _
                                   ByVal intStyleCode As Integer, _
                                   ByVal intDepartmentcode As Integer, _
                                   ByVal IntPatternCode As Integer) As Boolean Implements IItem.CheckItemExist

        Dim strSql As String
        Dim dtb As New DataTable

        Try

            strSql = "SELECT ISNULL(COUNT(Code),0) AS Code " & _
                     "FROM   mstItem " & _
                     "WHERE  mstItem.ItemCategoryCode = " & intItemCategoryCode & " AND " & _
                     "       mstItem.BrandCode = " & intBrandCode & " AND " & _
                     "       mstItem.StyleCode = " & intStyleCode & " AND " & _
                     "       mstItem.DepartmentCode = " & intDepartmentcode & " AND " & _
                     "       mstItem.PatternCode = " & IntPatternCode

            dtb = OData.OpenRecordSet(strSql)

            If dtb IsNot Nothing Then
                If dtb.Rows(0)("Code") = 0 Then
                    Return False
                Else
                    Return True
                End If
            Else
                Return False
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message, "Check Item Exist")
        End Try

    End Function

    Public Function SelectAllItemForHelp(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer, Optional ByVal blnPurchase As Boolean = False) As System.Data.DataTable Implements IItem.SelectAllItemForHelp
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            If blnPurchase = True Then
                Return objSQLDal.ExecuteDataTable("mstPurchaseItem_Help", CommandType.StoredProcedure) 
            Else
                Return objSQLDal.ExecuteDataTable("mstItem_Help", CommandType.StoredProcedure) 
            End If
           
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function




    Public Function GetTopSalesRate(ByVal intItemCode As Integer) As Double Implements IItem.GetTopSalesRate
        Dim strSql As String
        Dim dtb As New DataTable

        Try

            strSql = "SELECT TOP 1 ISNULL(SellRate,0) AS SellRate " & _
                     "FROM   mstTagItem " & _
                     "WHERE  mstTagItem.ItemCode = " & intItemCode & " " & _
                     "ORDER BY mstTagItem.Code DESC"

            dtb = OData.OpenRecordSet(strSql)

            If dtb IsNot Nothing Then
                Return dtb.Rows(0)("SellRate")
            Else
                Return 0
            End If

        Catch ex As Exception

        End Try
    End Function
End Class

