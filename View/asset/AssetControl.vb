Imports QLTS.Repository
Imports QLTS.Model
Imports QLTS.View.Shared

Namespace View
    Public Class AssetControl
    Inherits UserControl

    Private crud As CrudControl

    Public Sub New()
        InitializeComponent()
        LoadData()
        ApplyPermissions()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Color.White
        Me.Dock = DockStyle.Fill

        crud = New CrudControl()
        crud.Dock = DockStyle.Fill
        crud.Title = "Quản Lý Tài Sản"
        crud.SearchPlaceholder = "Tìm kiếm theo tên..."
        crud.AddButtonText = "Thêm Tài Sản"
        crud.EditButtonText = "Sửa Tài Sản"
        crud.DeleteButtonText = "Xóa Tài Sản"

        AddHandler crud.Search, AddressOf OnSearch
        AddHandler crud.AddItem, AddressOf BtnAdd_Click
        AddHandler crud.EditItem, AddressOf BtnEdit_Click
        AddHandler crud.DeleteItem, AddressOf BtnDelete_Click

        Me.Controls.Add(crud)
    End Sub

    Private Sub ApplyPermissions()
        ' Client still has permission to add/edit/delete their own assets
        ' If Session.CurrentUser.Role = "Client" Then
        '     crud.IsReadOnly = True
        ' End If
    End Sub

    Private Sub OnSearch(keyword As String)
        LoadData(keyword)
    End Sub

    Private Sub LoadData(Optional keyword As String = "")
        crud.Grid.DataSource = Nothing
        crud.Grid.Columns.Clear()

        Dim chkCol As New DataGridViewCheckBoxColumn()
        chkCol.Name = "Select"
        chkCol.HeaderText = ""
        chkCol.Width = 30
        chkCol.ReadOnly = False
        crud.Grid.Columns.Add(chkCol)

        Dim query = RepositoryContext.AssetRepository.GetAll().AsEnumerable()

        ' Filter for Client: Only show assets they own
        If Session.CurrentUser.Role = "Client" Then
            query = query.Where(Function(a) a.UserId.HasValue AndAlso a.UserId.Value = Session.CurrentUser.Id)
        End If

        If Not String.IsNullOrEmpty(keyword) Then
            query = query.Where(Function(a) a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
        End If

        Dim assets = query.ToList()
        Dim departments = RepositoryContext.DepartmentRepository.GetAll()
        Dim users = RepositoryContext.UserRepository.GetAll()

        For Each a In assets
            Dim d = departments.FirstOrDefault(Function(x) x.Id = a.DepartmentId)
            If d IsNot Nothing Then a.DepartmentName = d.Name
            
            If a.UserId.HasValue Then
                Dim u = users.FirstOrDefault(Function(x) x.Id = a.UserId.Value)
                If u IsNot Nothing Then a.UserName = u.Username
            Else
                a.UserName = ""
            End If
        Next

        crud.Grid.DataSource = assets

        For Each col As DataGridViewColumn In crud.Grid.Columns
            If col.Name <> "Select" Then col.ReadOnly = True
        Next
        
        If crud.Grid.Columns("DepartmentName") Is Nothing Then
            crud.Grid.Columns.Add("DepartmentName", "Phòng Ban")
            crud.Grid.Columns("DepartmentName").DataPropertyName = "DepartmentName"
            crud.Grid.Columns("DepartmentName").ReadOnly = True
        End If

        If crud.Grid.Columns("UserName") Is Nothing Then
            crud.Grid.Columns.Add("UserName", "Người Sở Hữu")
            crud.Grid.Columns("UserName").DataPropertyName = "UserName"
            crud.Grid.Columns("UserName").ReadOnly = True
        Else
            crud.Grid.Columns("UserName").HeaderText = "Người Sở Hữu"
        End If
        
        If crud.Grid.Columns("DepartmentId") IsNot Nothing Then crud.Grid.Columns("DepartmentId").Visible = False
        If crud.Grid.Columns("UserId") IsNot Nothing Then crud.Grid.Columns("UserId").Visible = False
    End Sub

    Private Sub BtnAdd_Click()
        Dim dlg As New AssetDialog()
        If dlg.ShowDialog() = DialogResult.OK Then
            RepositoryContext.AssetRepository.Add(dlg.Asset)
            LoadData()
            MessageBox.Show("Thêm tài sản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnEdit_Click()
        Dim selectedAssets = crud.GetSelectedItems(Of Asset)()

        If selectedAssets.Count = 0 Then
            MessageBox.Show("Vui lòng chọn ít nhất một tài sản để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If selectedAssets.Count = 1 Then
            Dim dlg As New AssetDialog(selectedAssets(0))
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadData()
                MessageBox.Show("Cập nhật tài sản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            ' Bulk Edit
            Dim dlg As New BulkEditAssetDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                For Each asset In selectedAssets
                    If dlg.ShouldUpdateStatus Then asset.Status = dlg.SelectedStatus
                    If dlg.ShouldUpdateDepartment Then asset.DepartmentId = dlg.SelectedDepartmentId
                    RepositoryContext.AssetRepository.Update(asset)
                Next
                LoadData()
                MessageBox.Show($"Cập nhật {selectedAssets.Count} tài sản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub BtnDelete_Click()
        Dim selectedAssets = crud.GetSelectedItems(Of Asset)()

        If selectedAssets.Count = 0 Then
            MessageBox.Show("Vui lòng chọn ít nhất một tài sản để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Bạn có chắc chắn muốn xóa {selectedAssets.Count} tài sản không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            For Each asset In selectedAssets
                RepositoryContext.AssetRepository.Delete(asset.Id)
            Next
            LoadData()
            MessageBox.Show("Xóa tài sản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    End Class
End Namespace
