Imports QLTS.Model
Imports QLTS.Repository.Interfaces
Imports Microsoft.Data.SqlClient

Namespace Repository.Implements.Sql
    Public Class SqlAssetRepository
        Inherits BaseSqlRepository
        Implements IAssetRepository

        Public Sub Add(entity As Asset) Implements IRepository(Of Asset).Add
            Dim query As String = "INSERT INTO Assets (Name, Description, Price, Status, DepartmentId, UserId) VALUES (@Name, @Description, @Price, @Status, @DepartmentId, @UserId)"
            Dim params As New Dictionary(Of String, Object) From {
                {"@Name", entity.Name},
                {"@Description", entity.Description},
                {"@Price", entity.Price},
                {"@Status", entity.Status},
                {"@DepartmentId", entity.DepartmentId},
                {"@UserId", entity.UserId}
            }
            ExecuteNonQuery(query, params)
        End Sub

        Public Sub Delete(id As Integer) Implements IRepository(Of Asset).Delete
            Dim query As String = "DELETE FROM Assets WHERE Id = @Id"
            Dim params As New Dictionary(Of String, Object) From {{"@Id", id}}
            ExecuteNonQuery(query, params)
        End Sub

        Public Function GetAll() As List(Of Asset) Implements IRepository(Of Asset).GetAll
            Dim query As String = "SELECT * FROM Assets"
            Dim dt = ExecuteReader(query, Nothing)
            Return MapDataTableToAssets(dt)
        End Function

        Public Function GetById(id As Integer) As Asset Implements IRepository(Of Asset).GetById
            Dim query As String = "SELECT * FROM Assets WHERE Id = @Id"
            Dim params As New Dictionary(Of String, Object) From {{"@Id", id}}
            Dim dt = ExecuteReader(query, params)
            If dt.Rows.Count > 0 Then
                Return MapDataRowToAsset(dt.Rows(0))
            End If
            Return Nothing
        End Function

        Public Function GetCountByDepartment(deptId As Integer) As Integer Implements IAssetRepository.GetCountByDepartment
            Dim query As String = "SELECT COUNT(1) FROM Assets WHERE DepartmentId = @DeptId"
            Dim params As New Dictionary(Of String, Object) From {{"@DeptId", deptId}}
            Return Convert.ToInt32(ExecuteScalar(query, params))
        End Function

        Public Function GetCountByStatus(status As String) As Integer Implements IAssetRepository.GetCountByStatus
            Dim query As String = "SELECT COUNT(1) FROM Assets WHERE Status = @Status"
            Dim params As New Dictionary(Of String, Object) From {{"@Status", status}}
            Return Convert.ToInt32(ExecuteScalar(query, params))
        End Function

        Public Function GetTotalValue() As Decimal Implements IAssetRepository.GetTotalValue
            Dim query As String = "SELECT SUM(Price) FROM Assets"
            Dim result = ExecuteScalar(query, Nothing)
            If IsDBNull(result) Then Return 0
            Return Convert.ToDecimal(result)
        End Function

        Public Function Search(keyword As String, userId As Integer?, role As String) As List(Of Asset) Implements IAssetRepository.Search
            Dim query As String = "SELECT * FROM Assets WHERE 1=1"
            Dim params As New Dictionary(Of String, Object)()

            If role = "Client" AndAlso userId.HasValue Then
                query &= " AND UserId = @UserId"
                params.Add("@UserId", userId.Value)
            End If

            If Not String.IsNullOrEmpty(keyword) Then
                query &= " AND Name LIKE @Keyword"
                params.Add("@Keyword", "%" & keyword & "%")
            End If

            Dim dt = ExecuteReader(query, params)
            Return MapDataTableToAssets(dt)
        End Function

        Public Sub Update(entity As Asset) Implements IRepository(Of Asset).Update
            Dim query As String = "UPDATE Assets SET Name=@Name, Description=@Description, Price=@Price, Status=@Status, DepartmentId=@DepartmentId, UserId=@UserId WHERE Id=@Id"
            Dim params As New Dictionary(Of String, Object) From {
                {"@Id", entity.Id},
                {"@Name", entity.Name},
                {"@Description", entity.Description},
                {"@Price", entity.Price},
                {"@Status", entity.Status},
                {"@DepartmentId", entity.DepartmentId},
                {"@UserId", entity.UserId}
            }
            ExecuteNonQuery(query, params)
        End Sub

        Private Function MapDataTableToAssets(dt As DataTable) As List(Of Asset)
            Dim list As New List(Of Asset)
            For Each row As DataRow In dt.Rows
                list.Add(MapDataRowToAsset(row))
            Next
            Return list
        End Function

        Private Function MapDataRowToAsset(row As DataRow) As Asset
            Dim a As New Asset()
            a.Id = Convert.ToInt32(row("Id"))
            a.Name = row("Name").ToString()
            a.Description = If(IsDBNull(row("Description")), "", row("Description").ToString())
            a.Price = Convert.ToDecimal(row("Price"))
            a.Status = row("Status").ToString()
            a.DepartmentId = If(IsDBNull(row("DepartmentId")), Nothing, Convert.ToInt32(row("DepartmentId")))
            a.UserId = If(IsDBNull(row("UserId")), Nothing, Convert.ToInt32(row("UserId")))
            Return a
        End Function
    End Class
End Namespace
