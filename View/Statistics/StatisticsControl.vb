Imports QLTS.Model
Imports QLTS.Repository
Imports System.Linq

Namespace View
    Public Class StatisticsControl
        Inherits UserControl

        Private lblTitle As Label
        Private pnlStats As FlowLayoutPanel
        Private currentCardsPanel As FlowLayoutPanel

        Public Sub New()
            InitializeComponent()
            LoadStats()
        End Sub

        Private Sub InitializeComponent()
            Me.BackColor = Color.White

            lblTitle = New Label()
            lblTitle.Text = "Bảng Thống Kê"
            lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitle.Location = New Point(20, 20)
            lblTitle.AutoSize = True
            Me.Controls.Add(lblTitle)

            pnlStats = New FlowLayoutPanel()
            pnlStats.Location = New Point(20, 70)
            pnlStats.Size = New Size(800, 500)
            pnlStats.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
            pnlStats.AutoScroll = True
            pnlStats.FlowDirection = FlowDirection.TopDown
            pnlStats.WrapContents = False
            AddHandler pnlStats.Resize, AddressOf PnlStats_Resize
            Me.Controls.Add(pnlStats)
        End Sub

        Private Sub PnlStats_Resize(sender As Object, e As EventArgs)
            For Each ctrl As Control In pnlStats.Controls
                ctrl.Width = Math.Max(pnlStats.ClientSize.Width - 30, 100)
                If TypeOf ctrl Is FlowLayoutPanel Then
                    For Each inner As Control In ctrl.Controls
                        If TypeOf inner Is FlowLayoutPanel Then
                            inner.Width = ctrl.Width
                        End If
                    Next
                End If
            Next
        End Sub

        Private Sub LoadStats()
            pnlStats.Controls.Clear()
            currentCardsPanel = Nothing

            Dim users = RepositoryContext.UserRepository.GetAll()
            Dim assets = RepositoryContext.AssetRepository.GetAll()
            Dim departments = RepositoryContext.DepartmentRepository.GetAll()

            ' General Statistic
            AddSectionHeader("Thống Kê Chung")
            
            Dim totalUsers = users.Count
            AddStatCard("Tổng Người Dùng", totalUsers.ToString(), Color.Teal)

            Dim totalAssets = assets.Count
            AddStatCard("Tổng Tài Sản", totalAssets.ToString(), Color.DodgerBlue)

            Dim totalDepts = departments.Count
            AddStatCard("Tổng Phòng Ban", totalDepts.ToString(), Color.SlateBlue)

            ' Asset Statistic
            AddSectionHeader("Thống Kê Tài Sản")
            
            Dim totalValue = assets.Sum(Function(a) a.Price)
            AddStatCard("Tổng Giá Trị", totalValue.ToString("C0"), Color.SeaGreen)

            Dim activeAssets = assets.Where(Function(a) a.Status = "Hoạt động").Count()
            AddStatCard("Tài Sản Hoạt Động", activeAssets.ToString(), Color.Orange)

            Dim brokenAssets = assets.Where(Function(a) a.Status <> "Hoạt động").Count()
            AddStatCard("Tài Sản Có Vấn Đề", brokenAssets.ToString(), Color.IndianRed)

            ' Department Statistic
            AddSectionHeader("Top 3 Phòng Ban")
            Dim topDepts = departments.
                Select(Function(d) New With {
                    .Name = d.Name,
                    .Count = assets.Where(Function(a) a.DepartmentId.HasValue AndAlso a.DepartmentId.Value = d.Id).Count()
                }).
                OrderByDescending(Function(x) x.Count).
                Take(3).ToList()

            For Each item In topDepts
                AddStatCard(item.Name, $"{item.Count} Tài Sản", Color.SlateBlue)
            Next
        End Sub

        Private Sub AddSectionHeader(title As String)
            Dim sectionPanel As New FlowLayoutPanel()
            sectionPanel.FlowDirection = FlowDirection.TopDown
            sectionPanel.WrapContents = False
            sectionPanel.AutoSize = True
            sectionPanel.Width = Math.Max(pnlStats.ClientSize.Width - 30, 100)
            sectionPanel.Margin = New Padding(0, 0, 0, 20)

            Dim lbl As New Label()
            lbl.Text = title
            lbl.Font = New Font("Segoe UI", 12, FontStyle.Bold Or FontStyle.Underline)
            lbl.AutoSize = True
            lbl.Margin = New Padding(10, 0, 0, 10)
            sectionPanel.Controls.Add(lbl)

            currentCardsPanel = New FlowLayoutPanel()
            currentCardsPanel.FlowDirection = FlowDirection.LeftToRight
            currentCardsPanel.WrapContents = True
            currentCardsPanel.AutoSize = True
            currentCardsPanel.Width = sectionPanel.Width
            currentCardsPanel.Margin = New Padding(0)
            sectionPanel.Controls.Add(currentCardsPanel)

            pnlStats.Controls.Add(sectionPanel)
        End Sub

        Private Sub AddStatCard(title As String, value As String, color As Color)
            Dim pnl As New Panel()
            pnl.Size = New Size(200, 120)
            pnl.BackColor = color
            pnl.Margin = New Padding(10)

            Dim lblVal As New Label()
            lblVal.Text = value
            lblVal.Font = New Font("Segoe UI", 20, FontStyle.Bold)
            lblVal.ForeColor = Color.White
            lblVal.AutoSize = False
            lblVal.TextAlign = ContentAlignment.MiddleCenter
            lblVal.Dock = DockStyle.Fill
            pnl.Controls.Add(lblVal)

            Dim lblTitle As New Label()
            lblTitle.Text = title
            lblTitle.Font = New Font("Segoe UI", 10, FontStyle.Regular)
            lblTitle.ForeColor = Color.White
            lblTitle.Dock = DockStyle.Top
            lblTitle.TextAlign = ContentAlignment.MiddleCenter
            lblTitle.Height = 30
            pnl.Controls.Add(lblTitle)

            If currentCardsPanel IsNot Nothing Then
                currentCardsPanel.Controls.Add(pnl)
            End If
        End Sub
    End Class
End Namespace
