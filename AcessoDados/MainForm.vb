'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 6/7/2005
' Time: 08:45
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System.Configuration
Imports System.Data.Common

Namespace AcessoDados
    Public Class MainForm
        Inherits Form
        Private BtnSQL As Button
        Private DtgDados As DataGrid
        Private BtnOleDb As Button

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
            Me.BtnOleDb = New Button
            Me.DtgDados = New DataGrid
            Me.BtnSQL = New Button
            CType(Me.DtgDados, ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'BtnOleDb
            '
            Me.BtnOleDb.Location = New System.Drawing.Point(496, 344)
            Me.BtnOleDb.Name = "BtnOleDb"
            Me.BtnOleDb.Size = New System.Drawing.Size(80, 32)
            Me.BtnOleDb.TabIndex = 2
            Me.BtnOleDb.Text = "OleDb"
            AddHandler Me.BtnOleDb.Click, AddressOf Me.BtnOleDbClick
            '
            'DtgDados
            '
            Me.DtgDados.DataMember = ""
            Me.DtgDados.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DtgDados.Location = New System.Drawing.Point(8, 8)
            Me.DtgDados.Name = "DtgDados"
            Me.DtgDados.Size = New System.Drawing.Size(568, 320)
            Me.DtgDados.TabIndex = 0
            '
            'BtnSQL
            '
            Me.BtnSQL.Location = New System.Drawing.Point(400, 344)
            Me.BtnSQL.Name = "BtnSQL"
            Me.BtnSQL.Size = New System.Drawing.Size(80, 32)
            Me.BtnSQL.TabIndex = 1
            Me.BtnSQL.Text = "SQL"
            AddHandler Me.BtnSQL.Click, AddressOf Me.BtnSQLClick
            '
            'MainForm
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(584, 390)
            Me.Controls.Add(Me.BtnOleDb)
            Me.Controls.Add(Me.BtnSQL)
            Me.Controls.Add(Me.DtgDados)
            Me.Name = "MainForm"
            Me.Text = "Acesso a Base de Dados com Código Independente"
            CType(Me.DtgDados, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub
#End Region

        Private Sub RetornaDados(providerName As String, connName As String)
            Dim factory = DbProviderFactories.GetFactory(providerName)
            Using conn = factory.CreateConnection(),
          da = factory.CreateDataAdapter()
                conn.ConnectionString = ConfigurationManager.ConnectionStrings(connName).ConnectionString
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "SELECT * FROM Pedidos"
                    da.SelectCommand = cmd
                    Dim ds As New DataSet()
                    da.Fill(ds)
                    DtgDados.DataSource = ds.Tables(0).DefaultView
                End Using
            End Using
        End Sub

        Private Sub BtnSQLClick(sender As Object, e As EventArgs)
            DtgDados.CaptionText = "Provedor SQL .NET"
            'Chama a função independente do provedor para retornar dados
            RetornaDados("System.Data.SqlClient", "SqlConn")
        End Sub

        Private Sub BtnOleDbClick(sender As Object, e As EventArgs)
            DtgDados.CaptionText = "Provedor OLE DB .NET"
            'Chama a função independente do provedor para retornar dados
            RetornaDados("System.Data.OleDb", "AccessConn")
        End Sub
    End Class
End Namespace
