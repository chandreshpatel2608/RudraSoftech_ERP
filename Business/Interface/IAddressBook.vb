Imports Entities
Public Interface IAddressBook
    Function InsertRecord(ByVal ent As Entities.AddressBook) As DBError
    Function UpdateRecord(ByVal ent As Entities.AddressBook) As DBError
    Function DeleteRecord(ByVal PassCode As Integer) As DBError
    Function SelectSingleRecord(ByVal PassCode As Integer) As Entities.AddressBook
    Function SelectAllRecord() As DataTable
End Interface
