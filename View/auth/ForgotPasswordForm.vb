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
            Me.Text = "Forgot Password - QLTS"
            Me.Size = New Size(400, 250)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            lblTitle = New Label()
            lblTitle.Text = "PASSWORD RECOVERY"
            lblTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            lblTitle.TextAlign = ContentAlignment.MiddleCenter
            lblTitle.Location = New Point(0, 20)
            lblTitle.Size = New Size(400, 30)
            Me.Controls.Add(lblTitle)

            lblInstruction = New Label()
            lblInstruction.Text = "Enter your username to reset password."
            lblInstruction.TextAlign = ContentAlignment.MiddleCenter
            lblInstruction.Location = New Point(0, 50)
            lblInstruction.Size = New Size(400, 20)
            Me.Controls.Add(lblInstruction)

            Dim x As Integer = 50
            Dim y As Integer = 90

            lblUsername = New Label()
            lblUsername.Text = "Username:"
            lblUsername.Location = New Point(x, y)
            lblUsername.AutoSize = True
            Me.Controls.Add(lblUsername)

            txtUsername = New TextBox()
            txtUsername.Location = New Point(x, y + 25)
            txtUsername.Size = New Size(280, 25)
            Me.Controls.Add(txtUsername)

            y += 60
            btnReset = New Button()
            btnReset.Text = "Reset Password"
            btnReset.Location = New Point(x, y)
            btnReset.Size = New Size(130, 35)
            btnReset.BackColor = Color.Orange
            btnReset.ForeColor = Color.White
            btnReset.FlatStyle = FlatStyle.Flat
            AddHandler btnReset.Click, AddressOf BtnReset_Click
            Me.Controls.Add(btnReset)

            btnCancel = New Button()
            btnCancel.Text = "Cancel"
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
                MessageBox.Show($"Password reset link has been sent to the email associated with {username}." & vbCrLf & "(Mock: Password is still '" & user.Password & "')", "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            Else
                MessageBox.Show("Username not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.Close()
        End Sub
    End Class
End Namespace
