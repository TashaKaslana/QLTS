Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class BulkEditAssetDialog
        Inherits Form

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property SelectedStatus As String
        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property SelectedDepartmentId As Integer?
        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property ShouldUpdateStatus As Boolean = False
        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property ShouldUpdateDepartment As Boolean = False

        Private chkStatus As CheckBox
        Private cmbStatus As ComboBox
        Private chkDept As CheckBox
        Private cmbDept As ComboBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "Sửa Nhiều Tài Sản"
            Me.Size = New Size(350, 300) ' Increased height
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            Dim x As Integer = 30
            Dim y As Integer = 30
            Dim w As Integer = 200

            ' Status
            chkStatus = New CheckBox() With {.Text = "Cập nhật Trạng thái", .Location = New Point(x, y), .AutoSize = True}
            AddHandler chkStatus.CheckedChanged, Sub(s, e) cmbStatus.Enabled = chkStatus.Checked
            Me.Controls.Add(chkStatus)

            cmbStatus = New ComboBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .Enabled = False, .DropDownStyle = ComboBoxStyle.DropDownList}
            cmbStatus.Items.AddRange(New String() {"Hoạt động", "Bảo trì", "Hỏng", "Thanh lý"})
            cmbStatus.SelectedIndex = 0
            Me.Controls.Add(cmbStatus)

            y += 80 ' Increased spacing

            ' Department
            chkDept = New CheckBox() With {.Text = "Cập nhật Phòng ban", .Location = New Point(x, y), .AutoSize = True}
            AddHandler chkDept.CheckedChanged, Sub(s, e) cmbDept.Enabled = chkDept.Checked
            Me.Controls.Add(chkDept)

            cmbDept = New ComboBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .Enabled = False, .DropDownStyle = ComboBoxStyle.DropDownList}
            cmbDept.DisplayMember = "Name"
            cmbDept.ValueMember = "Id"
            cmbDept.DataSource = RepositoryContext.DepartmentRepository.GetAll()
            Me.Controls.Add(cmbDept)

            y += 80 ' Increased spacing

            ' Buttons
            btnSave = New Button() With {.Text = "Lưu", .Location = New Point(x, y), .Size = New Size(90, 35), .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnSave.Click, AddressOf BtnSave_Click
            Me.Controls.Add(btnSave)

            btnCancel = New Button() With {.Text = "Hủy", .Location = New Point(x + 120, y), .Size = New Size(90, 35), .BackColor = Color.Gray, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)

            Me.AcceptButton = btnSave
            Me.CancelButton = btnCancel
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If Not chkStatus.Checked AndAlso Not chkDept.Checked Then
                MessageBox.Show("Vui lòng chọn ít nhất một trường để cập nhật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ShouldUpdateStatus = chkStatus.Checked
            SelectedStatus = cmbStatus.SelectedItem.ToString()

            ShouldUpdateDepartment = chkDept.Checked
            If cmbDept.SelectedValue IsNot Nothing Then
                SelectedDepartmentId = CInt(cmbDept.SelectedValue)
            End If

            Me.DialogResult = DialogResult.OK
            Me.Close()
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
    End Class
End Namespace
