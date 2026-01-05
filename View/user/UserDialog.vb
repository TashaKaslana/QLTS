Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class UserDialog
        Inherits Form

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property User As User

        Private lblUsername As Label
        Private txtUsername As TextBox
        Private lblPassword As Label
        Private txtPassword As TextBox
        Private lblFullName As Label
        Private txtFullName As TextBox
        Private lblEmail As Label
        Private txtEmail As TextBox
        Private lblPhone As Label
        Private txtPhone As TextBox
        Private lblRole As Label
        Private cboRole As ComboBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New(Optional user As User = Nothing)
            Me.User = user
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = If(User Is Nothing, "Thêm Người Dùng", "Sửa Người Dùng")
            Me.Size = New Size(400, 500)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            Dim x As Integer = 30
            Dim y As Integer = 30
            Dim w As Integer = 320

            lblUsername = New Label() With {.Text = "Tên đăng nhập:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblUsername)
            txtUsername = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtUsername)

            y += 60
            lblPassword = New Label() With {.Text = "Mật khẩu:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblPassword)
            txtPassword = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .UseSystemPasswordChar = True}
            Me.Controls.Add(txtPassword)

            y += 60
            lblFullName = New Label() With {.Text = "Họ và tên:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblFullName)
            txtFullName = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtFullName)

            y += 60
            lblEmail = New Label() With {.Text = "Email:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblEmail)
            txtEmail = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtEmail)

            y += 60
            lblPhone = New Label() With {.Text = "Số điện thoại:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblPhone)
            txtPhone = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtPhone)

            y += 60
            lblRole = New Label() With {.Text = "Vai trò:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblRole)
            cboRole = New ComboBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .DropDownStyle = ComboBoxStyle.DropDownList}
            cboRole.Items.AddRange(New String() {"Admin", "Client"})
            Me.Controls.Add(cboRole)

            y += 60
            btnSave = New Button() With {.Text = "Lưu", .Location = New Point(x + 60, y), .Size = New Size(90, 35), .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnSave.Click, AddressOf BtnSave_Click
            Me.Controls.Add(btnSave)

            btnCancel = New Button() With {.Text = "Hủy", .Location = New Point(x + 160, y), .Size = New Size(90, 35), .BackColor = Color.Gray, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)

            Me.AcceptButton = btnSave
            Me.CancelButton = btnCancel
        End Sub

        Private Sub LoadData()
            If User IsNot Nothing Then
                txtUsername.Text = User.Username
                txtUsername.ReadOnly = True ' Cannot change username
                txtPassword.Text = User.Password
                txtFullName.Text = User.FullName
                txtEmail.Text = User.Email
                txtPhone.Text = User.PhoneNumber
                cboRole.SelectedItem = User.Role
            Else
                cboRole.SelectedIndex = 1 ' Default Client
            End If
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
                MessageBox.Show("Tên đăng nhập và Mật khẩu là bắt buộc.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If User Is Nothing Then
                ' Add New
                If MockRepository.Users.Any(Function(u) u.Username = txtUsername.Text) Then
                    MessageBox.Show("Tên đăng nhập đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                Dim newId = If(MockRepository.Users.Count > 0, MockRepository.Users.Max(Function(u) u.Id) + 1, 1)
                User = New User(newId, txtUsername.Text, txtPassword.Text, txtFullName.Text, cboRole.SelectedItem.ToString(), txtEmail.Text, txtPhone.Text)
                MockRepository.Users.Add(User)
            Else
                ' Edit
                User.Password = txtPassword.Text
                User.FullName = txtFullName.Text
                User.Email = txtEmail.Text
                User.PhoneNumber = txtPhone.Text
                User.Role = cboRole.SelectedItem.ToString()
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
