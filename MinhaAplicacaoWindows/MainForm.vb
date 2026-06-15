'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 6/7/2005
' Time: 18:35
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualBasic

Namespace MinhaAplicacaoWindows
    Public Class MainForm
        Inherits System.Windows.Forms.Form
        Private label1 As System.Windows.Forms.Label
        Private button1 As System.Windows.Forms.Button
        Private textBox1 As System.Windows.Forms.TextBox
        Private button2 As System.Windows.Forms.Button

        Public Shared Sub Main()
            Dim fMainForm As New MainForm
            fMainForm.ShowDialog()
        End Sub

        Public Sub New()
            MyBase.New
            '
            ' The Me.InitializeComponent call is required for Windows Forms designer support.
            '
            Me.InitializeComponent
            '
            ' TODO : Add constructor code after InitializeComponents
            '
        End Sub

#Region " Windows Forms Designer generated code "
        ' This method is required for Windows Forms designer support.
        ' Do not change the method contents inside the source code editor. The Forms designer might
        ' not be able to load this method if it was changed manually.
        Private Sub InitializeComponent()
            Me.button2 = New System.Windows.Forms.Button
            Me.textBox1 = New System.Windows.Forms.TextBox
            Me.button1 = New System.Windows.Forms.Button
            Me.label1 = New System.Windows.Forms.Label
            Me.SuspendLayout()
            '
            'button2
            '
            Me.button2.Location = New System.Drawing.Point(176, 112)
            Me.button2.Name = "button2"
            Me.button2.Size = New System.Drawing.Size(88, 24)
            Me.button2.TabIndex = 3
            Me.button2.Text = "Sair"
            AddHandler Me.button2.Click, AddressOf Me.Button2Click
            '
            'textBox1
            '
            Me.textBox1.Location = New System.Drawing.Point(104, 24)
            Me.textBox1.Name = "textBox1"
            Me.textBox1.Size = New System.Drawing.Size(208, 20)
            Me.textBox1.TabIndex = 1
            Me.textBox1.Text = "textBox1"
            '
            'button1
            '
            Me.button1.Location = New System.Drawing.Point(160, 64)
            Me.button1.Name = "button1"
            Me.button1.Size = New System.Drawing.Size(120, 32)
            Me.button1.TabIndex = 2
            Me.button1.Text = "&Exibir Mensagem"
            AddHandler Me.button1.Click, AddressOf Me.Button1Click
            '
            'label1
            '
            Me.label1.Location = New System.Drawing.Point(24, 24)
            Me.label1.Name = "label1"
            Me.label1.Size = New System.Drawing.Size(72, 16)
            Me.label1.TabIndex = 0
            Me.label1.Text = "Mensagem:"
            AddHandler Me.label1.Click, AddressOf Me.Label1Click
            '
            'MainForm
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(344, 166)
            Me.Controls.Add(Me.button2)
            Me.Controls.Add(Me.button1)
            Me.Controls.Add(Me.textBox1)
            Me.Controls.Add(Me.label1)
            Me.Name = "MainForm"
            Me.Text = "Minha Aplicação Windows"
            Me.ResumeLayout(False)
        End Sub
#End Region

        Private Sub Button1Click(sender As System.Object, e As System.EventArgs)
            MsgBox("=> " & textBox1.Text, Microsoft.VisualBasic.MsgBoxStyle.Exclamation, "Mensagem")
        End Sub

        Private Sub Button2Click(sender As System.Object, e As System.EventArgs)
            Me.Close()
        End Sub

        Private Sub Label1Click(sender As System.Object, e As System.EventArgs)
            button1.Enabled = False
        End Sub
    End Class
End Namespace
