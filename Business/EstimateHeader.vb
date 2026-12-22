Imports Entities
Public Class EstimateHeader
    Inherits BaseBusinessComponent
    Implements IEstimateHeader

    Public Function DeleteRecordChalan(ByVal PassCode As Integer) As DBError Implements IEstimateHeader.DeleteRecordChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranChalan_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IEstimateHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.EstimateHeader) As DBError Implements IEstimateHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SGSTPercentage", SqlDbType.Float, ent.SGSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CGSTPercentage", SqlDbType.Float, ent.CGSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@SGST", SqlDbType.Float, ent.SGST, ParameterDirection.Input)
            objSQLDal.AddParameter("@CGST", SqlDbType.Float, ent.CGST, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecordChalan(ByVal ent As Entities.EstimateHeader) As DBError Implements IEstimateHeader.InsertRecordChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objDBError = objSQLDal.ExecuteNonQuery("tranChalan_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IEstimateHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranEstimateHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectAllRecordChalan(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IEstimateHeader.SelectAllRecordChalan
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranChalan_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements IEstimateHeader.SelectMaxBillNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateHeader_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectMaxBillNoChalan(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements IEstimateHeader.SelectMaxBillNoChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranChalan_GetMaxBillNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.EstimateHeader Implements IEstimateHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.EstimateHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranEstimateHeader_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .SalesManCode = CInt(dtb.Rows(0).Item("SalesManCode"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))

                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .CustomerName = CStr(dtb.Rows(0).Item("CustomerName"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityName = CStr(dtb.Rows(0).Item("CityName"))

                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    If dtb.Rows(0).Item("SGSTPercentage").ToString() <> "" Then
                        .SGSTPercentage = CDbl(dtb.Rows(0).Item("SGSTPercentage"))
                    End If
                    If dtb.Rows(0).Item("CGSTPercentage").ToString() <> "" Then
                        .CGSTPercentage = CDbl(dtb.Rows(0).Item("CGSTPercentage"))
                    End If
                    If dtb.Rows(0).Item("SGSTAmt").ToString() <> "" Then
                        .SGST = CDbl(dtb.Rows(0).Item("SGSTAmt"))
                    End If
                    If dtb.Rows(0).Item("CGSTAmt").ToString() <> "" Then
                        .CGST = CDbl(dtb.Rows(0).Item("CGSTAmt"))
                    End If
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
    Public Function SelectSingleRecordChalan(ByVal PassCode As Integer) As Entities.EstimateHeader Implements IEstimateHeader.SelectSingleRecordChalan
        Dim dtb As New DataTable
        Dim ent As New Entities.EstimateHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranChalan_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .SalesManCode = 0
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .CustomerName = CStr(dtb.Rows(0).Item("CustomerName"))
                    .Address1 = CStr(dtb.Rows(0).Item("Address1"))
                    .Address2 = CStr(dtb.Rows(0).Item("Address2"))
                    .CityName = CStr(dtb.Rows(0).Item("CityName"))
                    .AgentCode = 0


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
    Public Function UpdateRecord(ByVal ent As Entities.EstimateHeader) As DBError Implements IEstimateHeader.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.Int, ent.DocumentNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)


            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)

            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@SGSTPercentage", SqlDbType.Float, ent.SGSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@CGSTPercentage", SqlDbType.Float, ent.CGSTPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@SGST", SqlDbType.Float, ent.SGST, ParameterDirection.Input)
            objSQLDal.AddParameter("@CGST", SqlDbType.Float, ent.CGST, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranEstimateHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function UpdateRecordChalan(ByVal ent As Entities.EstimateHeader) As DBError Implements IEstimateHeader.UpdateRecordChalan
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.Int, ent.DocumentNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@CustomerName", SqlDbType.NVarChar, ent.CustomerName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Address1", SqlDbType.NVarChar, ent.Address1, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Address2", SqlDbType.NVarChar, ent.Address2, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@CityName", SqlDbType.NVarChar, ent.CityName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranChalan_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function PrintEstimate(ByVal Code As Integer) As System.Data.DataTable Implements IEstimateHeader.PrintEstimate
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_EstimatePrint", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function PrintEstimateChalan(ByVal Code As Integer) As System.Data.DataTable Implements IEstimateHeader.PrintEstimateChalan
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_ChalanPrint", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class

