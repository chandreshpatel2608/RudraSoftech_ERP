Imports Entities
Public Class PrintBarCode
    Inherits BaseBusinessComponent
    Implements IPrintBarCode

    Public Function InsertRecord(ByVal ent As Entities.PrintBarCode) As DBError Implements IPrintBarCode.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@BarCode1", SqlDbType.NVarChar, ent.BarCode1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Brand1", SqlDbType.NVarChar, ent.Brand1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Color1", SqlDbType.NVarChar, ent.Color1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyName1", SqlDbType.NVarChar, ent.CompanyName1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Department1", SqlDbType.NVarChar, ent.Department1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemCategory1", SqlDbType.NVarChar, ent.ItemCategory1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemShortName1", SqlDbType.NVarChar, ent.ItemShortName1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemName1", SqlDbType.NVarChar, ent.ItemName1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MRP1", SqlDbType.Float, ent.MRP1, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pattern1", SqlDbType.NVarChar, ent.Pattern1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PurchaseDate1", SqlDbType.DateTime, ent.PurchaseDate1, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity1", SqlDbType.Float, ent.Quantity1, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo1", SqlDbType.NVarChar, ent.ReferenceNo1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SecreateCode1", SqlDbType.NVarChar, ent.SecreateCode1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Size1", SqlDbType.NVarChar, ent.Size1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Style1", SqlDbType.NVarChar, ent.Style1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SupplierCode1", SqlDbType.NVarChar, ent.SupplierCode1, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@CostPrice1", SqlDbType.Float, ent.CostPrice1, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate1", SqlDbType.Float, ent.SellRate1, ParameterDirection.Input)

            objSQLDal.AddParameter("@BarCode2", SqlDbType.NVarChar, ent.BarCode2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Brand2", SqlDbType.NVarChar, ent.Brand2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Color2", SqlDbType.NVarChar, ent.Color2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyName2", SqlDbType.NVarChar, ent.CompanyName2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Department2", SqlDbType.NVarChar, ent.Department2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemCategory2", SqlDbType.NVarChar, ent.ItemCategory2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemShortName2", SqlDbType.NVarChar, ent.ItemShortName2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemName2", SqlDbType.NVarChar, ent.ItemName2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MRP2", SqlDbType.Float, ent.MRP2, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pattern2", SqlDbType.NVarChar, ent.Pattern2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PurchaseDate2", SqlDbType.DateTime, ent.PurchaseDate2, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity2", SqlDbType.Float, ent.Quantity2, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo2", SqlDbType.NVarChar, ent.ReferenceNo2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SecreateCode2", SqlDbType.NVarChar, ent.SecreateCode2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Size2", SqlDbType.NVarChar, ent.Size2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Style2", SqlDbType.NVarChar, ent.Style2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SupplierCode2", SqlDbType.NVarChar, ent.SupplierCode2, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@CostPrice2", SqlDbType.Float, ent.CostPrice2, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate2", SqlDbType.Float, ent.SellRate2, ParameterDirection.Input)

            objSQLDal.AddParameter("@BarCode3", SqlDbType.NVarChar, ent.BarCode3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Brand3", SqlDbType.NVarChar, ent.Brand3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Color3", SqlDbType.NVarChar, ent.Color3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyName3", SqlDbType.NVarChar, ent.CompanyName3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Department3", SqlDbType.NVarChar, ent.Department3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemCategory3", SqlDbType.NVarChar, ent.ItemCategory3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemShortName3", SqlDbType.NVarChar, ent.ItemShortName3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemName3", SqlDbType.NVarChar, ent.ItemName3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MRP3", SqlDbType.Float, ent.MRP3, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pattern3", SqlDbType.NVarChar, ent.Pattern3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PurchaseDate3", SqlDbType.DateTime, ent.PurchaseDate3, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity3", SqlDbType.Float, ent.Quantity3, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo3", SqlDbType.NVarChar, ent.ReferenceNo3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SecreateCode3", SqlDbType.NVarChar, ent.SecreateCode3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Size3", SqlDbType.NVarChar, ent.Size3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Style3", SqlDbType.NVarChar, ent.Style3, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SupplierCode3", SqlDbType.NVarChar, ent.SupplierCode3, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@CostPrice3", SqlDbType.Float, ent.CostPrice3, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate3", SqlDbType.Float, ent.SellRate3, ParameterDirection.Input)

            objSQLDal.AddParameter("@BarCode4", SqlDbType.NVarChar, ent.BarCode4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Brand4", SqlDbType.NVarChar, ent.Brand4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Color4", SqlDbType.NVarChar, ent.Color4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyName4", SqlDbType.NVarChar, ent.CompanyName4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Department4", SqlDbType.NVarChar, ent.Department4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemCategory4", SqlDbType.NVarChar, ent.ItemCategory4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemShortName4", SqlDbType.NVarChar, ent.ItemShortName4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemName4", SqlDbType.NVarChar, ent.ItemName4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MRP4", SqlDbType.Float, ent.MRP4, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pattern4", SqlDbType.NVarChar, ent.Pattern4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PurchaseDate4", SqlDbType.DateTime, ent.PurchaseDate4, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity4", SqlDbType.Float, ent.Quantity4, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo4", SqlDbType.NVarChar, ent.ReferenceNo4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SecreateCode4", SqlDbType.NVarChar, ent.SecreateCode4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Size4", SqlDbType.NVarChar, ent.Size4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Style4", SqlDbType.NVarChar, ent.Style4, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SupplierCode4", SqlDbType.NVarChar, ent.SupplierCode4, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@CostPrice4", SqlDbType.Float, ent.CostPrice4, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate4", SqlDbType.Float, ent.SellRate4, ParameterDirection.Input)

            objSQLDal.AddParameter("@BarCode5", SqlDbType.NVarChar, ent.BarCode5, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Brand5", SqlDbType.NVarChar, ent.Brand5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Color5", SqlDbType.NVarChar, ent.Color5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CompanyName5", SqlDbType.NVarChar, ent.CompanyName5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Department5", SqlDbType.NVarChar, ent.Department5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemCategory5", SqlDbType.NVarChar, ent.ItemCategory5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemShortName5", SqlDbType.NVarChar, ent.ItemShortName5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@ItemName5", SqlDbType.NVarChar, ent.ItemName5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@MRP5", SqlDbType.Float, ent.MRP5, ParameterDirection.Input)
            objSQLDal.AddParameter("@Pattern5", SqlDbType.NVarChar, ent.Pattern5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@PurchaseDate5", SqlDbType.DateTime, ent.PurchaseDate5, ParameterDirection.Input)
            objSQLDal.AddParameter("@Quantity5", SqlDbType.Float, ent.Quantity5, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo5", SqlDbType.NVarChar, ent.ReferenceNo5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SecreateCode5", SqlDbType.NVarChar, ent.SecreateCode5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Size5", SqlDbType.NVarChar, ent.Size5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Style5", SqlDbType.NVarChar, ent.Style5, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@SupplierCode5", SqlDbType.NVarChar, ent.SupplierCode5, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@CostPrice5", SqlDbType.Float, ent.CostPrice5, ParameterDirection.Input)
            objSQLDal.AddParameter("@SellRate5", SqlDbType.Float, ent.SellRate5, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("MSTPRINTTAG_ADD", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord() As DBError Implements IPrintBarCode.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objDBError = objSQLDal.ExecuteNonQuery("MSTPRINTTAG_UPDATE", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As System.Data.DataTable Implements IPrintBarCode.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("MSTPRINTTAG_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertManualLabelRecord(ByVal ent As Entities.ManualLabelPrint) As DBError Implements IPrintBarCode.InsertManualLabelRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@FirstLineNo1", SqlDbType.NVarChar, ent.FirstLineNo1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FirstLineNo2", SqlDbType.NVarChar, ent.FirstLineNo2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FirstLineNo3", SqlDbType.NVarChar, ent.FirstLineNo3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FirstLineNo4", SqlDbType.NVarChar, ent.FirstLineNo4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FirstLineNo5", SqlDbType.NVarChar, ent.FirstLineNo5, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@SecondLineNo1", SqlDbType.NVarChar, ent.SecondLineNo1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SecondLineNo2", SqlDbType.NVarChar, ent.SecondLineNo2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SecondLineNo3", SqlDbType.NVarChar, ent.SecondLineNo3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SecondLineNo4", SqlDbType.NVarChar, ent.SecondLineNo4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@SecondLineNo5", SqlDbType.NVarChar, ent.SecondLineNo5, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@ThirdLineNo1", SqlDbType.NVarChar, ent.ThirdLineNo1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ThirdLineNo2", SqlDbType.NVarChar, ent.ThirdLineNo2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ThirdLineNo3", SqlDbType.NVarChar, ent.ThirdLineNo3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ThirdLineNo4", SqlDbType.NVarChar, ent.ThirdLineNo4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ThirdLineNo5", SqlDbType.NVarChar, ent.ThirdLineNo5, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@ForthLineNo1", SqlDbType.NVarChar, ent.ForthLineNo1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ForthLineNo2", SqlDbType.NVarChar, ent.ForthLineNo2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ForthLineNo3", SqlDbType.NVarChar, ent.ForthLineNo3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ForthLineNo4", SqlDbType.NVarChar, ent.ForthLineNo4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@ForthLineNo5", SqlDbType.NVarChar, ent.ForthLineNo5, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@FifthLineNo1", SqlDbType.NVarChar, ent.FifthLineNo1, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FifthLineNo2", SqlDbType.NVarChar, ent.FifthLineNo2, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FifthLineNo3", SqlDbType.NVarChar, ent.FifthLineNo3, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FifthLineNo4", SqlDbType.NVarChar, ent.FifthLineNo4, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@FifthLineNo5", SqlDbType.NVarChar, ent.FifthLineNo5, ParameterDirection.Input, 50)


            objDBError = objSQLDal.ExecuteNonQuery("mstManualLabelPrint_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllManualLabelRecord() As System.Data.DataTable Implements IPrintBarCode.SelectAllManualLabelRecord
        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstManualLabelPrint_All", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
