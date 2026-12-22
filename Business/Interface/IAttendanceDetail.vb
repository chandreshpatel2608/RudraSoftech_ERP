Imports Entities
Public Interface IAttendanceDetail
    Function InsertRecord(ByVal ent As Entities.AttendanceDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.AttendanceDetail) As DBError
    Function SelectLastLoginStatus(ByVal datDocumentDate As DateTime, ByVal intUserCode As Integer) As Byte
    Function SelectLastLoginStatusDetail(ByVal datDocumentDate As DateTime, ByVal intUserCode As Integer) As Entities.AttendanceDetail
    Function GetData(ByVal Code As Integer) As DataTable
    Function DeleteMonthRecord(ByVal InsertedDt As Date) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function InsertRecordDetail(ByVal ent As Entities.AttendanceDetail) As DBError
    Function SelectAllRecord(ByVal btyShowCompanyWiseRecords As Byte, ByVal intCompanyCode As Integer) As System.Data.DataTable
End Interface
