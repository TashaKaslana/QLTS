Imports QLTS.Repository
Imports QLTS.Model

Namespace View
    Public Class AssetControl
    Inherits UserControl

    Private dgvAssets As DataGridView
    Private lblTitle As Label
    Private btnAdd As Button
    Private btnEdit As Button
    Private btnDelete As Button

    Public Sub New()
        InitializeComponent()
        LoadData()
        ApplyPermissions()
    End Sub

    Private Sub InitializeComponent()
        Me.BackColor = Color.White
        Me.Padding = New Padding(10)

        lblTitle = New Label()
        lblTitle.Text = "Asset Management"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.Location = New Point(10, 10)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        btnAdd = New Button()
        btnAdd.Text = "Add Asset"
        btnAdd.Location = New Point(10, 60)
        btnAdd.Size = New Size(100, 30)
        btnAdd.BackColor = Color.SeaGreen
        btnAdd.ForeColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        AddHandler btnAdd.Click, AddressOf BtnAdd_Click
        Me.Controls.Add(btnAdd)

        btnEdit = New Button()
        btnEdit.Text = "Edit Asset"
        btnEdit.Location = New Point(120, 60)
        btnEdit.Size = New Size(100, 30)
        btnEdit.BackColor = Color.Orange
        btnEdit.ForeColor = Color.White
        btnEdit.FlatStyle = FlatStyle.Flat
        AddHandler btnEdit.Click, AddressOf BtnEdit_Click
        Me.Controls.Add(btnEdit)

        btnDelete = New Button()
        btnDelete.Text = "Delete Asset"
        btnDelete.Location = New Point(230, 60)
        btnDelete.Size = New Size(100, 30)
        btnDelete.BackColor = Color.IndianRed
        btnDelete.ForeColor = Color.White
        btnDelete.FlatStyle = FlatStyle.Flat
        AddHandler btnDelete.Click, AddressOf BtnDelete_Click
        Me.Controls.Add(btnDelete)

        dgvAssets = New DataGridView()
        dgvAssets.Location = New Point(10, 100)
        dgvAssets.Size = New Size(Me.ClientSize.Width - 20, Me.ClientSize.Height - 110)
        dgvAssets.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        dgvAssets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAssets.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAssets.MultiSelect = True
        dgvAssets.ReadOnly = False
        dgvAssets.AllowUserToAddRows = False
        dgvAssets.RowHeadersVisible = False
        Me.Controls.Add(dgvAssets)
    End Sub

    Private Sub ApplyPermissions()
        If Session.CurrentUser.Role = "Client" Then
            btnAdd.Visible = False
            btnEdit.Visible = False
            btnDelete.Visible = False
        End If
    End Sub

    Private Sub LoadData()
        dgvAssets.DataSource = Nothing
        dgvAssets.Columns.Clear()

        Dim chkCol As New DataGridViewCheckBoxColumn()
        chkCol.Name = "Select"
        chkCol.HeaderText = ""
        chkCol.Width = 30
        chkCol.ReadOnly = False
        dgvAssets.Columns.Add(chkCol)

        dgvAssets.DataSource = MockRepository.Assets.ToList()

        For Each col As DataGridViewColumn In dgvAssets.Columns
            If col.Name <> "Select" Then col.ReadOnly = True
        Next
    End Sub

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
        Dim dlg As New AssetDialog()
        If dlg.ShowDialog() = DialogResult.OK Then
            LoadData()
            MessageBox.Show("Asset added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs)
        Dim selectedAssets As New List(Of Asset)
        For Each row As DataGridViewRow In dgvAssets.Rows
            If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                selectedAssets.Add(CType(row.DataBoundItem, Asset))
            End If
        Next

        If selectedAssets.Count = 0 Then
            If dgvAssets.SelectedRows.Count > 0 Then
                selectedAssets.Add(CType(dgvAssets.SelectedRows(0).DataBoundItem, Asset))
            End If
        End If

        If selectedAssets.Count = 0 Then
            MessageBox.Show("Please select at least one asset to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If selectedAssets.Count = 1 Then
            Dim dlg As New AssetDialog(selectedAssets(0))
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadData()
                MessageBox.Show("Asset updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            MessageBox.Show("Bulk edit for assets is not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
        Dim selectedAssets As New List(Of Asset)
        For Each row As DataGridViewRow In dgvAssets.Rows
            If Convert.ToBoolean(row.Cells("Select").Value) = True Then
                selectedAssets.Add(CType(row.DataBoundItem, Asset))
            End If
        Next

        If selectedAssets.Count = 0 Then
            If dgvAssets.SelectedRows.Count > 0 Then
                selectedAssets.Add(CType(dgvAssets.SelectedRows(0).DataBoundItem, Asset))
            End If
        End If

        If selectedAssets.Count = 0 Then
            MessageBox.Show("Please select at least one asset to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Are you sure you want to delete {selectedAssets.Count} asset(s)?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            For Each asset In selectedAssets
                MockRepository.Assets.Remove(asset)
            Next
            LoadData()
            MessageBox.Show("Asset(s) deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    End Class
End Namespace
