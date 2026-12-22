Imports Entities

Public Class OpeningBalance
    Inherits BaseBusinessComponent
    Implements IOpeningBalance



    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IOpeningBalance.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalance_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.OpeningBalance) As DBError Implements IOpeningBalance.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@MasterTranTypeCode", SqlDbType.TinyInt, AXS_INTERNAL_CODE_TRANSACTION, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, ent.VoucherTypeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@NTType", SqlDbType.TinyInt, ent.NTType, ParameterDirection.Input)
            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, ent.AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@IsSettle", SqlDbType.TinyInt, ent.IsSettle, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalance_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal CompanyCode As Integer, ByVal YearCode As Integer) As System.Data.DataTable Implements IOpeningBalance.SelectAllRecord


    End Function

    Public Function SelectSingleRecord(ByVal btyEntryType As Integer, ByVal AccountCode As Integer, ByVal CompanyCode As Integer, ByVal YearCode As Integer) As Entities.OpeningBalance Implements IOpeningBalance.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.OpeningBalance
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@AccountCode", SqlDbType.Int, AccountCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, YearCode, ParameterDirection.Input)

            If btyEntryType = 0 Then
                dtb = objSQLDal.ExecuteDataTable("tranOpeningBalance_Single", CommandType.StoredProcedure)
            Else
                dtb = objSQLDal.ExecuteDataTable("tranOpeningBalance_Single_Illegal", CommandType.StoredProcedure)
            End If


            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .VoucherTypeCode = CInt(dtb.Rows(0).Item("VoucherTypeCode"))
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .AccountCode = CInt(dtb.Rows(0).Item("AccountCode"))
                    .NTType = CByte(dtb.Rows(0).Item("NTType"))
                    .Notes = CStr(dtb.Rows(0).Item("Notes"))
                    .Amount = CDbl(dtb.Rows(0).Item("Amount"))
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

    Public Function UpdateRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.OpeningBalance) As DBError Implements IOpeningBalance.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@NTType", SqlDbType.TinyInt, ent.NTType, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Notes", SqlDbType.NVarChar, ent.Notes, ParameterDirection.Input, 255)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalance_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function UpdateSettleStatus(ByVal PassCode As Integer, ByVal btyStatus As Byte) As DBError Implements IOpeningBalance.UpdateSettleStatus
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try


            objSQLDal.AddParameter("@Settle", SqlDbType.TinyInt, btyStatus, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalance_UpdateSettleStatus", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function DeleteYearRecords(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal intCompanyCode As Integer) As DBError Implements IOpeningBalance.DeleteYearRecords
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalance_Delete_YearData", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function DeleteAccountYearRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal intCompanyCode As Integer, ByVal intAccountCode As Integer) As DBError Implements IOpeningBalance.DeleteAccountYearRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EntryType", SqlDbType.TinyInt, btyEntryType, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intAccountCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranOpeningBalance_Delete_Customer_YearData", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

End Class
