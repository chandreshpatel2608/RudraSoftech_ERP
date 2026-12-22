Imports Entities
Public Class AttendanceDetail
    Inherits BaseBusinessComponent
    Implements IAttendanceDetail
    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements IAttendanceDetail.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranAttendance_Delete", CommandType.StoredProcedure, False)
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function DeleteMonthRecord(ByVal InsertedDt As Date) As DBError Implements IAttendanceDetail.DeleteMonthRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try

            objSQLDal.AddParameter("@InsertedDt", SqlDbType.DateTime, InsertedDt, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranAttendanceAll_Delete", CommandType.StoredProcedure, False)
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function InsertRecord(ByVal ent As Entities.AttendanceDetail) As DBError Implements IAttendanceDetail.InsertRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError 
        Try  
            objSQLDal.AddParameter("@DocDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranAttendance_Add", CommandType.StoredProcedure, True)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function InsertRecordDetail(ByVal ent As Entities.AttendanceDetail) As DBError Implements IAttendanceDetail.InsertRecordDetail
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try
            objSQLDal.AddParameter("@HeaderCode", SqlDbType.Int, ent.HeaderCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@InTime", SqlDbType.Float, ent.InTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutTime", SqlDbType.Float, ent.InOutTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@LaunchIn", SqlDbType.Float, ent.LaunchIn, ParameterDirection.Input)
            objSQLDal.AddParameter("@LaunchOut", SqlDbType.Float, ent.LaunchOut, ParameterDirection.Input)
            objSQLDal.AddParameter("@WorkingHr", SqlDbType.Float, ent.workingHr, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmpCode", SqlDbType.Int, ent.EmpCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@In", SqlDbType.Float, ent.extraIn, ParameterDirection.Input)
            objSQLDal.AddParameter("@Out", SqlDbType.Float, ent.Out, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranAttendanceDetail_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectLastLoginStatus(ByVal datDocumentDate As Date, ByVal intUserCode As Integer) As Byte Implements IAttendanceDetail.SelectLastLoginStatus
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, datDocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            objDBError = objSQLDal.ExecuteNonQuery("tranAttendanceDetail_GetLastLoginStatus", CommandType.StoredProcedure, True)

            Return objDBError.ReturnCode

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function SelectLastLoginStatusDetail(ByVal datDocumentDate As DateTime, ByVal intUserCode As Integer) As Entities.AttendanceDetail Implements IAttendanceDetail.SelectLastLoginStatusDetail
        Dim dtb As New DataTable
        Dim ent As New Entities.AttendanceDetail
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@DocumentDate", SqlDbType.DateTime, datDocumentDate, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, intUserCode, ParameterDirection.Input)

            dtb = objSQLDal.ExecuteDataTable("tranAttendanceDetail_LastLoginDetail", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .DocumentDate = CDate(dtb.Rows(0).Item("DocumentDate"))
                    .InOutTime = dtb.Rows(0).Item("InOutTime")
                    .InOutType = CByte(dtb.Rows(0).Item("InOutType"))
                    .Remarks = CStr(dtb.Rows(0).Item("Remarks"))
                    .UserCode = CInt(dtb.Rows(0).Item("UserCode"))
                    .YearDetailCode = CInt(dtb.Rows(0).Item("YearDetailCode"))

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
    Public Function GetData(ByVal Code As Integer) As DataTable Implements IAttendanceDetail.GetData
        Dim dt As New DataTable
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try
            objSQLDal.AddParameter("@Code", SqlDbType.Int, Code, ParameterDirection.Input)
            dt = objSQLDal.ExecuteDataTable("tranAttendanceDetail_Single", CommandType.StoredProcedure)
        Catch ex As Exception

        End Try
        Return dt
    End Function
    Public Function UpdateRecord(ByVal ent As Entities.AttendanceDetail) As DBError Implements IAttendanceDetail.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError

        Try


            objSQLDal.AddParameter("@InTime", SqlDbType.DateTime, ent.InTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@OutTime", SqlDbType.DateTime, ent.InOutTime, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmpCode", SqlDbType.Int, ent.EmpCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input)
            objSQLDal.AddParameter("@DocDate", SqlDbType.DateTime, ent.DocumentDate, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranAttendanceDetail_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements IAttendanceDetail.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranAttendance_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
