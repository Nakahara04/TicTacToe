Public Class formGato
    Dim j1, j2, ganador, v1, v2, v3, v4, v5, v6, v7, v8, v9 As String
    Dim turno As Integer

    Private Sub SalirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalirToolStripMenuItem.Click
        If MsgBox("¿Deseas salir del juego?", 36, "Exit...") = 6 Then
            End
        End If
    End Sub

    Private Sub JugadoresToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles JugadoresToolStripMenuItem.Click
        ' Inicia un nuevo juego
        ' Reiniciamos los objetos y variables
        l1.Visible = False
        l2.Visible = False
        l3.Visible = False
        l4.Visible = False
        l5.Visible = False
        l6.Visible = False

        c1.Visible = False
        c2.Visible = False
        c3.Visible = False
        c4.Visible = False
        c5.Visible = False
        c6.Visible = False
        c7.Visible = False
        c8.Visible = False
        c9.Visible = False

        x1.Visible = False
        x2.Visible = False
        x3.Visible = False
        x4.Visible = False
        x5.Visible = False
        x6.Visible = False
        x7.Visible = False
        x8.Visible = False
        x9.Visible = False

        b1.Visible = True
        b2.Visible = True
        b3.Visible = True
        b4.Visible = True
        b5.Visible = True
        b6.Visible = True
        b7.Visible = True
        b8.Visible = True
        b9.Visible = True

        b1.Enabled = True
        b2.Enabled = True
        b3.Enabled = True
        b4.Enabled = True
        b5.Enabled = True
        b6.Enabled = True
        b7.Enabled = True
        b8.Enabled = True
        b9.Enabled = True

        v1 = ""
        v2 = ""
        v3 = ""
        v4 = ""
        v5 = ""
        v6 = ""
        v7 = ""
        v8 = ""
        v9 = ""

        ganador = ""

        turno = 1

        Do
            j1 = InputBox("Ingrese el nombre del primer jugador", "J1")
            If Len(j1) < 3 Then
                MsgBox("El nombre del jugador no puede estar vacío. Mínimo 3 letras", 16, "Invalid Input")
            Else
                Exit Do
            End If
        Loop Until (True)

        Do
            j2 = InputBox("Ingrese el nombre del primer jugador", "J2")
            If Len(j2) < 3 Then
                MsgBox("El nombre del jugador no puede estar vacío. Mínimo 3 letras", 16, "Invalid Input")
            Else
                Exit Do
            End If
        Loop Until (True)

        Label2.Text = j1
    End Sub

    Function DeshabilitarBotones()
        b1.Enabled = False
        b2.Enabled = False
        b3.Enabled = False
        b4.Enabled = False
        b5.Enabled = False
        b6.Enabled = False
        b7.Enabled = False
        b8.Enabled = False
        b9.Enabled = False
    End Function

    Sub ChecarGanador()
        ' Este procedimiento checará si alguien ganó o quedó empatado
        ' Validamos las opciones de ganar del primer jugador, osea, las X
        If v1 = "X" And v2 = "X" And v3 = "X" Then
            ganador = j1
            l1.Visible = True
            MsgBox("Ganó " & j1, 64, "Felicidades")
            DeshabilitarBotones()
            Exit Sub
        End If
        If v4 = "X" And v5 = "X" And v6 = "X" Then
            ganador = j1
            l2.Visible = True
            MsgBox("Ganó " & j1, 64, "Felicidades")
            DeshabilitarBotones()
            Exit Sub
        End If
        If v7 = "X" And v8 = "X" And v9 = "X" Then
            ganador = j1
            l3.Visible = True
            MsgBox("Ganó " & j1, 64, "Felicidades")
            DeshabilitarBotones()
            Exit Sub
        End If
        If v1 = "X" And v4 = "X" And v7 = "X" Then
            ganador = j1
            l4.Visible = True
            MsgBox("Ganó " & j1, 64, "Felicidades")
            DeshabilitarBotones()
            Exit Sub
        End If
        If v2 = "X" And v5 = "X" And v8 = "X" Then
            ganador = j1
            l5.Visible = True
            MsgBox("Ganó " & j1, 64, "Felicidades")
            DeshabilitarBotones()
            Exit Sub
        End If
        If v3 = "X" And v6 = "X" And v9 = "X" Then
            ganador = j1
            l6.Visible = True
            MsgBox("Ganó " & j1, 64, "Felicidades")
            DeshabilitarBotones()
            Exit Sub
        End If
    End Sub

    Sub CambiarTurno()
        If ganador = "" Then
            If turno = 1 Then
                turno = 2
                Label2.Text = j2
            Else
                turno = 1
                Label1.Text = j1
            End If
        End If
    End Sub

    Private Sub b1_Click(sender As Object, e As EventArgs) Handles b1.Click
        b1.Visible = False
        If turno = 1 Then
            x1.Visible = True
        Else
            c1.Visible = True
        End If
        ChecarGanador()
    End Sub
End Class
