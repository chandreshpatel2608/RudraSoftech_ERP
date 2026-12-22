Imports Entities
Public Interface IPayrollHeader
    Function InsertRecord(ByVal ent As Entities.PayrollHeader, ByVal intSalaryAccount As Integer) As DBError
    Function UpdateRecord(ByVal ent As Entities.PayrollHeader, ByVal intSalaryAccount As Integer) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.PayrollHeader
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer, ByVal intVoucherTypeCode As Integer) As Integer
    Function GetDataForPosting(ByVal datFromDate As DateTime, ByVal intCompanyCode As Integer) As DataTable
    Function GetSalaryData(ByVal datFromDate As Date, ByVal datToDate As Date, ByVal intCompanyCode As Integer) As System.Data.DataTable
End Interface
