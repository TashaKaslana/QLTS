Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class DepartmentDialog
        Inherits Form

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property Department As Department

        Private lblName As Label
        Private txtName As TextBox
        Private lblDesc As Label
        Private txtDesc As TextBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New(Optional department As Department = Nothing)
            Me.Department = department
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = If(Department Is Nothing, "Add Department", "Edit Department")
            Me.Size = New Size(400, 250)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            Dim x As Integer = 30
            Dim y As Integer = 30
            Dim w As Integer = 320

            lblName = New Label() With {.Text = "Department Name:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblName)
            txtName = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtName)

            y += 60
            lblDesc = New Label() With {.Text = "Description:", .Location = New Point(x, y), .AutoSize = True}
            Me.Controls.Add(lblDesc)
            txtDesc = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25)}
            Me.Controls.Add(txtDesc)

            y += 60
            btnSave = New Button() With {.Text = "Save", .Location = New Point(x + 60, y), .Size = New Size(90, 35), .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnSave.Click, AddressOf BtnSave_Click
            Me.Controls.Add(btnSave)

            btnCancel = New Button() With {.Text = "Cancel", .Location = New Point(x + 160, y), .Size = New Size(90, 35), .BackColor = Color.Gray, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)

            Me.AcceptButton = btnSave
            Me.CancelButton = btnCancel
        End Sub

        Private Sub LoadData()
            If Department IsNot Nothing Then
                txtName.Text = Department.Name
                txtDesc.Text = Department.Description
            End If
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If String.IsNullOrWhiteSpace(txtName.Text) Then
                MessageBox.Show("Department Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If Department Is Nothing Then
                ' Add New
                Dim newId = If(MockRepository.Departments.Count > 0, MockRepository.Departments.Max(Function(d) d.Id) + 1, 1)
                Department = New Department() With {
                    .Id = newId,
                    .Name = txtName.Text,
                    .Description = txtDesc.Text
                }
                MockRepository.Departments.Add(Department)
            Else
                ' Edit
                Department.Name = txtName.Text
                Department.Description = txtDesc.Text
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
