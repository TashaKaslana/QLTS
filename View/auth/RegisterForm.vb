Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class RegisterForm
        Inherits Form

        Private lblTitle As Label
        Private lblUsername As Label
        Private txtUsername As TextBox
        Private lblFullName As Label
        Private txtFullName As TextBox
        Private lblPassword As Label
        Private txtPassword As TextBox
        Private lblConfirmPass As Label
        Private txtConfirmPass As TextBox
        Private btnRegister As Button
        Private btnCancel As Button

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "Đăng Ký - QLTS"
            Me.Size = New Size(400, 600) ' Increased height
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            lblTitle = New Label()
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN MỚI"
            lblTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            lblTitle.TextAlign = ContentAlignment.MiddleCenter
            lblTitle.Location = New Point(0, 20)
            lblTitle.Size = New Size(400, 30)
            Me.Controls.Add(lblTitle)

            Dim x As Integer = 50
            Dim y As Integer = 70

            lblUsername = New Label()
            lblUsername.Text = "Tên đăng nhập:"
            lblUsername.Location = New Point(x, y)
            lblUsername.AutoSize = True
            Me.Controls.Add(lblUsername)

            txtUsername = New TextBox()
            txtUsername.Location = New Point(x, y + 25)
            txtUsername.Size = New Size(280, 25)
            Me.Controls.Add(txtUsername)

            y += 60
            lblFullName = New Label()
            lblFullName.Text = "Họ và tên:"
            lblFullName.Location = New Point(x, y)
            lblFullName.AutoSize = True
            Me.Controls.Add(lblFullName)

            txtFullName = New TextBox()
            txtFullName.Location = New Point(x, y + 25)
            txtFullName.Size = New Size(280, 25)
            Me.Controls.Add(txtFullName)

            y += 60
            Dim lblEmail As New Label()
            lblEmail.Text = "Email:"
            lblEmail.Location = New Point(x, y)
            lblEmail.AutoSize = True
            Me.Controls.Add(lblEmail)

            Dim txtEmail As New TextBox()
            txtEmail.Name = "txtEmail"
            txtEmail.Location = New Point(x, y + 25)
            txtEmail.Size = New Size(280, 25)
            Me.Controls.Add(txtEmail)

            y += 60
            Dim lblPhone As New Label()
            lblPhone.Text = "Số điện thoại:"
            lblPhone.Location = New Point(x, y)
            lblPhone.AutoSize = True
            Me.Controls.Add(lblPhone)

            Dim txtPhone As New TextBox()
            txtPhone.Name = "txtPhone"
            txtPhone.Location = New Point(x, y + 25)
            txtPhone.Size = New Size(280, 25)
            Me.Controls.Add(txtPhone)

            y += 60
            lblPassword = New Label()
            lblPassword.Text = "Mật khẩu:"
            lblPassword.Location = New Point(x, y)
            lblPassword.AutoSize = True
            Me.Controls.Add(lblPassword)

            txtPassword = New TextBox()
            txtPassword.Location = New Point(x, y + 25)
            txtPassword.Size = New Size(280, 25)
            txtPassword.UseSystemPasswordChar = True
            Me.Controls.Add(txtPassword)

            y += 60
            lblConfirmPass = New Label()
            lblConfirmPass.Text = "Xác nhận mật khẩu:"
            lblConfirmPass.Location = New Point(x, y)
            lblConfirmPass.AutoSize = True
            Me.Controls.Add(lblConfirmPass)

            txtConfirmPass = New TextBox()
            txtConfirmPass.Location = New Point(x, y + 25)
            txtConfirmPass.Size = New Size(280, 25)
            txtConfirmPass.UseSystemPasswordChar = True
            Me.Controls.Add(txtConfirmPass)

            y += 60
            btnRegister = New Button()
            btnRegister.Text = "Đăng ký"
            btnRegister.Location = New Point(x, y)
            btnRegister.Size = New Size(130, 35)
            btnRegister.BackColor = Color.SeaGreen
            btnRegister.ForeColor = Color.White
            btnRegister.FlatStyle = FlatStyle.Flat
            AddHandler btnRegister.Click, AddressOf BtnRegister_Click
            Me.Controls.Add(btnRegister)

            btnCancel = New Button()
            btnCancel.Text = "Hủy"
            btnCancel.Location = New Point(x + 150, y)
            btnCancel.Size = New Size(130, 35)
            btnCancel.BackColor = Color.Gray
            btnCancel.ForeColor = Color.White
            btnCancel.FlatStyle = FlatStyle.Flat
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)
            
            Me.AcceptButton = btnRegister
            Me.CancelButton = btnCancel
        End Sub

        Private Sub BtnRegister_Click(sender As Object, e As EventArgs)
            If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If txtPassword.Text <> txtConfirmPass.Text Then
                MessageBox.Show("Mật khẩu không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MockRepository.Users.Any(Function(u) u.Username = txtUsername.Text) Then
                MessageBox.Show("Tên đăng nhập đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim txtEmail = CType(Me.Controls("txtEmail"), TextBox)
            Dim txtPhone = CType(Me.Controls("txtPhone"), TextBox)

            Dim newId = MockRepository.Users.Max(Function(u) u.Id) + 1
            Dim newUser As New User(newId, txtUsername.Text, txtPassword.Text, txtFullName.Text, "Client", txtEmail.Text, txtPhone.Text)
            MockRepository.Users.Add(newUser)

            MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay bây giờ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.Close()
        End Sub
    End Class
End Namespace
