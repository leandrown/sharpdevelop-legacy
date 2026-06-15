using System;
// 
// Created by SharpDevelop.
// User: Leandro Vieira
// Date: 6/7/2005
// Time: 08:45
// 
// To change this template use Tools | Options | Coding | Edit Standard Headers.
// 
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Windows.Forms;

namespace AcessoDados.AcessoDados
{
    public class MainForm : Form
    {
        private Button BtnSQL;
        private DataGrid DtgDados;
        private Button BtnOleDb;

        public static void Main()
        {
            var fMainForm = new MainForm();
            fMainForm.ShowDialog();
        }

        public MainForm() : base()
        {
            // 
            // The Me.InitializeComponent call is required for Windows Forms designer support.
            // 
            InitializeComponent();
            // 
            // TODO : Add constructor code after InitializeComponents
            // 
        }

        #region  Windows Forms Designer generated code 
        // This method is required for Windows Forms designer support.
        // Do not change the method contents inside the source code editor. The Forms designer might
        // not be able to load this method if it was changed manually.
        private void InitializeComponent()
        {
            BtnOleDb = new Button();
            DtgDados = new DataGrid();
            BtnSQL = new Button();
            ((System.ComponentModel.ISupportInitialize)DtgDados).BeginInit();
            SuspendLayout();
            // 
            // BtnOleDb
            // 
            BtnOleDb.Location = new Point(496, 344);
            BtnOleDb.Name = "BtnOleDb";
            BtnOleDb.Size = new Size(80, 32);
            BtnOleDb.TabIndex = 2;
            BtnOleDb.Text = "OleDb";
            BtnOleDb.Click += BtnOleDbClick;
            // 
            // DtgDados
            // 
            DtgDados.DataMember = "";
            DtgDados.HeaderForeColor = SystemColors.ControlText;
            DtgDados.Location = new Point(8, 8);
            DtgDados.Name = "DtgDados";
            DtgDados.Size = new Size(568, 320);
            DtgDados.TabIndex = 0;
            // 
            // BtnSQL
            // 
            BtnSQL.Location = new Point(400, 344);
            BtnSQL.Name = "BtnSQL";
            BtnSQL.Size = new Size(80, 32);
            BtnSQL.TabIndex = 1;
            BtnSQL.Text = "SQL";
            BtnSQL.Click += BtnSQLClick;
            // 
            // MainForm
            // 
            AutoScaleBaseSize = new Size(5, 13);
            ClientSize = new Size(584, 390);
            Controls.Add(BtnOleDb);
            Controls.Add(BtnSQL);
            Controls.Add(DtgDados);
            Name = "MainForm";
            Text = "Acesso a Base de Dados com Código Independente";
            ((System.ComponentModel.ISupportInitialize)DtgDados).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private void RetornaDados(string providerName, string connName)
        {
            var factory = DbProviderFactories.GetFactory(providerName);
            using (var conn = factory.CreateConnection())
            using (var da = factory.CreateDataAdapter())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings[connName].ConnectionString;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM Pedidos";
                    da.SelectCommand = cmd;
                    var ds = new DataSet();
                    da.Fill(ds);
                    DtgDados.DataSource = ds.Tables[0].DefaultView;
                }
            }
        }

        private void BtnSQLClick(object sender, EventArgs e)
        {
            DtgDados.CaptionText = "Provedor SQL .NET";
            // Chama a função independente do provedor para retornar dados
            RetornaDados("System.Data.SqlClient", "SqlConn");
        }

        private void BtnOleDbClick(object sender, EventArgs e)
        {
            DtgDados.CaptionText = "Provedor OLE DB .NET";
            // Chama a função independente do provedor para retornar dados
            RetornaDados("System.Data.OleDb", "AccessConn");
        }
    }
}