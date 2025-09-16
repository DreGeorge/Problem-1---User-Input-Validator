
Public Class Form1

    Private Sub btnCheckAge_Click(sender As Object, e As EventArgs) Handles btnCheckAge.Click
        Dim age As Integer

        Try

            age = Integer.Parse(txtUserAge.Text)

            If age < 0 Then
                lblResult.Text = "Age cannot be negative."
            Else
                lblResult.Text = "Your age is: " & age
            End If

        Catch ex As FormatException

            lblResult.Text = "Invalid input. Please enter a number."
        End Try
    End Sub

End Class
