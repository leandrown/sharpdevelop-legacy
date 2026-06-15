'
' Created by SharpDevelop.
' User: LEANDRO VIEIRA
' Date: 6/5/2005
' Time: 15:19
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace TesteMDI
    Public Class FormFilho2
        Inherits System.Windows.Forms.Form
        Private numericUpDown1 As System.Windows.Forms.NumericUpDown
        Private domainUpDown1 As System.Windows.Forms.DomainUpDown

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
            Me.domainUpDown1 = New System.Windows.Forms.DomainUpDown
            Me.numericUpDown1 = New System.Windows.Forms.NumericUpDown
            CType(Me.numericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'domainUpDown1
            '
            Me.domainUpDown1.Location = New System.Drawing.Point(56, 64)
            Me.domainUpDown1.Name = "domainUpDown1"
            Me.domainUpDown1.Size = New System.Drawing.Size(112, 21)
            Me.domainUpDown1.TabIndex = 0
            Me.domainUpDown1.Text = "domainUpDown1"
            '
            'numericUpDown1
            '
            Me.numericUpDown1.Location = New System.Drawing.Point(72, 136)
            Me.numericUpDown1.Name = "numericUpDown1"
            Me.numericUpDown1.Size = New System.Drawing.Size(40, 21)
            Me.numericUpDown1.TabIndex = 1
            '
            'FormFilho2
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 14)
            Me.ClientSize = New System.Drawing.Size(292, 266)
            Me.Controls.Add(Me.numericUpDown1)
            Me.Controls.Add(Me.domainUpDown1)
            Me.Name = "FormFilho2"
            Me.Text = "FormFilho2"
            CType(Me.numericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub
#End Region
    End Class
End Namespace
