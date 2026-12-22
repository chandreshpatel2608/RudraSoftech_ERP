Imports Entities
Public Class CouponHeader
    Inherits BaseBusinessComponent
    Implements ICouponHeader

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ICouponHeader.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("mstCouponHeader_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.CouponHeader) As DBError Implements ICouponHeader.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, CDate(ent.DocumentDate), ParameterDirection.Input)
            objSQLDal.AddParameter("@DocumentNo", SqlDbType.NVarChar, ent.DocumentNo, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, ent.YearCode, ParameterDirection.Input)

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAmount", SqlDbType.Float, ent.CouponAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@FromCouponNo", SqlDbType.Int, ent.FromCouponNo, ParameterDirection.Input)
            objSQLDal.AddParameter("@ToCouponNo", SqlDbType.Int, ent.ToCouponNo, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstCouponHeader_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As System.Data.DataTable Implements ICouponHeader.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.NVarChar, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.NVarChar, intYearCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstCouponHeader_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.CouponHeader Implements ICouponHeader.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.CouponHeader
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("mstCouponHeader_Single", CommandType.StoredProcedure)

            If dtb.Rows.Count > 0 Then
                With ent
                    .CompanyCode = CInt(dtb.Rows(0).Item("CompanyCode"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .DocumentNo = CStr(dtb.Rows(0).Item("DocumentNo"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .YearCode = CInt(dtb.Rows(0).Item("YearCode"))
                    .CouponAmount = CDbl(dtb.Rows(0).Item("CouponAmount"))
                    .FromCouponNo = CInt(dtb.Rows(0).Item("FromCouponNo"))
                    .ToCouponNo = CInt(dtb.Rows(0).Item("ToCouponNo"))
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

    Public Function GetDocumentNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer Implements ICouponHeader.GetDocumentNo
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@YearCode", SqlDbType.Int, intYearCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstCouponHeader_GetMaxDocumentNo", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
