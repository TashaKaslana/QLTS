Imports QLTS.Model
Imports QLTS.Repository
Imports QLTS.View.Shared

Namespace View
    Public Class DepartmentControl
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
            crud.Title = "Quản Lý Phòng Ban"
            crud.SearchPlaceholder = "Tìm kiếm theo tên..."
            crud.AddButtonText = "Thêm Phòng Ban"
            crud.EditButtonText = "Sửa Phòng Ban"
            crud.DeleteButtonText = "Xóa Phòng Ban"

            AddHandler crud.Search, AddressOf OnSearch
            AddHandler crud.AddItem, AddressOf BtnAdd_Click
            AddHandler crud.EditItem, AddressOf BtnEdit_Click
            AddHandler crud.DeleteItem, AddressOf BtnDelete_Click

            Me.Controls.Add(crud)
        End Sub

        Private Sub ApplyPermissions()
            If Session.CurrentUser.Role = "Client" Then
                crud.IsReadOnly = True
            End If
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

            Dim depts = RepositoryContext.DepartmentRepository.Search(keyword)
            crud.Grid.DataSource = depts

            For Each col As DataGridViewColumn In crud.Grid.Columns
                If col.Name <> "Select" Then col.ReadOnly = True
            Next
            
            ' Rename headers
            If crud.Grid.Columns("Name") IsNot Nothing Then crud.Grid.Columns("Name").HeaderText = "Tên phòng ban"
            If crud.Grid.Columns("Description") IsNot Nothing Then crud.Grid.Columns("Description").HeaderText = "Mô tả"
        End Sub

        Private Sub BtnAdd_Click()
            Dim dlg As New DepartmentDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                RepositoryContext.DepartmentRepository.Add(dlg.Department)
                LoadData()
                MessageBox.Show("Thêm phòng ban thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnEdit_Click()
            Dim selectedDepts = crud.GetSelectedItems(Of Department)()

            If selectedDepts.Count = 0 Then
                MessageBox.Show("Vui lòng chọn ít nhất một phòng ban để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If selectedDepts.Count = 1 Then
                Dim deptToEdit = selectedDepts(0)
                Dim dlg As New DepartmentDialog(deptToEdit)
                If dlg.ShowDialog() = DialogResult.OK Then
                    RepositoryContext.DepartmentRepository.Update(deptToEdit)
                    LoadData()
                    MessageBox.Show("Cập nhật phòng ban thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                ' Bulk Edit
                Dim dlg As New BulkEditDepartmentDialog()
                If dlg.ShowDialog() = DialogResult.OK Then
                    For Each dept In selectedDepts
                        If dlg.ShouldUpdateDescription Then dept.Description = dlg.SelectedDescription
                        RepositoryContext.DepartmentRepository.Update(dept)
                    Next
                    LoadData()
                    MessageBox.Show($"Cập nhật {selectedDepts.Count} phòng ban thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Sub

        Private Sub BtnDelete_Click()
            Dim selectedDepts = crud.GetSelectedItems(Of Department)()

            If selectedDepts.Count = 0 Then
                MessageBox.Show("Vui lòng chọn ít nhất một phòng ban để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show($"Bạn có chắc chắn muốn xóa {selectedDepts.Count} phòng ban không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                For Each dept In selectedDepts
                    ' Check if used
                    If RepositoryContext.AssetRepository.GetCountByDepartment(dept.Id) > 0 Then
                        MessageBox.Show($"Không thể xóa phòng ban '{dept.Name}' vì đang có tài sản gán vào.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Continue For
                    End If
                    RepositoryContext.DepartmentRepository.Delete(dept.Id)
                Next
                LoadData()
                MessageBox.Show("Xóa phòng ban thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub
    End Class
End Namespace
