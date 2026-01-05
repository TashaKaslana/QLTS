Imports QLTS.Repository
Imports QLTS.Model

Namespace View
    Public Class AssetControl
    Inherits UserControl

    Private dgvAssets As DataGridView
    Private lblTitle As Label
    Private btnAdd As Button

    Public Sub New()
        InitializeComponent()
        LoadData()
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
        btnAdd.Text = "Add New Asset"
        btnAdd.Location = New Point(20, 60)
        btnAdd.Size = New Size(120, 30)
        btnAdd.BackColor = Color.SeaGreen
        btnAdd.ForeColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        Me.Controls.Add(btnAdd)

        dgvAssets = New DataGridView()
        dgvAssets.Location = New Point(20, 100)
        dgvAssets.Size = New Size(700, 400)
        dgvAssets.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        dgvAssets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.Controls.Add(dgvAssets)
    End Sub

    Private Sub LoadData()
        dgvAssets.DataSource = Nothing
        dgvAssets.DataSource = MockRepository.Assets
    End Sub
    End Class
End Namespace
