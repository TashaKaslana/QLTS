Imports QLTS.View

Module Program
    <STAThread>
    Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        
        Dim loginForm As New QLTS.View.LoginForm()
        If loginForm.ShowDialog() = DialogResult.OK Then
            Application.Run(New MainForm())
        End If
    End Sub
End Module
