Imports QLTS.Repository
Imports QLTS.Model

Namespace View
    Public Class LoginForm
    Inherits Form

    Private lblTitle As Label
    Private lblUsername As Label
    Private txtUsername As TextBox
    Private lblPassword As Label
    Private txtPassword As TextBox
    Private btnLogin As Button
    Private btnExit As Button
    Private lnkRegister As LinkLabel
    Private lnkForgotPass As LinkLabel

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Đăng Nhập - QLTS"
        Me.Size = New Size(400, 380) ' Increased height
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        lblTitle = New Label()
        lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG"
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
        btnLogin = New Button()
        btnLogin.Text = "Đăng nhập"
        btnLogin.Location = New Point(x, y)
        btnLogin.Size = New Size(130, 35)
        btnLogin.BackColor = Color.DodgerBlue
        btnLogin.ForeColor = Color.White
        btnLogin.FlatStyle = FlatStyle.Flat
        AddHandler btnLogin.Click, AddressOf BtnLogin_Click
        Me.Controls.Add(btnLogin)

        btnExit = New Button()
        btnExit.Text = "Thoát"
        btnExit.Location = New Point(x + 150, y)
        btnExit.Size = New Size(130, 35)
        btnExit.BackColor = Color.IndianRed
        btnExit.ForeColor = Color.White
        btnExit.FlatStyle = FlatStyle.Flat
        AddHandler btnExit.Click, AddressOf BtnExit_Click
        Me.Controls.Add(btnExit)
        
        y += 50
        lnkRegister = New LinkLabel()
        lnkRegister.Text = "Đăng ký tài khoản mới"
        lnkRegister.Location = New Point(x, y)
        lnkRegister.AutoSize = True
        AddHandler lnkRegister.LinkClicked, AddressOf LnkRegister_LinkClicked
        Me.Controls.Add(lnkRegister)

        lnkForgotPass = New LinkLabel()
        lnkForgotPass.Text = "Quên mật khẩu?"
        lnkForgotPass.Location = New Point(x + 180, y)
        lnkForgotPass.AutoSize = True
        AddHandler lnkForgotPass.LinkClicked, AddressOf LnkForgotPass_LinkClicked
        Me.Controls.Add(lnkForgotPass)

        Me.AcceptButton = btnLogin
    End Sub

    Private Sub LnkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim regForm As New RegisterForm()
        regForm.ShowDialog()
    End Sub

    Private Sub LnkForgotPass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim forgotForm As New ForgotPasswordForm()
        forgotForm.ShowDialog()
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs)
        Dim username = txtUsername.Text
        Dim password = txtPassword.Text

        Dim users = RepositoryContext.UserRepository.GetAll()
        Dim user = users.FirstOrDefault(Function(u) (u.Username = username OrElse u.Email = username) AndAlso u.Password = password)

        If user IsNot Nothing Then
            Session.CurrentUser = user
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs)
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
    End Class
End Namespace
