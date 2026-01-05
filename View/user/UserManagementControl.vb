Imports QLTS.Model
Imports QLTS.Repository
Imports QLTS.View.Shared

Namespace View
    Public Class UserManagementControl
        Inherits UserControl

        Private crud As CrudControl

        Public Sub New()
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            Me.BackColor = Color.White
            Me.Dock = DockStyle.Fill

            crud = New CrudControl()
            crud.Dock = DockStyle.Fill
            crud.Title = "Quản Lý Người Dùng"
            crud.SearchPlaceholder = "Tìm kiếm theo Tên đăng nhập/Tên..."
            crud.AddButtonText = "Thêm Người Dùng"
            crud.EditButtonText = "Sửa Người Dùng"
            crud.DeleteButtonText = "Xóa Người Dùng"

            AddHandler crud.Search, AddressOf OnSearch
            AddHandler crud.AddItem, AddressOf BtnAdd_Click
            AddHandler crud.EditItem, AddressOf BtnEdit_Click
            AddHandler crud.DeleteItem, AddressOf BtnDelete_Click

            Me.Controls.Add(crud)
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

            Dim users = RepositoryContext.UserRepository.Search(keyword)
            
            ' Populate Department Name (if needed for display, though User model has DepartmentName property now?)
            ' The User model has DepartmentName property, but it might not be populated by the repo if it's a simple select.
            ' Let's check if we need to manually populate it.
            ' In MockRepo, it's not populated automatically. In SqlRepo, it's not joined.
            ' So we should populate it here for display purposes.
            For Each u In users
                If u.DepartmentId.HasValue Then
                    Dim d = RepositoryContext.DepartmentRepository.GetById(u.DepartmentId.Value)
                    If d IsNot Nothing Then u.DepartmentName = d.Name
                End If
            Next

            crud.Grid.DataSource = users
            
            For Each col As DataGridViewColumn In crud.Grid.Columns
                If col.Name <> "Select" Then col.ReadOnly = True
            Next

            ' Hide sensitive/unnecessary columns
            If crud.Grid.Columns("Password") IsNot Nothing Then crud.Grid.Columns("Password").Visible = False
            If crud.Grid.Columns("AvatarPath") IsNot Nothing Then crud.Grid.Columns("AvatarPath").Visible = False
            If crud.Grid.Columns("DepartmentId") IsNot Nothing Then crud.Grid.Columns("DepartmentId").Visible = False
            
            If crud.Grid.Columns("DepartmentName") Is Nothing Then
                crud.Grid.Columns.Add("DepartmentName", "Phòng Ban")
                crud.Grid.Columns("DepartmentName").DataPropertyName = "DepartmentName"
                crud.Grid.Columns("DepartmentName").ReadOnly = True
            End If
            
            ' Rename headers for better localization
            If crud.Grid.Columns("Username") IsNot Nothing Then crud.Grid.Columns("Username").HeaderText = "Tên đăng nhập"
            If crud.Grid.Columns("FullName") IsNot Nothing Then crud.Grid.Columns("FullName").HeaderText = "Họ và tên"
            If crud.Grid.Columns("PhoneNumber") IsNot Nothing Then crud.Grid.Columns("PhoneNumber").HeaderText = "SĐT"
            If crud.Grid.Columns("Role") IsNot Nothing Then crud.Grid.Columns("Role").HeaderText = "Vai trò"
            If crud.Grid.Columns("Status") IsNot Nothing Then crud.Grid.Columns("Status").HeaderText = "Trạng thái"
        End Sub

        Private Sub BtnAdd_Click()
            Dim dlg As New UserDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                RepositoryContext.UserRepository.Add(dlg.User)
                LoadData()
                MessageBox.Show("Thêm người dùng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnEdit_Click()
            Dim selectedUsers = crud.GetSelectedItems(Of User)()

            If selectedUsers.Count = 0 Then
                MessageBox.Show("Vui lòng chọn ít nhất một người dùng để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If selectedUsers.Count = 1 Then
                ' Single Edit
                Dim userToEdit = selectedUsers(0)
                Dim dlg As New UserDialog(userToEdit)
                If dlg.ShowDialog() = DialogResult.OK Then
                    RepositoryContext.UserRepository.Update(userToEdit)
                    LoadData()
                    MessageBox.Show("Cập nhật người dùng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                ' Bulk Edit
                Dim dlg As New BulkEditUserDialog()
                If dlg.ShowDialog() = DialogResult.OK Then
                    For Each user In selectedUsers
                        If dlg.ShouldUpdateRole Then user.Role = dlg.SelectedRole
                        If dlg.ShouldUpdateStatus Then user.Status = dlg.SelectedStatus
                        RepositoryContext.UserRepository.Update(user)
                    Next
                    LoadData()
                    MessageBox.Show($"Cập nhật {selectedUsers.Count} người dùng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Sub

        Private Sub BtnDelete_Click()
            Dim selectedUsers = crud.GetSelectedItems(Of User)()

            If selectedUsers.Count = 0 Then
                MessageBox.Show("Vui lòng chọn ít nhất một người dùng để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show($"Bạn có chắc chắn muốn xóa {selectedUsers.Count} người dùng không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim deletedCount As Integer = 0
                For Each user In selectedUsers
                    If user.Id = Session.CurrentUser.Id Then
                        MessageBox.Show($"Bỏ qua việc xóa người dùng hiện tại '{user.Username}'.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Continue For
                    End If
                    RepositoryContext.UserRepository.Delete(user.Id)
                    deletedCount += 1
                Next
                LoadData()
                
                If deletedCount > 0 Then
                    MessageBox.Show($"Xóa {deletedCount} người dùng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Sub
    End Class
End Namespace
