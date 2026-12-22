Imports Entities

Public Class PurchaseDetail
    Inherits BaseBusinessComponent
    Implements IPurchaseDetail

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IPurchaseDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("TRANPURCHASEDETAIL_DELETE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.PurchaseDetail, ByVal intTagItemCode As Integer) As DBError Implements IPurchaseDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ColorCode", SqlDbType.Int, ent.ColorCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SizeCode", SqlDbType.Int, ent.SizeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LotNoCode", SqlDbType.Int, ent.LotNoCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@PurchaseRate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CostRate", SqlDbType.Float, ent.CostRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@MRPAmount", SqlDbType.Float, ent.MRPAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate", SqlDbType.Float, ent.SellRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAmount", SqlDbType.Float, ent.TotalAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.Text, ent.ReferenceNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@IsItemInExistingStock", SqlDbType.TinyInt, ent.IsItemInExistingStock, ParameterDirection.Input)
            objSQLDal.AddParameter("@SecreatCode", SqlDbType.Text, ent.SecreatCode, ParameterDirection.Input, 10)

            objSQLDal.AddParameter("@VatPercentage", SqlDbType.Float, ent.VatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VatAmount", SqlDbType.Float, ent.VatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVatPercentage", SqlDbType.Float, ent.AddVatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVatAmount", SqlDbType.Float, ent.AddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemShortName", SqlDbType.NVarChar, ent.ItemShortName, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DesignCode", SqlDbType.Int, ent.DesignCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SrNo", SqlDbType.VarChar, ent.SrNo, ParameterDirection.Input, 500)
            objSQLDal.AddParameter("@CompanyBarcode", SqlDbType.NVarChar, ent.CompanyBarcode, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@TagItemCode", SqlDbType.Int, intTagItemCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@WholeSalesRate", SqlDbType.Float, ent.WholeSalesRate, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("TRANPURCHASEDETAIL_ADD", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertTagItemRecords(ByVal HeaderCode As Integer, ByVal StockEntryType As Byte) As DBError
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@StockEntryType", SqlDbType.TinyInt, StockEntryType, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("Insert_mstTagItem_Purchase", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertSingleTagItemRecord(ByVal Code As Integer, ByVal StockEntryType As Byte, ByVal dblQuantity As Double, ByVal dblPcs As Double) As DBError
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, dblQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, dblPcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@StockEntryType", SqlDbType.TinyInt, StockEntryType, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("Insert_mstTagItem_Purchase_Detail", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal PassCode As Integer) As System.Data.DataTable Implements IPurchaseDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, PassCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("TRANPURCHASEDETAIL_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PurchaseDetail Implements IPurchaseDetail.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.PurchaseDetail
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranPurchaseDetail_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .ColorCode = CInt(dtb.Rows(0).Item("ColorCode"))
                    .LotNoCode = CInt(dtb.Rows(0).Item("LotNoCode"))
                    .CostRate = CDbl(dtb.Rows(0).Item("CostRate"))
                    .HeaderCode = CInt(dtb.Rows(0).Item("HeaderCode"))
                    .ItemCode = CInt(dtb.Rows(0).Item("ItemCode"))
                    .MRPAmount = CDbl(dtb.Rows(0).Item("MRPAmount"))
                    .Quantity = CDbl(dtb.Rows(0).Item("Quantity"))
                    .Pcs = CDbl(dtb.Rows(0).Item("Pcs"))
                    .Rate = CDbl(dtb.Rows(0).Item("PurchaseRate"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .SellRate = CDbl(dtb.Rows(0).Item("SellRate"))
                    .SizeCode = CInt(dtb.Rows(0).Item("SizeCode"))
                    .TotalAmount = CDbl(dtb.Rows(0).Item("TotalAmount"))
                    .SecreatCode = CStr(dtb.Rows(0).Item("SecreatCode"))
                    .AddVatPercentage = CDbl(dtb.Rows(0).Item("AddVatPercentage"))
                    .AddVatAmount = CDbl(dtb.Rows(0).Item("AddVatAmount"))
                    .VatPercentage = CDbl(dtb.Rows(0).Item("VatPercentage"))
                    .VatAmount = CDbl(dtb.Rows(0).Item("VatAmount"))
                    .CSTPercentage = CDbl(dtb.Rows(0).Item("CSTPercentage"))
                    .CSTAmount = CDbl(dtb.Rows(0).Item("CSTAmount"))
                    .ItemShortName = CStr(dtb.Rows(0).Item("ItemShortName"))
                    .DesignCode = CInt(dtb.Rows(0).Item("DesignCode"))
                    .CompanyBarcode = CStr(dtb.Rows(0).Item("CompanyBarcode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.PurchaseDetail) As DBError Implements IPurchaseDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@MRPAmount", SqlDbType.Float, ent.MRPAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate", SqlDbType.Float, ent.SellRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Rate", SqlDbType.Float, ent.Rate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CostRate", SqlDbType.Float, ent.CostRate, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity", SqlDbType.Float, ent.Quantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pcs", SqlDbType.Float, ent.Pcs, ParameterDirection.Input)
            objSQLDal.AddParameter("@TotalAmount", SqlDbType.Float, ent.TotalAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVatPercentage", SqlDbType.Float, ent.AddVatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@AddVatAmount", SqlDbType.Float, ent.AddVatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@VatPercentage", SqlDbType.Float, ent.VatPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@VatAmount", SqlDbType.Float, ent.VatAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ItemShortName", SqlDbType.NVarChar, ent.ItemShortName, ParameterDirection.Input, 15)

            objSQLDal.AddParameter("@CSTPercentage", SqlDbType.Float, ent.CSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CSTAmount", SqlDbType.Float, ent.CSTAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyBarcode", SqlDbType.NVarChar, ent.CompanyBarcode, ParameterDirection.Input, 25)

            objSQLDal.AddParameter("@ItemCode", SqlDbType.Int, ent.ItemCode, ParameterDirection.Input) 
            objSQLDal.AddParameter("@SerNo", SqlDbType.VarChar, ent.SrNo, ParameterDirection.Input, 500) 
            objSQLDal.AddParameter("@WholeSalesRate", SqlDbType.Float, ent.WholeSalesRate, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("TRANPURCHASEDETAIL_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class
