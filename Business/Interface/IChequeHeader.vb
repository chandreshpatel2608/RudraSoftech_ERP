Imports Entities
Public Interface IChequeHeader
    Function InsertRecord(ByVal ent As Entities.ChequeHeader) As DBError
    Function SelectAllRecord(ByVal intBankCode As Integer) As DataTable
    Function SelectAllPendingCheque(ByVal intBankCode As Integer) As DataTable
End Interface
