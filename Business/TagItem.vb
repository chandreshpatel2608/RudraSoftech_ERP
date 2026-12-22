Imports Entities

Public Class TagItem

    Inherits BaseBusinessComponent
    Implements ITagItem

    Public Function InsertRecords(ByVal HeaderCode As Integer, ByVal CostEncryptMethodCode As Integer) As DBError Implements ITagItem.InsertRecords
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, HeaderCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("Insert_mstTagItem_Purchase", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function TruncateTable(ByVal strTableName As String) As DBError Implements ITagItem.TruncateTable
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@strTableName", SqlDbType.NVarChar, strTableName, ParameterDirection.Input, 50)
            objDBError = objSQLDal.ExecuteNonQuery("Truncate_Table", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxCode() As Integer Implements ITagItem.SelectMaxCode
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objDBError = objSQLDal.ExecuteNonQuery("mstTagItem_SelectMaxCode", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllForSalesRecord(ByVal CompanyWiseSellItem As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITagItem.SelectAllForSalesRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.Int, CompanyWiseSellItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstTagItem_SelectAllRecordForSales", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
    Public Function SelectAllItemRecord(ByVal btyShowCompanyWiseItem As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITagItem.SelectAllItemRecord

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.TinyInt, btyShowCompanyWiseItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstItem_SelectAllRecordForSales", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.TagItem Implements ITagItem.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.TagItem
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstTagItem_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .BarCode = CStr(dtb.Rows(0).Item("BarCode"))
                    .BarCodePrinted = CByte(dtb.Rows(0).Item("BarCodePrinted"))

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ColorCode = CInt(dtb.Rows(0).Item("ColorCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))

                    '.CostPrice = CDbl(dtb.Rows(0).Item("Price"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .ItemCode = CStr(dtb.Rows(0).Item("ItemCode"))
                    .MarkUpPercentage = CInt(dtb.Rows(0).Item("MarkUpPercentage"))
                    .MarkUpValue = CDbl(dtb.Rows(0).Item("MarkUpValue"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))


                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .PurchaseCode = CInt(dtb.Rows(0).Item("PurchaseCode"))
                    .PurchaseDetailCode = CInt(dtb.Rows(0).Item("PurchaseDetailCode"))
                    .PurchaseDate = CDate(dtb.Rows(0).Item("PurchaseDate"))
                    .Quantity = CDbl(dtb.Rows(0).Item("Quantity"))
                    .Pcs = CDbl(dtb.Rows(0).Item("Pcs"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .SaleQuantity = CDbl(dtb.Rows(0).Item("SaleQuantity"))


                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))

                    .SizeCode = CInt(dtb.Rows(0).Item("SizeCode"))
                    .DesignCode = CInt(dtb.Rows(0).Item("DesignCode"))
                    .SupplierCode = CInt(dtb.Rows(0).Item("SupplierCode"))
                    .SupplierGroupCode = CInt(dtb.Rows(0).Item("SupplierGroupCode"))
                    .TagPrice = CDbl(dtb.Rows(0).Item("TagPrice"))
                    .SellRate = CDbl(dtb.Rows(0).Item("SellRate"))

                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .PurchasePrice = CDbl(dtb.Rows(0).Item("PurchasePrice"))

                    .Weight = CDbl(dtb.Rows(0).Item("Weight"))
                    .IsWeightable = CByte(dtb.Rows(0).Item("IsWeightable"))
                    .AllowSellAsFree = CByte(dtb.Rows(0).Item("AllowSellAsFree"))


                    .MinQuantity = CDbl(dtb.Rows(0).Item("MinQuantity"))
                    .MaxQuantity = CDbl(dtb.Rows(0).Item("MaxQuantity"))
                    .MinReOrderQuantity = CDbl(dtb.Rows(0).Item("MinReOrderQuantity"))
                    .ReOrderQuantityLevel = CDbl(dtb.Rows(0).Item("ReOrderQuantityLevel"))

                    .IsDeleted = CByte(dtb.Rows(0).Item("IsDeleted"))
                    .SecreatCode = CStr(dtb.Rows(0).Item("SecreatCode"))
                    .StockEntryType = CByte(dtb.Rows(0).Item("StockEntryType"))
                    .SalesManCommission = CDbl(dtb.Rows(0).Item("SalesManCommission"))
                    .ProductionQuantity = CDbl(dtb.Rows(0).Item("ProductionQuantity"))

                    .LotNoCode = CInt(dtb.Rows(0).Item("LotNoCode"))

                    .PurchaseReturnQuantity = CDbl(dtb.Rows(0).Item("PurchaseReturnQuantity"))
                    .SalesReturnQuantity = CDbl(dtb.Rows(0).Item("SalesReturnQuantity"))
                    .CurrentStock = CDbl(dtb.Rows(0).Item("CurrentStock"))
                    .ImageName = CStr(dtb.Rows(0).Item("ImageName"))

                    .ProductionHeaderCode = CInt(dtb.Rows(0).Item("ProductionHeaderCode"))
                    .ProductionDetailCode = CInt(dtb.Rows(0).Item("ProductionDetailCode"))
                    .JobOrderDetailCode = CInt(dtb.Rows(0).Item("JobOrderDetailCode"))
                    .WholeSalesRate = CDbl(dtb.Rows(0).Item("WholeSalesRate"))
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
    Public Function SelectSingleCustRecord(ByVal PassCode As Integer, ByVal CustCode As Integer) As Entities.TagItem Implements ITagItem.SelectSingleCustRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.TagItem
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustCode", SqlDbType.Int, CustCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstTagCustItem_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .BarCode = CStr(dtb.Rows(0).Item("BarCode"))
                    .BarCodePrinted = CByte(dtb.Rows(0).Item("BarCodePrinted"))

                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ColorCode = CInt(dtb.Rows(0).Item("ColorCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))

                    .CostPrice = CDbl(dtb.Rows(0).Item("Price"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .ItemCode = CStr(dtb.Rows(0).Item("ItemCode"))
                    .MarkUpPercentage = CInt(dtb.Rows(0).Item("MarkUpPercentage"))
                    .MarkUpValue = CDbl(dtb.Rows(0).Item("MarkUpValue"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))


                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .PurchaseCode = CInt(dtb.Rows(0).Item("PurchaseCode"))
                    .PurchaseDetailCode = CInt(dtb.Rows(0).Item("PurchaseDetailCode"))
                    .PurchaseDate = CDate(dtb.Rows(0).Item("PurchaseDate"))
                    .Quantity = CDbl(dtb.Rows(0).Item("Quantity"))
                    .Pcs = CDbl(dtb.Rows(0).Item("Pcs"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .SaleQuantity = CDbl(dtb.Rows(0).Item("SaleQuantity"))


                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))

                
                    .SupplierCode = CInt(dtb.Rows(0).Item("SupplierCode"))
                    .SupplierGroupCode = CInt(dtb.Rows(0).Item("SupplierGroupCode"))
                    .TagPrice = CDbl(dtb.Rows(0).Item("TagPrice"))
                    .SellRate = CDbl(dtb.Rows(0).Item("SellRate"))

                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .PurchasePrice = CDbl(dtb.Rows(0).Item("PurchasePrice"))

                    .Weight = CDbl(dtb.Rows(0).Item("Weight"))
                    .IsWeightable = CByte(dtb.Rows(0).Item("IsWeightable"))
                     
                    .MinQuantity = CDbl(dtb.Rows(0).Item("MinQuantity"))
                    .MaxQuantity = CDbl(dtb.Rows(0).Item("MaxQuantity"))
                    .MinReOrderQuantity = CDbl(dtb.Rows(0).Item("MinReOrderQuantity"))
                    .ReOrderQuantityLevel = CDbl(dtb.Rows(0).Item("ReOrderQuantityLevel"))

                    .IsDeleted = CByte(dtb.Rows(0).Item("IsDeleted"))
                    .SecreatCode = CStr(dtb.Rows(0).Item("SecreatCode"))
                    .StockEntryType = CByte(dtb.Rows(0).Item("StockEntryType"))   
                    .PurchaseReturnQuantity = CDbl(dtb.Rows(0).Item("PurchaseReturnQuantity"))
                    .SalesReturnQuantity = CDbl(dtb.Rows(0).Item("SalesReturnQuantity"))
                    .CurrentStock = CDbl(dtb.Rows(0).Item("CurrentStock"))
                    .ImageName = CStr(dtb.Rows(0).Item("ImageName"))
                     
                    .WholeSalesRate = CDbl(dtb.Rows(0).Item("WholeSalesRate"))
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
    Public Function InsertManualRecord(ByVal ent As Entities.TagItem) As DBError Implements ITagItem.InsertManualRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@BarCode", SqlDbType.NVarChar, ent.BarCode, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@BarCodePrinted", SqlDbType.TinyInt, ent.BarCodePrinted, ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CostPrice", SqlDbType.Float, ent.CostPrice, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@MarkUpPercentage", SqlDbType.Int, ent.MarkUpPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@MarkUpValue", SqlDbType.Float, ent.MarkUpValue, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PurchaseCode", SqlDbType.Int, ent.PurchaseCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseDetailCode", SqlDbType.Int, ent.PurchaseDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseDate", SqlDbType.DateTime, Format(ent.PurchaseDate, "yyyy-MM-dd"), ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchasePrice", SqlDbType.Float, ent.PurchasePrice, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SaleQuantity", SqlDbType.Float, ent.SaleQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SupplierGroupCode", SqlDbType.Int, ent.SupplierGroupCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, ent.SupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagPrice", SqlDbType.Float, ent.TagPrice, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate", SqlDbType.Float, ent.SellRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsWeightable", SqlDbType.TinyInt, ent.IsWeightable, ParameterDirection.Input)
            objSQLDal.AddParameter("@Weight", SqlDbType.Float, ent.Weight, ParameterDirection.Input)
            objSQLDal.AddParameter("@AllowSellAsFree", SqlDbType.TinyInt, ent.AllowSellAsFree, ParameterDirection.Input)
            objSQLDal.AddParameter("@MaxQuantity", SqlDbType.Float, ent.MaxQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@MinQuantity", SqlDbType.Float, ent.MinQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReOrderQuantityLevel", SqlDbType.Float, ent.ReOrderQuantityLevel, ParameterDirection.Input)
            objSQLDal.AddParameter("@MinReOrderQuantity", SqlDbType.Float, ent.MinReOrderQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsDeleted", SqlDbType.TinyInt, ent.IsDeleted, ParameterDirection.Input)
            objSQLDal.AddParameter("@SecreatCode", SqlDbType.NVarChar, ent.SecreatCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@StockEntryType", SqlDbType.TinyInt, ent.StockEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCommission", SqlDbType.Float, ent.SalesManCommission, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionQuantity", SqlDbType.Float, ent.ProductionQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseReturnQuantity", SqlDbType.Float, ent.PurchaseReturnQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesReturnQuantity", SqlDbType.Float, ent.SalesReturnQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ImageName", SqlDbType.NVarChar, ent.ImageName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ProductionHeaderCode", SqlDbType.Int, ent.ProductionHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionDetailCode", SqlDbType.Int, ent.ProductionDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderDetailCode", SqlDbType.Int, ent.JobOrderDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@WholeSalesRate", SqlDbType.Float, ent.WholeSalesRate, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstTagItem_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal ent As Entities.TagItem) As DBError Implements ITagItem.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@BarCode", SqlDbType.NVarChar, ent.BarCode, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, ent.SupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ShortName", SqlDbType.NVarChar, ent.ShortName, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CostPrice", SqlDbType.Float, ent.CostPrice, ParameterDirection.Input)
            objSQLDal.AddParameter("@MarkUpPercentage", SqlDbType.Int, ent.MarkUpPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@MarkUpValue", SqlDbType.Float, ent.MarkUpValue, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchasePrice", SqlDbType.Float, ent.PurchasePrice, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagPrice", SqlDbType.Float, ent.TagPrice, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate", SqlDbType.Float, ent.SellRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseDate", SqlDbType.DateTime, Format(ent.PurchaseDate, "yyyy-MM-dd"), ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@IsWeightable", SqlDbType.TinyInt, ent.IsWeightable, ParameterDirection.Input)
            objSQLDal.AddParameter("@Weight", SqlDbType.Float, ent.Weight, ParameterDirection.Input)
            objSQLDal.AddParameter("@AllowSellAsFree", SqlDbType.TinyInt, ent.AllowSellAsFree, ParameterDirection.Input)

            objSQLDal.AddParameter("@MaxQuantity", SqlDbType.Float, ent.MaxQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@MinQuantity", SqlDbType.Float, ent.MinQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReOrderQuantityLevel", SqlDbType.Float, ent.ReOrderQuantityLevel, ParameterDirection.Input)
            objSQLDal.AddParameter("@MinReOrderQuantity", SqlDbType.Float, ent.MinReOrderQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsDeleted", SqlDbType.TinyInt, ent.IsDeleted, ParameterDirection.Input)

            objSQLDal.AddParameter("@SecreatCode", SqlDbType.NVarChar, ent.SecreatCode, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@StockEntryType", SqlDbType.TinyInt, ent.StockEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCommission", SqlDbType.Float, ent.SalesManCommission, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ImageName", SqlDbType.NVarChar, ent.ImageName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@WholeSalesRate", SqlDbType.Float, ent.WholeSalesRate, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstTagItem_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecords(ByVal btyShowCompanyWiseRecords As Byte, ByVal btyStockEntryType As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITagItem.SelectAllRecords

        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@btyStockEntryType", SqlDbType.TinyInt, btyStockEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstTagItem_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try


    End Function

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ITagItem.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstTagItem_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCustomerWiseSoldItemHelp(ByVal intCompanyCode As Integer, _
                                            ByVal btyShowCompanyWiseItem As Byte, _
                                            ByVal intCustomerCode As Integer) As System.Data.DataTable Implements ITagItem.SelectCustomerWiseSoldItemHelp

        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.Int, btyShowCompanyWiseItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstTagItem_CustomerWiseSoldItemHelp", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function


    Public Function GetRecordByBarCode(ByVal strBarcode As String) As Entities.TagItem Implements ITagItem.GetRecordByBarCode
        Dim dtb As New DataTable
        Dim ent As New Entities.TagItem
        Dim objSQLDal As New SQLDAL


        Try

            objSQLDal.AddParameter("@BarCode", SqlDbType.Text, strBarcode, ParameterDirection.Input, 20)
            dtb = objSQLDal.ExecuteDataTable("mstTagItem_GetRecordByBarCode", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then

                With ent

                    .BarCode = CStr(dtb.Rows(0).Item("BarCode"))
                    .BarCodePrinted = CByte(dtb.Rows(0).Item("BarCodePrinted"))
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ColorCode = CInt(dtb.Rows(0).Item("ColorCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .CostPrice = CDbl(dtb.Rows(0).Item("CostPrice"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .ItemCode = CStr(dtb.Rows(0).Item("ItemCode"))
                    .MarkUpPercentage = CDbl(dtb.Rows(0).Item("MarkUpPercentage"))
                    .MarkUpPercentage = CInt(dtb.Rows(0).Item("MarkUpPercentage"))
                    .MarkUpValue = CDbl(dtb.Rows(0).Item("MarkUpValue"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .PurchaseCode = CInt(dtb.Rows(0).Item("PurchaseCode"))
                    .PurchaseDate = CDate(dtb.Rows(0).Item("PurchaseDate"))
                    .Quantity = CDbl(dtb.Rows(0).Item("Quantity"))
                    .Pcs = CDbl(dtb.Rows(0).Item("Pcs"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .SaleQuantity = CDbl(dtb.Rows(0).Item("SaleQuantity"))
                    .ShortName = CStr(dtb.Rows(0).Item("ShortName"))
                    .SizeCode = CInt(dtb.Rows(0).Item("SizeCode"))
                    .DesignCode = CInt(dtb.Rows(0).Item("DesignCode"))
                    .SupplierCode = CInt(dtb.Rows(0).Item("SupplierCode"))
                    .SupplierGroupCode = CInt(dtb.Rows(0).Item("SupplierGroupCode"))
                    .TagPrice = CDbl(dtb.Rows(0).Item("TagPrice"))
                    .SellRate = CDbl(dtb.Rows(0).Item("TagPrice"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .PurchasePrice = CDbl(dtb.Rows(0).Item("PurchasePrice"))
                    .Weight = CDbl(dtb.Rows(0).Item("Weight"))
                    .IsWeightable = CByte(dtb.Rows(0).Item("IsWeightable"))
                    .AllowSellAsFree = CByte(dtb.Rows(0).Item("AllowSellAsFree"))
                    .MinQuantity = CDbl(dtb.Rows(0).Item("MinQuantity"))
                    .MaxQuantity = CDbl(dtb.Rows(0).Item("MaxQuantity"))
                    .MinReOrderQuantity = CDbl(dtb.Rows(0).Item("MinReOrderQuantity"))
                    .ReOrderQuantityLevel = CDbl(dtb.Rows(0).Item("ReOrderQuantityLevel"))
                    .IsDeleted = CByte(dtb.Rows(0).Item("IsDeleted"))
                    .SecreatCode = CStr(dtb.Rows(0).Item("SecreatCode"))
                    .StockEntryType = CByte(dtb.Rows(0).Item("StockEntryType"))
                    .SalesManCommission = CDbl(dtb.Rows(0).Item("SalesManCommission"))
                    .ProductionQuantity = CDbl(dtb.Rows(0).Item("ProductionQuantity"))
                    .LotNoCode = CInt(dtb.Rows(0).Item("LotNoCode"))
                    .PurchaseReturnQuantity = CDbl(dtb.Rows(0).Item("PurchaseReturnQuantity"))
                    .SalesReturnQuantity = CDbl(dtb.Rows(0).Item("SalesReturnQuantity"))
                    .CurrentStock = CDbl(dtb.Rows(0).Item("CurrentStock"))
                    .ImageName = CStr(dtb.Rows(0).Item("ImageName"))
                    .ProductionHeaderCode = CInt(dtb.Rows(0).Item("ProductionHeaderCode"))
                    .ProductionDetailCode = CInt(dtb.Rows(0).Item("ProductionDetailCode"))
                    .JobOrderDetailCode = CInt(dtb.Rows(0).Item("JobOrderDetailCode"))
                    .WholeSalesRate = CDbl(dtb.Rows(0).Item("WholeSalesRate"))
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

    Public Function SelectAllRecordsForHelp() As System.Data.DataTable Implements ITagItem.SelectAllRecordsForHelp
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstTagItemHelp_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSupplierWisePurchaseItemHelp(ByVal intCompanyCode As Integer, _
                                                       ByVal intPurchaseCode As Integer, _
                                                       ByVal intSupplierCode As Integer, _
                                                       ByVal btyEntryType As Byte) As System.Data.DataTable Implements ITagItem.SelectSupplierWisePurchaseItemHelp

        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseCode", SqlDbType.Int, intPurchaseCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SupplierCode", SqlDbType.Int, intSupplierCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@btyEntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstTagItem_SupplierWisePurchaseItemHelp", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetBarCodeWiseItem(ByVal strBarCode As String, ByVal BillDate As Date, ByVal btyShowCompanyWiseItem As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITagItem.GetBarCodeWiseItem
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@BarCode", SqlDbType.NVarChar, "%" + strBarCode, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Date", SqlDbType.DateTime, BillDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.TinyInt, btyShowCompanyWiseItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_GetItemByBarCode", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetBarCodeWiseReturnItem(ByVal strBarCode As String, ByVal btyShowCompanyWiseItem As Byte, ByVal intCompanyCode As Integer, ByVal intCustomerCode As Integer) As System.Data.DataTable Implements ITagItem.GetBarCodeWiseReturnItem
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@BarCode", SqlDbType.NVarChar, "%" + strBarCode, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.TinyInt, btyShowCompanyWiseItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_GetReturnItemByBarCode", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectRetailSoldItemHelp(ByVal intCompanyCode As Integer, ByVal btyShowCompanyWiseItem As Byte, ByVal intCustomerCode As Integer) As System.Data.DataTable Implements ITagItem.SelectRetailSoldItemHelp
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.Int, btyShowCompanyWiseItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstTagItem_RetailSoldItemHelp", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetBarCodeWiseReturnItemFromStock(ByVal strBarCode As String) As System.Data.DataTable Implements ITagItem.GetBarCodeWiseReturnItemFromStock
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@BarCode", SqlDbType.NVarChar, "%" + strBarCode, ParameterDirection.Input, 25)

            Return objSQLDal.ExecuteDataTable("PROC_GetReturnItemByBarCodeFromStock", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordsWithImage() As System.Data.DataTable Implements ITagItem.SelectAllRecordsWithImage

        Dim objSQLDal As New SQLDAL
        Try

            Return objSQLDal.ExecuteDataTable("mstTagItem_SelectAllRecordWithImage", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateBarcodePrintStatus(ByVal intCode As Integer) As DBError Implements ITagItem.UpdateBarcodePrintStatus
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstTagItem_UpdatePrintStatus", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateProductionQuantity(ByVal intTagItemCode As Integer, ByVal dblProductionQuantity As Double) As DBError Implements ITagItem.UpdateProductionQuantity
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, intTagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionQuantity", SqlDbType.Int, dblProductionQuantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstTagItem_UpdateProdcutionQuantity", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try


    End Function

    Public Function GetTagItemByCode(ByVal intCode As Integer, ByVal BillDate As Date, ByVal btyShowCompanyWiseItem As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ITagItem.GetTagItemByCode
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@Code", SqlDbType.NVarChar, intCode, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@Date", SqlDbType.DateTime, BillDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowCompanyWiseItem", SqlDbType.TinyInt, btyShowCompanyWiseItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("PROC_GetItemByCode", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class