Imports QLTS.Repository
Imports QLTS.Model

Namespace View
    Public Class MainForm
    Inherits Form

    Private pnlSidebar As Panel
    Private pnlContent As Panel
    Private picAvatar As PictureBox
    Private lblUserName As Label
    Private btnProfile As Button
    Private btnAssets As Button
    Private btnDepartments As Button
    Private btnStatistics As Button
    Private btnUsers As Button
    Private btnLogout As Button

    Public Sub New()
        InitializeComponent()
        ApplyPermissions()
        LoadView(New UserProfileControl())
        
        ' Subscribe to avatar change event if we had one, or just expose a public method
    End Sub

    Public Sub UpdateUserInfo()
        lblUserName.Text = Session.CurrentUser.FullName
        If Not String.IsNullOrEmpty(Session.CurrentUser.AvatarPath) AndAlso System.IO.File.Exists(Session.CurrentUser.AvatarPath) Then
            picAvatar.Image = Image.FromFile(Session.CurrentUser.AvatarPath)
        End If
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Quản Lý Tài Sản"
        Me.Size = New Size(1024, 768)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Sidebar
        pnlSidebar = New Panel()
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Width = 250
        pnlSidebar.BackColor = Color.FromArgb(45, 45, 48)
        pnlSidebar.ForeColor = Color.White
        Me.Controls.Add(pnlSidebar)

        ' Content
        pnlContent = New Panel()
        pnlContent.Dock = DockStyle.Fill
        pnlContent.BackColor = Color.WhiteSmoke
        Me.Controls.Add(pnlContent)
        pnlContent.BringToFront()

        ' Avatar
        picAvatar = New PictureBox()
        picAvatar.Size = New Size(100, 100)
        picAvatar.Location = New Point(75, 20)
        picAvatar.BackColor = Color.Gray ' Placeholder
        picAvatar.SizeMode = PictureBoxSizeMode.StretchImage
        pnlSidebar.Controls.Add(picAvatar)

        ' User Name
        lblUserName = New Label()
        lblUserName.Text = Session.CurrentUser.FullName
        lblUserName.TextAlign = ContentAlignment.MiddleCenter
        lblUserName.Location = New Point(10, 130)
        lblUserName.Size = New Size(230, 30)
        lblUserName.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        pnlSidebar.Controls.Add(lblUserName)

        ' Menu Buttons
        Dim yPos As Integer = 180
        Dim spacing As Integer = 55 ' Increased spacing for better layout
        
        btnProfile = CreateMenuButton("Profile", yPos)
        AddHandler btnProfile.Click, AddressOf BtnProfile_Click
        pnlSidebar.Controls.Add(btnProfile)
        yPos += spacing

        btnAssets = CreateMenuButton("Assets", yPos)
        AddHandler btnAssets.Click, AddressOf BtnAssets_Click
        pnlSidebar.Controls.Add(btnAssets)
        yPos += spacing

        btnDepartments = CreateMenuButton("Departments", yPos)
        AddHandler btnDepartments.Click, AddressOf BtnDepartments_Click
        pnlSidebar.Controls.Add(btnDepartments)
        yPos += spacing

        btnStatistics = CreateMenuButton("Statistics", yPos)
        AddHandler btnStatistics.Click, AddressOf BtnStatistics_Click
        pnlSidebar.Controls.Add(btnStatistics)
        yPos += spacing

        btnUsers = CreateMenuButton("User Management", yPos)
        AddHandler btnUsers.Click, AddressOf BtnUsers_Click
        pnlSidebar.Controls.Add(btnUsers)
        yPos += spacing

        btnLogout = CreateMenuButton("Logout", Me.ClientSize.Height - 60)
        btnLogout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnLogout.BackColor = Color.IndianRed
        AddHandler btnLogout.Click, AddressOf BtnLogout_Click
        pnlSidebar.Controls.Add(btnLogout)

    End Sub

    Private Function CreateMenuButton(text As String, y As Integer) As Button
        Dim btn As New Button()
        btn.Text = text
        btn.Location = New Point(10, y)
        btn.Size = New Size(230, 45) ' Increased height
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.FromArgb(60, 60, 65)
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 11) ' Increased font size
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Padding = New Padding(15, 0, 0, 0) ' Increased padding
        btn.Cursor = Cursors.Hand ' Add hand cursor
        
        ' Add hover effect
        AddHandler btn.MouseEnter, Sub(sender, e) btn.BackColor = Color.FromArgb(80, 80, 85)
        AddHandler btn.MouseLeave, Sub(sender, e) btn.BackColor = Color.FromArgb(60, 60, 65)
        
        Return btn
    End Function

    Private Sub ApplyPermissions()
        Dim role = Session.CurrentUser.Role
        
        ' Admin has full access
        ' Client has limited access
        
        If role = "Client" Then
            btnUsers.Visible = False
            ' Department management is optional for user, let's say disabled for now as per doc hint
            btnDepartments.Visible = False 
        End If
    End Sub

    Public Sub LoadView(view As UserControl)
        pnlContent.Controls.Clear()
        view.Dock = DockStyle.Fill
        pnlContent.Controls.Add(view)
    End Sub

    Private Sub BtnProfile_Click(sender As Object, e As EventArgs)
        LoadView(New UserProfileControl())
    End Sub

    Private Sub BtnAssets_Click(sender As Object, e As EventArgs)
        LoadView(New AssetControl())
    End Sub

    Private Sub BtnDepartments_Click(sender As Object, e As EventArgs)
        ' LoadView(New DepartmentControl())
        MessageBox.Show("Department Management Module")
    End Sub

    Private Sub BtnStatistics_Click(sender As Object, e As EventArgs)
        ' LoadView(New StatisticsControl())
        MessageBox.Show("Statistics Module")
    End Sub

    Private Sub BtnUsers_Click(sender As Object, e As EventArgs)
        ' LoadView(New UserManagementControl())
        MessageBox.Show("User Management Module")
    End Sub

    Private Sub BtnLogout_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    End Class
End Namespace
