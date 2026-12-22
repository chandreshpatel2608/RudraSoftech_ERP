Imports Entities
Public Interface ISupportLog

    Function InsertRecord(ByVal ent As Entities.SupportLog) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectMaxDocumentNo() As Integer
    Function SelectAllRecord() As DataTable
    Function SelectStatusWiseRecords(ByVal btyStatus As Byte) As DataTable
    Function UpdateRecord(ByVal ent As Entities.SupportLog) As DBError

End Interface
