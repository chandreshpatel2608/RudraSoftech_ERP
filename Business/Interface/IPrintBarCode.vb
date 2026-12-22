Imports Entities
Public Interface IPrintBarCode
    Function InsertRecord(ByVal ent As Entities.PrintBarCode) As DBError
    Function UpdateRecord() As DBError
    Function SelectAllRecord() As DataTable


    Function InsertManualLabelRecord(ByVal ent As Entities.ManualLabelPrint) As DBError
    Function SelectAllManualLabelRecord() As DataTable
End Interface
