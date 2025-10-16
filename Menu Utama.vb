Public Class Menu_Utama
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub dompet1_Click(sender As Object, e As EventArgs) Handles dompet1.Click
        dompet.Show()
        Me.Hide()
    End Sub

    Private Sub mutasi1_Click(sender As Object, e As EventArgs) Handles mutasi1.Click
        mutasi.Show()
        Me.Hide()
    End Sub

    Private Sub Menu_Utama_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub transaksi1_Click(sender As Object, e As EventArgs) Handles transaksi1.Click
        transaksi.Show()
        Me.Hide()
    End Sub
End Class