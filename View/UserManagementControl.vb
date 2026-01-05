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

        Public Sub New()
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            Me.BackColor = Color.White

            lblTitle = New Label()
            lblTitle.Text = "User Management"
            lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitle.Location = New Point(20, 20)
            lblTitle.AutoSize = True
            Me.Controls.Add(lblTitle)

            btnAdd = New Button()
            btnAdd.Text = "Add User"
            btnAdd.Location = New Point(20, 60)
            btnAdd.Size = New Size(100, 30)
            btnAdd.BackColor = Color.SeaGreen
            btnAdd.ForeColor = Color.White
            btnAdd.FlatStyle = FlatStyle.Flat
            AddHandler btnAdd.Click, AddressOf BtnAdd_Click
            Me.Controls.Add(btnAdd)

            btnEdit = New Button()
            btnEdit.Text = "Edit User"
            btnEdit.Location = New Point(130, 60)
            btnEdit.Size = New Size(100, 30)
            btnEdit.BackColor = Color.Orange
            btnEdit.ForeColor = Color.White
            btnEdit.FlatStyle = FlatStyle.Flat
            AddHandler btnEdit.Click, AddressOf BtnEdit_Click
            Me.Controls.Add(btnEdit)

            btnDelete = New Button()
            btnDelete.Text = "Delete User"
            btnDelete.Location = New Point(240, 60)
            btnDelete.Size = New Size(100, 30)
            btnDelete.BackColor = Color.IndianRed
            btnDelete.ForeColor = Color.White
            btnDelete.FlatStyle = FlatStyle.Flat
            AddHandler btnDelete.Click, AddressOf BtnDelete_Click
            Me.Controls.Add(btnDelete)

            dgvUsers = New DataGridView()
            dgvUsers.Location = New Point(20, 100)
            dgvUsers.Size = New Size(700, 400)
            dgvUsers.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvUsers.MultiSelect = False
            dgvUsers.ReadOnly = True
            Me.Controls.Add(dgvUsers)
        End Sub

        Private Sub LoadData()
            dgvUsers.DataSource = Nothing
            dgvUsers.DataSource = MockRepository.Users.ToList() ' Create a copy to refresh
            
            ' Hide sensitive/unnecessary columns
            If dgvUsers.Columns("Password") IsNot Nothing Then dgvUsers.Columns("Password").Visible = False
            If dgvUsers.Columns("AvatarPath") IsNot Nothing Then dgvUsers.Columns("AvatarPath").Visible = False
        End Sub

        Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
            Dim dlg As New UserDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadData()
                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnEdit_Click(sender As Object, e As EventArgs)
            If dgvUsers.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a user to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim user = CType(dgvUsers.SelectedRows(0).DataBoundItem, User)
            Dim dlg As New UserDialog(user)
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadData()
                MessageBox.Show("User updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
            If dgvUsers.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a user to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim user = CType(dgvUsers.SelectedRows(0).DataBoundItem, User)
            
            If user.Id = Session.CurrentUser.Id Then
                MessageBox.Show("You cannot delete yourself.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If MessageBox.Show($"Are you sure you want to delete user '{user.Username}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                MockRepository.Users.Remove(user)
                LoadData()
                MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub
    End Class
End Namespace
