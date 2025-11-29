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
        Me.Mainform = New System.Windows.Forms.GroupBox()
        Me.rbntApple = New System.Windows.Forms.RadioButton()
        Me.rbtnbanana = New System.Windows.Forms.RadioButton()
        Me.rnbntorange = New System.Windows.Forms.RadioButton()
        Me.Extras = New System.Windows.Forms.GroupBox()
        Me.chkHoney = New System.Windows.Forms.CheckBox()
        Me.chkYogurt = New System.Windows.Forms.CheckBox()
        Me.cmbFlavor = New System.Windows.Forms.ComboBox()
        Me.IstSelection = New System.Windows.Forms.ListBox()
        Me.btnShowSelection = New System.Windows.Forms.Button()
        Me.btnsummary = New System.Windows.Forms.Button()
        Me.Mainform.SuspendLayout()
        Me.Extras.SuspendLayout()
        Me.SuspendLayout()
        '
        'Mainform
        '
        Me.Mainform.BackColor = System.Drawing.Color.Bisque
        Me.Mainform.Controls.Add(Me.rnbntorange)
        Me.Mainform.Controls.Add(Me.rbtnbanana)
        Me.Mainform.Controls.Add(Me.rbntApple)
        Me.Mainform.Font = New System.Drawing.Font("Palatino Linotype", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Mainform.Location = New System.Drawing.Point(29, 2)
        Me.Mainform.Name = "Mainform"
        Me.Mainform.Size = New System.Drawing.Size(305, 100)
        Me.Mainform.TabIndex = 0
        Me.Mainform.TabStop = False
        Me.Mainform.Text = "Select a fruit"
        '
        'rbntApple
        '
        Me.rbntApple.AutoSize = True
        Me.rbntApple.Font = New System.Drawing.Font("Palatino Linotype", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbntApple.Location = New System.Drawing.Point(6, 24)
        Me.rbntApple.Name = "rbntApple"
        Me.rbntApple.Size = New System.Drawing.Size(62, 22)
        Me.rbntApple.TabIndex = 1
        Me.rbntApple.TabStop = True
        Me.rbntApple.Text = "Apple"
        Me.rbntApple.UseVisualStyleBackColor = True
        '
        'rbtnbanana
        '
        Me.rbtnbanana.AutoSize = True
        Me.rbtnbanana.Location = New System.Drawing.Point(6, 49)
        Me.rbtnbanana.Name = "rbtnbanana"
        Me.rbtnbanana.Size = New System.Drawing.Size(71, 22)
        Me.rbtnbanana.TabIndex = 2
        Me.rbtnbanana.TabStop = True
        Me.rbtnbanana.Text = "Banana"
        Me.rbtnbanana.UseVisualStyleBackColor = True
        '
        'rnbntorange
        '
        Me.rnbntorange.AutoSize = True
        Me.rnbntorange.Location = New System.Drawing.Point(6, 72)
        Me.rnbntorange.Name = "rnbntorange"
        Me.rnbntorange.Size = New System.Drawing.Size(70, 22)
        Me.rnbntorange.TabIndex = 3
        Me.rnbntorange.TabStop = True
        Me.rnbntorange.Text = "Orange"
        Me.rnbntorange.UseVisualStyleBackColor = True
        '
        'Extras
        '
        Me.Extras.BackColor = System.Drawing.Color.Bisque
        Me.Extras.Controls.Add(Me.chkYogurt)
        Me.Extras.Controls.Add(Me.chkHoney)
        Me.Extras.Font = New System.Drawing.Font("Palatino Linotype", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Extras.Location = New System.Drawing.Point(25, 108)
        Me.Extras.Name = "Extras"
        Me.Extras.Size = New System.Drawing.Size(442, 93)
        Me.Extras.TabIndex = 1
        Me.Extras.TabStop = False
        Me.Extras.Text = "Extras"
        '
        'chkHoney
        '
        Me.chkHoney.AutoSize = True
        Me.chkHoney.Location = New System.Drawing.Point(6, 24)
        Me.chkHoney.Name = "chkHoney"
        Me.chkHoney.Size = New System.Drawing.Size(66, 22)
        Me.chkHoney.TabIndex = 0
        Me.chkHoney.Text = "Honey"
        Me.chkHoney.UseVisualStyleBackColor = True
        '
        'chkYogurt
        '
        Me.chkYogurt.AutoSize = True
        Me.chkYogurt.Location = New System.Drawing.Point(6, 52)
        Me.chkYogurt.Name = "chkYogurt"
        Me.chkYogurt.Size = New System.Drawing.Size(68, 22)
        Me.chkYogurt.TabIndex = 1
        Me.chkYogurt.Text = "Yogurt"
        Me.chkYogurt.UseVisualStyleBackColor = True
        '
        'cmbFlavor
        '
        Me.cmbFlavor.BackColor = System.Drawing.Color.Bisque
        Me.cmbFlavor.Font = New System.Drawing.Font("Palatino Linotype", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbFlavor.FormattingEnabled = True
        Me.cmbFlavor.Location = New System.Drawing.Point(29, 207)
        Me.cmbFlavor.Name = "cmbFlavor"
        Me.cmbFlavor.Size = New System.Drawing.Size(572, 26)
        Me.cmbFlavor.TabIndex = 2
        Me.cmbFlavor.Text = "Sweet, Sour, Mixed"
        '
        'IstSelection
        '
        Me.IstSelection.BackColor = System.Drawing.Color.Bisque
        Me.IstSelection.Font = New System.Drawing.Font("Palatino Linotype", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IstSelection.FormattingEnabled = True
        Me.IstSelection.ItemHeight = 18
        Me.IstSelection.Location = New System.Drawing.Point(29, 239)
        Me.IstSelection.Name = "IstSelection"
        Me.IstSelection.Size = New System.Drawing.Size(657, 22)
        Me.IstSelection.TabIndex = 3
        '
        'btnShowSelection
        '
        Me.btnShowSelection.BackColor = System.Drawing.Color.LightBlue
        Me.btnShowSelection.Font = New System.Drawing.Font("Palatino Linotype", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowSelection.Location = New System.Drawing.Point(29, 271)
        Me.btnShowSelection.Name = "btnShowSelection"
        Me.btnShowSelection.Size = New System.Drawing.Size(301, 22)
        Me.btnShowSelection.TabIndex = 4
        Me.btnShowSelection.Text = "Show Selection"
        Me.btnShowSelection.UseVisualStyleBackColor = False
        '
        'btnsummary
        '
        Me.btnsummary.BackColor = System.Drawing.Color.LightBlue
        Me.btnsummary.Font = New System.Drawing.Font("Palatino Linotype", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsummary.Location = New System.Drawing.Point(347, 271)
        Me.btnsummary.Name = "btnsummary"
        Me.btnsummary.Size = New System.Drawing.Size(325, 22)
        Me.btnsummary.TabIndex = 5
        Me.btnsummary.Text = "View Summary"
        Me.btnsummary.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(834, 344)
        Me.Controls.Add(Me.btnsummary)
        Me.Controls.Add(Me.btnShowSelection)
        Me.Controls.Add(Me.IstSelection)
        Me.Controls.Add(Me.cmbFlavor)
        Me.Controls.Add(Me.Extras)
        Me.Controls.Add(Me.Mainform)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.Mainform.ResumeLayout(False)
        Me.Mainform.PerformLayout()
        Me.Extras.ResumeLayout(False)
        Me.Extras.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Mainform As System.Windows.Forms.GroupBox
    Friend WithEvents rnbntorange As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnbanana As System.Windows.Forms.RadioButton
    Friend WithEvents rbntApple As System.Windows.Forms.RadioButton
    Friend WithEvents Extras As System.Windows.Forms.GroupBox
    Friend WithEvents chkYogurt As System.Windows.Forms.CheckBox
    Friend WithEvents chkHoney As System.Windows.Forms.CheckBox
    Friend WithEvents cmbFlavor As System.Windows.Forms.ComboBox
    Friend WithEvents IstSelection As System.Windows.Forms.ListBox
    Friend WithEvents btnShowSelection As System.Windows.Forms.Button
    Friend WithEvents btnsummary As System.Windows.Forms.Button

End Class
