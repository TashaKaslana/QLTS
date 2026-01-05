Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class EditProfileDialog
        Inherits Form

        Private lblFullName As Label
        Private txtFullName As TextBox
        Private lblEmail As Label
        Private txtEmail As TextBox
        Private lblPhone As Label
        Private txtPhone As TextBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New()
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "Chỉnh Sửa Hồ Sơ"
            Me.Size = New Size(350, 350) ' Increased height
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            lblFullName = New Label()
            lblFullName.Text = "Họ và tên:"
            lblFullName.Location = New Point(20, 20)
            lblFullName.AutoSize = True
            Me.Controls.Add(lblFullName)

            txtFullName = New TextBox()
            txtFullName.Location = New Point(20, 45)
            txtFullName.Size = New Size(280, 25)
            Me.Controls.Add(txtFullName)

            Dim y As Integer = 80
            lblEmail = New Label()
            lblEmail.Text = "Email:"
            lblEmail.Location = New Point(20, y)
            lblEmail.AutoSize = True
            Me.Controls.Add(lblEmail)

            txtEmail = New TextBox()
            txtEmail.Location = New Point(20, y + 25)
            txtEmail.Size = New Size(280, 25)
            Me.Controls.Add(txtEmail)

            y += 60
            lblPhone = New Label()
            lblPhone.Text = "Số điện thoại:"
            lblPhone.Location = New Point(20, y)
            lblPhone.AutoSize = True
            Me.Controls.Add(lblPhone)

            txtPhone = New TextBox()
            txtPhone.Location = New Point(20, y + 25)
            txtPhone.Size = New Size(280, 25)
            Me.Controls.Add(txtPhone)

            y += 60
            btnSave = New Button()
            btnSave.Text = "Lưu"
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

        Private Sub LoadData()
            txtFullName.Text = Session.CurrentUser.FullName
            txtEmail.Text = Session.CurrentUser.Email
            txtPhone.Text = Session.CurrentUser.PhoneNumber
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If String.IsNullOrWhiteSpace(txtFullName.Text) Then
                MessageBox.Show("Họ và tên không được để trống.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Session.CurrentUser.FullName = txtFullName.Text
            Session.CurrentUser.Email = txtEmail.Text
            Session.CurrentUser.PhoneNumber = txtPhone.Text
            RepositoryContext.UserRepository.Update(Session.CurrentUser)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
    End Class
End Namespace
