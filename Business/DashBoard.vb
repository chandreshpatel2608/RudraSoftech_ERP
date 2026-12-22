Imports Entities
Public Class DashBoard
    Inherits BaseBusinessComponent
    Implements IDashBoard

    Public Function SelectAllRecord() As System.Data.DataTable Implements IDashBoard.SelectAllRecord

        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("MSTDashBoard_ALL", CommandType.StoredProcedure)  'oData.SelectRecord(params)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try

    End Function

    Public Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.DashBoard Implements IDashBoard.SelectSingleRecord
        Dim dtb As New DataTable
        Dim ent As New Entities.DashBoard
        Dim objSQLDal As New SQLDAL

        Try

            objSQLDal.AddParameter("@Code", SqlDbType.Int, PassCode, ParameterDirection.Input)
            dtb = objSQLDal.ExecuteDataTable("MSTDashBoard_SINGLE", CommandType.StoredProcedure)   'oData.SelectRecord(params)

            If dtb.Rows.Count > 0 Then
                With ent
                    .Code = CInt(dtb.Rows(0).Item("Code"))
                    .Name = CStr(dtb.Rows(0).Item("Name"))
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

    Public Function SelectAllDashBoardHelp() As System.Data.DataTable Implements IDashBoard.SelectAllDashBoardHelp

        Dim objSQLDal As New SQLDAL
        Try
            Return objSQLDal.ExecuteDataTable("mstDashBoardHelp_All", CommandType.StoredProcedure)
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        Finally
            objSQLDal = Nothing
        End Try
    End Function
End Class
