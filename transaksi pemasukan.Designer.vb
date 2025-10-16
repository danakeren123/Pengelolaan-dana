<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class transaksi_pemasukan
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(transaksi_pemasukan))
        Button1 = New Button()
        Label1 = New Label()
        kategori = New ComboBox()
        metodepembayaran = New Button()
        catatan = New Button()
        pangan = New RadioButton()
        GroupBoxPrimer = New GroupBox()
        others1 = New TextBox()
        others = New RadioButton()
        tampattinggal = New RadioButton()
        pakaian = New RadioButton()
        GroupBox2 = New GroupBox()
        TextBox1 = New TextBox()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton3 = New RadioButton()
        RadioButton4 = New RadioButton()
        GroupBox1 = New GroupBox()
        TextBox2 = New TextBox()
        RadioButton5 = New RadioButton()
        RadioButton6 = New RadioButton()
        RadioButton7 = New RadioButton()
        RadioButton8 = New RadioButton()
        GroupBoxPrimer.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Transparent
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Location = New Point(419, 646)
        Button1.Name = "Button1"
        Button1.Size = New Size(488, 70)
        Button1.TabIndex = 0
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Tahoma", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.DarkRed
        Label1.Location = New Point(653, 158)
        Label1.Name = "Label1"
        Label1.Size = New Size(123, 39)
        Label1.TabIndex = 1
        Label1.Text = "Label1"
        ' 
        ' kategori
        ' 
        kategori.Font = New Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        kategori.FormattingEnabled = True
        kategori.Items.AddRange(New Object() {"Primer", "Sekunder", "Tersier"})
        kategori.Location = New Point(123, 274)
        kategori.Name = "kategori"
        kategori.Size = New Size(346, 37)
        kategori.TabIndex = 2
        ' 
        ' metodepembayaran
        ' 
        metodepembayaran.BackColor = Color.Transparent
        metodepembayaran.FlatAppearance.BorderSize = 0
        metodepembayaran.FlatAppearance.MouseDownBackColor = Color.Transparent
        metodepembayaran.FlatAppearance.MouseOverBackColor = Color.Transparent
        metodepembayaran.FlatStyle = FlatStyle.Flat
        metodepembayaran.Font = New Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        metodepembayaran.ForeColor = Color.DarkRed
        metodepembayaran.Location = New Point(123, 368)
        metodepembayaran.Name = "metodepembayaran"
        metodepembayaran.Size = New Size(346, 66)
        metodepembayaran.TabIndex = 3
        metodepembayaran.Text = "Metode Pembayaran"
        metodepembayaran.UseVisualStyleBackColor = False
        ' 
        ' catatan
        ' 
        catatan.BackColor = Color.Transparent
        catatan.FlatAppearance.BorderSize = 0
        catatan.FlatAppearance.MouseDownBackColor = Color.Transparent
        catatan.FlatAppearance.MouseOverBackColor = Color.Transparent
        catatan.FlatStyle = FlatStyle.Flat
        catatan.Font = New Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        catatan.ForeColor = Color.DarkRed
        catatan.Location = New Point(123, 477)
        catatan.Name = "catatan"
        catatan.Size = New Size(346, 66)
        catatan.TabIndex = 4
        catatan.Text = "Catatan"
        catatan.UseVisualStyleBackColor = False
        ' 
        ' pangan
        ' 
        pangan.AutoSize = True
        pangan.BackColor = Color.Transparent
        pangan.FlatAppearance.BorderSize = 0
        pangan.FlatAppearance.MouseDownBackColor = Color.Transparent
        pangan.FlatAppearance.MouseOverBackColor = Color.Transparent
        pangan.FlatStyle = FlatStyle.Flat
        pangan.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        pangan.ForeColor = Color.DarkRed
        pangan.Location = New Point(25, 37)
        pangan.Name = "pangan"
        pangan.Size = New Size(261, 31)
        pangan.TabIndex = 5
        pangan.TabStop = True
        pangan.Text = "Makanan dan Minuman"
        pangan.UseVisualStyleBackColor = False
        ' 
        ' GroupBoxPrimer
        ' 
        GroupBoxPrimer.BackColor = Color.Transparent
        GroupBoxPrimer.Controls.Add(others1)
        GroupBoxPrimer.Controls.Add(others)
        GroupBoxPrimer.Controls.Add(tampattinggal)
        GroupBoxPrimer.Controls.Add(pakaian)
        GroupBoxPrimer.Controls.Add(pangan)
        GroupBoxPrimer.Font = New Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBoxPrimer.Location = New Point(760, 274)
        GroupBoxPrimer.Name = "GroupBoxPrimer"
        GroupBoxPrimer.Size = New Size(343, 259)
        GroupBoxPrimer.TabIndex = 6
        GroupBoxPrimer.TabStop = False
        GroupBoxPrimer.Text = "Primer"
        ' 
        ' others1
        ' 
        others1.Location = New Point(49, 207)
        others1.Name = "others1"
        others1.Size = New Size(237, 29)
        others1.TabIndex = 9
        ' 
        ' others
        ' 
        others.AutoSize = True
        others.BackColor = Color.Transparent
        others.FlatAppearance.BorderSize = 0
        others.FlatAppearance.MouseDownBackColor = Color.Transparent
        others.FlatAppearance.MouseOverBackColor = Color.Transparent
        others.FlatStyle = FlatStyle.Flat
        others.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        others.ForeColor = Color.DarkRed
        others.Location = New Point(25, 170)
        others.Name = "others"
        others.Size = New Size(100, 31)
        others.TabIndex = 8
        others.TabStop = True
        others.Text = "Others"
        others.UseVisualStyleBackColor = False
        ' 
        ' tampattinggal
        ' 
        tampattinggal.AutoSize = True
        tampattinggal.BackColor = Color.Transparent
        tampattinggal.FlatAppearance.BorderSize = 0
        tampattinggal.FlatAppearance.MouseDownBackColor = Color.Transparent
        tampattinggal.FlatAppearance.MouseOverBackColor = Color.Transparent
        tampattinggal.FlatStyle = FlatStyle.Flat
        tampattinggal.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        tampattinggal.ForeColor = Color.DarkRed
        tampattinggal.Location = New Point(25, 125)
        tampattinggal.Name = "tampattinggal"
        tampattinggal.Size = New Size(187, 31)
        tampattinggal.TabIndex = 7
        tampattinggal.TabStop = True
        tampattinggal.Text = "Tempat Tinggal"
        tampattinggal.UseVisualStyleBackColor = False
        ' 
        ' pakaian
        ' 
        pakaian.AutoSize = True
        pakaian.BackColor = Color.Transparent
        pakaian.FlatAppearance.BorderSize = 0
        pakaian.FlatAppearance.MouseDownBackColor = Color.Transparent
        pakaian.FlatAppearance.MouseOverBackColor = Color.Transparent
        pakaian.FlatStyle = FlatStyle.Flat
        pakaian.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        pakaian.ForeColor = Color.DarkRed
        pakaian.Location = New Point(25, 80)
        pakaian.Name = "pakaian"
        pakaian.Size = New Size(111, 31)
        pakaian.TabIndex = 6
        pakaian.TabStop = True
        pakaian.Text = "Pakaian"
        pakaian.UseVisualStyleBackColor = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Transparent
        GroupBox2.Controls.Add(TextBox1)
        GroupBox2.Controls.Add(RadioButton1)
        GroupBox2.Controls.Add(RadioButton2)
        GroupBox2.Controls.Add(RadioButton3)
        GroupBox2.Controls.Add(RadioButton4)
        GroupBox2.Font = New Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.Location = New Point(491, 368)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(343, 259)
        GroupBox2.TabIndex = 10
        GroupBox2.TabStop = False
        GroupBox2.Text = "Sekunder"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(49, 207)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(237, 29)
        TextBox1.TabIndex = 9
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.BackColor = Color.Transparent
        RadioButton1.FlatAppearance.BorderSize = 0
        RadioButton1.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton1.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton1.FlatStyle = FlatStyle.Flat
        RadioButton1.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton1.ForeColor = Color.DarkRed
        RadioButton1.Location = New Point(25, 170)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(100, 31)
        RadioButton1.TabIndex = 8
        RadioButton1.TabStop = True
        RadioButton1.Text = "Others"
        RadioButton1.UseVisualStyleBackColor = False
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.BackColor = Color.Transparent
        RadioButton2.FlatAppearance.BorderSize = 0
        RadioButton2.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton2.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton2.FlatStyle = FlatStyle.Flat
        RadioButton2.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton2.ForeColor = Color.DarkRed
        RadioButton2.Location = New Point(25, 125)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(113, 31)
        RadioButton2.TabIndex = 7
        RadioButton2.TabStop = True
        RadioButton2.Text = "Tagihan"
        RadioButton2.UseVisualStyleBackColor = False
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.BackColor = Color.Transparent
        RadioButton3.FlatAppearance.BorderSize = 0
        RadioButton3.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton3.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton3.FlatStyle = FlatStyle.Flat
        RadioButton3.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton3.ForeColor = Color.DarkRed
        RadioButton3.Location = New Point(25, 80)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(156, 31)
        RadioButton3.TabIndex = 6
        RadioButton3.TabStop = True
        RadioButton3.Text = "Transportasi"
        RadioButton3.UseVisualStyleBackColor = False
        ' 
        ' RadioButton4
        ' 
        RadioButton4.AutoSize = True
        RadioButton4.BackColor = Color.Transparent
        RadioButton4.FlatAppearance.BorderSize = 0
        RadioButton4.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton4.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton4.FlatStyle = FlatStyle.Flat
        RadioButton4.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton4.ForeColor = Color.DarkRed
        RadioButton4.Location = New Point(25, 37)
        RadioButton4.Name = "RadioButton4"
        RadioButton4.Size = New Size(140, 31)
        RadioButton4.TabIndex = 5
        RadioButton4.TabStop = True
        RadioButton4.Text = "Kebugaran"
        RadioButton4.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(TextBox2)
        GroupBox1.Controls.Add(RadioButton5)
        GroupBox1.Controls.Add(RadioButton6)
        GroupBox1.Controls.Add(RadioButton7)
        GroupBox1.Controls.Add(RadioButton8)
        GroupBox1.Font = New Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(167, 498)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(343, 259)
        GroupBox1.TabIndex = 11
        GroupBox1.TabStop = False
        GroupBox1.Text = "Tersier"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(49, 207)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(237, 29)
        TextBox2.TabIndex = 9
        ' 
        ' RadioButton5
        ' 
        RadioButton5.AutoSize = True
        RadioButton5.BackColor = Color.Transparent
        RadioButton5.FlatAppearance.BorderSize = 0
        RadioButton5.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton5.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton5.FlatStyle = FlatStyle.Flat
        RadioButton5.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton5.ForeColor = Color.DarkRed
        RadioButton5.Location = New Point(25, 170)
        RadioButton5.Name = "RadioButton5"
        RadioButton5.Size = New Size(100, 31)
        RadioButton5.TabIndex = 8
        RadioButton5.TabStop = True
        RadioButton5.Text = "Others"
        RadioButton5.UseVisualStyleBackColor = False
        ' 
        ' RadioButton6
        ' 
        RadioButton6.AutoSize = True
        RadioButton6.BackColor = Color.Transparent
        RadioButton6.FlatAppearance.BorderSize = 0
        RadioButton6.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton6.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton6.FlatStyle = FlatStyle.Flat
        RadioButton6.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton6.ForeColor = Color.DarkRed
        RadioButton6.Location = New Point(25, 125)
        RadioButton6.Name = "RadioButton6"
        RadioButton6.Size = New Size(124, 31)
        RadioButton6.TabIndex = 7
        RadioButton6.TabStop = True
        RadioButton6.Text = "Shopping"
        RadioButton6.UseVisualStyleBackColor = False
        ' 
        ' RadioButton7
        ' 
        RadioButton7.AutoSize = True
        RadioButton7.BackColor = Color.Transparent
        RadioButton7.FlatAppearance.BorderSize = 0
        RadioButton7.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton7.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton7.FlatStyle = FlatStyle.Flat
        RadioButton7.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton7.ForeColor = Color.DarkRed
        RadioButton7.Location = New Point(25, 80)
        RadioButton7.Name = "RadioButton7"
        RadioButton7.Size = New Size(138, 31)
        RadioButton7.TabIndex = 6
        RadioButton7.TabStop = True
        RadioButton7.Text = "Perawatan"
        RadioButton7.UseVisualStyleBackColor = False
        ' 
        ' RadioButton8
        ' 
        RadioButton8.AutoSize = True
        RadioButton8.BackColor = Color.Transparent
        RadioButton8.FlatAppearance.BorderSize = 0
        RadioButton8.FlatAppearance.MouseDownBackColor = Color.Transparent
        RadioButton8.FlatAppearance.MouseOverBackColor = Color.Transparent
        RadioButton8.FlatStyle = FlatStyle.Flat
        RadioButton8.Font = New Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RadioButton8.ForeColor = Color.DarkRed
        RadioButton8.Location = New Point(25, 37)
        RadioButton8.Name = "RadioButton8"
        RadioButton8.Size = New Size(111, 31)
        RadioButton8.TabIndex = 5
        RadioButton8.TabStop = True
        RadioButton8.Text = "Hiburan"
        RadioButton8.UseVisualStyleBackColor = False
        ' 
        ' transaksi_pemasukan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(1365, 769)
        Controls.Add(GroupBox1)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBoxPrimer)
        Controls.Add(catatan)
        Controls.Add(metodepembayaran)
        Controls.Add(kategori)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Name = "transaksi_pemasukan"
        Text = "transaksi_pemasukan"
        GroupBoxPrimer.ResumeLayout(False)
        GroupBoxPrimer.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents kategori As ComboBox
    Friend WithEvents metodepembayaran As Button
    Friend WithEvents catatan As Button
    Friend WithEvents pangan As RadioButton
    Friend WithEvents GroupBoxPrimer As GroupBox
    Friend WithEvents pakaian As RadioButton
    Friend WithEvents tampattinggal As RadioButton
    Friend WithEvents others1 As TextBox
    Friend WithEvents others As RadioButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents RadioButton4 As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents RadioButton5 As RadioButton
    Friend WithEvents RadioButton6 As RadioButton
    Friend WithEvents RadioButton7 As RadioButton
    Friend WithEvents RadioButton8 As RadioButton
End Class
