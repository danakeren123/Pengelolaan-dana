<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class signup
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(signup))
        createacc = New Button()
        email1 = New TextBox()
        username1 = New TextBox()
        password1 = New TextBox()
        confirmpass1 = New TextBox()
        SuspendLayout()
        ' 
        ' createacc
        ' 
        createacc.BackColor = Color.Transparent
        createacc.FlatAppearance.BorderSize = 0
        createacc.FlatAppearance.MouseDownBackColor = Color.Transparent
        createacc.FlatAppearance.MouseOverBackColor = Color.Transparent
        createacc.FlatStyle = FlatStyle.Flat
        createacc.Location = New Point(439, 620)
        createacc.Name = "createacc"
        createacc.Size = New Size(493, 71)
        createacc.TabIndex = 0
        createacc.UseVisualStyleBackColor = False
        ' 
        ' email1
        ' 
        email1.BorderStyle = BorderStyle.None
        email1.Location = New Point(390, 236)
        email1.Name = "email1"
        email1.Size = New Size(587, 24)
        email1.TabIndex = 1
        ' 
        ' username1
        ' 
        username1.BorderStyle = BorderStyle.None
        username1.Location = New Point(390, 348)
        username1.Name = "username1"
        username1.Size = New Size(587, 24)
        username1.TabIndex = 2
        ' 
        ' password1
        ' 
        password1.BorderStyle = BorderStyle.None
        password1.Location = New Point(390, 448)
        password1.Name = "password1"
        password1.Size = New Size(587, 24)
        password1.TabIndex = 3
        ' 
        ' confirmpass1
        ' 
        confirmpass1.BorderStyle = BorderStyle.None
        confirmpass1.Location = New Point(390, 555)
        confirmpass1.Name = "confirmpass1"
        confirmpass1.Size = New Size(587, 24)
        confirmpass1.TabIndex = 4
        ' 
        ' signup
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(1365, 768)
        Controls.Add(confirmpass1)
        Controls.Add(password1)
        Controls.Add(username1)
        Controls.Add(email1)
        Controls.Add(createacc)
        Name = "signup"
        Text = "signup"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents createacc As Button
    Friend WithEvents email1 As TextBox
    Friend WithEvents username1 As TextBox
    Friend WithEvents password1 As TextBox
    Friend WithEvents confirmpass1 As TextBox
End Class
