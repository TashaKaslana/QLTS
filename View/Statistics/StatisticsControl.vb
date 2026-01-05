Imports QLTS.Model
Imports QLTS.Repository
Imports System.Linq

Namespace View
    Public Class StatisticsControl
        Inherits UserControl

        Private lblTitle As Label
        Private pnlStats As FlowLayoutPanel

        Public Sub New()
            InitializeComponent()
            LoadStats()
        End Sub

        Private Sub InitializeComponent()
            Me.BackColor = Color.White

            lblTitle = New Label()
            lblTitle.Text = "Statistics Dashboard"
            lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
            lblTitle.Location = New Point(20, 20)
            lblTitle.AutoSize = True
            Me.Controls.Add(lblTitle)

            pnlStats = New FlowLayoutPanel()
            pnlStats.Location = New Point(20, 70)
            pnlStats.Size = New Size(800, 500)
            pnlStats.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
            pnlStats.AutoScroll = True
            Me.Controls.Add(pnlStats)
        End Sub

        Private Sub LoadStats()
            pnlStats.Controls.Clear()

            ' Total Assets
            Dim totalAssets = MockRepository.Assets.Count
            AddStatCard("Total Assets", totalAssets.ToString(), Color.DodgerBlue)

            ' Total Value
            Dim totalValue = MockRepository.Assets.Sum(Function(a) a.Price)
            AddStatCard("Total Value", totalValue.ToString("C0"), Color.SeaGreen)

            ' Active Assets
            Dim activeAssets = MockRepository.Assets.Where(Function(a) a.Status = "Active").Count()
            AddStatCard("Active Assets", activeAssets.ToString(), Color.Orange)

            ' Broken/Maintenance
            Dim brokenAssets = MockRepository.Assets.Where(Function(a) a.Status <> "Active").Count()
            AddStatCard("Issue Assets", brokenAssets.ToString(), Color.IndianRed)

            ' By Department
            For Each dept In MockRepository.Departments
                Dim count = MockRepository.Assets.Where(Function(a) a.DepartmentId = dept.Id).Count()
                AddStatCard($"Dept: {dept.Name}", $"{count} Assets", Color.Gray)
            Next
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

            pnlStats.Controls.Add(pnl)
        End Sub
    End Class
End Namespace
