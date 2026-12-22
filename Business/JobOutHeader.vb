Imports Entities
Public Class JobOutHeader
    Inherits BaseBusinessComponent
    Implements IJobOutHeader


    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IJobOutHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.JobOutHeader) As DBError Implements IJobOutHeader.InsertRecord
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
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeliveryDate", SqlDbType.DateTime, ent.DeliveryDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, ent.WorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProcessCode", SqlDbType.Int, ent.ProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, ent.Status, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PurchaseHeaderCode", SqlDbType.Int, ent.PurchaseHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculateAverageQuantity", SqlDbType.TinyInt, ent.CalculateAverageQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderCode", SqlDbType.Int, ent.JobOrderCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal EntryType As Byte) As System.Data.DataTable Implements IJobOutHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, EntryType, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobOutHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectMaxDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements IJobOutHeader.SelectMaxDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutHeader_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.JobOutHeader Implements IJobOutHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.JobOutHeader
        Dim objSQLDal As New SQLDAL


        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranJobOutHeader_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DeliveryDate = CDate(dtb.Rows(0).Item("DeliveryDate"))
                    .DocumentNoPrefix = CStr(dtb.Rows(0).Item("DocumentNoPrefix"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .DocumentNoSufix = CStr(dtb.Rows(0).Item("DocumentNoSufix"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .WorkerCode = CInt(dtb.Rows(0).Item("WorkerCode"))
                    .ProcessCode = CInt(dtb.Rows(0).Item("ProcessCode"))
                    .Status = CByte(dtb.Rows(0).Item("Status"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .ReferenceNo = CStr(dtb.Rows(0).Item("ReferenceNo"))
                    .PurchaseHeaderCode = CInt(dtb.Rows(0).Item("PurchaseHeaderCode"))
                    .JobOrderCode = CInt(dtb.Rows(0).Item("JobOrderCode"))
                    .CalculateAverageQuantity = CByte(dtb.Rows(0).Item("CalculateAverageQuantity"))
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

    Public Function UpdateRecord(ByVal ent As Entities.JobOutHeader) As DBError Implements IJobOutHeader.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeliveryDate", SqlDbType.DateTime, ent.DeliveryDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, ent.WorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@ProcessCode", SqlDbType.Int, ent.ProcessCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, ent.Status, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@ReferenceNo", SqlDbType.NVarChar, ent.ReferenceNo, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@PurchaseHeaderCode", SqlDbType.Int, ent.PurchaseHeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CalculateAverageQuantity", SqlDbType.TinyInt, ent.CalculateAverageQuantity, ParameterDirection.Input)
            objSQLDal.AddParameter("@JobOrderCode", SqlDbType.Int, ent.JobOrderCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranJobOutHeader_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function PrintBill(ByVal Code As Integer) As System.Data.DataTable Implements IJobOutHeader.PrintBill
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("Proc_JobIssuePrint", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectWorkerWisePendingRecords(ByVal btyEntryType As Byte, ByVal intWorkerCode As Integer, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IJobOutHeader.SelectWorkerWisePendingRecords
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkerCode", SqlDbType.Int, intWorkerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobOutHeader_WorkerWise_Pening_Records", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function GetNotIssuedPurchaseBill(ByVal btyEntryType As Byte, ByVal intYearCode As Integer) As System.Data.DataTable Implements IJobOutHeader.GetNotIssuedPurchaseBill
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@btyEntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranJobOutHeader_PendingPurchaseBill", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
