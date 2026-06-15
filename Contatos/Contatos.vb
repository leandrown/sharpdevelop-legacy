'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 30/6/2005
' Time: 15:23
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.OleDb

Namespace Contatos
    Public Class FormContatos
        Inherits System.Windows.Forms.Form
        Private lblNome As System.Windows.Forms.Label
        Private btnAnterior As System.Windows.Forms.Button
        Private WithEvents btnExcluir As System.Windows.Forms.Button
        Private WithEvents btnProximo As System.Windows.Forms.Button
        Private WithEvents btnSalvar As System.Windows.Forms.Button
        Private lblTelefone As System.Windows.Forms.Label
        Private btnPrimeiro As System.Windows.Forms.Button
        Private txtNome As System.Windows.Forms.TextBox
        Private btnUltimo As System.Windows.Forms.Button
        Private lblEndereco As System.Windows.Forms.Label
        Private txtEndereco As System.Windows.Forms.TextBox
        Private WithEvents btnCancelar As System.Windows.Forms.Button
        Private dsClientes As System.Data.DataSet
        Private txtDisplayNav As System.Windows.Forms.TextBox
        Private cnAgenda As System.Data.OleDb.OleDbConnection
        Private daClientes As System.Data.OleDb.OleDbDataAdapter
        Private WithEvents btnIncluir As System.Windows.Forms.Button
        Private txtTelefone As System.Windows.Forms.TextBox
        Private WithEvents btnSair As System.Windows.Forms.Button

        Public Shared Sub Main()
            Dim fFrmContatos As New FormContatos
            fFrmContatos.ShowDialog()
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
            Me.btnSair = New System.Windows.Forms.Button()
            Me.txtTelefone = New System.Windows.Forms.TextBox()
            Me.btnIncluir = New System.Windows.Forms.Button()
            Me.daClientes = New System.Data.OleDb.OleDbDataAdapter()
            Me.cnAgenda = New System.Data.OleDb.OleDbConnection()
            Me.txtDisplayNav = New System.Windows.Forms.TextBox()
            Me.dsClientes = New System.Data.DataSet()
            Me.btnCancelar = New System.Windows.Forms.Button()
            Me.txtEndereco = New System.Windows.Forms.TextBox()
            Me.lblEndereco = New System.Windows.Forms.Label()
            Me.btnUltimo = New System.Windows.Forms.Button()
            Me.txtNome = New System.Windows.Forms.TextBox()
            Me.btnPrimeiro = New System.Windows.Forms.Button()
            Me.lblTelefone = New System.Windows.Forms.Label()
            Me.btnSalvar = New System.Windows.Forms.Button()
            Me.btnProximo = New System.Windows.Forms.Button()
            Me.btnExcluir = New System.Windows.Forms.Button()
            Me.btnAnterior = New System.Windows.Forms.Button()
            Me.lblNome = New System.Windows.Forms.Label()
            CType(Me.dsClientes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'btnSair
            '
            Me.btnSair.Location = New System.Drawing.Point(360, 120)
            Me.btnSair.Name = "btnSair"
            Me.btnSair.Size = New System.Drawing.Size(72, 24)
            Me.btnSair.TabIndex = 10
            Me.btnSair.Text = "Sai&r"
            '
            'txtTelefone
            '
            Me.txtTelefone.Location = New System.Drawing.Point(64, 72)
            Me.txtTelefone.Name = "txtTelefone"
            Me.txtTelefone.Size = New System.Drawing.Size(88, 20)
            Me.txtTelefone.TabIndex = 5
            '
            'btnIncluir
            '
            Me.btnIncluir.Location = New System.Drawing.Point(360, 8)
            Me.btnIncluir.Name = "btnIncluir"
            Me.btnIncluir.Size = New System.Drawing.Size(72, 24)
            Me.btnIncluir.TabIndex = 6
            Me.btnIncluir.Text = "I&ncluir"
            '
            'cnAgenda
            '
            Me.cnAgenda.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=F:\repos-tfs\SharpDevelop Legacy\Sha" &
    "rpDevelopLegacy\Data\Agenda.mdb"
            '
            'txtDisplayNav
            '
            Me.txtDisplayNav.Location = New System.Drawing.Point(64, 120)
            Me.txtDisplayNav.Name = "txtDisplayNav"
            Me.txtDisplayNav.Size = New System.Drawing.Size(152, 20)
            Me.txtDisplayNav.TabIndex = 13
            '
            'dsClientes
            '
            Me.dsClientes.DataSetName = "cnAgenda"
            Me.dsClientes.Locale = New System.Globalization.CultureInfo("pt-BR")
            Me.dsClientes.Namespace = "cnAgenda"
            Me.dsClientes.Prefix = "Clientes"
            '
            'btnCancelar
            '
            Me.btnCancelar.Location = New System.Drawing.Point(360, 56)
            Me.btnCancelar.Name = "btnCancelar"
            Me.btnCancelar.Size = New System.Drawing.Size(72, 24)
            Me.btnCancelar.TabIndex = 8
            Me.btnCancelar.Text = "&Cancelar"
            '
            'txtEndereco
            '
            Me.txtEndereco.Location = New System.Drawing.Point(64, 40)
            Me.txtEndereco.Name = "txtEndereco"
            Me.txtEndereco.Size = New System.Drawing.Size(264, 20)
            Me.txtEndereco.TabIndex = 4
            '
            'lblEndereco
            '
            Me.lblEndereco.Location = New System.Drawing.Point(8, 40)
            Me.lblEndereco.Name = "lblEndereco"
            Me.lblEndereco.Size = New System.Drawing.Size(56, 16)
            Me.lblEndereco.TabIndex = 1
            Me.lblEndereco.Text = "Endereço:"
            '
            'btnUltimo
            '
            Me.btnUltimo.Location = New System.Drawing.Point(240, 120)
            Me.btnUltimo.Name = "btnUltimo"
            Me.btnUltimo.Size = New System.Drawing.Size(32, 24)
            Me.btnUltimo.TabIndex = 15
            Me.btnUltimo.Text = ">>"
            '
            'txtNome
            '
            Me.txtNome.Location = New System.Drawing.Point(64, 8)
            Me.txtNome.Name = "txtNome"
            Me.txtNome.Size = New System.Drawing.Size(168, 20)
            Me.txtNome.TabIndex = 3
            '
            'btnPrimeiro
            '
            Me.btnPrimeiro.Location = New System.Drawing.Point(8, 120)
            Me.btnPrimeiro.Name = "btnPrimeiro"
            Me.btnPrimeiro.Size = New System.Drawing.Size(32, 24)
            Me.btnPrimeiro.TabIndex = 11
            Me.btnPrimeiro.Text = "<<"
            '
            'lblTelefone
            '
            Me.lblTelefone.Location = New System.Drawing.Point(8, 72)
            Me.lblTelefone.Name = "lblTelefone"
            Me.lblTelefone.Size = New System.Drawing.Size(56, 16)
            Me.lblTelefone.TabIndex = 2
            Me.lblTelefone.Text = "Telefone:"
            '
            'btnSalvar
            '
            Me.btnSalvar.Location = New System.Drawing.Point(360, 32)
            Me.btnSalvar.Name = "btnSalvar"
            Me.btnSalvar.Size = New System.Drawing.Size(72, 24)
            Me.btnSalvar.TabIndex = 7
            Me.btnSalvar.Text = "&Salvar"
            '
            'btnProximo
            '
            Me.btnProximo.Location = New System.Drawing.Point(216, 120)
            Me.btnProximo.Name = "btnProximo"
            Me.btnProximo.Size = New System.Drawing.Size(24, 24)
            Me.btnProximo.TabIndex = 14
            Me.btnProximo.Text = ">"
            '
            'btnExcluir
            '
            Me.btnExcluir.Location = New System.Drawing.Point(360, 80)
            Me.btnExcluir.Name = "btnExcluir"
            Me.btnExcluir.Size = New System.Drawing.Size(72, 24)
            Me.btnExcluir.TabIndex = 9
            Me.btnExcluir.Text = "E&xcluir"
            '
            'btnAnterior
            '
            Me.btnAnterior.Location = New System.Drawing.Point(40, 120)
            Me.btnAnterior.Name = "btnAnterior"
            Me.btnAnterior.Size = New System.Drawing.Size(24, 24)
            Me.btnAnterior.TabIndex = 12
            Me.btnAnterior.Text = "<"
            '
            'lblNome
            '
            Me.lblNome.Location = New System.Drawing.Point(8, 8)
            Me.lblNome.Name = "lblNome"
            Me.lblNome.Size = New System.Drawing.Size(56, 16)
            Me.lblNome.TabIndex = 0
            Me.lblNome.Text = "Nome:"
            '
            'FormContatos
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(440, 150)
            Me.Controls.Add(Me.btnUltimo)
            Me.Controls.Add(Me.btnProximo)
            Me.Controls.Add(Me.txtDisplayNav)
            Me.Controls.Add(Me.btnAnterior)
            Me.Controls.Add(Me.btnPrimeiro)
            Me.Controls.Add(Me.btnSair)
            Me.Controls.Add(Me.btnExcluir)
            Me.Controls.Add(Me.btnCancelar)
            Me.Controls.Add(Me.btnSalvar)
            Me.Controls.Add(Me.btnIncluir)
            Me.Controls.Add(Me.txtTelefone)
            Me.Controls.Add(Me.txtEndereco)
            Me.Controls.Add(Me.txtNome)
            Me.Controls.Add(Me.lblTelefone)
            Me.Controls.Add(Me.lblEndereco)
            Me.Controls.Add(Me.lblNome)
            Me.Name = "FormContatos"
            Me.Text = "Meus Contatos"
            CType(Me.dsClientes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub
#End Region

        Private Sub MainFormLoad(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
            Dim SQL As String = "SELECT * FROM Clientes"
            Dim Adaptador As New OleDbDataAdapter(SQL, cnAgenda.ConnectionString)
            Dim DS As New DataSet

            'Load the data into the form's dataset
            Try
                cnAgenda.Open()
                Adaptador.Fill(dsClientes, "Clientes")
                'You might want to bind the data to controls here
            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message)
            Finally
                If cnAgenda.State = ConnectionState.Open Then
                    cnAgenda.Close()
                End If
            End Try
        End Sub

        Public Sub CarregaDataSet(ByVal DataSet As System.Data.DataSet)
            Me.cnAgenda.Open()
            DataSet.EnforceConstraints = False
            Try 'dispara o método Fill do Objeto DataAdapter
                Me.daClientes.Fill(DataSet, "Clientes")
            Catch cException As System.Exception
                Throw cException
            Finally
                DataSet.EnforceConstraints = True
                Me.cnAgenda.Close()
            End Try
        End Sub

        ' Alternative method that works with the form's own dataset
        Public Sub CarregaDataSetInterno()
            Me.cnAgenda.Open()
            Me.dsClientes.EnforceConstraints = False
            Try
                Me.daClientes.Fill(Me.dsClientes, "Clientes")
            Catch cException As System.Exception
                Throw cException
            Finally
                Me.dsClientes.EnforceConstraints = True
                Me.cnAgenda.Close()
            End Try
        End Sub

        Private Sub btnIncluirClick(sender As Object, e As EventArgs) Handles btnIncluir.Click
            ' Clean all the fields to enable insert the new registry
            txtNome.Text = ""
            txtEndereco.Text = ""
            txtTelefone.Text = ""
        End Sub

        Private Sub btnSalvarClick(sender As Object, e As EventArgs) Handles btnSalvar.Click
            ' Validate the fields and save the new registry into the table in database
            If txtNome.Text = "" Or txtEndereco.Text = "" Or txtTelefone.Text = "" Then
                MessageBox.Show("Por favor, preencha todos os campos.")
                Return
            End If

            Dim novoRegistro As DataRow = dsClientes.Tables("Clientes").NewRow()
            novoRegistro("Nome") = txtNome.Text
            novoRegistro("Endereco") = txtEndereco.Text
            novoRegistro("Telefone") = txtTelefone.Text
            dsClientes.Tables("Clientes").Rows.Add(novoRegistro)

            Dim cmdBuilder As New OleDbCommandBuilder(daClientes)
            daClientes.Update(dsClientes, "Clientes")
            MessageBox.Show("Registro salvo com sucesso!")
        End Sub

        Private Sub btnCancelarClick(sender As Object, e As EventArgs) Handles btnCancelar.Click
            ' Ask the user to confirm operation. If yes, clean all the fields
            Dim resposta As DialogResult
            resposta = MessageBox.Show("Deseja cancelar a operação?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If resposta = DialogResult.Yes Then
                txtNome.Text = ""
                txtEndereco.Text = ""
                txtTelefone.Text = ""
            End If
        End Sub

        Private Sub btnExcluirClick(sender As Object, e As EventArgs) Handles btnExcluir.Click
            ' Check if current data exists and delete the data from the table in database
            If dsClientes.Tables("Clientes").Rows.Count = 0 Then
                MessageBox.Show("Nenhum registro para excluir.")
                Return
            End If

            Dim registroAtual As DataRow = dsClientes.Tables("Clientes").Rows(0) ' Get the current row
            registroAtual.Delete()

            Dim cmdBuilder As New OleDbCommandBuilder(daClientes)
            daClientes.Update(dsClientes, "Clientes")
            MessageBox.Show("Registro excluído com sucesso!")
        End Sub

        Private Sub btnSairClick(sender As Object, e As EventArgs) Handles btnSair.Click
            End
        End Sub
    End Class
End Namespace
