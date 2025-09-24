Imports System.Data.SQLite

Public Class LoginForm
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        OpenConnection()
        Dim cmd As New SQLiteCommand("SELECT UserID FROM Users WHERE Username=@u AND Password=@p", conn)
        cmd.Parameters.AddWithValue("@u", txtUsername.Text)
        cmd.Parameters.AddWithValue("@p", txtPassword.Text)

        Dim result = cmd.ExecuteScalar()
        If result IsNot Nothing Then
            MainForm.CurrentUserID = CInt(result)
            Me.Hide()
            MainForm.Show()
        Else
            MessageBox.Show("Username atau password salah!")
        End If
        CloseConnection()
    End Sub
End Class
