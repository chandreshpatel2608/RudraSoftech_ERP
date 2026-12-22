Imports Entities
Public Class Leave
    Inherits BaseBusinessComponent
    Implements ILeave

    Public Function DeleteRecord(ByVal PassCode As Integer) As DBError Implements ILeave.DeleteRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            objDBError = objSQLDal.ExecuteNonQuery("tranLeave_Delete", CommandType.StoredProcedure, False)
            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal ent As Entities.Leave) As DBError Implements ILeave.InsertRecord

        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeptCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmpCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LeaveType", SqlDbType.VarChar, ent.LeaveType, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@StartDate", SqlDbType.DateTime, ent.StartDate, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@EndDate", SqlDbType.DateTime, ent.EndDate, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@NoOfLeave", SqlDbType.Int, ent.NofDaysLeave, ParameterDirection.Input)
            objSQLDal.AddParameter("@LeaveBalance", SqlDbType.Int, ent.LeaveBalance, ParameterDirection.Input) 
            objSQLDal.AddParameter("@Status", SqlDbType.VarChar, ent.Status, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@LeaveDesc", SqlDbType.VarChar, ent.LeaveDesc, ParameterDirection.Input, 100)
            objDBError = objSQLDal.ExecuteNonQuery("tranLeave_Add", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable Implements ILeave.SelectAllRecord
        Dim objSQLDal As New SQLDAL
        Try
            objSQLDal.AddParameter("@ShowCompanyWiseRecords", SqlDbType.TinyInt, btyShowCompanyWiseRecords, ParameterDirection.Input)
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, intCompanyCode, ParameterDirection.Input)
            Return objSQLDal.ExecuteDataTable("tranLeave_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Leave Implements ILeave.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.Leave
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("tranLeave_Single", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = Convert.ToInt32(dtb.Rows(0).Item("Code"))
                    If Not IsDBNull(dtb.Rows(0).Item("ApplicableAmount")) Then
                        .ApplicableAmount = Convert.ToDouble(dtb.Rows(0).Item("ApplicableAmount"))
                    End If
                    If Not IsDBNull(dtb.Rows(0).Item("ApprovedUserCode")) Then
                        .ApprovedDate = Convert.ToDateTime(dtb.Rows(0).Item("ApprovedDate"))
                        .ApprovedUser = Convert.ToInt32(dtb.Rows(0).Item("ApprovedUserCode"))
                    End If
                    .CompanyCode = Convert.ToInt32(dtb.Rows(0).Item("CompanyCode"))
                    .DepartmentCode = Convert.ToInt32(dtb.Rows(0).Item("DepartmentCode"))
                    .UserCode = Convert.ToInt32(dtb.Rows(0).Item("UserCode"))
                    .EmployeeCode = Convert.ToInt32(dtb.Rows(0).Item("EmployeeCode"))
                    .EndDate = Convert.ToDateTime(dtb.Rows(0).Item("LeaveEndDate"))
                    .StartDate = Convert.ToDateTime(dtb.Rows(0).Item("LeaveStartDate"))
                    .LeaveBalance = Convert.ToInt32(dtb.Rows(0).Item("LeaveBalance"))
                    .LeaveDesc = CStr(dtb.Rows(0).Item("LeaveDescription"))
                    .LeaveType = CStr(dtb.Rows(0).Item("LeaveType"))
                    .NofDaysLeave = Convert.ToInt32(dtb.Rows(0).Item("NofDaysLeave"))
                    .Status = CStr(dtb.Rows(0).Item("Status"))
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

    Public Function UpdateRecord(ByVal ent As Entities.Leave) As DBError Implements ILeave.UpdateRecord
        Dim objSQLDal As New SQLDAL
        Dim objDBError As New DBError
        Try 
            objSQLDal.AddParameter("@CompanyCode", SqlDbType.Int, ent.CompanyCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@DeptCode", SqlDbType.Int, ent.DepartmentCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@EmpCode", SqlDbType.Int, ent.EmployeeCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@UserCode", SqlDbType.Int, ent.UserCode, ParameterDirection.Input)
            objSQLDal.AddParameter("@LeaveType", SqlDbType.VarChar, ent.LeaveType, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@StartDate", SqlDbType.Date, ent.StartDate, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@EndDate", SqlDbType.Date, ent.EndDate, ParameterDirection.Input, 15)
            objSQLDal.AddParameter("@NoOfLeave", SqlDbType.Int, ent.NofDaysLeave, ParameterDirection.Input)
            objSQLDal.AddParameter("@LeaveBalance", SqlDbType.Int, ent.LeaveBalance, ParameterDirection.Input)
            objSQLDal.AddParameter("@Status", SqlDbType.VarChar, ent.Status, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@LeaveDesc", SqlDbType.VarChar, ent.LeaveDesc, ParameterDirection.Input, 100)
            objSQLDal.AddParameter("@Code", SqlDbType.Int, ent.Code, ParameterDirection.Input) 
            objDBError = objSQLDal.ExecuteNonQuery("tranLeave_Update", CommandType.StoredProcedure, False)

            Return objDBError

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
