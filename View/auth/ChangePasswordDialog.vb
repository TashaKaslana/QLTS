Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class ChangePasswordDialog
        Inherits Form

        Private lblOldPass As Label
        Private txtOldPass As TextBox
        Private lblNewPass As Label
        Private txtNewPass As TextBox
        Private lblConfirmPass As Label
        Private txtConfirmPass As TextBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "Đổi Mật Khẩu"
            Me.Size = New Size(350, 300)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            Dim y As Integer = 20

            lblOldPass = New Label()
            lblOldPass.Text = "Mật khẩu cũ:"
            lblOldPass.Location = New Point(20, y)
            lblOldPass.AutoSize = True
            Me.Controls.Add(lblOldPass)

            txtOldPass = New TextBox()
            txtOldPass.Location = New Point(20, y + 25)
            txtOldPass.Size = New Size(280, 25)
            txtOldPass.UseSystemPasswordChar = True
            Me.Controls.Add(txtOldPass)

            y += 60
            lblNewPass = New Label()
            lblNewPass.Text = "Mật khẩu mới:"
            lblNewPass.Location = New Point(20, y)
            lblNewPass.AutoSize = True
            Me.Controls.Add(lblNewPass)

            txtNewPass = New TextBox()
            txtNewPass.Location = New Point(20, y + 25)
            txtNewPass.Size = New Size(280, 25)
            txtNewPass.UseSystemPasswordChar = True
            Me.Controls.Add(txtNewPass)

            y += 60
            lblConfirmPass = New Label()
            lblConfirmPass.Text = "Xác nhận mật khẩu:"
            lblConfirmPass.Location = New Point(20, y)
            lblConfirmPass.AutoSize = True
            Me.Controls.Add(lblConfirmPass)

            txtConfirmPass = New TextBox()
            txtConfirmPass.Location = New Point(20, y + 25)
            txtConfirmPass.Size = New Size(280, 25)
            txtConfirmPass.UseSystemPasswordChar = True
            Me.Controls.Add(txtConfirmPass)

            y += 60
            btnSave = New Button()
            btnSave.Text = "Đổi"
            btnSave.Location = New Point(110, y)
            btnSave.Size = New Size(90, 30)
            btnSave.BackColor = Color.DodgerBlue
            btnSave.ForeColor = Color.White
            btnSave.FlatStyle = FlatStyle.Flat
            AddHandler btnSave.Click, AddressOf BtnSave_Click
            Me.Controls.Add(btnSave)

            btnCancel = New Button()
            btnCancel.Text = "Hủy"
            btnCancel.Location = New Point(210, y)
            btnCancel.Size = New Size(90, 30)
            btnCancel.BackColor = Color.Gray
            btnCancel.ForeColor = Color.White
            btnCancel.FlatStyle = FlatStyle.Flat
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)
            
            Me.AcceptButton = btnSave
            Me.CancelButton = btnCancel
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If txtOldPass.Text <> Session.CurrentUser.Password Then
                MessageBox.Show("Mật khẩu cũ không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If String.IsNullOrWhiteSpace(txtNewPass.Text) Then
                MessageBox.Show("Mật khẩu mới không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If txtNewPass.Text <> txtConfirmPass.Text Then
                MessageBox.Show("Mật khẩu mới không khớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Session.CurrentUser.Password = txtNewPass.Text
            RepositoryContext.UserRepository.Update(Session.CurrentUser)
            MessageBox.Show("Đổi mật khẩu thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
    End Class
End Namespace
