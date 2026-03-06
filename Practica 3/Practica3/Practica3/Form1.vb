Public Class Form1
    Private Sub Calcular_Click(sender As Object, e As EventArgs) Handles Calcular.Click
        Dim m1, m2, m3, m4, m5, m6, m7 As Double
        Dim m8, m9, m10, m11, m12, m13 As Double
        Dim Promedio As Double

        m1 = Val(Materia1.Text)
        m2 = Val(Materia2.Text)
        m3 = Val(Materia3.Text)
        m4 = Val(Materia4.Text)
        m5 = Val(Materia5.Text)
        m6 = Val(Materia6.Text)
        m7 = Val(Materia7.Text)
        m8 = Val(Materia8.Text)
        m9 = Val(Materia9.Text)
        m10 = Val(Materia10.Text)
        m11 = Val(Materia11.Text)
        m12 = Val(Materia12.Text)
        m13 = Val(Materia13.Text)

        Promedio = (m1 + m2 + m3 + m4 + m5 + m6 + m7 + m8 + m9 + m10 + m11 + m12 + m13) / 13

        Dim Redondeo As Double = Math.Round(Promedio, 2)

        Resultado.Text = Redondeo.ToString()

        If Redondeo = 10 Then
            Label17.BackColor = Color.SeaGreen
            Label17.ForeColor = Color.White
            Label17.Text = "Excelencia Academica"
        ElseIf Redondeo >= 6 Then
            Label17.BackColor = Color.LimeGreen
            Label17.ForeColor = Color.White
            Label17.Text = "Aprobado"
        Else
            Label17.BackColor = Color.Crimson
            Label17.ForeColor = Color.White
            Label17.Text = "Reprobado"
        End If
    End Sub
End Class
