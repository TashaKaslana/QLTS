Imports QLTS.Repository
Imports QLTS.Model

Namespace View
    Public Class UserProfileControl
        Inherits UserControl

        Private lblTitle As Label
        Private lblUsername As Label
        Private txtUsername As TextBox
        Private lblFullName As Label
        Private txtFullName As TextBox
        Private lblEmail As Label
        Private txtEmail As TextBox
        Private lblPhone As Label
        Private txtPhone As TextBox
        Private btnEditProfile As Button
        Private btnChangePassword As Button
        Private picAvatar As PictureBox
        Private btnUploadAvatar As Button

        Public Sub New()
            InitializeComponent()
            LoadUserData()
        End Sub

        Private Sub InitializeComponent()
            Me.BackColor = Color.White
            
            lblTitle = New Label()
            lblTitle.Text = "Hồ Sơ Người Dùng"
            lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitle.Location = New Point(20, 20)
            lblTitle.AutoSize = True
            Me.Controls.Add(lblTitle)

            ' Avatar
            picAvatar = New PictureBox()
            picAvatar.Size = New Size(120, 120)
            picAvatar.Location = New Point(20, 70)
            picAvatar.BackColor = Color.LightGray
            picAvatar.SizeMode = PictureBoxSizeMode.StretchImage
            picAvatar.BorderStyle = BorderStyle.FixedSingle
            Me.Controls.Add(picAvatar)

            btnUploadAvatar = New Button()
            btnUploadAvatar.Text = "Đổi Ảnh"
            btnUploadAvatar.Location = New Point(20, 200)
            btnUploadAvatar.Size = New Size(120, 30)
            AddHandler btnUploadAvatar.Click, AddressOf BtnUploadAvatar_Click
            Me.Controls.Add(btnUploadAvatar)

            ' Form Fields
            Dim x As Integer = 180
            Dim y As Integer = 70

            lblUsername = New Label()
            lblUsername.Text = "Tên đăng nhập:"
            lblUsername.Location = New Point(x, y)
            Me.Controls.Add(lblUsername)

            txtUsername = New TextBox()
            txtUsername.Location = New Point(x, y + 25)
            txtUsername.Size = New Size(250, 25)
            txtUsername.ReadOnly = True
            txtUsername.Enabled = False
            Me.Controls.Add(txtUsername)

            y += 60
            lblFullName = New Label()
            lblFullName.Text = "Họ và tên:"
            lblFullName.Location = New Point(x, y)
            Me.Controls.Add(lblFullName)

            txtFullName = New TextBox()
            txtFullName.Location = New Point(x, y + 25)
            txtFullName.Size = New Size(250, 25)
            txtFullName.ReadOnly = True
            txtFullName.Enabled = False
            Me.Controls.Add(txtFullName)

            y += 60
            lblEmail = New Label()
            lblEmail.Text = "Email:"
            lblEmail.Location = New Point(x, y)
            Me.Controls.Add(lblEmail)

            txtEmail = New TextBox()
            txtEmail.Location = New Point(x, y + 25)
            txtEmail.Size = New Size(250, 25)
            txtEmail.ReadOnly = True
            txtEmail.Enabled = False
            Me.Controls.Add(txtEmail)

            y += 60
            lblPhone = New Label()
            lblPhone.Text = "Số điện thoại:"
            lblPhone.Location = New Point(x, y)
            Me.Controls.Add(lblPhone)

            txtPhone = New TextBox()
            txtPhone.Location = New Point(x, y + 25)
            txtPhone.Size = New Size(250, 25)
            txtPhone.ReadOnly = True
            txtPhone.Enabled = False
            Me.Controls.Add(txtPhone)

            y += 60
            btnEditProfile = New Button()
            btnEditProfile.Text = "Sửa Hồ Sơ"
            btnEditProfile.Location = New Point(x, y)
            btnEditProfile.Size = New Size(120, 35)
            btnEditProfile.BackColor = Color.DodgerBlue
            btnEditProfile.ForeColor = Color.White
            btnEditProfile.FlatStyle = FlatStyle.Flat
            AddHandler btnEditProfile.Click, AddressOf BtnEditProfile_Click
            Me.Controls.Add(btnEditProfile)

            btnChangePassword = New Button()
            btnChangePassword.Text = "Đổi Mật Khẩu"
            btnChangePassword.Location = New Point(x + 130, y)
            btnChangePassword.Size = New Size(120, 35)
            btnChangePassword.BackColor = Color.Orange
            btnChangePassword.ForeColor = Color.White
            btnChangePassword.FlatStyle = FlatStyle.Flat
            AddHandler btnChangePassword.Click, AddressOf BtnChangePassword_Click
            Me.Controls.Add(btnChangePassword)

        End Sub

        Private Sub LoadUserData()
            Dim user = Session.CurrentUser
            txtUsername.Text = user.Username
            txtFullName.Text = user.FullName
            txtEmail.Text = user.Email
            txtPhone.Text = user.PhoneNumber
            
            If Not String.IsNullOrEmpty(user.AvatarPath) AndAlso System.IO.File.Exists(user.AvatarPath) Then
                Try
                    ' Use a memory stream to avoid locking the file
                    Using fs As New System.IO.FileStream(user.AvatarPath, System.IO.FileMode.Open, System.IO.FileAccess.Read)
                        picAvatar.Image = Image.FromStream(fs)
                    End Using
                Catch ex As Exception
                    ' Ignore error loading image
                End Try
            End If
        End Sub

        Private Sub BtnEditProfile_Click(sender As Object, e As EventArgs)
            Dim dlg As New EditProfileDialog()
            If dlg.ShowDialog() = DialogResult.OK Then
                LoadUserData()
                
                ' Sync with Main Form (Name change)
                Dim mainForm = TryCast(Me.ParentForm, MainForm)
                If mainForm IsNot Nothing Then
                    mainForm.UpdateUserInfo()
                End If
                
                MessageBox.Show("Cập nhật hồ sơ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnChangePassword_Click(sender As Object, e As EventArgs)
            Dim dlg As New ChangePasswordDialog()
            dlg.ShowDialog()
        End Sub

        Private Sub BtnUploadAvatar_Click(sender As Object, e As EventArgs)
            Dim openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                ' In real app, copy file to app data and save path
                picAvatar.Image = Image.FromFile(openFileDialog.FileName)
                Session.CurrentUser.AvatarPath = openFileDialog.FileName
                RepositoryContext.UserRepository.Update(Session.CurrentUser)
                
                ' Sync with Main Form
                Dim mainForm = TryCast(Me.ParentForm, MainForm)
                If mainForm IsNot Nothing Then
                    mainForm.UpdateUserInfo()
                End If
            End If
        End Sub
    End Class
End Namespace
