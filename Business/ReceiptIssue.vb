Imports Entities
Public Class ReceiptIssue
    Inherits BaseBusinessComponent
    Implements IReceiptIssue

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IReceiptIssue.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstReceiptBookIssue_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.ReceiptIssue) As DBError Implements IReceiptIssue.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IssueByUserCode", SqlDbType.Int, ent.IssueByUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IssueDate", SqlDbType.DateTime, ent.IssueDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ReceiptNo", SqlDbType.NVarChar, ent.ReceiptNo, ParameterDirection.Input, 4)
            objSQLDal.AddParameter("@Remarks", SqlDbType.NVarChar, ent.Remarks, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, ent.Status, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)


            objDBError = objSQLDal.ExecuteNonQuery("mstReceiptBookIssue_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllPendingReceipt(ByVal intUserCode As Integer, ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As System.Data.DataTable Implements IReceiptIssue.SelectAllPendingReceipt
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("mstReceiptBookIssue_AllPendingReceipt", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intUserCode As Integer, ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As System.Data.DataTable Implements IReceiptIssue.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstReceiptBookIssue_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal PassCode As Integer, ByVal btyStatus As Byte) As DBError Implements IReceiptIssue.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, btyStatus, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstReceiptBookIssue_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.ReceiptIssue Implements IReceiptIssue.SelectSingleRecord

        Dim dtb As New DataTable
        Dim ent As New Entities.ReceiptIssue
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstReceiptBookIssue_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .IssueByUserCode = CInt(dtb.Rows(0).Item("IssueByUserCode"))
                    .IssueDate = CDate(dtb.Rows(0).Item("IssueDate"))
                    .ReceiptNo = CStr(dtb.Rows(0).Item("ReceiptNo"))
                    .Remarks = CStr(dtb.Rows(0).Item("Remarks"))
                    .Status = CByte(dtb.Rows(0).Item("Status"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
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
