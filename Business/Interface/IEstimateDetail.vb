Imports Entities
Public Interface IEstimateDetail

    Function InsertRecord(ByVal ent As Entities.EstimateDetail) As DBError
    Function UpdateRecord(ByVal ent As Entities.EstimateDetail) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectAllRecord(ByVal PassCode As Integer) As DataTable
    Function InsertRecordChalan(ByVal ent As Entities.EstimateDetail) As DBError
    Function UpdateRecordChalan(ByVal ent As Entities.EstimateDetail) As DBError
    Function DeleteRecordChalan(ByVal PassCode As Integer) As DBError
    Function SelectAllRecordChalan(ByVal PassCode As Integer) As DataTable
End Interface
