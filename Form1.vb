Public Class Form1
    Dim name As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = "alaa"
        TextBox2.Text = "Abdubari"
        TextBox3.Text = "Sahem"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        name = TextBox2.Text
        Dim a As String
        a = name.Substring(1, 3)
        TextBox4.Text = a
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        name = TextBox1.Text
        Dim m As String
        m = name.Remove(3, 1)
        TextBox4.Text = m
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        name = TextBox2.Text
        Dim r As String
        r = name.Insert(0, "alaa")
        TextBox4.Text = r
    End Sub
End Class
