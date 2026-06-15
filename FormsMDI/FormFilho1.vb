'
' Created by SharpDevelop.
' User: LEANDRO VIEIRA
' Date: 6/5/2005
' Time: 15:18
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'

Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace TesteMDI
    Public Class FormFilho1
        Inherits System.Windows.Forms.Form
        Private panel1 As System.Windows.Forms.Panel
        Private groupBox1 As System.Windows.Forms.GroupBox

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
            Me.groupBox1 = New System.Windows.Forms.GroupBox
            Me.panel1 = New System.Windows.Forms.Panel
            Me.SuspendLayout()
            '
            'groupBox1
            '
            Me.groupBox1.Location = New System.Drawing.Point(32, 104)
            Me.groupBox1.Name = "groupBox1"
            Me.groupBox1.Size = New System.Drawing.Size(168, 104)
            Me.groupBox1.TabIndex = 1
            Me.groupBox1.TabStop = False
            Me.groupBox1.Text = "groupBox1"
            '
            'panel1
            '
            Me.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.panel1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.panel1.Location = New System.Drawing.Point(16, 40)
            Me.panel1.Name = "panel1"
            Me.panel1.Size = New System.Drawing.Size(256, 32)
            Me.panel1.TabIndex = 0
            '
            'FormFilho1
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(292, 266)
            Me.Controls.Add(Me.groupBox1)
            Me.Controls.Add(Me.panel1)
            Me.Name = "FormFilho1"
            Me.Text = "FormFilho1"
            Me.ResumeLayout(False)
        End Sub
#End Region
    End Class
End Namespace
