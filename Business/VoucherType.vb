Imports Entities

Public Class VoucherType
    Inherits BaseBusinessComponent
    Implements IVoucherType

    Public Function SelectAllRecord(ByVal CompanyCode As Integer) As System.Data.DataTable Implements IVoucherType.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("stmVoucherType_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function UpdateRecord(ByVal ent As Entities.VoucherType) As DBError Implements IVoucherType.UpdateRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Name", SqlDbType.NVarChar, ent.Name, ParameterDirection.Input, 50)
            objSQLDal.AddParameter("@Prefix", SqlDbType.NVarChar, ent.Prefix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Sufix", SqlDbType.NVarChar, ent.Sufix, ParameterDirection.Input, 10)
            objSQLDal.AddParameter("@Digit", SqlDbType.NVarChar, ent.Digit, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNoStartFrom", SqlDbType.Int, ent.DocumentNoStartFrom, ParameterDirection.Input)
            objSQLDal.AddParameter("@ShowYear", SqlDbType.TinyInt, ent.ShowYear, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("stmVoucherType_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal CompanyCode As Integer, ByVal VoucherTypeCode As Integer) As Entities.VoucherType Implements IVoucherType.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.VoucherType
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@VoucherTypeCode", SqlDbType.Int, VoucherTypeCode, ParameterDirection.Input)


            dtb = objSQLDal.ExecuteDataTable("stmVoucherType_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
                    .Prefix = CStr(dtb.Rows(0).Item("Prefix"))
                    .Sufix = CStr(dtb.Rows(0).Item("Sufix"))
                    .Digit = CByte(dtb.Rows(0).Item("Digit"))
                    .DocumentNoStartFrom = CInt(dtb.Rows(0).Item("DocumentNoStartFrom"))
                    .ShowYear = CByte(dtb.Rows(0).Item("ShowYear"))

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

    Public Function SelectLegalVoucherType(ByVal CompanyCode As Integer, ByVal datFromDate As DateTime, ByVal datToDate As DateTime) As System.Data.DataTable Implements IVoucherType.SelectLegalVoucherType
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromDate", SqlDbType.DateTime, datFromDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToDate", SqlDbType.DateTime, datToDate, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("stmVoucherType_Legal", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectOtherVoucherType(ByVal CompanyCode As Integer) As System.Data.DataTable Implements IVoucherType.SelectOtherVoucherType
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, CompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("stmVoucherType_Other", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class

