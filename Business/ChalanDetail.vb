Imports Entities

Public Class ChalanDetail
    Inherits BaseBusinessComponent
    Implements IChalanDetail


    Public Function InsertSalesDetailRecord(ByVal ent As Entities.SalesDetail) As DBError Implements IChalanDetail.InsertSalesDetailRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreeQuantity", SqlDbType.Float, ent.FreeQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)

            objSQLDal.AddParameter("@LessPercentage", SqlDbType.Float, ent.LessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@LessAmount", SqlDbType.Float, ent.LessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddCharges", SqlDbType.Float, ent.AddCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProfitAmount", SqlDbType.Float, ent.ProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemNotes", SqlDbType.NVarChar, ent.ItemNotes, ParameterDirection.Input, 500)
            objSQLDal.AddParameter("@QuantityDescription", SqlDbType.Text, ent.QuantityDescription, ParameterDirection.Input, 1000)
            objSQLDal.AddParameter("@IsReturnItem", SqlDbType.TinyInt, ent.IsReturnItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemName", SqlDbType.NVarChar, ent.ItemName, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesStockEntryType", SqlDbType.TinyInt, ent.SalesStockEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Delivered", SqlDbType.TinyInt, ent.Delivered, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderDetailCode", SqlDbType.Int, ent.JobOrderDetailCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("TRANSALESDETAIL_ADD", CommandType.StoredProcedure, True)
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal PassCode As Integer) As System.Data.DataTable Implements IChalanDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("TRANSALESDETAIL_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SalesDetail Implements IChalanDetail.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.SalesDetail
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranSalesDetail_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .AddCharges = CDbl(dtb.Rows(0).Item("AddCharges"))
                    .AddVATAmount = CDbl(dtb.Rows(0).Item("AddVATAmount"))
                    .AddVATPercentage = CDbl(dtb.Rows(0).Item("AddVATPercentage"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
                    .HeaderCode = CInt(dtb.Rows(0).Item("HeaderCode"))
                    .ItemNotes = CStr(dtb.Rows(0).Item("ItemNotes"))
                    .LessAmount = CDbl(dtb.Rows(0).Item("LessAmount"))
                    .LessPercentage = CDbl(dtb.Rows(0).Item("LessPercentage"))
                    .NetRate = CDbl(dtb.Rows(0).Item("NetRate"))
                    .Pcs = CDbl(dtb.Rows(0).Item("Pcs"))
                    .ProfitAmount = CDbl(dtb.Rows(0).Item("ProfitAmount"))
                    .Quantity = CDbl(dtb.Rows(0).Item("Quantity"))
                    .FreeQuantity = CDbl(dtb.Rows(0).Item("FreeQuantity"))
                    .QuantityDescription = CStr(dtb.Rows(0).Item("QuantityDescription"))
                    .Rate = CDbl(dtb.Rows(0).Item("Rate"))
                    .TagItemCode = CInt(dtb.Rows(0).Item("TagItemCode"))
                    .VATAmount = CDbl(dtb.Rows(0).Item("VATAmount"))
                    .VATPercentage = CDbl(dtb.Rows(0).Item("VATPercentage"))
                    .IsReturnItem = CByte(dtb.Rows(0).Item("IsReturnItem"))
                    .ItemCode = CInt(dtb.Rows(0).Item("ItemCode"))
                    .ItemName = CStr(dtb.Rows(0).Item("ItemName"))
                    .ColorCode = CInt(dtb.Rows(0).Item("ColorCode"))
                    .DesignCode = CInt(dtb.Rows(0).Item("DesignCode"))
                    .LotNoCode = CInt(dtb.Rows(0).Item("LotNoCode"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .CSTAmount = CDbl(dtb.Rows(0).Item("CSTAmount"))
                    .SalesStockEntryType = CByte(dtb.Rows(0).Item("SalesStockEntryType"))
                    .Delivered = CByte(dtb.Rows(0).Item("Delivered"))
                    .SalesManCode = CInt(dtb.Rows(0).Item("SalesManCode"))
                    .JobOrderDetailCode = CInt(dtb.Rows(0).Item("JobOrderDetailCode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.SalesDetail) As DBError Implements IChalanDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DrRate", SqlDbType.Float, ent.DRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DrAmt", SqlDbType.Float, ent.DAmt, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddCharges", SqlDbType.Float, ent.AddCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("TRANSALESDETAIL_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteSingleRecord(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double, ByVal FreeQuantity As Double, ByVal IsReturnItem As Byte) As DBError Implements IChalanDetail.DeleteSingleRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreeQuantity", SqlDbType.Float, FreeQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsReturnItem", SqlDbType.TinyInt, IsReturnItem, ParameterDirection.Input) 
            objDBError = objSQLDal.ExecuteNonQuery("tranSalesDetail_DeleteSingleRecord", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function DeleteTempSalesItemRecord(ByVal intItemCode As Integer, ByVal intUserCode As Integer) As DBError Implements IChalanDetail.DeleteTempSalesItemRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, intItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tmpItemSales_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertTempSalesItemRecord(ByVal intItemCode As Integer, ByVal intUserCode As Integer, ByVal dblQuantity As Double) As DBError Implements IChalanDetail.InsertTempSalesItemRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, intItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, dblQuantity, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tmpItemSales_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteAllTempSalesItemRecords(ByVal intUserCode As Integer) As DBError Implements IChalanDetail.DeleteAllTempSalesItemRecords
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tmpItemSalesAll_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function InsertSalesIllegalRecord(ByVal ent As Entities.SalesDetail) As DBError Implements IChalanDetail.InsertSalesIllegalRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreeQuantity", SqlDbType.Float, ent.FreeQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)

            objSQLDal.AddParameter("@LessPercentage", SqlDbType.Float, ent.LessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@LessAmount", SqlDbType.Float, ent.LessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddCharges", SqlDbType.Float, ent.AddCharges, ParameterDirection.Input)

            objSQLDal.AddParameter("@VATPercentage", SqlDbType.Float, ent.VATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATPercentage", SqlDbType.Float, ent.AddVATPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProfitAmount", SqlDbType.Float, ent.ProfitAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemNotes", SqlDbType.NVarChar, ent.ItemNotes, ParameterDirection.Input, 500)
            objSQLDal.AddParameter("@QuantityDescription", SqlDbType.Text, ent.QuantityDescription, ParameterDirection.Input, 1000)
            objSQLDal.AddParameter("@IsReturnItem", SqlDbType.TinyInt, ent.IsReturnItem, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemName", SqlDbType.NVarChar, ent.ItemName, ParameterDirection.Input, 100)

            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesStockEntryType", SqlDbType.TinyInt, ent.SalesStockEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Delivered", SqlDbType.TinyInt, ent.Delivered, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderDetailCode", SqlDbType.Int, ent.JobOrderDetailCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranSalesDetailI_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordWithIllegal(ByVal PassCode As Integer) As System.Data.DataTable Implements IChalanDetail.SelectAllRecordWithIllegal
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input) 
            Return objSQLDal.ExecuteDataTable("tranSalesDetail_All_WithI", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteSingleRecordIllegal(ByVal PassCode As Integer, ByVal ItemCode As Integer, ByVal Quantity As Double, ByVal FreeQuantity As Double, ByVal IsReturnItem As Byte) As DBError Implements IChalanDetail.DeleteSingleRecordIllegal
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreeQuantity", SqlDbType.Float, FreeQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@IsReturnItem", SqlDbType.TinyInt, IsReturnItem, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesDetailI_DeleteSingleRecord", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecordIllegal(ByVal ent As Entities.SalesDetail) As DBError Implements IChalanDetail.UpdateRecordIllegal
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@LessPercentage", SqlDbType.Float, ent.LessPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@LessAmount", SqlDbType.Float, ent.LessAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetRate", SqlDbType.Float, ent.NetRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddCharges", SqlDbType.Float, ent.AddCharges, ParameterDirection.Input)
            objSQLDal.AddParameter("@VATAmount", SqlDbType.Float, ent.VATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVATAmount", SqlDbType.Float, ent.AddVATAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@FreeQuantity", SqlDbType.Float, ent.FreeQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Delivered", SqlDbType.TinyInt, ent.Delivered, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, ent.TagItemCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesDetailI_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateTagItemCodeAndStatus(ByVal intDetailCode As Integer, ByVal intTagItemCode As Integer, ByVal btyEntryType As Byte) As DBError Implements IChalanDetail.UpdateTagItemCodeAndStatus
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, intDetailCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, intTagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranSalesDetail_UpdateTagItemAndStatus", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecordIllegal(ByVal PassCode As Integer) As Entities.SalesDetail Implements IChalanDetail.SelectSingleRecordIllegal
        Dim dtb As New DataTable
        Dim ent As New Entities.SalesDetail
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranSalesDetailI_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .AddCharges = CDbl(dtb.Rows(0).Item("AddCharges"))
                    .AddVATAmount = CDbl(dtb.Rows(0).Item("AddVATAmount"))
                    .AddVATPercentage = CDbl(dtb.Rows(0).Item("AddVATPercentage"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
                    .HeaderCode = CInt(dtb.Rows(0).Item("HeaderCode"))
                    .ItemNotes = CStr(dtb.Rows(0).Item("ItemNotes"))
                    .LessAmount = CDbl(dtb.Rows(0).Item("LessAmount"))
                    .LessPercentage = CDbl(dtb.Rows(0).Item("LessPercentage"))
                    .NetRate = CDbl(dtb.Rows(0).Item("NetRate"))
                    .Pcs = CDbl(dtb.Rows(0).Item("Pcs"))
                    .ProfitAmount = CDbl(dtb.Rows(0).Item("ProfitAmount"))
                    .Quantity = CDbl(dtb.Rows(0).Item("Quantity"))
                    .FreeQuantity = CDbl(dtb.Rows(0).Item("FreeQuantity"))
                    .QuantityDescription = CStr(dtb.Rows(0).Item("QuantityDescription"))
                    .Rate = CDbl(dtb.Rows(0).Item("Rate"))
                    .TagItemCode = CInt(dtb.Rows(0).Item("TagItemCode"))
                    .VATAmount = CDbl(dtb.Rows(0).Item("VATAmount"))
                    .VATPercentage = CDbl(dtb.Rows(0).Item("VATPercentage"))
                    .IsReturnItem = CByte(dtb.Rows(0).Item("IsReturnItem"))
                    .ItemCode = CInt(dtb.Rows(0).Item("ItemCode"))
                    .ItemName = CStr(dtb.Rows(0).Item("ItemName"))
                    .ColorCode = CInt(dtb.Rows(0).Item("ColorCode"))
                    .DesignCode = CInt(dtb.Rows(0).Item("DesignCode"))
                    .LotNoCode = CInt(dtb.Rows(0).Item("LotNoCode"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .CSTAmount = CDbl(dtb.Rows(0).Item("CSTAmount"))
                    .SalesStockEntryType = CByte(dtb.Rows(0).Item("SalesStockEntryType"))
                    .Delivered = CByte(dtb.Rows(0).Item("Delivered"))
                    .SalesManCode = CInt(dtb.Rows(0).Item("SalesManCode"))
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
End Class
