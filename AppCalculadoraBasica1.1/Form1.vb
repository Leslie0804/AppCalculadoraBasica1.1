Public Class Form1
    Private calculadora As New CalculadoraSimple()
    Private valorActual As String = ""
    Private valorAnterior As Double = 0
    Private operacionActual As String = ""
    Private nuevaOperacion As Boolean = True

    Private Sub Numero_Click(sender As Object, e As EventArgs) Handles btn0.Click, btn1.Click, btn2.Click, btn3.Click, btn4.Click, btn5.Click, btn6.Click, btn7.Click, btn8.Click, btn9.Click
        Dim btn As Button = CType(sender, Button)
        
        If nuevaOperacion Then
            txtDisplay.Text = ""
            nuevaOperacion = False
        End If

        txtDisplay.Text &= btn.Text
    End Sub

    Private Sub Operacion_Click(sender As Object, e As EventArgs) Handles btnSumar.Click, btnRestar.Click, btnMultiplicar.Click, btnDividir.Click
        Dim btn As Button = CType(sender, Button)
        
        If txtDisplay.Text <> "" Then
            valorAnterior = Convert.ToDouble(txtDisplay.Text)
            operacionActual = btn.Text
            nuevaOperacion = True
        End If
    End Sub

    Private Sub btnIgual_Click(sender As Object, e As EventArgs) Handles btnIgual.Click
        If txtDisplay.Text <> "" AndAlso operacionActual <> "" Then
            Dim valorSegundo As Double = Convert.ToDouble(txtDisplay.Text)
            Dim resultado As Double = 0

            Try
                Select Case operacionActual
                    Case "+"
                        resultado = calculadora.Sumar(valorAnterior, valorSegundo)
                    Case "-"
                        resultado = calculadora.Restar(valorAnterior, valorSegundo)
                    Case "*"
                        resultado = calculadora.Multiplicar(valorAnterior, valorSegundo)
                    Case "/"
                        resultado = calculadora.Dividir(valorAnterior, valorSegundo)
                End Select

                txtDisplay.Text = resultado.ToString()
                valorAnterior = 0
                operacionActual = ""
                nuevaOperacion = True
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtDisplay.Text = ""
                nuevaOperacion = True
            End Try
        End If
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        txtDisplay.Text = ""
        valorAnterior = 0
        operacionActual = ""
        nuevaOperacion = True
    End Sub
End Class
