/*
 * Created by SharpDevelop.
 * User: LEANDRO VIEIRA
 * Date: 9/5/2005
 * Time: 12:49
 *
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace NavegadorSharp
{
    /// <summary>
    /// Description of MainForm.
    /// </summary>
    public class MainForm : Form
    {
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGrid dataGrid1;
        private NavegadorSharp.UserControl1 bar1;
        private System.Data.DataSet dataSet1;
        private System.Data.SqlClient.SqlDataAdapter sqlDataAdapter1;
        private System.Data.SqlClient.SqlConnection sqlConnection1;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        public static void Main()
        {
            MainForm fMainForm = new MainForm();
            fMainForm.ShowDialog();
        }

        public MainForm()
        {
            //
            // The InitializeComponent() call is required for Windows Forms designer support.
            //
            InitializeComponent();

            //
            // TODO: Add constructor code after the InitializeComponent() call.
            //
        }

        #region Windows Forms Designer generated code
        /// <summary>
        /// This method is required for Windows Forms designer support.
        /// Do not change the method contents inside the source code editor. The Forms designer might
        /// not be able to load this method if it was changed manually.
        /// </summary>
        private void InitializeComponent()
        {
            this.sqlConnection1 = new System.Data.SqlClient.SqlConnection();
            this.sqlDataAdapter1 = new System.Data.SqlClient.SqlDataAdapter();
            this.dataSet1 = new System.Data.DataSet();
            this.bar1 = new NavegadorSharp.UserControl1();
            this.dataGrid1 = new System.Windows.Forms.DataGrid();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).BeginInit();
            this.SuspendLayout();
            //
            // dataSet1
            //
            this.dataSet1.DataSetName = "NewDataSet";
            this.dataSet1.Locale = new System.Globalization.CultureInfo("pt-BR");
            //
            // bar1
            //
            this.bar1.BindingObject = this.dataGrid1;
            this.bar1.Location = new System.Drawing.Point(88, 16);
            this.bar1.Name = "bar1";
            this.bar1.Size = new System.Drawing.Size(352, 24);
            this.bar1.TabIndex = 0;
            //
            // dataGrid1
            //
            this.dataGrid1.DataMember = "";
            this.dataGrid1.DataSource = this.dataSet1;
            this.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.dataGrid1.Location = new System.Drawing.Point(8, 48);
            this.dataGrid1.Name = "dataGrid1";
            this.dataGrid1.Size = new System.Drawing.Size(528, 264);
            this.dataGrid1.TabIndex = 3;
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(8, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 24);
            this.button1.TabIndex = 1;
            this.button1.Text = "Query";
            this.button1.Click += new System.EventHandler(this.Button1Click);
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(448, 16);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(88, 24);
            this.button2.TabIndex = 2;
            this.button2.Text = "Atualizar";
            this.button2.Click += new System.EventHandler(this.Button2Click);
            //
            // MainForm
            //
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 14);
            this.ClientSize = new System.Drawing.Size(544, 327);
            this.Controls.Add(this.dataGrid1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.bar1);
            this.Name = "MainForm";
            this.Text = "NavegadorSharp Demo";
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        // Execute the query
        void Button1Click(object sender, EventArgs e)
        {
            sqlDataAdapter1.Fill(dataSet1);
            bar1.UpdatePosChange();
        }

        // Update
        void Button2Click(object sender, System.EventArgs e)
        {
            if (dataSet1.HasChanges())
            {
                DataSet Changes = dataSet1.GetChanges();
                sqlDataAdapter1.Update(Changes);
                dataSet1.AcceptChanges();
            }
        }
    }
}
