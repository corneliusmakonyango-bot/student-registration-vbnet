Imports Microsoft.Data.SqlClient

Public Class Form2

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True   ' hide the password
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Enter username and password")
            Return
        End If

        Try
            Using con = GetConnection()
                con.Open()
                Dim cmd As New SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", con)
                cmd.Parameters.AddWithValue("@u", txtUsername.Text)
                cmd.Parameters.AddWithValue("@p", txtPassword.Text)

                If CInt(cmd.ExecuteScalar()) > 0 Then
                    Dim students As New Form1
                    students.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Wrong username or password")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub
End Class