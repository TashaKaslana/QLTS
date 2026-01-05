Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class UserManagementControl
        Inherits UserControl

        Private dgvUsers As DataGridView
        Private lblTitle As Label
        Private btnAdd As Button
        Private btnEdit As Button
        Private btnDelete As Button

Private txtSearch As TextBox
    Private btnSearch As Button

    Public Sub New()
        InitializeComponent()
        LoadData()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Color.White
        Me.Padding = New Padding(10)

        lblTitle = New Label()
        lblTitle.Text = "Quản Lý Người Dùng"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.Location = New Point(10, 10)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        ' Search
        txtSearch = New TextBox()
        txtSearch.Location = New Point(10, 62)
        txtSearch.Size = New Size(200, 25)
        txtSearch.PlaceholderText = "Tìm kiếm theo Tên đăng nhập/Tên..."
        AddHandler txtSearch.KeyDown, Sub(s, e)
                                          If e.KeyCode = Keys.Enter Then
                                              btnSearch.PerformClick()
                                              e.SuppressKeyPress = True
                                          End If
                                      End Sub
        Me.Controls.Add(txtSearch)

        btnSearch = New Button()
        btnSearch.Text = "Tìm kiếm"
        btnSearch.Location = New Point(220, 60)
        btnSearch.Size = New Size(80, 30)
        btnSearch.BackColor = Color.DodgerBlue
        btnSearch.ForeColor = Color.White
        btnSearch.FlatStyle = FlatStyle.Flat
        AddHandler btnSearch.Click, Sub(s, e) LoadData(txtSearch.Text)
        Me.Controls.Add(btnSearch)

        ' Buttons (Right Aligned)
        Dim btnWidth As Integer = 120
        Dim spacing As Integer = 10
        Dim startX As Integer = Me.ClientSize.Width - (btnWidth * 3 + spacing * 2) - 20

        btnAdd = New Button()
        btnAdd.Text = "Thêm Người Dùng"
        btnAdd.Location = New Point(startX, 60)
        btnAdd.Size = New Size(btnWidth, 30)
        btnAdd.BackColor = Color.SeaGreen
        btnAdd.ForeColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler btnAdd.Click, AddressOf BtnAdd_Click
        Me.Controls.Add(btnAdd)

        btnEdit = New Button()
        btnEdit.Text = "Sửa Người Dùng"
        btnEdit.Location = New Point(startX + btnWidth + spacing, 60)
        btnEdit.Size = New Size(btnWidth, 30)
        btnEdit.BackColor = Color.Orange
        btnEdit.ForeColor = Color.White
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler btnEdit.Click, AddressOf BtnEdit_Click
        Me.Controls.Add(btnEdit)

        btnDelete = New Button()
        btnDelete.Text = "Xóa Người Dùng"
        btnDelete.Location = New Point(startX + (btnWidth + spacing) * 2, 60)
        btnDelete.Size = New Size(btnWidth, 30)
        btnDelete.BackColor = Color.IndianRed
        btnDelete.ForeColor = Color.White
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler btnDelete.Click, AddressOf BtnDelete_Click
        Me.Controls.Add(btnDelete)

        dgvUsers = New DataGridView()
        dgvUsers.Location = New Point(10, 100)
        dgvUsers.Size = New Size(Me.ClientSize.Width - 20, Me.ClientSize.Height - 110)
        dgvUsers.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsers.MultiSelect = True
        dgvUsers.ReadOnly = False
        dgvUsers.AllowUserToAddRows = False
        dgvUsers.RowHeadersVisible = False
        Me.Controls.Add(dgvUsers)
    End Sub

    Private Sub LoadData(Optional keyword As String = "")
        dgvUsers.DataSource = Nothing
        dgvUsers.Columns.Clear()

        Dim chkCol As New DataGridViewCheckBoxColumn()
        chkCol.Name = "Select"
        chkCol.HeaderText = ""
        chkCol.Width = 30
        chkCol.ReadOnly = False
        dgvUsers.Columns.Add(chkCol)

        Dim query = MockRepository.Users.AsEnumerable()
        If Not String.IsNullOrEmpty(keyword) Then
            query = query.Where(Function(u) u.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase) OrElse u.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
        End If

        Dim users = query.ToList()
        For Each u In users
            If u.DepartmentId.HasValue Then
                Dim d = MockRepository.Departments.FirstOrDefault(Function(x) x.Id = u.DepartmentId.Value)
                If d IsNot Nothing Then u.DepartmentName = d.Name
            End If
        Next

        dgvUsers.DataSource = users
        
        For Each col As DataGridViewColumn In dgvUsers.Columns
            If col.Name <> "Select" Then col.ReadOnly = True
        Next

        ' Hide sensitive/unnecessary columns
        If dgvUsers.Columns("Password") IsNot Nothing Then dgvUsers.Columns("Password").Visible = False
        If dgvUsers.Columns("AvatarPath") IsNot Nothing Then dgvUsers.Columns("AvatarPath").Visible = False
        
        If dgvUsers.Columns("DepartmentName") Is Nothing Then
            dgvUsers.Columns.Add("DepartmentName", "Phòng Ban")
            dgvUsers.Columns("DepartmentName").DataPropertyName = "DepartmentName"
            dgvUsers.Columns("DepartmentName").ReadOnly = True
        End If
        End Sub

        Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
            Dim dlg As New UserDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadData()
                MessageBox.Show("Thêm người dùng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnEdit_Click(sender As Object, e As EventArgs)
            Dim selectedUsers As New List(Of User)
            For Each row As DataGridViewRow In dgvUsers.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    selectedUsers.Add(CType(row.DataBoundItem, User))
                End If
            Next

            If selectedUsers.Count = 0 Then
                ' Fallback to single selection via row header if no checkboxes checked
                If dgvUsers.SelectedRows.Count > 0 Then
                    selectedUsers.Add(CType(dgvUsers.SelectedRows(0).DataBoundItem, User))
                End If
            End If

            If selectedUsers.Count = 0 Then
                MessageBox.Show("Vui lòng chọn ít nhất một người dùng để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If selectedUsers.Count = 1 Then
                ' Single Edit
                Dim dlg As New UserDialog(selectedUsers(0))
                If dlg.ShowDialog() = DialogResult.OK Then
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
                    Next
                    LoadData()
                    MessageBox.Show($"Cập nhật {selectedUsers.Count} người dùng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        End Sub

        Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
            Dim selectedUsers As New List(Of User)
            For Each row As DataGridViewRow In dgvUsers.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    selectedUsers.Add(CType(row.DataBoundItem, User))
                End If
            Next

            If selectedUsers.Count = 0 Then
                ' Fallback to single selection
                If dgvUsers.SelectedRows.Count > 0 Then
                    selectedUsers.Add(CType(dgvUsers.SelectedRows(0).DataBoundItem, User))
                End If
            End If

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
                    MockRepository.Users.Remove(user)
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
