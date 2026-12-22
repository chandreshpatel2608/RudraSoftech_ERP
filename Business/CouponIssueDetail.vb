Imports Entities
Public Class CouponIssueDetail
    Inherits BaseBusinessComponent
    Implements ICouponIssueDetail

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ICouponIssueDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranCouponIssueDetail_Delete", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.CouponIssueDetail) As DBError Implements ICouponIssueDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@CouponCode", SqlDbType.Int, ent.CouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Amount", SqlDbType.Float, ent.Amount, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.TinyInt, ent.Status, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranCouponIssueDetail_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal intHeaderCode As Integer) As System.Data.DataTable Implements ICouponIssueDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, intHeaderCode, ParameterDirection.Input)


            Return objSQLDal.ExecuteDataTable("tranCouponIssueDetail_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectSingleRecord(ByVal intCode As Integer) As Entities.CouponIssueDetail Implements ICouponIssueDetail.SelectSingleRecord

    End Function

    Public Function UpdateRecord(ByVal ent As Entities.CouponIssueDetail) As DBError Implements ICouponIssueDetail.UpdateRecord

    End Function

    Public Function SelectCustomerIssueCoupon(ByVal intCustomerCode As Integer) As System.Data.DataTable Implements ICouponIssueDetail.SelectCustomerIssueCoupon
        Dim objSQLDal As New SQLDAL
        Try

            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)


            Return objSQLDal.ExecuteDataTable("tranCouponIssueDetail_CustomerWiseIssue", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectCustomerWiseCouponAmount(ByVal intCustomerCode As Integer, ByVal intStartCouponCode As Integer, ByVal intEndCouponCode As Integer) As System.Data.DataTable Implements ICouponIssueDetail.SelectCustomerWiseCouponAmount
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@CustomerCode", SqlDbType.Int, intCustomerCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@StartCouponCode", SqlDbType.Int, intStartCouponCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EndCouponCode", SqlDbType.Int, intEndCouponCode, ParameterDirection.Input)

            Return objSQLDal.ExecuteDataTable("tranCouponIssueDetail_BetweenCouponCodeData", CommandType.StoredProcedure)

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
