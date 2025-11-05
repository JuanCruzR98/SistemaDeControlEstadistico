
Imports PdfSharp.Drawing
Imports PdfSharp.Fonts
Imports PdfSharp.Pdf
Imports System.IO
Imports System.Windows.Forms.DataVisualization.Charting


' Resolver fuentes para .NET 6+ / MigraDoc
Public Class Form1
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frmNIncidencia As frmNuevaIncidenciavb = New frmNuevaIncidenciavb()
        If (frmNIncidencia.ShowDialog() = DialogResult.OK) Then
            MessageBox.Show("Incidencia Registrada", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarDatos()
        Else
            MessageBox.Show("Error al registrar incidencia", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        CargarDatos()
    End Sub

    Private Sub btnReportes_Click(sender As Object, e As EventArgs) Handles btnReportes.Click
        GlobalFontSettings.FontResolver = New MyFontResolver()
        Dim doc As New PdfDocument()
        Dim page = doc.AddPage()
        Dim gfx = XGraphics.FromPdfPage(page)

        Dim font = New XFont("Heveltica", 14, XFontStyleEx.Regular)
        gfx.DrawString("Hola mundo PDF con PDFsharp!", font, XBrushes.Black, 50, 100)

        doc.Save("output.pdf")
    End Sub

    Private Sub CargarDatos()
        DataGridView1.DataSource = Nothing
        DataGridView1.DataSource = Globales.ListaIncidencias
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MessageBox.Show("changed")
    End Sub


End Class


Public Class MyFontResolver
    Implements IFontResolver

    Private arialBytes As Byte()

    Public Sub New()
        ' Cargar TTF desde Windows
        arialBytes = File.ReadAllBytes("C:\Windows\Fonts\arial.ttf")
    End Sub

    Public Function ResolveTypeface(familyName As String, isBold As Boolean, isItalic As Boolean) As FontResolverInfo Implements IFontResolver.ResolveTypeface
        ' Mapear cualquier fuente a Arial
        Return New FontResolverInfo("Arial")
    End Function

    Public Function GetFont(name As String) As Byte() Implements IFontResolver.GetFont
        ' Retornar los bytes del TTF
        Return arialBytes
    End Function
End Class