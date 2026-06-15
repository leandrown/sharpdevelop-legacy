'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 30/6/2005
' Time: 20:52
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'

Imports System
Imports System.Data
Imports System.Data.Common
Imports System.Data.OleDb
Imports System.Configuration

Namespace CadastroClientesClass
    Public Class Clientes
        Inherits AcessoBD
        'Propriedades do objeto cliente
        Public mCodigo As Integer
        Private mNome As String
        Private mEndereco As String
        Private mCidade As String
        Private mEstado As String
        Private mTelefone As String
        Private mEmail As String
        Public mErro As String
        Private m_Clientes As DataTable
        'Variáveis usadas no projeto
        Dim strConexaoOleDb As String
        Dim conexaoOleDb As OleDbConnection
        Dim comandoOleDb As OleDbCommand
        Dim drOleDb As OleDbDataReader
        Dim daOleDb As OleDbDataAdapter
        Dim dsOleDb As DataSet

        ' Modern way to get connection string
        Private Function GetConnectionString() As String
            Try
                ' Modern approach using ConfigurationManager
                Return ConfigurationManager.ConnectionStrings("strConexaoBD").ConnectionString
            Catch ex As Exception
                ' Fallback for backwards compatibility
                Return ConfigurationManager.AppSettings("strConexaoBD")
            End Try
        End Function

        Public Property Codigo() As Integer
            Get
                Return mCodigo
            End Get
            Set(Value As Integer)
                mCodigo = Value
            End Set
        End Property

        Public Property Nome() As String
            Get
                Return mNome
            End Get
            Set(Value As String)
                mNome = Value
            End Set
        End Property

        Public Property Endereco() As String
            Get
                Return mEndereco
            End Get
            Set(Value As String)
                mEndereco = Value
            End Set
        End Property

        Public Property Cidade() As String
            Get
                Return mCidade
            End Get
            Set(Value As String)
                mCidade = Value
            End Set
        End Property

        Public Property Estado() As String
            Get
                Return mEstado
            End Get
            Set(Value As String)
                mEstado = Value
            End Set
        End Property

        Public Property Telefone() As String
            Get
                Return mTelefone
            End Get
            Set(Value As String)
                mTelefone = Value
            End Set
        End Property

        Public Property Email() As String
            Get
                Return mEmail
            End Get
            Set(Value As String)
                mEmail = Value
            End Set
        End Property

        Public Property Erro() As String
            Get
                Return mErro
            End Get
            Set(Value As String)
                mErro = Value
            End Set
        End Property

        Public Property mClientes() As DataTable
            Get
                Return mClientes
            End Get
            Set(Valor As DataTable)
                mClientes = Valor
            End Set
        End Property

        Public Sub ListaCliente(Nome As String)
            Dim strConexaoOleDb As String = GetConnectionString()
            Dim strSQL As String = "SELECT * FROM Clientes WHERE Nome = '" & Nome & "'"
            Try
                conexaoOleDb = CriaConexaoOleDb(strConexaoOleDb)
                drOleDb = CriaDataReaderOleDb(conexaoOleDb, strSQL)
                While drOleDb.Read
                    If Not IsDBNull(drOleDb.Item("Codigo")) Then
                        mCodigo = drOleDb.Item("Codigo")
                    End If
                    If Not IsDBNull(drOleDb.Item("Nome")) Then
                        mNome = drOleDb.Item("Nome")
                    End If
                    If Not IsDBNull(drOleDb.Item("Endereco")) Then
                        mEndereco = drOleDb.Item("Endereco")
                    End If
                    If Not IsDBNull(drOleDb.Item("Cidade")) Then
                        mCidade = drOleDb.Item("Cidade")
                    End If
                    If Not IsDBNull(drOleDb.Item("Estado")) Then
                        mEstado = drOleDb.Item("Estado")
                    End If
                    If Not IsDBNull(drOleDb.Item("Telefone")) Then
                        mTelefone = drOleDb.Item("Telefone")
                    End If
                    If Not IsDBNull(drOleDb.Item("Email")) Then
                        mEmail = drOleDb.Item("Email")
                    End If
                End While
            Catch mExcecao As System.Exception
                mErro = mExcecao.ToString
                If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                    conexaoOleDb.Close()
                End If
            End Try
            If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                conexaoOleDb.Close()
            End If
        End Sub

        Function ListaTodosClientes() As DataSet
            Dim strConexaoOleDb As String = GetConnectionString()
            Dim strSQL As String = "SELECT * FROM Clientes"
            Try
                conexaoOleDb = CriaConexaoOleDb(strConexaoOleDb)
                daOleDb = CriaDataAdapterOleDb(conexaoOleDb, strSQL)
                comandoOleDb = CriaComandoOleDb(conexaoOleDb, strSQL)
                dsOleDb = CriaDataSetOleDb(daOleDb)
                Return dsOleDb
            Catch mExcecao As System.Exception
                mErro = mExcecao.ToString
                If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                    conexaoOleDb.Close()
                End If
                Return Nothing
            Finally
                If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                    conexaoOleDb.Close()
                End If
            End Try
        End Function

        Public Sub IncluirNovoCliente(Nome As String, ClienteEndereco As String, ClienteCidade As String, ClienteEstado As String, ClienteTelefone As String, ClienteEmail As String)
            Dim strConexaoOleDb As String = GetConnectionString()
            Dim strSQL As String = "INSERT INTO Clientes(Nome, Endereco, Cidade, Estado, Telefone, Email) VALUES(@Nome, @Endereco, @Cidade, @Estado, @Telefone, @Email)"
            Try
                conexaoOleDb = CriaConexaoOleDb(strConexaoOleDb)
                daOleDb = CriaDataAdapterOleDb(conexaoOleDb, strSQL)
                comandoOleDb = CriaComandoOleDb(conexaoOleDb, strSQL)
                comandoOleDb.Parameters.Add(New OleDbParameter("@Nome", OleDbType.VarChar, 50))
                comandoOleDb.Parameters("@Nome").Value = Nome
                comandoOleDb.Parameters.Add(New OleDbParameter("@Endereco", OleDbType.VarChar, 50))
                comandoOleDb.Parameters("@Endereco").Value = ClienteEndereco
                comandoOleDb.Parameters.Add(New OleDbParameter("@Cidade", OleDbType.VarChar, 50))
                comandoOleDb.Parameters("@Cidade").Value = ClienteCidade
                comandoOleDb.Parameters.Add(New OleDbParameter("@Estado", OleDbType.VarChar, 50))
                comandoOleDb.Parameters("@Estado").Value = ClienteEstado
                comandoOleDb.Parameters.Add(New OleDbParameter("@Telefone", OleDbType.VarChar, 50))
                comandoOleDb.Parameters("@Telefone").Value = ClienteTelefone
                comandoOleDb.Parameters.Add(New OleDbParameter("@Email", OleDbType.VarChar, 100))
                comandoOleDb.Parameters("@Email").Value = ClienteEmail
                comandoOleDb.ExecuteNonQuery()
            Catch mExcecao As System.Exception
                mErro = mExcecao.ToString
            Finally
                If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                    conexaoOleDb.Close()
                End If
            End Try
        End Sub

        Public Sub AtualizaCliente(Codigo As Integer, Nome As String, ClienteEndereco As String, ClienteCidade As String, ClienteEstado As String, ClienteTelefone As String, ClienteEmail As String)
            Dim strConexaoOleDb As String = GetConnectionString()
            Dim strSQL As String = "UPDATE Clientes SET Nome= " & Nome & ", Endereco = " & ClienteEndereco & ", Cidade = " & ClienteCidade & ", Estado = " & ClienteEstado & ", Telefone = " & ClienteTelefone & ", Email = " & ClienteEmail & " WHERE Codigo = " & Codigo & ""
            Try
                conexaoOleDb = CriaConexaoOleDb(strConexaoOleDb)
                daOleDb = CriaDataAdapterOleDb(conexaoOleDb, strSQL)
                comandoOleDb = CriaComandoOleDb(conexaoOleDb, strSQL)
                comandoOleDb.ExecuteNonQuery()
            Catch mExcecao As System.Exception
                mErro = mExcecao.ToString
            Finally
                If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                    conexaoOleDb.Close()
                End If
            End Try
        End Sub

        Public Sub ExcluirCliente(mCodigo As Integer)
            Dim strConexaoOledb As String = GetConnectionString()
            Dim strSQL As String = "DELETE FROM Clientes WHERE Codigo = " & mCodigo & ""
            Try
                conexaoOleDb = CriaConexaoOleDb(strConexaoOledb)
                daOleDb = CriaDataAdapterOleDb(conexaoOleDb, strSQL)
                comandoOleDb = CriaComandoOleDb(conexaoOleDb, strSQL)
                comandoOleDb.ExecuteNonQuery()
            Catch mExcecao As System.Exception
                mErro = mExcecao.ToString
            Finally
                If conexaoOleDb IsNot Nothing AndAlso conexaoOleDb.State = ConnectionState.Open Then
                    conexaoOleDb.Close()
                End If
            End Try
        End Sub
    End Class
End Namespace
