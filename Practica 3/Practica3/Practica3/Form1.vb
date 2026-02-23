Public Class Form1
    Private Sub Calcular_Click(sender As Object, e As EventArgs) Handles Calcular.Click
        Dim mat1, mat2, mat3, mat4, mat5 As Double
        Dim Promedio As Double

        mat1 = Val(Materia1.Text)
        mat2 = Val(Materia2.Text)
        mat3 = Val(Materia3.Text)
        mat4 = Val(Materia4.Text)
        mat5 = Val(Materia5.Text)

        Promedio = (mat1 + mat2 + mat3 + mat4 + mat5) / 5

        Resultado.Text = Promedio.ToString()
    End Sub
End Class
