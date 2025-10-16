Public Class Form1
    Private Sub username_TextChanged(sender As Object, e As EventArgs) Handles username1.TextChanged

    End Sub

    Private Sub login_Click(sender As Object, e As EventArgs) Handles login.Click
        Dim Username As String = username1.Text
        Dim Password As String = password1.Text
        If Username = "Admin" Then
            If Password = "123" Then
                'MsgBox("Login sebagai Admin")
                Menu_Utama.Show()
                Me.Hide()
            Else MsgBox("Password salah")
            End If
        Else MsgBox("Username salah")
        End If
    End Sub

    Private Sub signup_Click(sender As Object, e As EventArgs) Handles signup1.Click
        signup.Show()
        Me.Hide()
    End Sub
End Class
