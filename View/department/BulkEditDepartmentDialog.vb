Imports QLTS.Model
Imports QLTS.Repository

Namespace View
    Public Class BulkEditDepartmentDialog
        Inherits Form

        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property SelectedDescription As String
        <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
        Public Property ShouldUpdateDescription As Boolean = False

        Private chkDesc As CheckBox
        Private txtDesc As TextBox
        Private btnSave As Button
        Private btnCancel As Button

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.Text = "Bulk Edit Departments"
            Me.Size = New Size(350, 200)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            Dim x As Integer = 30
            Dim y As Integer = 30
            Dim w As Integer = 200

            ' Description
            chkDesc = New CheckBox() With {.Text = "Update Description", .Location = New Point(x, y), .AutoSize = True}
            AddHandler chkDesc.CheckedChanged, Sub(s, e) txtDesc.Enabled = chkDesc.Checked
            Me.Controls.Add(chkDesc)

            txtDesc = New TextBox() With {.Location = New Point(x, y + 25), .Size = New Size(w, 25), .Enabled = False}
            Me.Controls.Add(txtDesc)

            y += 70

            ' Buttons
            btnSave = New Button() With {.Text = "Save", .Location = New Point(x, y), .Size = New Size(90, 35), .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnSave.Click, AddressOf BtnSave_Click
            Me.Controls.Add(btnSave)

            btnCancel = New Button() With {.Text = "Cancel", .Location = New Point(x + 110, y), .Size = New Size(90, 35), .BackColor = Color.Gray, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            AddHandler btnCancel.Click, AddressOf BtnCancel_Click
            Me.Controls.Add(btnCancel)

            Me.AcceptButton = btnSave
            Me.CancelButton = btnCancel
        End Sub

        Private Sub BtnSave_Click(sender As Object, e As EventArgs)
            If Not chkDesc.Checked Then
                MessageBox.Show("Please select at least one field to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ShouldUpdateDescription = chkDesc.Checked
            SelectedDescription = txtDesc.Text

            Me.DialogResult = DialogResult.OK
            Me.Close()
        End Sub

        Private Sub BtnCancel_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
    End Class
End Namespace
