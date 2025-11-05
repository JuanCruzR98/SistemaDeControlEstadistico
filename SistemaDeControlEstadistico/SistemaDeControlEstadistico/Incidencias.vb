Public Class Incidencias
    'Propiedades
    Public Property codigo As String
    Public Property descripcion As String
    Public Property fechaocurrencia As Date
    Public Property maquinaafectada As String

    'Metodos
    Public Function MostrarDatos()
        Return "Codigo = " + codigo + "\n Descripcion = " + descripcion + "\n Maquina Afectada = " + maquinaafectada + "\n Fecha de Ocuerrencia = " + fechaocurrencia
    End Function

End Class
