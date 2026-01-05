Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class AssetDialog
        Inherits Form

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property Asset As Asset

        Private lblName As Label
        Private txtName As TextBox
        Private lblDesc As Label
        Private txtDesc As TextBox
        Private lblPrice As Label
        Private txtPrice As TextBox
        Private lblStatus As Label
        Private cboStatus As ComboBox
        Private lblDept As Label
        Private cboDept As ComboBox
        Private lblUser As Label
        Private cboUser As ComboBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New(Optional asset As Asset = Nothing)
            Me.Asset = asset
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = If(Asset Is Nothing, "Add Asset", "Edit Asset")
            Me.Size = New Size(400, 520)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            Dim x As Integer = 30
            Dim y As Integer = 30
            Dim w As Integer = 320

            lblName = New Label() With {.Text = "Asset Name:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblName)
            txtName = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtName)

            y += 60
            lblDesc = New Label() With {.Text = "Description:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblDesc)
            txtDesc = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtDesc)

            y += 60
            lblPrice = New Label() With {.Text = "Price:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblPrice)
            txtPrice = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtPrice)

            y += 60
            lblStatus = New Label() With {.Text = "Status:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblStatus)
            cboStatus = New ComboBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .DropDownStyle = ComboBoxStyle.DropDownList}
            cboStatus.Items.AddRange(New String() {"Active", "Broken", "Maintenance", "Liquidated"})
            Me.Controls.Add(cboStatus)

            y += 60
            lblDept = New Label() With {.Text = "Department:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblDept)
            cboDept = New ComboBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .DropDownStyle = ComboBoxStyle.DropDownList}
            ' Bind Departments
            cboDept.DataSource = MockRepository.Departments
            cboDept.DisplayMember = "Name"
            cboDept.ValueMember = "Id"
            Me.Controls.Add(cboDept)

            y += 60
            lblUser = New Label() With {.Text = "Owner (User):", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblUser)
            cboUser = New ComboBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .DropDownStyle = ComboBoxStyle.DropDownList}
            ' Bind Users
            Dim users = MockRepository.Users.ToList()
            users.Insert(0, New User() With {.Id = -1, .Username = "-- None --"})
            cboUser.DataSource = users
            cboUser.DisplayMember = "Username"
            cboUser.ValueMember = "Id"
            Me.Controls.Add(cboUser)

            y += 60
            btnSave = New Button() With {.Text = "Save", .Location = New Point(x + 60, y), .Size = New Size(90, 35), .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnSave.Click, AddressOf BtnSave_Click
            Me.Controls.Add(btnSave)

            btnCancel = New Button() With {.Text = "Cancel", .Location = New Point(x + 160, y), .Size = New Size(90, 35), .BackColor = Color.Gray, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)

            Me.AcceptButton = btnSave
            Me.CancelButton = btnCancel
        End Sub

        Private Sub LoadData()
            If Asset IsNot Nothing Then
                txtName.Text = Asset.Name
                txtDesc.Text = Asset.Description
                txtPrice.Text = Asset.Price.ToString()
                cboStatus.SelectedItem = Asset.Status
                cboDept.SelectedValue = If(Asset.DepartmentId.HasValue, Asset.DepartmentId.Value, 0)
                cboUser.SelectedValue = If(Asset.UserId.HasValue, Asset.UserId.Value, -1)
            Else
                cboStatus.SelectedIndex = 0
                If cboDept.Items.Count > 0 Then cboDept.SelectedIndex = 0
                cboUser.SelectedValue = -1
            End If
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If String.IsNullOrWhiteSpace(txtName.Text) Then
                MessageBox.Show("Asset Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim price As Decimal
            If Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Invalid Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim deptId As Integer = CInt(cboDept.SelectedValue)
            Dim userId As Integer = CInt(cboUser.SelectedValue)
            Dim selectedUserId As Integer? = If(userId > 0, userId, Nothing)
            Dim selectedUserName As String = Nothing
            
            If selectedUserId.HasValue Then
                Dim user = MockRepository.Users.FirstOrDefault(Function(u) u.Id = selectedUserId.Value)
                If user IsNot Nothing Then
                    selectedUserName = user.Username
                End If
            End If

            If Asset Is Nothing Then
                ' Add New
                Dim newId = If(MockRepository.Assets.Count > 0, MockRepository.Assets.Max(Function(a) a.Id) + 1, 1)
                Asset = New Asset() With {
                    .Id = newId,
                    .Name = txtName.Text,
                    .Description = txtDesc.Text,
                    .Price = price,
                    .Status = cboStatus.SelectedItem.ToString(),
                    .DepartmentId = deptId,
                    .UserId = selectedUserId,
                    .UserName = selectedUserName,
                    .PurchaseDate = DateTime.Now
                }
                MockRepository.Assets.Add(Asset)
            Else
                ' Edit
                Asset.Name = txtName.Text
                Asset.Description = txtDesc.Text
                Asset.Price = price
                Asset.Status = cboStatus.SelectedItem.ToString()
                Asset.DepartmentId = deptId
                Asset.UserId = selectedUserId
                Asset.UserName = selectedUserName
            End If

            Me.DialogResult = DialogResult.OK
            Me.Close()
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
    End Class
End Namespace
