<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mutasi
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mutasi))
        TableLayoutPanel1 = New TableLayoutPanel()
        no = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label3 = New Label()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 5
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.9054432F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 83.09456F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 293F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 312F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 303F))
        TableLayoutPanel1.Controls.Add(Label3, 3, 0)
        TableLayoutPanel1.Controls.Add(Label1, 2, 0)
        TableLayoutPanel1.Controls.Add(no, 0, 0)
        TableLayoutPanel1.Controls.Add(Label2, 1, 0)
        TableLayoutPanel1.Location = New Point(52, 247)
        TableLayoutPanel1.Margin = New Padding(4, 4, 4, 4)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 48F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 52F))
        TableLayoutPanel1.Size = New Size(1258, 103)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' no
        ' 
        no.AutoSize = True
        no.Font = New Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        no.Location = New Point(4, 4)
        no.Margin = New Padding(4)
        no.Name = "no"
        no.Size = New Size(37, 24)
        no.TabIndex = 0
        no.Text = "No"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(63, 4)
        Label2.Margin = New Padding(4)
        Label2.Name = "Label2"
        Label2.Size = New Size(100, 27)
        Label2.TabIndex = 1
        Label2.Text = "Tanggal"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(353, 4)
        Label1.Margin = New Padding(4)
        Label1.Name = "Label1"
        Label1.Size = New Size(98, 27)
        Label1.TabIndex = 2
        Label1.Text = "Sumber"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(646, 4)
        Label3.Margin = New Padding(4)
        Label3.Name = "Label3"
        Label3.Size = New Size(98, 27)
        Label3.TabIndex = 3
        Label3.Text = "Catatan"
        ' 
        ' mutasi
        ' 
        AutoScaleDimensions = New SizeF(12F, 30F)
        AutoScaleMode = AutoScaleMode.Font
        AutoValidate = AutoValidate.EnablePreventFocusChange
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(1367, 917)
        Controls.Add(TableLayoutPanel1)
        Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4, 4, 4, 4)
        Name = "mutasi"
        Text = "mutasi"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents no As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
End Class
