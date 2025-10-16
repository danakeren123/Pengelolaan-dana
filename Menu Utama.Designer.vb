<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Menu_Utama
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Menu_Utama))
        dompet1 = New Button()
        transaksi1 = New Button()
        mutasi1 = New Button()
        akun1 = New Button()
        LinkLabel1 = New LinkLabel()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' dompet1
        ' 
        dompet1.BackColor = Color.Transparent
        dompet1.FlatAppearance.BorderSize = 0
        dompet1.FlatAppearance.MouseDownBackColor = Color.Transparent
        dompet1.FlatAppearance.MouseOverBackColor = Color.Transparent
        dompet1.FlatStyle = FlatStyle.Flat
        dompet1.Location = New Point(261, 476)
        dompet1.Name = "dompet1"
        dompet1.Size = New Size(400, 73)
        dompet1.TabIndex = 0
        dompet1.UseVisualStyleBackColor = False
        ' 
        ' transaksi1
        ' 
        transaksi1.BackColor = Color.Transparent
        transaksi1.FlatAppearance.BorderSize = 0
        transaksi1.FlatStyle = FlatStyle.Flat
        transaksi1.Location = New Point(261, 572)
        transaksi1.Name = "transaksi1"
        transaksi1.Size = New Size(400, 73)
        transaksi1.TabIndex = 1
        transaksi1.UseVisualStyleBackColor = False
        ' 
        ' mutasi1
        ' 
        mutasi1.BackColor = Color.Transparent
        mutasi1.FlatAppearance.BorderSize = 0
        mutasi1.FlatStyle = FlatStyle.Flat
        mutasi1.Location = New Point(704, 476)
        mutasi1.Name = "mutasi1"
        mutasi1.Size = New Size(400, 73)
        mutasi1.TabIndex = 2
        mutasi1.UseVisualStyleBackColor = False
        ' 
        ' akun1
        ' 
        akun1.BackColor = Color.Transparent
        akun1.FlatAppearance.BorderSize = 0
        akun1.FlatStyle = FlatStyle.Flat
        akun1.Location = New Point(704, 572)
        akun1.Name = "akun1"
        akun1.Size = New Size(400, 73)
        akun1.TabIndex = 3
        akun1.UseVisualStyleBackColor = False
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.Location = New Point(535, 324)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(0, 25)
        LinkLabel1.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0)
        Label1.ForeColor = Color.DarkRed
        Label1.Location = New Point(402, 324)
        Label1.Name = "Label1"
        Label1.Size = New Size(438, 45)
        Label1.TabIndex = 5
        Label1.Text = "Label1vvvvvvvvvvvvvvv"
        ' 
        ' Menu_Utama
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(1366, 766)
        Controls.Add(Label1)
        Controls.Add(LinkLabel1)
        Controls.Add(akun1)
        Controls.Add(mutasi1)
        Controls.Add(transaksi1)
        Controls.Add(dompet1)
        Name = "Menu_Utama"
        Text = "Menu_Utama"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dompet1 As Button
    Friend WithEvents transaksi1 As Button
    Friend WithEvents mutasi1 As Button
    Friend WithEvents akun1 As Button
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents Label1 As Label
End Class
