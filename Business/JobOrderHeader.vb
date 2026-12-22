Imports Entities
Public Class JobOrderHeader
    Inherits BaseBusinessComponent
    Implements IJobOrderHeader

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IJobOrderHeader.DeleteRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranJobOrderHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JobOrderHeader) As DBError Implements IJobOrderHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@GenerateSalesBill", SqlDbType.Int, ent.GenerateSalesBill, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@OrderReceivedUserCode", SqlDbType.Int, ent.OrderReceivedUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeliveryDate", SqlDbType.DateTime, ent.DeliveryDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, ent.WorkerCode, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("tranJobOrderHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function PrintJobOrder(ByVal PassCode As String) As System.Data.DataTable Implements IJobOrderHeader.PrintJobOrder
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_JobOrderPrint", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal btyEntryType As Byte, ByVal IntYearCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IJobOrderHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, IntYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobOrderHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer Implements IJobOrderHeader.SelectMaxDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, intVoucherTypeCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOrderHeader_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobOrderHeader Implements IJobOrderHeader.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.JobOrderHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranJobOrderHeader_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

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
                    .GenerateSalesBill = CByte(dtb.Rows(0).Item("GenerateSalesBill"))
                    .CustomerCode = CInt(dtb.Rows(0).Item("CustomerCode"))
                    .SalesManCode = CInt(dtb.Rows(0).Item("SalesManCode"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .RoundOffAmount = CDbl(dtb.Rows(0).Item("RoundOffAmount"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .AgentCode = CInt(dtb.Rows(0).Item("AgentCode"))
                    .EntryTime = CDate(dtb.Rows(0).Item("EntryTime"))
                    .DeliveryDate = CDate(dtb.Rows(0).Item("DeliveryDate"))
                    .OrderReceivedUserCode = CInt(dtb.Rows(0).Item("OrderReceivedUserCode"))
                    .WorkerCode = CInt(dtb.Rows(0).Item("WorkerCode"))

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

    Public Function UpdateRecord(ByVal ent As Entities.JobOrderHeader) As DBError Implements IJobOrderHeader.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@AgentCode", SqlDbType.Int, ent.AgentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, ent.CustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@EntryTime", SqlDbType.DateTime, ent.EntryTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@GenerateSalesBill", SqlDbType.Int, ent.GenerateSalesBill, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@RoundOffAmount", SqlDbType.Float, ent.RoundOffAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@SalesManCode", SqlDbType.Int, ent.SalesManCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@OrderReceivedUserCode", SqlDbType.Int, ent.OrderReceivedUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeliveryDate", SqlDbType.DateTime, ent.DeliveryDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, ent.WorkerCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOrderHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordForJobIssue(ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IJobOrderHeader.SelectAllRecordForJobIssue
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobOrderHeader_AllForJobIssue", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCustomerWisePendingJobOrderForSales(ByVal intCustomerCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IJobOrderHeader.SelectCustomerWisePendingJobOrderForSales
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobOrderHeader_PendingOrderForSale", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateBillImage(ByVal ent As Entities.JobOrderHeader) As DBError Implements IJobOrderHeader.UpdateBillImage
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@BillImage", SqlDbType.Image, ent.BillImage, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOrderHeader_UpdateBillImage", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function
End Class
