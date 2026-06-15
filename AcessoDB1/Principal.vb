'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 5/7/2005
' Time: 23:10
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Drawing
Imports System.Windows.Forms

Imports System.Data
Imports System.Data.OleDb

Namespace AcessoDB1
    Public Class FrmPrincipal
        Inherits System.Windows.Forms.Form
        Private DtgDados As System.Windows.Forms.DataGrid
        Private BtnCarregarDados As System.Windows.Forms.Button

        Public Shared Sub Main()
            Dim fFrmPrincipal As New FrmPrincipal
            fFrmPrincipal.ShowDialog()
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
            Me.BtnCarregarDados = New System.Windows.Forms.Button
            Me.DtgDados = New System.Windows.Forms.DataGrid
            CType(Me.DtgDados, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'BtnCarregarDados
            '
            Me.BtnCarregarDados.Location = New System.Drawing.Point(176, 248)
            Me.BtnCarregarDados.Name = "BtnCarregarDados"
            Me.BtnCarregarDados.Size = New System.Drawing.Size(128, 24)
            Me.BtnCarregarDados.TabIndex = 1
            Me.BtnCarregarDados.Text = "Carregar Dados"
            AddHandler Me.BtnCarregarDados.Click, AddressOf Me.BtnCarregarDadosClick
            '
            'DtgDados
            '
            Me.DtgDados.DataMember = ""
            Me.DtgDados.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DtgDados.Location = New System.Drawing.Point(8, 8)
            Me.DtgDados.Name = "DtgDados"
            Me.DtgDados.Size = New System.Drawing.Size(464, 224)
            Me.DtgDados.TabIndex = 0
            '
            'FrmPrincipal
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(480, 278)
            Me.Controls.Add(Me.BtnCarregarDados)
            Me.Controls.Add(Me.DtgDados)
            Me.Name = "FrmPrincipal"
            Me.Text = "Usando MSDE com SharpDevelop"
            CType(Me.DtgDados, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub
#End Region

        Private Sub BtnCarregarDadosClick(sender As System.Object, e As System.EventArgs)
            Dim Conexao As String = "Provider = Microsoft.Jet.OLEDB.4.0; Data Source = F:\repos-tfs\SharpDevelop Legacy\SharpDevelopLegacy\Data\Northwind.mdb"
            Dim SQL As String = "SELECT * FROM Funcionarios"
            Dim DA As New OleDbDataAdapter(SQL, Conexao)
            Dim DS As New DataSet
            DtgDados.CaptionText = "Funcionários"
            DA.Fill(DS, "Funcionarios")
            DtgDados.DataSource = DS
            DtgDados.DataMember = "Funcionarios"
        End Sub

    End Class
End Namespace
