Imports Entities
Public Interface ISettlementAllocationDetail
    Function InsertRecord(ByVal ent As Entities.SettlementAllocationDetail) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function DeleteSingleRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.SettlementAllocationDetail
    Function SelectAllRecord(ByVal HeaderCode As Integer, ByVal VoucherTypeCode As Integer) As DataTable


    'Function InsertTempSettleBill(ByVal intVoucherTypeCode As Integer, _
    '                                  ByVal intBillCode As Integer, _
    '                                  ByVal dblAmount As Double, _
    '                                  ByVal intUserCode As Integer) As DBError

    'Function DeleteTempSettleBill(ByVal intBillCode As Integer, ByVal intUserCode As Integer) As DBError
    'Function DeleteAllTempSettleBill(ByVal intUserCode As Integer) As DBError
End Interface
