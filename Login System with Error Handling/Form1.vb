Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim username As String = txtUsername.Text
            Dim password As String = txtPassword.Text

            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
                Throw New ApplicationException("Username and password cannot be empty.")
            End If

            lblMessage.Text = "Login successful! Welcome, " & username
        Catch ex As ApplicationException
            lblMessage.Text = "Error: " & ex.Message
        End Try
    End Sub
End Class