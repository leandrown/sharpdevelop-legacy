'
' Created by SharpDevelop.
' User: LEANDRO VIEIRA
' Date: 5/5/2005
' Time: 22:09
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace HerdaControle
    Public Class FormBaseHeranca
        Inherits System.Windows.Forms.Form
        Private label2 As System.Windows.Forms.Label
        Private label1 As System.Windows.Forms.Label
        Private txtNome As System.Windows.Forms.TextBox
        Public txtSalario As System.Windows.Forms.TextBox
        Private button2 As System.Windows.Forms.Button
        Private button1 As System.Windows.Forms.Button
        Private lblResultado As System.Windows.Forms.Label

        'O código abaixo define qual será o formulário principal do projeto.
        'Através deste código define-se qual formulário será executado primeiro.

        'Public Shared Sub Main
        'Dim fMainForm As New FormBaseHeranca
        'fMainForm.ShowDialog()
        'End Sub

        Public Sub New()
            MyBase.New
            '
            ' The Me.InitializeComponent call is required for Windows Forms designer support.
            '
            Me.InitializeComponent()
            '
            ' TODO : Add constructor code after InitializeComponents
            '
        End Sub

#Region " Windows Forms Designer generated code "
        ' This method is required for Windows Forms designer support.
        ' Do not change the method contents inside the source code editor. The Forms designer might
        ' not be able to load this method if it was changed manually.
        Private Sub InitializeComponent()
            Me.lblResultado = New System.Windows.Forms.Label
            Me.button1 = New System.Windows.Forms.Button
            Me.button2 = New System.Windows.Forms.Button
            Me.txtSalario = New System.Windows.Forms.TextBox
            Me.txtNome = New System.Windows.Forms.TextBox
            Me.label1 = New System.Windows.Forms.Label
            Me.label2 = New System.Windows.Forms.Label
            Me.SuspendLayout()
            '
            'lblResultado
            '
            Me.lblResultado.Location = New System.Drawing.Point(16, 80)
            Me.lblResultado.Name = "lblResultado"
            Me.lblResultado.Size = New System.Drawing.Size(280, 16)
            Me.lblResultado.TabIndex = 4
            '
            'button1
            '
            Me.button1.Location = New System.Drawing.Point(304, 16)
            Me.button1.Name = "button1"
            Me.button1.Size = New System.Drawing.Size(136, 24)
            Me.button1.TabIndex = 5
            Me.button1.Text = "Captura Usuário"
            AddHandler Me.button1.Click, AddressOf Me.Button1Click
            '
            'button2
            '
            Me.button2.Location = New System.Drawing.Point(304, 48)
            Me.button2.Name = "button2"
            Me.button2.Size = New System.Drawing.Size(136, 24)
            Me.button2.TabIndex = 6
            Me.button2.Text = "Calcula Imposto Renda"
            AddHandler Me.button2.Click, AddressOf Me.Button2Click
            '
            'txtSalario
            '
            Me.txtSalario.Location = New System.Drawing.Point(88, 48)
            Me.txtSalario.Name = "txtSalario"
            Me.txtSalario.Size = New System.Drawing.Size(200, 20)
            Me.txtSalario.TabIndex = 3
            Me.txtSalario.Text = ""
            '
            'txtNome
            '
            Me.txtNome.Location = New System.Drawing.Point(88, 16)
            Me.txtNome.Name = "txtNome"
            Me.txtNome.Size = New System.Drawing.Size(200, 20)
            Me.txtNome.TabIndex = 2
            Me.txtNome.Text = ""
            '
            'label1
            '
            Me.label1.Location = New System.Drawing.Point(16, 16)
            Me.label1.Name = "label1"
            Me.label1.Size = New System.Drawing.Size(64, 16)
            Me.label1.TabIndex = 0
            Me.label1.Text = "Usuário:"
            '
            'label2
            '
            Me.label2.Location = New System.Drawing.Point(16, 56)
            Me.label2.Name = "label2"
            Me.label2.Size = New System.Drawing.Size(64, 16)
            Me.label2.TabIndex = 1
            Me.label2.Text = "Salário:"
            '
            'FormBaseHeranca
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(456, 111)
            Me.Controls.Add(Me.button2)
            Me.Controls.Add(Me.button1)
            Me.Controls.Add(Me.lblResultado)
            Me.Controls.Add(Me.txtSalario)
            Me.Controls.Add(Me.txtNome)
            Me.Controls.Add(Me.label2)
            Me.Controls.Add(Me.label1)
            Me.Name = "FormBaseHeranca"
            Me.Text = "Cálculo do Imposto de Renda"
            AddHandler Closing, AddressOf Me.FormBaseHerancaClosing
            AddHandler Load, AddressOf Me.FormBaseHerancaLoad
            Me.ResumeLayout(False)
        End Sub
#End Region

        Function CalculaIR(ByVal Salario As Double) As Double
            'Calcula o Imposto de Renda de acordo com o salário
            Select Case Salario
                Case Is < 900
                    CalculaIR = 0
                Case 901 To 1800
                    CalculaIR = (Salario * 0.15) - 135
                Case Is > 1800
                    CalculaIR = (Salario * 0.275) - 360
            End Select
            Return CalculaIR
        End Function

        Private Sub Button1Click(sender As System.Object, e As System.EventArgs)
            Dim varNome As String = txtNome.Text.Trim
            If varNome <> "" Then
                lblResultado.Text = varNome.ToUpper
            Else
                MessageBox.Show("Digite o nome do usuário.", "MSDN", MessageBoxButtons.OK)
                txtNome.Focus()
            End If
        End Sub

        Private Sub Button2Click(sender As System.Object, e As System.EventArgs)
            Dim varsal As Double = Double.Parse(txtSalario.Text)
            If varsal >= 0 Then
                'lblResultado.Text = "O valor do IR é: " & FormatNumber(CalculaIR(varSal), 2)
                lblResultado.Text = "O valor do IR é: " & CalculaIR(varsal)
            Else
                MessageBox.Show("Digite o salário.", "MSDN", MessageBoxButtons.OK)
            End If
        End Sub

        Private Sub FormBaseHerancaLoad(sender As System.Object, e As System.EventArgs)
            txtNome.Focus()
            txtNome.SelectAll()
        End Sub

        Private Sub FormBaseHerancaClosing(sender As System.Object, e As System.ComponentModel.CancelEventArgs)
            If MessageBox.Show("Fechar?", "MSDN", MessageBoxButtons.YesNo) = DialogResult.No Then
                e.Cancel() = True
            End If
        End Sub
    End Class
End Namespace
