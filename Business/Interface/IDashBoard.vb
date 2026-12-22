Imports Entities
Public Interface IDashBoard
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.DashBoard
    Function SelectAllRecord() As DataTable
    Function SelectAllDashBoardHelp() As DataTable
End Interface
