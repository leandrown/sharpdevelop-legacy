'
' Created by SharpDevelop.
' User: LEANDRO VIEIRA
' Date: 5/5/2005
' Time: 22:53
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace HerdaControle
    Public Class MainForm
        Inherits HerdaControle.FormBaseHeranca
        Private lblHE As System.Windows.Forms.Label
        Private lblAdicionais As System.Windows.Forms.Label
        Private lblNovoIR As System.Windows.Forms.Label
        Private WithEvents btnCalculo As System.Windows.Forms.Button
        Private txtHE As System.Windows.Forms.TextBox
        Private txtAdicionais As System.Windows.Forms.TextBox

        Public Shared Sub Main()
            Dim fMainForm As New MainForm
            fMainForm.ShowDialog()
        End Sub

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
            Me.txtAdicionais = New System.Windows.Forms.TextBox
            Me.txtHE = New System.Windows.Forms.TextBox
            Me.btnCalculo = New System.Windows.Forms.Button
            Me.lblNovoIR = New System.Windows.Forms.Label
            Me.lblAdicionais = New System.Windows.Forms.Label
            Me.lblHE = New System.Windows.Forms.Label
            Me.SuspendLayout
            '
            'txtAdicionais
            '
            Me.txtAdicionais.Location = New System.Drawing.Point(104, 152)
            Me.txtAdicionais.Name = "txtAdicionais"
            Me.txtAdicionais.Size = New System.Drawing.Size(152, 21)
            Me.txtAdicionais.TabIndex = 10
            Me.txtAdicionais.Text = ""
            '
            'txtHE
            '
            Me.txtHE.Location = New System.Drawing.Point(104, 120)
            Me.txtHE.Name = "txtHE"
            Me.txtHE.Size = New System.Drawing.Size(152, 21)
            Me.txtHE.TabIndex = 9
            Me.txtHE.Text = ""
            '
            'btnCalculo
            '
            Me.btnCalculo.Location = New System.Drawing.Point(304, 136)
            Me.btnCalculo.Name = "btnCalculo"
            Me.btnCalculo.Size = New System.Drawing.Size(136, 24)
            Me.btnCalculo.TabIndex = 11
            Me.btnCalculo.Text = "Cálculo IR com extras"
            AddHandler Me.btnCalculo.Click, AddressOf Me.btnCalculoClick
            '
            'lblNovoIR
            '
            Me.lblNovoIR.Location = New System.Drawing.Point(16, 184)
            Me.lblNovoIR.Name = "lblNovoIR"
            Me.lblNovoIR.Size = New System.Drawing.Size(232, 16)
            Me.lblNovoIR.TabIndex = 12
            '
            'txtSalario
            '
            Me.txtSalario.Name = "txtSalario"
            Me.txtSalario.Size = New System.Drawing.Size(200, 21)
            '
            'lblAdicionais
            '
            Me.lblAdicionais.Location = New System.Drawing.Point(16, 152)
            Me.lblAdicionais.Name = "lblAdicionais"
            Me.lblAdicionais.Size = New System.Drawing.Size(64, 16)
            Me.lblAdicionais.TabIndex = 8
            Me.lblAdicionais.Text = "Adicionais:"
            '
            'lblHE
            '
            Me.lblHE.Location = New System.Drawing.Point(16, 120)
            Me.lblHE.Name = "lblHE"
            Me.lblHE.Size = New System.Drawing.Size(80, 16)
            Me.lblHE.TabIndex = 7
            Me.lblHE.Text = "Horas Extras:"
            '
            'MainForm
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 14)
            Me.ClientSize = New System.Drawing.Size(464, 223)
            Me.Controls.Add(Me.lblNovoIR)
            Me.Controls.Add(Me.btnCalculo)
            Me.Controls.Add(Me.txtAdicionais)
            Me.Controls.Add(Me.txtHE)
            Me.Controls.Add(Me.lblAdicionais)
            Me.Controls.Add(Me.lblHE)
            Me.Name = "MainForm"
            Me.Text = "Form que herdou alguns controles do FormBaseHeranca"
            Me.Controls.SetChildIndex(Me.txtSalario, 0)
            Me.Controls.SetChildIndex(Me.lblHE, 0)
            Me.Controls.SetChildIndex(Me.lblAdicionais, 0)
            Me.Controls.SetChildIndex(Me.txtHE, 0)
            Me.Controls.SetChildIndex(Me.txtAdicionais, 0)
            Me.Controls.SetChildIndex(Me.btnCalculo, 0)
            Me.Controls.SetChildIndex(Me.lblNovoIR, 0)
            Me.ResumeLayout(False)
        End Sub
#End Region

        Private Sub btnCalculoClick(sender As Object, e As EventArgs)
            Dim valorTotal As Double
            valorTotal = Double.Parse(txtSalario.Text) + Double.Parse(txtHE.Text) + Double.Parse(txtAdicionais.Text)
            lblNovoIR.Text = "IR recalculado: " & CalculaIR(valorTotal)
        End Sub
    End Class
End Namespace
