Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class DepartmentControl
        Inherits UserControl

        Private dgvDepartments As DataGridView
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
            Me.Padding = New Padding(10)

            lblTitle = New Label()
            lblTitle.Text = "Department Management"
            lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitle.Location = New Point(10, 10)
            lblTitle.AutoSize = True
            Me.Controls.Add(lblTitle)

            btnAdd = New Button()
            btnAdd.Text = "Add Department"
            btnAdd.Location = New Point(10, 60)
            btnAdd.Size = New Size(120, 30)
            btnAdd.BackColor = Color.SeaGreen
            btnAdd.ForeColor = Color.White
            btnAdd.FlatStyle = FlatStyle.Flat
            AddHandler btnAdd.Click, AddressOf BtnAdd_Click
            Me.Controls.Add(btnAdd)

            btnEdit = New Button()
            btnEdit.Text = "Edit Department"
            btnEdit.Location = New Point(140, 60)
            btnEdit.Size = New Size(120, 30)
            btnEdit.BackColor = Color.Orange
            btnEdit.ForeColor = Color.White
            btnEdit.FlatStyle = FlatStyle.Flat
            AddHandler btnEdit.Click, AddressOf BtnEdit_Click
            Me.Controls.Add(btnEdit)

            btnDelete = New Button()
            btnDelete.Text = "Delete Department"
            btnDelete.Location = New Point(270, 60)
            btnDelete.Size = New Size(120, 30)
            btnDelete.BackColor = Color.IndianRed
            btnDelete.ForeColor = Color.White
            btnDelete.FlatStyle = FlatStyle.Flat
            AddHandler btnDelete.Click, AddressOf BtnDelete_Click
            Me.Controls.Add(btnDelete)

            dgvDepartments = New DataGridView()
            dgvDepartments.Location = New Point(10, 100)
            dgvDepartments.Size = New Size(Me.ClientSize.Width - 20, Me.ClientSize.Height - 110)
            dgvDepartments.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
            dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvDepartments.MultiSelect = True
            dgvDepartments.ReadOnly = False
            dgvDepartments.AllowUserToAddRows = False
            dgvDepartments.RowHeadersVisible = False
            Me.Controls.Add(dgvDepartments)
        End Sub

        Private Sub LoadData()
            dgvDepartments.DataSource = Nothing
            dgvDepartments.Columns.Clear()

            Dim chkCol As New DataGridViewCheckBoxColumn()
            chkCol.Name = "Select"
            chkCol.HeaderText = ""
            chkCol.Width = 30
            chkCol.ReadOnly = False
            dgvDepartments.Columns.Add(chkCol)

            dgvDepartments.DataSource = MockRepository.Departments.ToList()

            For Each col As DataGridViewColumn In dgvDepartments.Columns
                If col.Name <> "Select" Then col.ReadOnly = True
            Next
        End Sub

        Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
            Dim dlg As New DepartmentDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadData()
                MessageBox.Show("Department added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnEdit_Click(sender As Object, e As EventArgs)
            Dim selectedDepts As New List(Of Department)
            For Each row As DataGridViewRow In dgvDepartments.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    selectedDepts.Add(CType(row.DataBoundItem, Department))
                End If
            Next

            If selectedDepts.Count = 0 Then
                If dgvDepartments.SelectedRows.Count > 0 Then
                    selectedDepts.Add(CType(dgvDepartments.SelectedRows(0).DataBoundItem, Department))
                End If
            End If

            If selectedDepts.Count = 0 Then
                MessageBox.Show("Please select at least one department to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If selectedDepts.Count = 1 Then
                Dim dlg As New DepartmentDialog(selectedDepts(0))
                If dlg.ShowDialog() = DialogResult.OK Then
                    LoadData()
                    MessageBox.Show("Department updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                MessageBox.Show("Bulk edit for departments is not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
            Dim selectedDepts As New List(Of Department)
            For Each row As DataGridViewRow In dgvDepartments.Rows
                If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                    selectedDepts.Add(CType(row.DataBoundItem, Department))
                End If
            Next

            If selectedDepts.Count = 0 Then
                If dgvDepartments.SelectedRows.Count > 0 Then
                    selectedDepts.Add(CType(dgvDepartments.SelectedRows(0).DataBoundItem, Department))
                End If
            End If

            If selectedDepts.Count = 0 Then
                MessageBox.Show("Please select at least one department to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show($"Are you sure you want to delete {selectedDepts.Count} department(s)?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                For Each dept In selectedDepts
                    ' Check if used
                    If MockRepository.Assets.Any(Function(a) a.DepartmentId = dept.Id) Then
                        MessageBox.Show($"Cannot delete department '{dept.Name}' because it has assigned assets.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Continue For
                    End If
                    MockRepository.Departments.Remove(dept)
                Next
                LoadData()
                MessageBox.Show("Department(s) deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub
    End Class
End Namespace
