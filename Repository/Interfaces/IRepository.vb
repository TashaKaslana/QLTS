Imports System.Collections.Generic

Namespace Repository.Interfaces
    Public Interface IRepository(Of T)
        Function GetAll() As List(Of T)
        Function GetById(id As Integer) As T
        Sub Add(entity As T)
        Sub Update(entity As T)
        Sub Delete(id As Integer)
    End Interface
End Namespace
