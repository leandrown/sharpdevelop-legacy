'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 30/6/2005
' Time: 17:50
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Configuration
Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace CadastroClientesClass
    Public Class FormClientes
        Inherits System.Windows.Forms.Form
        Private CboEstado As System.Windows.Forms.ComboBox
        Private LblNome As System.Windows.Forms.Label
        Private LblCodigo As System.Windows.Forms.Label
        Private LblEstado As System.Windows.Forms.Label
        Private TabRelclientes As System.Windows.Forms.TabPage
        Private WithEvents BtnExcluir As System.Windows.Forms.Button
        Private TxtFone As System.Windows.Forms.TextBox
        Private TabCadclientes As System.Windows.Forms.TabPage
        Private TabCtrlClientes As System.Windows.Forms.TabControl
        Private WithEvents BtnSalvar As System.Windows.Forms.Button
        Private TxtEmail As System.Windows.Forms.TextBox
        Private TxtEndereco As System.Windows.Forms.TextBox
        Private LblEmail As System.Windows.Forms.Label
        Private LblEndereco As System.Windows.Forms.Label
        Private TxtCodigo As System.Windows.Forms.TextBox
        Private WithEvents TxtNome As System.Windows.Forms.TextBox
        Private LblFone As System.Windows.Forms.Label
        Private TxtCidade As System.Windows.Forms.TextBox
        Private WithEvents BtnClientes As System.Windows.Forms.Button
        Private DtgClientes As System.Windows.Forms.DataGrid
        Private GrpCtrlClientes As System.Windows.Forms.GroupBox
        Private WithEvents BtnPesquisar As System.Windows.Forms.Button
        Private WithEvents BtnIncluir As System.Windows.Forms.Button
        Private WithEvents BtnSair As System.Windows.Forms.Button
        Private LblCidade As System.Windows.Forms.Label
        Public mCliCod As Integer

        Public Shared Sub Main()
            Dim formClientes As New FormClientes
            formClientes.ShowDialog()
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
            Me.LblCidade = New System.Windows.Forms.Label()
            Me.BtnSair = New System.Windows.Forms.Button()
            Me.BtnIncluir = New System.Windows.Forms.Button()
            Me.BtnPesquisar = New System.Windows.Forms.Button()
            Me.GrpCtrlClientes = New System.Windows.Forms.GroupBox()
            Me.TxtEmail = New System.Windows.Forms.TextBox()
            Me.LblEmail = New System.Windows.Forms.Label()
            Me.CboEstado = New System.Windows.Forms.ComboBox()
            Me.LblEstado = New System.Windows.Forms.Label()
            Me.TxtCidade = New System.Windows.Forms.TextBox()
            Me.TxtFone = New System.Windows.Forms.TextBox()
            Me.LblFone = New System.Windows.Forms.Label()
            Me.TxtEndereco = New System.Windows.Forms.TextBox()
            Me.LblEndereco = New System.Windows.Forms.Label()
            Me.TxtNome = New System.Windows.Forms.TextBox()
            Me.LblNome = New System.Windows.Forms.Label()
            Me.TxtCodigo = New System.Windows.Forms.TextBox()
            Me.LblCodigo = New System.Windows.Forms.Label()
            Me.DtgClientes = New System.Windows.Forms.DataGrid()
            Me.BtnClientes = New System.Windows.Forms.Button()
            Me.BtnSalvar = New System.Windows.Forms.Button()
            Me.TabCtrlClientes = New System.Windows.Forms.TabControl()
            Me.TabCadclientes = New System.Windows.Forms.TabPage()
            Me.BtnExcluir = New System.Windows.Forms.Button()
            Me.TabRelclientes = New System.Windows.Forms.TabPage()
            Me.GrpCtrlClientes.SuspendLayout()
            CType(Me.DtgClientes, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabCtrlClientes.SuspendLayout()
            Me.TabCadclientes.SuspendLayout()
            Me.TabRelclientes.SuspendLayout()
            Me.SuspendLayout()
            '
            'LblCidade
            '
            Me.LblCidade.Location = New System.Drawing.Point(16, 128)
            Me.LblCidade.Name = "LblCidade"
            Me.LblCidade.Size = New System.Drawing.Size(48, 16)
            Me.LblCidade.TabIndex = 8
            Me.LblCidade.Text = "Cidade:"
            '
            'BtnSair
            '
            Me.BtnSair.Location = New System.Drawing.Point(472, 256)
            Me.BtnSair.Name = "BtnSair"
            Me.BtnSair.Size = New System.Drawing.Size(72, 24)
            Me.BtnSair.TabIndex = 5
            Me.BtnSair.Text = "Sai&r"
            '
            'BtnIncluir
            '
            Me.BtnIncluir.Location = New System.Drawing.Point(128, 256)
            Me.BtnIncluir.Name = "BtnIncluir"
            Me.BtnIncluir.Size = New System.Drawing.Size(72, 24)
            Me.BtnIncluir.TabIndex = 2
            Me.BtnIncluir.Text = "I&ncluir"
            '
            'BtnPesquisar
            '
            Me.BtnPesquisar.Location = New System.Drawing.Point(16, 256)
            Me.BtnPesquisar.Name = "BtnPesquisar"
            Me.BtnPesquisar.Size = New System.Drawing.Size(72, 24)
            Me.BtnPesquisar.TabIndex = 1
            Me.BtnPesquisar.Text = "&Pesquisar"
            '
            'GrpCtrlClientes
            '
            Me.GrpCtrlClientes.Controls.Add(Me.TxtEmail)
            Me.GrpCtrlClientes.Controls.Add(Me.LblEmail)
            Me.GrpCtrlClientes.Controls.Add(Me.CboEstado)
            Me.GrpCtrlClientes.Controls.Add(Me.LblEstado)
            Me.GrpCtrlClientes.Controls.Add(Me.TxtCidade)
            Me.GrpCtrlClientes.Controls.Add(Me.LblCidade)
            Me.GrpCtrlClientes.Controls.Add(Me.TxtFone)
            Me.GrpCtrlClientes.Controls.Add(Me.LblFone)
            Me.GrpCtrlClientes.Controls.Add(Me.TxtEndereco)
            Me.GrpCtrlClientes.Controls.Add(Me.LblEndereco)
            Me.GrpCtrlClientes.Controls.Add(Me.TxtNome)
            Me.GrpCtrlClientes.Controls.Add(Me.LblNome)
            Me.GrpCtrlClientes.Controls.Add(Me.TxtCodigo)
            Me.GrpCtrlClientes.Controls.Add(Me.LblCodigo)
            Me.GrpCtrlClientes.Location = New System.Drawing.Point(16, 16)
            Me.GrpCtrlClientes.Name = "GrpCtrlClientes"
            Me.GrpCtrlClientes.Size = New System.Drawing.Size(528, 224)
            Me.GrpCtrlClientes.TabIndex = 0
            Me.GrpCtrlClientes.TabStop = False
            '
            'TxtEmail
            '
            Me.TxtEmail.Location = New System.Drawing.Point(16, 192)
            Me.TxtEmail.Name = "TxtEmail"
            Me.TxtEmail.Size = New System.Drawing.Size(496, 20)
            Me.TxtEmail.TabIndex = 13
            '
            'LblEmail
            '
            Me.LblEmail.Location = New System.Drawing.Point(16, 176)
            Me.LblEmail.Name = "LblEmail"
            Me.LblEmail.Size = New System.Drawing.Size(40, 16)
            Me.LblEmail.TabIndex = 12
            Me.LblEmail.Text = "E-mail:"
            '
            'CboEstado
            '
            Me.CboEstado.Location = New System.Drawing.Point(400, 144)
            Me.CboEstado.Name = "CboEstado"
            Me.CboEstado.Size = New System.Drawing.Size(112, 21)
            Me.CboEstado.TabIndex = 11
            '
            'LblEstado
            '
            Me.LblEstado.Location = New System.Drawing.Point(400, 128)
            Me.LblEstado.Name = "LblEstado"
            Me.LblEstado.Size = New System.Drawing.Size(48, 16)
            Me.LblEstado.TabIndex = 10
            Me.LblEstado.Text = "Estado:"
            '
            'TxtCidade
            '
            Me.TxtCidade.Location = New System.Drawing.Point(16, 144)
            Me.TxtCidade.Name = "TxtCidade"
            Me.TxtCidade.Size = New System.Drawing.Size(264, 20)
            Me.TxtCidade.TabIndex = 9
            '
            'TxtFone
            '
            Me.TxtFone.Location = New System.Drawing.Point(400, 96)
            Me.TxtFone.Name = "TxtFone"
            Me.TxtFone.Size = New System.Drawing.Size(112, 20)
            Me.TxtFone.TabIndex = 7
            '
            'LblFone
            '
            Me.LblFone.Location = New System.Drawing.Point(400, 80)
            Me.LblFone.Name = "LblFone"
            Me.LblFone.Size = New System.Drawing.Size(40, 16)
            Me.LblFone.TabIndex = 6
            Me.LblFone.Text = "Fone:"
            '
            'TxtEndereco
            '
            Me.TxtEndereco.Location = New System.Drawing.Point(16, 96)
            Me.TxtEndereco.Name = "TxtEndereco"
            Me.TxtEndereco.Size = New System.Drawing.Size(360, 20)
            Me.TxtEndereco.TabIndex = 5
            '
            'LblEndereco
            '
            Me.LblEndereco.Location = New System.Drawing.Point(16, 80)
            Me.LblEndereco.Name = "LblEndereco"
            Me.LblEndereco.Size = New System.Drawing.Size(56, 16)
            Me.LblEndereco.TabIndex = 4
            Me.LblEndereco.Text = "Endereço:"
            '
            'TxtNome
            '
            Me.TxtNome.Location = New System.Drawing.Point(128, 48)
            Me.TxtNome.Name = "TxtNome"
            Me.TxtNome.Size = New System.Drawing.Size(384, 20)
            Me.TxtNome.TabIndex = 3
            '
            'LblNome
            '
            Me.LblNome.Location = New System.Drawing.Point(128, 32)
            Me.LblNome.Name = "LblNome"
            Me.LblNome.Size = New System.Drawing.Size(40, 16)
            Me.LblNome.TabIndex = 2
            Me.LblNome.Text = "Nome:"
            '
            'TxtCodigo
            '
            Me.TxtCodigo.Enabled = False
            Me.TxtCodigo.Location = New System.Drawing.Point(16, 48)
            Me.TxtCodigo.Name = "TxtCodigo"
            Me.TxtCodigo.Size = New System.Drawing.Size(56, 20)
            Me.TxtCodigo.TabIndex = 1
            '
            'LblCodigo
            '
            Me.LblCodigo.Location = New System.Drawing.Point(16, 32)
            Me.LblCodigo.Name = "LblCodigo"
            Me.LblCodigo.Size = New System.Drawing.Size(48, 16)
            Me.LblCodigo.TabIndex = 0
            Me.LblCodigo.Text = "Código:"
            '
            'DtgClientes
            '
            Me.DtgClientes.DataMember = ""
            Me.DtgClientes.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.DtgClientes.Location = New System.Drawing.Point(8, 48)
            Me.DtgClientes.Name = "DtgClientes"
            Me.DtgClientes.Size = New System.Drawing.Size(536, 240)
            Me.DtgClientes.TabIndex = 1
            '
            'BtnClientes
            '
            Me.BtnClientes.Location = New System.Drawing.Point(8, 16)
            Me.BtnClientes.Name = "BtnClientes"
            Me.BtnClientes.Size = New System.Drawing.Size(120, 24)
            Me.BtnClientes.TabIndex = 0
            Me.BtnClientes.Text = "Relação de Clientes"
            '
            'BtnSalvar
            '
            Me.BtnSalvar.Location = New System.Drawing.Point(352, 256)
            Me.BtnSalvar.Name = "BtnSalvar"
            Me.BtnSalvar.Size = New System.Drawing.Size(72, 24)
            Me.BtnSalvar.TabIndex = 4
            Me.BtnSalvar.Text = "&Salvar"
            '
            'TabCtrlClientes
            '
            Me.TabCtrlClientes.Controls.Add(Me.TabCadclientes)
            Me.TabCtrlClientes.Controls.Add(Me.TabRelclientes)
            Me.TabCtrlClientes.Location = New System.Drawing.Point(16, 16)
            Me.TabCtrlClientes.Name = "TabCtrlClientes"
            Me.TabCtrlClientes.SelectedIndex = 0
            Me.TabCtrlClientes.Size = New System.Drawing.Size(560, 320)
            Me.TabCtrlClientes.TabIndex = 0
            '
            'TabCadclientes
            '
            Me.TabCadclientes.Controls.Add(Me.BtnSair)
            Me.TabCadclientes.Controls.Add(Me.BtnSalvar)
            Me.TabCadclientes.Controls.Add(Me.BtnExcluir)
            Me.TabCadclientes.Controls.Add(Me.BtnIncluir)
            Me.TabCadclientes.Controls.Add(Me.BtnPesquisar)
            Me.TabCadclientes.Controls.Add(Me.GrpCtrlClientes)
            Me.TabCadclientes.Location = New System.Drawing.Point(4, 22)
            Me.TabCadclientes.Name = "TabCadclientes"
            Me.TabCadclientes.Size = New System.Drawing.Size(552, 294)
            Me.TabCadclientes.TabIndex = 0
            Me.TabCadclientes.Text = "Cadastro de Clientes"
            '
            'BtnExcluir
            '
            Me.BtnExcluir.Location = New System.Drawing.Point(240, 256)
            Me.BtnExcluir.Name = "BtnExcluir"
            Me.BtnExcluir.Size = New System.Drawing.Size(72, 24)
            Me.BtnExcluir.TabIndex = 3
            Me.BtnExcluir.Text = "&Excluir"
            '
            'TabRelclientes
            '
            Me.TabRelclientes.Controls.Add(Me.DtgClientes)
            Me.TabRelclientes.Controls.Add(Me.BtnClientes)
            Me.TabRelclientes.Location = New System.Drawing.Point(4, 22)
            Me.TabRelclientes.Name = "TabRelclientes"
            Me.TabRelclientes.Size = New System.Drawing.Size(552, 294)
            Me.TabRelclientes.TabIndex = 1
            Me.TabRelclientes.Text = "Relação de Clientes"
            '
            'FormClientes
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.ClientSize = New System.Drawing.Size(592, 350)
            Me.Controls.Add(Me.TabCtrlClientes)
            Me.Name = "FormClientes"
            Me.Text = "Cadastro de Clientes"
            Me.GrpCtrlClientes.ResumeLayout(False)
            Me.GrpCtrlClientes.PerformLayout()
            CType(Me.DtgClientes, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabCtrlClientes.ResumeLayout(False)
            Me.TabCadclientes.ResumeLayout(False)
            Me.TabRelclientes.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
#End Region

        Private Sub LimpaCampos()
            With Me
                mCliCod = 0
                .TxtCodigo.Text = ""
                .TxtNome.Text = ""
                .TxtEndereco.Text = ""
                .TxtCidade.Text = ""
                .CboEstado.Text = ""
                .TxtFone.Text = ""
                .TxtEmail.Text = ""
                .TxtNome.Focus()
            End With
        End Sub

        Private Sub BtnPesquisarClick(sender As System.Object, e As System.EventArgs) Handles BtnPesquisar.Click
            Dim oCliente As New Clientes
            If TxtNome.Text <> "" Then
                With Me
                    .TxtCodigo.Text = ""
                    .TxtEndereco.Text = ""
                    .TxtCidade.Text = ""
                    .CboEstado.Text = ""
                    .TxtFone.Text = ""
                    .TxtEmail.Text = ""
                End With
                oCliente.ListaCliente(TxtNome.Text)
            Else
                MsgBox("Por favor, informe um nome para um cliente!", MsgBoxStyle.Information, "Cadstro de Clientes")
                Exit Sub
            End If
            If oCliente.mErro = "" Then
                With Me
                    mCliCod = oCliente.Codigo
                    .TxtCodigo.Text = oCliente.Codigo
                    .TxtNome.Text = oCliente.Nome
                    .TxtEndereco.Text = oCliente.Endereco
                    .TxtCidade.Text = oCliente.Cidade
                    .CboEstado.Text = oCliente.Estado
                    .TxtFone.Text = oCliente.Telefone
                    .TxtEmail.Text = oCliente.Email
                End With
            Else
                MsgBox(oCliente.mErro, MsgBoxStyle.Information, "Cadastro de Clientes")
                Exit Sub
            End If
            If oCliente.Codigo = 0 Then
                MsgBox("Cliente não cadastrado com esse nome!", MsgBoxStyle.Information, "Cadastro de Clientes")
            End If
        End Sub

        Private Sub BtnClientesClick(sender As System.Object, e As System.EventArgs) Handles BtnClientes.Click
            Dim oClientes As New Clientes
            Dim ds As DataSet
            Try
                ds = oClientes.ListaTodosClientes
                Me.DtgClientes.DataSource = ds
            Catch Excecao As Exception
                MsgBox(oClientes.mErro, MsgBoxStyle.Information, "Cadastro de Clientes")
            End Try
        End Sub

        Private Sub BtnIncluirClick(sender As System.Object, e As System.EventArgs) Handles BtnIncluir.Click
            LimpaCampos()
        End Sub

        Private Sub BtnSalvarClick(sender As System.Object, e As System.EventArgs) Handles BtnSalvar.Click
            If Me.TxtNome.Text = "" Then
                MsgBox("Por favor, informe um nome para este cliente.", MsgBoxStyle.Information, "Cadastro de Clientes")
                TxtNome.Focus()
                Exit Sub
            ElseIf TxtEndereco.Text = "" Then
                MsgBox("Por favor, informe o endereço do cliente.", MsgBoxStyle.Information, "Cadastro de Clientes")
                TxtEndereco.Focus()
                Exit Sub
            ElseIf TxtCidade.Text = "" Then
                MsgBox("Por favor, informe a cidade do cliente.", MsgBoxStyle.Information, "Cadastro de Clientes")
                TxtCidade.Focus()
                Exit Sub
            ElseIf CboEstado.Text = "" Then
                MsgBox("Por favor, informe o Estado do cliente.", MsgBoxStyle.Information, "Cadastro de Clientes")
                CboEstado.Focus()
                Exit Sub
            ElseIf TxtFone.Text = "" Then
                MsgBox("Por favor, informe o telefone do cliente.", MsgBoxStyle.Information, "Cadastro de Clientes")
                TxtFone.Focus()
                Exit Sub
            Else
                If mCliCod <> 0 Then
                    Dim oClientes As New Clientes
                    oClientes.AtualizaCliente(TxtCodigo.Text, TxtNome.Text, TxtEndereco.Text, TxtCidade.Text, CboEstado.Text, TxtFone.Text, TxtEmail.Text)
                    If oClientes.mErro = "" Then
                        MsgBox("Dados atualizados com sucesso!", MsgBoxStyle.Information, "Cadastro de Clientes")
                        Exit Sub
                    Else
                        MsgBox("Erro ao atualizar dados do cliente!", MsgBoxStyle.Information, "Cadastro de Clientes")
                        Exit Sub
                    End If
                Else
                    'Incluir Novo Cliente
                    Dim oClientes As New Clientes
                    oClientes.IncluirNovoCliente(TxtNome.Text, TxtEndereco.Text, TxtCidade.Text, CboEstado.Text, TxtFone.Text, TxtEmail.Text)
                    If oClientes.mErro = "" Then
                        MsgBox("Cliente incluído com sucesso!", MsgBoxStyle.Information, "Cadastro de Clientes")
                        Exit Sub
                    Else
                        MsgBox("Erro ao incluir cliente no banco de dados.", MsgBoxStyle.Information, "Cadastro de Clientes")
                        Exit Sub
                    End If
                End If
            End If
        End Sub

        Private Sub BtnExcluirClick(sender As System.Object, e As System.EventArgs) Handles BtnExcluir.Click
            Dim oCliente As New Clientes
            Dim Opcao As String
            If TxtCodigo.Text <> "" Then
                Opcao = MsgBox("Confirma a Exclusão deste cliente?", MsgBoxStyle.YesNo, "Cadastro de Clientes")
                If Opcao = 6 Then
                    oCliente.ExcluirCliente(CInt(TxtCodigo.Text))
                    If oCliente.mErro <> "" Then
                        MsgBox("Erro ao excluir o cliente!" & vbCrLf & oCliente.mErro, MsgBoxStyle.Information, "Cadastro de Clientes")
                        Exit Sub
                    Else
                        MsgBox("Cliente excluído com sucesso.", MsgBoxStyle.Information, "Cadsatro de Clientes")
                        LimpaCampos()
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
            Else
                MsgBox("Selecione o cliente a ser excluído usando o botão <Pesquisar>", MsgBoxStyle.Information, "Cadastro de Clientes")
            End If
        End Sub

        Private Sub FormClientesLoad(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
            Dim estados() = {"AC", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MG", "MT", "MS", "PB", "PE", "SP", "RJ", "RN", "RS"}
            CboEstado.DataSource = estados
            CboEstado.SelectedIndex = -1
        End Sub

        Private Sub TxtNomeKeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TxtNome.KeyPress
            'Ao pressionar a tecla ENTER (Return) o foco vai para o próximo controle
            If e.KeyChar = Convert.ToChar(Keys.Return) Then
                e.Handled = True
                TxtEndereco.Focus()
            End If
        End Sub

        Private Sub BtnSairClick(sender As Object, e As EventArgs) Handles BtnSair.Click
            End
        End Sub
    End Class
End Namespace
