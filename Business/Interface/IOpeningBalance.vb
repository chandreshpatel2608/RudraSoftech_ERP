Imports Entities
Public Interface IOpeningBalance

    Function InsertRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.OpeningBalance) As DBError
    Function UpdateRecord(ByVal btyEntryType As Byte, ByVal ent As Entities.OpeningBalance) As DBError
    Function UpdateSettleStatus(ByVal PassCode As Integer, ByVal btyStatus As Byte) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function DeleteYearRecords(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal intCompanyCode As Integer) As DBError
    Function DeleteAccountYearRecord(ByVal intYearCode As Integer, ByVal btyEntryType As Byte, ByVal intCompanyCode As Integer, ByVal intAccountCode As Integer) As DBError
    Function SelectSingleRecord(ByVal btyEntryType As Integer, _
                                ByVal AccountCode As Integer, _
                                ByVal CompanyCode As Integer, _
                                ByVal YearCode As Integer) As Entities.OpeningBalance
    Function SelectAllRecord(ByVal CompanyCode As Integer, ByVal YearCode As Integer) As DataTable

    

End Interface
