Imports Entities
Public Class CouponDetail
    Inherits BaseBusinessComponent
    Implements ICouponDetail

    Public Function InsertRecord(ByVal ent As Entities.CouponDetail) As DBError Implements ICouponDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponAmount", SqlDbType.Float, ent.CouponAmount, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponCode", SqlDbType.Int, ent.CouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@IssueStatus", SqlDbType.Int, ent.IssueStatus, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("mstCouponDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements ICouponDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)


            Return objSQLDal.ExecuteDataTable("mstCouponDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecordForIssue() As System.Data.DataTable Implements ICouponDetail.SelectAllRecordForIssue
        Dim objSQLDal As New SQLDAL
        Try

            Return objSQLDal.ExecuteDataTable("mstCouponDetail_AllForIssue", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectRecordsBetweenCouponCode(ByVal intStartCouponCode As Integer, ByVal intEndCouponCode As Integer) As System.Data.DataTable Implements ICouponDetail.SelectRecordsBetweenCouponCode
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@StartCouponCode", SqlDbType.NVarChar, intStartCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EndCouponCode", SqlDbType.NVarChar, intEndCouponCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("mstCouponDetail_BetweenCouponCodeData", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
