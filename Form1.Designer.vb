<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        login = New Button()
        signup1 = New Button()
        username1 = New TextBox()
        password1 = New TextBox()
        SuspendLayout()
        ' 
        ' login
        ' 
        login.BackColor = Color.Transparent
        login.FlatAppearance.BorderSize = 0
        login.FlatAppearance.MouseDownBackColor = Color.Transparent
        login.FlatAppearance.MouseOverBackColor = Color.Transparent
        login.FlatStyle = FlatStyle.Flat
        login.Location = New Point(547, 481)
        login.Name = "login"
        login.Size = New Size(271, 67)
        login.TabIndex = 2
        login.UseVisualStyleBackColor = False
        ' 
        ' signup1
        ' 
        signup1.BackColor = Color.Transparent
        signup1.FlatAppearance.BorderSize = 0
        signup1.FlatAppearance.MouseDownBackColor = Color.Transparent
        signup1.FlatAppearance.MouseOverBackColor = Color.Transparent
        signup1.FlatStyle = FlatStyle.Flat
        signup1.Location = New Point(547, 619)
        signup1.Name = "signup1"
        signup1.Size = New Size(271, 67)
        signup1.TabIndex = 3
        signup1.UseVisualStyleBackColor = False
        ' 
        ' username1
        ' 
        username1.BorderStyle = BorderStyle.None
        username1.Location = New Point(382, 279)
        username1.Name = "username1"
        username1.Size = New Size(593, 24)
        username1.TabIndex = 4
        ' 
        ' password1
        ' 
        password1.BorderStyle = BorderStyle.None
        password1.Location = New Point(382, 412)
        password1.Name = "password1"
        password1.Size = New Size(593, 24)
        password1.TabIndex = 5
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(1356, 764)
        Controls.Add(password1)
        Controls.Add(username1)
        Controls.Add(signup1)
        Controls.Add(login)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Button1 As Button
    Friend WithEvents login As Button
    Friend WithEvents signup1 As Button
    Friend WithEvents username1 As TextBox
    Friend WithEvents password1 As TextBox

End Class
