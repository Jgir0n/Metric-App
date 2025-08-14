<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MetricAppForm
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
        Me.MilesLabel = New System.Windows.Forms.Label()
        Me.KilometersLabel = New System.Windows.Forms.Label()
        Me.MilesTextBox = New System.Windows.Forms.TextBox()
        Me.KilometersTextBox = New System.Windows.Forms.TextBox()
        Me.EqualButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'MilesLabel
        '
        Me.MilesLabel.AutoSize = True
        Me.MilesLabel.Location = New System.Drawing.Point(25, 83)
        Me.MilesLabel.Name = "MilesLabel"
        Me.MilesLabel.Size = New System.Drawing.Size(37, 13)
        Me.MilesLabel.TabIndex = 0
        Me.MilesLabel.Text = "Mile(s)"
        '
        'KilometersLabel
        '
        Me.KilometersLabel.AutoSize = True
        Me.KilometersLabel.Location = New System.Drawing.Point(25, 181)
        Me.KilometersLabel.Name = "KilometersLabel"
        Me.KilometersLabel.Size = New System.Drawing.Size(61, 13)
        Me.KilometersLabel.TabIndex = 1
        Me.KilometersLabel.Text = "Kilometer(s)"
        '
        'MilesTextBox
        '
        Me.MilesTextBox.Location = New System.Drawing.Point(158, 76)
        Me.MilesTextBox.Name = "MilesTextBox"
        Me.MilesTextBox.Size = New System.Drawing.Size(100, 20)
        Me.MilesTextBox.TabIndex = 2
        '
        'KilometersTextBox
        '
        Me.KilometersTextBox.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.KilometersTextBox.Location = New System.Drawing.Point(168, 178)
        Me.KilometersTextBox.Name = "KilometersTextBox"
        Me.KilometersTextBox.Size = New System.Drawing.Size(100, 20)
        Me.KilometersTextBox.TabIndex = 3
        '
        'EqualButton
        '
        Me.EqualButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.EqualButton.Location = New System.Drawing.Point(132, 257)
        Me.EqualButton.Name = "EqualButton"
        Me.EqualButton.Size = New System.Drawing.Size(75, 23)
        Me.EqualButton.TabIndex = 4
        Me.EqualButton.Text = "Equals"
        Me.EqualButton.UseVisualStyleBackColor = False
        '
        'MetricAppForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(343, 337)
        Me.Controls.Add(Me.EqualButton)
        Me.Controls.Add(Me.KilometersTextBox)
        Me.Controls.Add(Me.MilesTextBox)
        Me.Controls.Add(Me.KilometersLabel)
        Me.Controls.Add(Me.MilesLabel)
        Me.Name = "MetricAppForm"
        Me.Text = "Miles to Kilometers Coverter - Jhonatan Giron("
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MilesLabel As Label
    Friend WithEvents KilometersLabel As Label
    Friend WithEvents MilesTextBox As TextBox
    Friend WithEvents KilometersTextBox As TextBox
    Friend WithEvents EqualButton As Button
End Class
