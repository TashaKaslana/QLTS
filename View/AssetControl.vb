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

        lblTitle = New Label()
        lblTitle.Text = "Asset Management"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.Location = New Point(20, 20)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        btnAdd = New Button()
        btnAdd.Text = "Add Asset"
        btnAdd.Location = New Point(20, 60)
        btnAdd.Size = New Size(100, 30)
        btnAdd.BackColor = Color.SeaGreen
        btnAdd.ForeColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        AddHandler btnAdd.Click, AddressOf BtnAdd_Click
        Me.Controls.Add(btnAdd)

        btnEdit = New Button()
        btnEdit.Text = "Edit Asset"
        btnEdit.Location = New Point(130, 60)
        btnEdit.Size = New Size(100, 30)
        btnEdit.BackColor = Color.Orange
        btnEdit.ForeColor = Color.White
        btnEdit.FlatStyle = FlatStyle.Flat
        AddHandler btnEdit.Click, AddressOf BtnEdit_Click
        Me.Controls.Add(btnEdit)

        btnDelete = New Button()
        btnDelete.Text = "Delete Asset"
        btnDelete.Location = New Point(240, 60)
        btnDelete.Size = New Size(100, 30)
        btnDelete.BackColor = Color.IndianRed
        btnDelete.ForeColor = Color.White
        btnDelete.FlatStyle = FlatStyle.Flat
        AddHandler btnDelete.Click, AddressOf BtnDelete_Click
        Me.Controls.Add(btnDelete)

        dgvAssets = New DataGridView()
        dgvAssets.Location = New Point(20, 100)
        dgvAssets.Size = New Size(700, 400)
        dgvAssets.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        dgvAssets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAssets.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAssets.MultiSelect = False
        dgvAssets.ReadOnly = True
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
        dgvAssets.DataSource = MockRepository.Assets.ToList()
    End Sub

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
        Dim dlg As New AssetDialog()
        If dlg.ShowDialog() = DialogResult.OK Then
            LoadData()
            MessageBox.Show("Asset added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs)
        If dgvAssets.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an asset to edit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim asset = CType(dgvAssets.SelectedRows(0).DataBoundItem, Asset)
        Dim dlg As New AssetDialog(asset)
        If dlg.ShowDialog() = DialogResult.OK Then
            LoadData()
            MessageBox.Show("Asset updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
        If dgvAssets.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an asset to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim asset = CType(dgvAssets.SelectedRows(0).DataBoundItem, Asset)
        If MessageBox.Show($"Are you sure you want to delete asset '{asset.Name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            MockRepository.Assets.Remove(asset)
            LoadData()
            MessageBox.Show("Asset deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    End Class
End Namespace
