Imports Entities
Public Interface IEstimateHeader

    Function InsertRecord(ByVal ent As Entities.EstimateHeader) As DBError
    Function UpdateRecord(ByVal ent As Entities.EstimateHeader) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.EstimateHeader
    Function SelectAllRecord(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNo(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    Function PrintEstimate(ByVal Code As Integer) As DataTable
    Function InsertRecordChalan(ByVal ent As Entities.EstimateHeader) As DBError
    Function UpdateRecordChalan(ByVal ent As Entities.EstimateHeader) As DBError
    Function DeleteRecordChalan(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecordChalan(ByVal PassCode As Integer) As Entities.EstimateHeader
    Function SelectAllRecordChalan(ByVal intYearCode As Integer, ByVal intCompanyCode As Integer) As DataTable
    Function SelectMaxBillNoChalan(ByVal intCompanyCode As Integer, ByVal intYearCode As Integer) As Integer

    Function PrintEstimateChalan(ByVal Code As Integer) As DataTable
End Interface
