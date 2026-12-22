Imports Entities
Public Interface ICompany
    Function InsertRecord(ByVal ent As Entities.Company) As DBError
    Function UpdateRecord(ByVal ent As Entities.Company) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.Company
    Function SelectAllRecord(Optional ByVal blnSubComp As Boolean = False) As DataTable 
    Function SelectCompanyDetailsByName(ByVal strName As String) As Entities.Company

End Interface
