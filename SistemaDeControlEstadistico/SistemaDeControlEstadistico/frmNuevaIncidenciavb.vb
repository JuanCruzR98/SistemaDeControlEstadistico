Public Class frmNuevaIncidenciavb
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Aqui se utiliza la clase de Insidencias
        Dim objeto As Incidencias = New Incidencias()
        objeto.codigo = TextBox1.Text
        objeto.descripcion = TextBox2.Text
        objeto.maquinaafectada = TextBox3.Text
        objeto.fechaocurrencia = DateTimePicker1.Value

        MessageBox.Show("Guardado")
        Globales.ListaIncidencias.Add(objeto)
        Me.DialogResult = DialogResult.OK

        Me.Close()
    End Sub
End Class