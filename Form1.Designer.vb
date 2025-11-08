<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btncommander = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RadioButton3 = New System.Windows.Forms.RadioButton()
        Me.burger = New System.Windows.Forms.RadioButton()
        Me.pizza = New System.Windows.Forms.RadioButton()
        Me.grpsupplément = New System.Windows.Forms.GroupBox()
        Me.CheckBox3 = New System.Windows.Forms.CheckBox()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.fromage = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.listboisson = New System.Windows.Forms.ListBox()
        Me.LblAfficher = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.grpsupplément.SuspendLayout()
        Me.SuspendLayout()
        '
        'btncommander
        '
        Me.btncommander.BackColor = System.Drawing.Color.Blue
        Me.btncommander.Location = New System.Drawing.Point(197, 245)
        Me.btncommander.Name = "btncommander"
        Me.btncommander.Size = New System.Drawing.Size(120, 47)
        Me.btncommander.TabIndex = 0
        Me.btncommander.Text = "btncommander"
        Me.btncommander.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Blue
        Me.Button2.Location = New System.Drawing.Point(380, 245)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(118, 47)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "annuler"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.GroupBox1.Controls.Add(Me.RadioButton3)
        Me.GroupBox1.Controls.Add(Me.burger)
        Me.GroupBox1.Controls.Add(Me.pizza)
        Me.GroupBox1.Location = New System.Drawing.Point(30, 23)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(188, 149)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "choix de plat"
        '
        'RadioButton3
        '
        Me.RadioButton3.AutoSize = True
        Me.RadioButton3.Location = New System.Drawing.Point(9, 115)
        Me.RadioButton3.Name = "RadioButton3"
        Me.RadioButton3.Size = New System.Drawing.Size(56, 17)
        Me.RadioButton3.TabIndex = 5
        Me.RadioButton3.TabStop = True
        Me.RadioButton3.Text = "pàtes"
        Me.RadioButton3.UseVisualStyleBackColor = True
        '
        'burger
        '
        Me.burger.AutoSize = True
        Me.burger.Location = New System.Drawing.Point(7, 78)
        Me.burger.Name = "burger"
        Me.burger.Size = New System.Drawing.Size(61, 17)
        Me.burger.TabIndex = 4
        Me.burger.TabStop = True
        Me.burger.Text = "burger"
        Me.burger.UseVisualStyleBackColor = True
        '
        'pizza
        '
        Me.pizza.AutoSize = True
        Me.pizza.Location = New System.Drawing.Point(7, 37)
        Me.pizza.Name = "pizza"
        Me.pizza.Size = New System.Drawing.Size(54, 17)
        Me.pizza.TabIndex = 3
        Me.pizza.TabStop = True
        Me.pizza.Text = "pizza"
        Me.pizza.UseVisualStyleBackColor = True
        '
        'grpsupplément
        '
        Me.grpsupplément.BackColor = System.Drawing.SystemColors.WindowFrame
        Me.grpsupplément.Controls.Add(Me.CheckBox3)
        Me.grpsupplément.Controls.Add(Me.CheckBox2)
        Me.grpsupplément.Controls.Add(Me.fromage)
        Me.grpsupplément.Location = New System.Drawing.Point(254, 23)
        Me.grpsupplément.Name = "grpsupplément"
        Me.grpsupplément.Size = New System.Drawing.Size(213, 149)
        Me.grpsupplément.TabIndex = 3
        Me.grpsupplément.TabStop = False
        Me.grpsupplément.Text = "supplément"
        '
        'CheckBox3
        '
        Me.CheckBox3.AutoSize = True
        Me.CheckBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox3.Location = New System.Drawing.Point(9, 114)
        Me.CheckBox3.Name = "CheckBox3"
        Me.CheckBox3.Size = New System.Drawing.Size(83, 22)
        Me.CheckBox3.TabIndex = 2
        Me.CheckBox3.Text = "dessert"
        Me.CheckBox3.UseVisualStyleBackColor = True
        '
        'CheckBox2
        '
        Me.CheckBox2.AutoSize = True
        Me.CheckBox2.Location = New System.Drawing.Point(9, 78)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(54, 17)
        Me.CheckBox2.TabIndex = 1
        Me.CheckBox2.Text = "frites"
        Me.CheckBox2.UseVisualStyleBackColor = True
        '
        'fromage
        '
        Me.fromage.AutoSize = True
        Me.fromage.Location = New System.Drawing.Point(9, 37)
        Me.fromage.Name = "fromage"
        Me.fromage.Size = New System.Drawing.Size(71, 17)
        Me.fromage.TabIndex = 0
        Me.fromage.Text = "fromage"
        Me.fromage.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(527, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "boisson"
        '
        'listboisson
        '
        Me.listboisson.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.listboisson.FormattingEnabled = True
        Me.listboisson.Location = New System.Drawing.Point(624, 61)
        Me.listboisson.Name = "listboisson"
        Me.listboisson.Size = New System.Drawing.Size(200, 134)
        Me.listboisson.TabIndex = 5
        '
        'LblAfficher
        '
        Me.LblAfficher.AutoSize = True
        Me.LblAfficher.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.LblAfficher.Location = New System.Drawing.Point(530, 212)
        Me.LblAfficher.Name = "LblAfficher"
        Me.LblAfficher.Size = New System.Drawing.Size(47, 13)
        Me.LblAfficher.TabIndex = 7
        Me.LblAfficher.Text = "facture"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(933, 450)
        Me.Controls.Add(Me.LblAfficher)
        Me.Controls.Add(Me.listboisson)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.grpsupplément)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btncommander)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grpsupplément.ResumeLayout(False)
        Me.grpsupplément.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btncommander As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents burger As RadioButton
    Friend WithEvents pizza As RadioButton
    Friend WithEvents grpsupplément As GroupBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents fromage As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents listboisson As ListBox
    Friend WithEvents LblAfficher As Label
End Class
