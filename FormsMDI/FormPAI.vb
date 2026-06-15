'
' Created by SharpDevelop.
' User: LEANDRO VIEIRA
' Date: 6/5/2005
' Time: 08:39
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace TesteMDI
    Public Class FormPAI
        Inherits System.Windows.Forms.Form
        Private radioButton2 As System.Windows.Forms.RadioButton
        Private radioButton3 As System.Windows.Forms.RadioButton
        Private button1 As System.Windows.Forms.Button
        Private radioButton1 As System.Windows.Forms.RadioButton
        Private groupBox1 As System.Windows.Forms.GroupBox

        Public Shared Sub Main()
            Dim fMainForm As New FormPAI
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
            Me.groupBox1 = New System.Windows.Forms.GroupBox
            Me.radioButton1 = New System.Windows.Forms.RadioButton
            Me.button1 = New System.Windows.Forms.Button
            Me.radioButton3 = New System.Windows.Forms.RadioButton
            Me.radioButton2 = New System.Windows.Forms.RadioButton
            Me.groupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'groupBox1
            '
            Me.groupBox1.Controls.Add(Me.radioButton3)
            Me.groupBox1.Controls.Add(Me.radioButton2)
            Me.groupBox1.Controls.Add(Me.radioButton1)
            Me.groupBox1.Location = New System.Drawing.Point(56, 72)
            Me.groupBox1.Name = "groupBox1"
            Me.groupBox1.Size = New System.Drawing.Size(160, 120)
            Me.groupBox1.TabIndex = 2
            Me.groupBox1.TabStop = False
            Me.groupBox1.Text = "groupBox1"
            '
            'radioButton1
            '
            Me.radioButton1.Location = New System.Drawing.Point(16, 32)
            Me.radioButton1.Name = "radioButton1"
            Me.radioButton1.Size = New System.Drawing.Size(128, 16)
            Me.radioButton1.TabIndex = 0
            Me.radioButton1.Text = "Cascate"
            AddHandler Me.radioButton1.CheckedChanged, AddressOf Me.RadioButton1CheckedChanged
            '
            'button1
            '
            Me.button1.Location = New System.Drawing.Point(80, 24)
            Me.button1.Name = "button1"
            Me.button1.Size = New System.Drawing.Size(112, 32)
            Me.button1.TabIndex = 1
            Me.button1.Text = "Open MDI Forms"
            AddHandler Me.button1.Click, AddressOf Me.Button1Click
            '
            'radioButton3
            '
            Me.radioButton3.Location = New System.Drawing.Point(16, 80)
            Me.radioButton3.Name = "radioButton3"
            Me.radioButton3.Size = New System.Drawing.Size(128, 16)
            Me.radioButton3.TabIndex = 2
            Me.radioButton3.Text = "Vertical"
            AddHandler Me.radioButton3.CheckedChanged, AddressOf Me.RadioButton3CheckedChanged
            '
            'radioButton2
            '
            Me.radioButton2.Location = New System.Drawing.Point(16, 56)
            Me.radioButton2.Name = "radioButton2"
            Me.radioButton2.Size = New System.Drawing.Size(128, 16)
            Me.radioButton2.TabIndex = 1
            Me.radioButton2.Text = "Horizontal"
            AddHandler Me.radioButton2.CheckedChanged, AddressOf Me.RadioButton2CheckedChanged
            '
            'FormPAI
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(292, 266)
            Me.Controls.Add(Me.groupBox1)
            Me.Controls.Add(Me.button1)
            Me.IsMdiContainer = True
            Me.Name = "FormPAI"
            Me.Text = "MainForm"
            Me.groupBox1.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub
#End Region

        Private Sub Button1Click(sender As System.Object, e As System.EventArgs)
            Dim filho1 As New FormFilho1()
            filho1.MdiParent = Me
            filho1.Show()

            Dim filho2 As New FormFilho2()
            filho2.MdiParent = Me
            filho2.Show()
        End Sub

        Private Sub RadioButton1CheckedChanged(sender As System.Object, e As System.EventArgs)
            Me.LayoutMdi(MdiLayout.Cascade)
        End Sub

        Private Sub RadioButton2CheckedChanged(sender As System.Object, e As System.EventArgs)
            Me.LayoutMdi(MdiLayout.TileHorizontal)
        End Sub

        Private Sub RadioButton3CheckedChanged(sender As System.Object, e As System.EventArgs)
            Me.LayoutMdi(MdiLayout.TileVertical)
        End Sub
    End Class
End Namespace
