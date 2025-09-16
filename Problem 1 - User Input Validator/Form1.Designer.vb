<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lblResult = New System.Windows.Forms.Label()
        Me.txtUserAge = New System.Windows.Forms.TextBox()
        Me.btnCheckAge = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblResult
        '
        Me.lblResult.AutoSize = True
        Me.lblResult.Location = New System.Drawing.Point(369, 218)
        Me.lblResult.Name = "lblResult"
        Me.lblResult.Size = New System.Drawing.Size(48, 16)
        Me.lblResult.TabIndex = 0
        Me.lblResult.Text = "Label1"
        '
        'txtUserAge
        '
        Me.txtUserAge.Location = New System.Drawing.Point(340, 94)
        Me.txtUserAge.Name = "txtUserAge"
        Me.txtUserAge.Size = New System.Drawing.Size(100, 22)
        Me.txtUserAge.TabIndex = 1
        Me.txtUserAge.Text = "`"
        '
        'btnCheckAge
        '
        Me.btnCheckAge.Location = New System.Drawing.Point(354, 151)
        Me.btnCheckAge.Name = "btnCheckAge"
        Me.btnCheckAge.Size = New System.Drawing.Size(75, 23)
        Me.btnCheckAge.TabIndex = 2
        Me.btnCheckAge.Text = "Button1"
        Me.btnCheckAge.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnCheckAge)
        Me.Controls.Add(Me.txtUserAge)
        Me.Controls.Add(Me.lblResult)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblResult As Label
    Friend WithEvents txtUserAge As TextBox
    Friend WithEvents btnCheckAge As Button
End Class
