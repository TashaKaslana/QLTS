Imports System.Windows.Forms
Imports System.Drawing
Imports System.ComponentModel

Namespace View.Shared
    Public Class CrudControl
        Inherits UserControl

        Public Event Search(keyword As String)
        Public Event AddItem()
        Public Event EditItem()
        Public Event DeleteItem()

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property Grid As DataGridView
            Get
                Return dgv
            End Get
        End Property

        Private lblTitle As Label
        Private txtSearch As TextBox
        Private btnSearch As Button
        Private btnAdd As Button
        Private btnEdit As Button
        Private btnDelete As Button
        Private dgv As DataGridView
        Private _isReadOnly As Boolean = False

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property Title As String
            Get
                Return lblTitle.Text
            End Get
            Set(value As String)
                lblTitle.Text = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SearchPlaceholder As String
            Get
                Return txtSearch.PlaceholderText
            End Get
            Set(value As String)
                txtSearch.PlaceholderText = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property AddButtonText As String
            Get
                Return btnAdd.Text
            End Get
            Set(value As String)
                btnAdd.Text = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property EditButtonText As String
            Get
                Return btnEdit.Text
            End Get
            Set(value As String)
                btnEdit.Text = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property DeleteButtonText As String
            Get
                Return btnDelete.Text
            End Get
            Set(value As String)
                btnDelete.Text = value
            End Set
        End Property

        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property IsReadOnly As Boolean
            Get
                Return _isReadOnly
            End Get
            Set(value As Boolean)
                _isReadOnly = value
                UpdateButtonsVisibility()
            End Set
        End Property

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.BackColor = Color.White
            Me.Padding = New Padding(10)

            lblTitle = New Label()
            lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitle.Location = New Point(10, 10)
            lblTitle.AutoSize = True
            Me.Controls.Add(lblTitle)

            ' Search
            txtSearch = New TextBox()
            txtSearch.Location = New Point(10, 62)
            txtSearch.Size = New Size(200, 25)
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
            AddHandler btnSearch.Click, Sub(s, e) RaiseEvent Search(txtSearch.Text)
            Me.Controls.Add(btnSearch)

            ' Buttons (Right Aligned)
            Dim btnWidth As Integer = 120
            Dim spacing As Integer = 10
            Dim startX As Integer = Me.ClientSize.Width - (btnWidth * 3 + spacing * 2) - 20

            btnAdd = New Button()
            btnAdd.Location = New Point(startX, 60)
            btnAdd.Size = New Size(btnWidth, 30)
            btnAdd.BackColor = Color.SeaGreen
            btnAdd.ForeColor = Color.White
            btnAdd.FlatStyle = FlatStyle.Flat
            btnAdd.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            AddHandler btnAdd.Click, Sub(s, e) RaiseEvent AddItem()
            Me.Controls.Add(btnAdd)

            btnEdit = New Button()
            btnEdit.Location = New Point(startX + btnWidth + spacing, 60)
            btnEdit.Size = New Size(btnWidth, 30)
            btnEdit.BackColor = Color.Orange
            btnEdit.ForeColor = Color.White
            btnEdit.FlatStyle = FlatStyle.Flat
            btnEdit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            AddHandler btnEdit.Click, Sub(s, e) RaiseEvent EditItem()
            Me.Controls.Add(btnEdit)

            btnDelete = New Button()
            btnDelete.Location = New Point(startX + (btnWidth + spacing) * 2, 60)
            btnDelete.Size = New Size(btnWidth, 30)
            btnDelete.BackColor = Color.IndianRed
            btnDelete.ForeColor = Color.White
            btnDelete.FlatStyle = FlatStyle.Flat
            btnDelete.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            AddHandler btnDelete.Click, Sub(s, e) RaiseEvent DeleteItem()
            Me.Controls.Add(btnDelete)

            dgv = New DataGridView()
            dgv.Location = New Point(10, 100)
            dgv.Size = New Size(Me.ClientSize.Width - 20, Me.ClientSize.Height - 110)
            dgv.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgv.MultiSelect = True
            dgv.ReadOnly = False
            dgv.AllowUserToAddRows = False
            dgv.RowHeadersVisible = False
            Me.Controls.Add(dgv)
        End Sub

        Private Sub UpdateButtonsVisibility()
            btnAdd.Visible = Not _isReadOnly
            btnEdit.Visible = Not _isReadOnly
            btnDelete.Visible = Not _isReadOnly
        End Sub

        Public Function GetSelectedItems(Of T)() As List(Of T)
            Dim items As New List(Of T)
            Dim hasChecked As Boolean = False

            ' 1. Check for Checkbox column "Select"
            If dgv.Columns.Contains("Select") Then
                For Each row As DataGridViewRow In dgv.Rows
                    Dim chk As DataGridViewCheckBoxCell = TryCast(row.Cells("Select"), DataGridViewCheckBoxCell)
                    If chk IsNot Nothing AndAlso Convert.ToBoolean(chk.Value) = True Then
                        items.Add(CType(row.DataBoundItem, T))
                        hasChecked = True
                    End If
                Next
            End If

            ' 2. Fallback to SelectedRows if no checkboxes checked
            If Not hasChecked AndAlso dgv.SelectedRows.Count > 0 Then
                For Each row As DataGridViewRow In dgv.SelectedRows
                    items.Add(CType(row.DataBoundItem, T))
                Next
            End If

            Return items
        End Function
    End Class
End Namespace
