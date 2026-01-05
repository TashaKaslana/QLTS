Imports QLTS.Repository

Namespace View
    Public Class ForgotPasswordForm
        Inherits Form

        Private lblTitle As Label
        Private lblInstruction As Label
        Private lblUsername As Label
        Private txtUsername As TextBox
        Private btnReset As Button
        Private btnCancel As Button

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "Quên Mật Khẩu - QLTS"
            Me.Size = New Size(400, 250)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            lblTitle = New Label()
            lblTitle.Text = "KHÔI PHỤC MẬT KHẨU"
            lblTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            lblTitle.TextAlign = ContentAlignment.MiddleCenter
            lblTitle.Location = New Point(0, 20)
            lblTitle.Size = New Size(400, 30)
            Me.Controls.Add(lblTitle)

            lblInstruction = New Label()
            lblInstruction.Text = "Nhập tên đăng nhập để đặt lại mật khẩu."
            lblInstruction.TextAlign = ContentAlignment.MiddleCenter
            lblInstruction.Location = New Point(0, 50)
            lblInstruction.Size = New Size(400, 20)
            Me.Controls.Add(lblInstruction)

            Dim x As Integer = 50
            Dim y As Integer = 90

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
            btnReset = New Button()
            btnReset.Text = "Đặt lại mật khẩu"
            btnReset.Location = New Point(x, y)
            btnReset.Size = New Size(130, 35)
            btnReset.BackColor = Color.Orange
            btnReset.ForeColor = Color.White
            btnReset.FlatStyle = FlatStyle.Flat
            AddHandler btnReset.Click, AddressOf BtnReset_Click
            Me.Controls.Add(btnReset)

            btnCancel = New Button()
            btnCancel.Text = "Hủy"
            btnCancel.Location = New Point(x + 150, y)
            btnCancel.Size = New Size(130, 35)
            btnCancel.BackColor = Color.Gray
            btnCancel.ForeColor = Color.White
            btnCancel.FlatStyle = FlatStyle.Flat
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)
        End Sub

        Private Sub BtnReset_Click(sender As Object, e As EventArgs)
            Dim username = txtUsername.Text
            Dim user = MockRepository.Users.FirstOrDefault(Function(u) u.Username = username)

            If user IsNot Nothing Then
                ' Mock reset
                MessageBox.Show($"Liên kết đặt lại mật khẩu đã được gửi đến email liên kết với {username}." & vbCrLf & "(Mock: Mật khẩu vẫn là '" & user.Password & "')", "Đã gửi email", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Else
                MessageBox.Show("Không tìm thấy tên đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.Close()
        End Sub
    End Class
End Namespace
