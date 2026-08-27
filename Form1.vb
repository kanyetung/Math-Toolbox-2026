Public Class Form1

    ' 计算绝对值、最大值、最小值和平方根的按钮点击事件处理程序
    Private Sub btnAbs_Click(sender As Object, e As EventArgs) Handles btnAbs.Click
        ' 计算A的绝对值
        Dim valueA As Double = CDbl(txtValueA.Text)
        Dim result As Double = Math.Abs(valueA)
        lblResult.Text = "A的绝对值: " & result.ToString()
    End Sub

    Private Sub btnMaxMin_Click(sender As Object, e As EventArgs) Handles btnMaxMin.Click
        ' 计算A和B的较大值和较小值
        Dim valueA As Double = CDbl(txtValueA.Text)
        Dim valueB As Double = CDbl(txtValueB.Text)

        Dim highest As Double = Math.Max(valueA, valueB)
        Dim lowest As Double = Math.Min(valueA, valueB)

        lblResult.Text =
            "较大值: " & highest.ToString("N2") & Environment.NewLine &
            "较小值: " & lowest.ToString("N2")
    End Sub

    Private Sub btnSqrt_Click(sender As Object, e As EventArgs) Handles btnSqrt.Click
        ' 计算A的平方根
        Dim valueA As Double = CDbl(txtValueA.Text)
        Dim result As Double = Math.Sqrt(valueA)

        If valueA < 0 Then
            lblResult.Text = "A不能为负数，无法计算平方根。"
        Else
            lblResult.Text = "A的平方根: " & result.ToString("N2")
        End If
    End Sub

    Private Sub btnPower_Click(sender As Object, e As EventArgs) Handles btnPower.Click
        ' 计算A的B次方
        Dim valueA As Double = CDbl(txtValueA.Text)
        Dim valueB As Double = CDbl(txtValueB.Text)

        Dim result As Double = Math.Pow(valueA, valueB)

        lblResult.Text = "A的B次方: " & result.ToString("N4")
    End Sub

    Private Sub btnRound_Click(sender As Object, e As EventArgs) Handles btnRound.Click
        ' 计算A的四舍五入值
        Dim valueA As Double = CDbl(txtValueA.Text)
        Dim roundedValue As Double = Math.Round(valueA)

        lblResult.Text =
            "原数值： " & valueA.ToString("N4") & Environment.NewLine &
            "四舍五入值： " & roundedValue.ToString("N2") & Environment.NewLine &
            "Floor值： " & Math.Floor(valueA).ToString("N2") & Environment.NewLine &
            "Ceiling值： " & Math.Ceiling(valueA).ToString("N2") & Environment.NewLine &
            "Truncate值： " & Math.Truncate(valueA).ToString("N2")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' 清除输入和输出
        txtValueA.Clear()
        txtValueB.Clear()
        lblResult.Text = ""
        txtValueA.Focus()
    End Sub
End Class

