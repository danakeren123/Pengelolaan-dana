Imports System.Net

Public Class signup
    Private Sub username_TextChanged(sender As Object, e As EventArgs) Handles username1.TextChanged

    End Sub

    Private Sub createacc_Click(sender As Object, e As EventArgs) Handles createacc.Click
        Dim Email As String = email1.Text
        Dim Username As String = username1.Text
        Dim Password As String = password1.Text
        Dim ConfirmPass As String = confirmpass1.Text
        If Email = "" Then
            MsgBox("Email tidak boleh kosong")
        ElseIf Username = "" Then
            MsgBox("Username tidak boleh kosong")
        ElseIf Password = "" Then
            MsgBox("Password tidak boleh kosong")
        ElseIf ConfirmPass = "" Then
            MsgBox("Password tidak boleh kosong")
        Else
            'MsgBox("Pendaftaran Berhasil!")
            Form1.Show()
            Me.Hide()
        End If
    End Sub
End Class