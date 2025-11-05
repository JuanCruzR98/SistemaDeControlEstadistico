<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNuevaIncidenciavb
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        TextBox2 = New TextBox()
        Label3 = New Label()
        TextBox3 = New TextBox()
        DateTimePicker1 = New DateTimePicker()
        Label4 = New Label()
        Button1 = New Button()
        DateTimePicker2 = New DateTimePicker()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(19, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(58, 20)
        Label1.TabIndex = 0
        Label1.Text = "Codigo"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(17, 56)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(330, 27)
        TextBox1.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(15, 117)
        Label2.Name = "Label2"
        Label2.Size = New Size(87, 20)
        Label2.TabIndex = 2
        Label2.Text = "Descripcion"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(19, 158)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(327, 27)
        TextBox2.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(15, 224)
        Label3.Name = "Label3"
        Label3.Size = New Size(131, 20)
        Label3.TabIndex = 4
        Label3.Text = "Maquina Afectada"
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(19, 263)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(328, 27)
        TextBox3.TabIndex = 5
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(17, 358)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(329, 27)
        DateTimePicker1.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 325)
        Label4.Name = "Label4"
        Label4.Size = New Size(118, 20)
        Label4.TabIndex = 7
        Label4.Text = "Fecha Incidencia"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(114, 421)
        Button1.Name = "Button1"
        Button1.Size = New Size(130, 34)
        Button1.TabIndex = 8
        Button1.Text = "Guardar"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Location = New Point(155, 0)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(250, 27)
        DateTimePicker2.TabIndex = 9
        ' 
        ' frmNuevaIncidenciavb
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(364, 486)
        Controls.Add(DateTimePicker2)
        Controls.Add(Button1)
        Controls.Add(Label4)
        Controls.Add(DateTimePicker1)
        Controls.Add(TextBox3)
        Controls.Add(Label3)
        Controls.Add(TextBox2)
        Controls.Add(Label2)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Name = "frmNuevaIncidenciavb"
        Text = "1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents DateTimePicker2 As DateTimePicker
End Class
