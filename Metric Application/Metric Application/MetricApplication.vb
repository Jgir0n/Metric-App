Public Class MetricAppForm

    Private Sub EqualButton_Click(sender As Object, e As EventArgs) Handles EqualButton.Click
        KilometersTextBox.Text = MilesTextBox.Text * 1.61
    End Sub
End Class
