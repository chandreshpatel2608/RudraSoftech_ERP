Imports Entities
Public Class JobInHeader
    Inherits BaseBusinessComponent
    Implements IJobInHeader

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IJobInHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranJobInHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JobInHeader, ByVal intCashLedgerAccount As Integer, ByVal intProductionLedgerAccount As Integer) As DBError Implements IJobInHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)

            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DocumentNoPrefix", SqlDbType.NVarChar, ent.DocumentNoPrefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@DocumentNoSufix", SqlDbType.NVarChar, ent.DocumentNoSufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, ent.BillNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@BillType", SqlDbType.TinyInt, ent.BillType, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, ent.WorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOutHeaderCode", SqlDbType.Int, ent.JobOutHeaderCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@NextProcessCode", SqlDbType.Int, ent.NextProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProcessStatus", SqlDbType.Int, ent.ProcessStatus, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@CashLedgerAccount", SqlDbType.Int, intCashLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionLedgerAccount", SqlDbType.Int, intProductionLedgerAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@NextProcessWorkerCode", SqlDbType.Int, ent.NextProcessWorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 25)

            objSQLDal.AddParameter("@ImageName", SqlDbType.NVarChar, ent.ImageName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@JobOrderCode", SqlDbType.Int, ent.JobOrderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionAccountCode", SqlDbType.Int, ent.ProductionAccountCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intYearCode As Integer, ByVal EntryType As Byte) As System.Data.DataTable Implements IJobInHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobInHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements IJobInHeader.SelectMaxDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInHeader_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobInHeader Implements IJobInHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.JobInHeader
        Dim objSQLDal As New SQLDAL


        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranJobInHeader_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent

                    .BillNo = CStr(dtb.Rows(0).Item("BillNo"))
                    .BillType = CByte(dtb.Rows(0).Item("BillType"))
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DiscountAmount = CDbl(dtb.Rows(0).Item("DiscountAmount"))
                    .DiscountPercentage = CDbl(dtb.Rows(0).Item("DiscountPercentage"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .GrossAmount = CDbl(dtb.Rows(0).Item("GrossAmount"))
                    .JobOutHeaderCode = CInt(dtb.Rows(0).Item("JobOutHeaderCode"))
                    .NetAmount = CDbl(dtb.Rows(0).Item("NetAmount"))
                    .NextProcessCode = CInt(dtb.Rows(0).Item("NextProcessCode"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .ProcessStatus = CByte(dtb.Rows(0).Item("ProcessStatus"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .WorkerCode = CInt(dtb.Rows(0).Item("WorkerCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .NextProcessWorkerCode = CInt(dtb.Rows(0).Item("NextProcessWorkerCode"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .ImageName = CStr(dtb.Rows(0).Item("ImageName"))
                    .JobOrderCode = CInt(dtb.Rows(0).Item("JobOrderCode"))
                    .ProductionAccountCode = CInt(dtb.Rows(0).Item("ProductionAccountCode"))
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

    Public Function UpdateRecord(ByVal ent As Entities.JobInHeader, ByVal intCashLedgerAccount As Integer, ByVal intProductionLedgerAccount As Integer) As DBError Implements IJobInHeader.UpdateRecord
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
            objSQLDal.AddParameter("@BillNo", SqlDbType.NVarChar, ent.BillNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@BillType", SqlDbType.TinyInt, ent.BillType, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)

            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, ent.WorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOutHeaderCode", SqlDbType.Int, ent.JobOutHeaderCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@DiscountPercentage", SqlDbType.Float, ent.DiscountPercentage, ParameterDirection.Input)
            objSQLDal.AddParameter("@DiscountAmount", SqlDbType.Float, ent.DiscountAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@GrossAmount", SqlDbType.Float, ent.GrossAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@NetAmount", SqlDbType.Float, ent.NetAmount, ParameterDirection.Input)

            objSQLDal.AddParameter("@NextProcessCode", SqlDbType.Int, ent.NextProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProcessStatus", SqlDbType.Int, ent.ProcessStatus, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)

            objSQLDal.AddParameter("@CashLedgerAccount", SqlDbType.Int, intCashLedgerAccount, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionLedgerAccount", SqlDbType.Int, intProductionLedgerAccount, ParameterDirection.Input)

            objSQLDal.AddParameter("@NextProcessWorkerCode", SqlDbType.Int, ent.NextProcessWorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 25)
            objSQLDal.AddParameter("@ImageName", SqlDbType.NVarChar, ent.ImageName, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@JobOrderCode", SqlDbType.Int, ent.JobOrderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProductionAccountCode", SqlDbType.Int, ent.ProductionAccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobInHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function PrintBill(ByVal Code As Integer) As System.Data.DataTable Implements IJobInHeader.PrintBill
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_JobReceivedPrint", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class