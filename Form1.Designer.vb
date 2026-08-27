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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtValueA = New TextBox()
        txtValueB = New TextBox()
        btnAbs = New Button()
        btnMaxMin = New Button()
        btnSqrt = New Button()
        btnPower = New Button()
        lblResult = New Label()
        btnRound = New Button()
        btnClear = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(28, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(70, 25)
        Label1.TabIndex = 0
        Label1.Text = "数值A："
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(28, 103)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 25)
        Label2.TabIndex = 1
        Label2.Text = "数值B："
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(28, 166)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 25)
        Label3.TabIndex = 2
        Label3.Text = "操作："
        ' 
        ' txtValueA
        ' 
        txtValueA.Location = New Point(148, 36)
        txtValueA.Name = "txtValueA"
        txtValueA.Size = New Size(497, 31)
        txtValueA.TabIndex = 3
        ' 
        ' txtValueB
        ' 
        txtValueB.Location = New Point(148, 103)
        txtValueB.Name = "txtValueB"
        txtValueB.Size = New Size(497, 31)
        txtValueB.TabIndex = 4
        ' 
        ' btnAbs
        ' 
        btnAbs.Location = New Point(148, 166)
        btnAbs.Name = "btnAbs"
        btnAbs.Size = New Size(83, 34)
        btnAbs.TabIndex = 5
        btnAbs.Text = "绝对值"
        btnAbs.UseVisualStyleBackColor = True
        ' 
        ' btnMaxMin
        ' 
        btnMaxMin.Location = New Point(237, 166)
        btnMaxMin.Name = "btnMaxMin"
        btnMaxMin.Size = New Size(101, 34)
        btnMaxMin.TabIndex = 6
        btnMaxMin.Text = "最大/最小"
        btnMaxMin.UseVisualStyleBackColor = True
        ' 
        ' btnSqrt
        ' 
        btnSqrt.Location = New Point(344, 166)
        btnSqrt.Name = "btnSqrt"
        btnSqrt.Size = New Size(79, 34)
        btnSqrt.TabIndex = 7
        btnSqrt.Text = "平方根"
        btnSqrt.UseVisualStyleBackColor = True
        ' 
        ' btnPower
        ' 
        btnPower.Location = New Point(429, 166)
        btnPower.Name = "btnPower"
        btnPower.Size = New Size(98, 34)
        btnPower.TabIndex = 8
        btnPower.Text = "A的B次方"
        btnPower.UseVisualStyleBackColor = True
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Location = New Point(63, 226)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(0, 25)
        lblResult.TabIndex = 9
        ' 
        ' btnRound
        ' 
        btnRound.Location = New Point(533, 166)
        btnRound.Name = "btnRound"
        btnRound.Size = New Size(112, 34)
        btnRound.TabIndex = 10
        btnRound.Text = "四舍五入"
        btnRound.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(676, 36)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(112, 163)
        btnClear.TabIndex = 11
        btnClear.Text = "清除"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnClear)
        Controls.Add(btnRound)
        Controls.Add(lblResult)
        Controls.Add(btnPower)
        Controls.Add(btnSqrt)
        Controls.Add(btnMaxMin)
        Controls.Add(btnAbs)
        Controls.Add(txtValueB)
        Controls.Add(txtValueA)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Math Toolbox 2026"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtValueA As TextBox
    Friend WithEvents txtValueB As TextBox
    Friend WithEvents btnAbs As Button
    Friend WithEvents btnMaxMin As Button
    Friend WithEvents btnSqrt As Button
    Friend WithEvents btnPower As Button
    Friend WithEvents lblResult As Label
    Friend WithEvents btnRound As Button
    Friend WithEvents btnClear As Button

End Class
