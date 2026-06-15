'
' Created by SharpDevelop.
' User: Leandro Vieira
' Date: 30/6/2005
' Time: 20:00
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'

Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.OleDb

Namespace CadastroClientesClass
    Public Class AcessoBD
        Function CriaConexaoOleDb(strConexao As String) As OleDbConnection
            Dim conexaoOleDb As OleDbConnection
            If strConexao.ToLower.IndexOf("provider=") >= 0 Then
                conexaoOleDb = New OleDbConnection(strConexao)
                conexaoOleDb.Open()
                Return conexaoOleDb
            End If
            Return Nothing
        End Function

        Function CriaDataReaderOleDb(conexaoOleDb As OleDbConnection, strSQl As String) As OleDb.OleDbDataReader
            Dim comando As New OleDbCommand(strSQl, conexaoOleDb)
            Dim dr As OleDbDataReader = comando.ExecuteReader(CommandBehavior.CloseConnection)
            comando.Dispose()
            Return dr
        End Function

        Function CriaDataAdapterOleDb(conexaoOleDb As OleDbConnection, strSQL As String) As OleDbDataAdapter
            Dim da As New OleDbDataAdapter(strSQL, conexaoOleDb)
            Return da
        End Function

        Function CriaDataSetOleDb(conexaoOledb As OleDbConnection, strSQL As String) As DataSet
            Dim da As New OleDbDataAdapter(strSQL, conexaoOledb)
            Dim ds As New DataSet
            da.Fill(ds)
            Return ds
        End Function

        Function CriaDataSetOleDb(da As OleDbDataAdapter, tabela As DataTable) As DataSet
            Dim ds As New DataSet
            da.Fill(tabela)
            Return ds
        End Function

        Function CriaDataSetOleDb(da As OleDbDataAdapter) As DataSet
            Dim ds As New DataSet
            da.Fill(ds)
            Return ds
        End Function

        Function CriaComandoOleDb(conexao As OleDbConnection, strSQL As String) As OleDbCommand
            Dim comando As OleDbCommand = conexao.CreateCommand()
            comando.CommandText = strSQL
            comando.CommandType = CommandType.Text
            Return comando
        End Function

        Sub PreencheTabela(tabela As DataTable, comando As OleDbCommand, da As OleDbDataAdapter)
            tabela.Clear()
            comando.ExecuteNonQuery()
            da.SelectCommand = comando
            da.Fill(tabela)
        End Sub
    End Class
End Namespace
