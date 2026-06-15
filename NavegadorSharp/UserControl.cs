/*
 * Created by SharpDevelop.
 * User: LEANDRO VIEIRA
 * Date: 9/5/2005
 * Time: 10:22
 *
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data;

namespace NavegadorSharp
{
    /// <summary>
    /// Description of UserControl1.
    /// </summary>
    public class UserControl1 : System.Windows.Forms.UserControl
    {
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox txtStatus;
        public UserControl1()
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
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // txtStatus
            //
            this.txtStatus.Location = new System.Drawing.Point(64, 0);
            this.txtStatus.MaxLength = 10;
            this.txtStatus.Multiline = true;
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(128, 24);
            this.txtStatus.TabIndex = 7;
            this.txtStatus.Text = "";
            //
            // button4
            //
            this.button4.Location = new System.Drawing.Point(192, 0);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(32, 24);
            this.button4.TabIndex = 3;
            this.button4.Text = ">";
            this.button4.Click += new System.EventHandler(this.Button4Click);
            //
            // button5
            //
            this.button5.Location = new System.Drawing.Point(256, 0);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(32, 24);
            this.button5.TabIndex = 4;
            this.button5.Text = "—";
            this.button5.Click += new System.EventHandler(this.Button5Click);
            //
            // button6
            //
            this.button6.Location = new System.Drawing.Point(288, 0);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(32, 24);
            this.button6.TabIndex = 5;
            this.button6.Text = "+";
            this.button6.Click += new System.EventHandler(this.Button6Click);
            //
            // button7
            //
            this.button7.Location = new System.Drawing.Point(320, 0);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(32, 24);
            this.button7.TabIndex = 6;
            this.button7.Text = "x";
            this.button7.Click += new System.EventHandler(this.Button7Click);
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(32, 24);
            this.button1.TabIndex = 0;
            this.button1.Text = "<<";
            this.button1.Click += new System.EventHandler(this.Button1Click);
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(32, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(32, 24);
            this.button2.TabIndex = 1;
            this.button2.Text = "<";
            this.button2.Click += new System.EventHandler(this.Button2Click);
            //
            // button3
            //
            this.button3.Location = new System.Drawing.Point(224, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(32, 24);
            this.button3.TabIndex = 2;
            this.button3.Text = ">>";
            this.button3.Click += new System.EventHandler(this.Button3Click);
            //
            // UserControl1
            //
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(352, 24);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            this.ResumeLayout(false);
        }
        #endregion

        #region Properties
        private DataTable FTable;
        private Control FBindingObject;

        [Description("Table to navigate"), DefaultValue(null), Category("Data")]
        public DataTable Table
        {
            get
            {
                return FTable;
            }
            set
            {
                FTable = value;
                UpdatePosChange();
            }
        }
        [Description("Control that holds the components to bind to"), DefaultValue(null), Category("Data")]
        public Control BindingObject
        {
            get
            {
                return FBindingObject;
            }
            set
            {
                FBindingObject = value;
                UpdatePosChange();
            }
        }

        #endregion

        #region Utility Functions

        ///<summary>
        /// Get the binder for the control and DataTable
        /// </summary>
        /// <returns>The Binder or null if unavailable</returns>
        private BindingManagerBase GetBinder()
        {
            BindingManagerBase Bnd = null;
            if ((FBindingObject != null) & (FTable != null))
            {
                if ((FBindingObject.BindingContext != null))
                {
                    Bnd = FBindingObject.BindingContext[FTable];
                }
            }
            return Bnd;
        }

        /// <summary>
        /// Cancel edit mode
        /// </summary>
        private void CancelEdit()
        {
            BindingManagerBase Bnd = GetBinder();
            if ((Bnd != null))
            {
                Bnd.CancelCurrentEdit();
                UpdatePosChange();
            }
        }

        ///<summary>
        ///Update status indicator
        ///</summary>
        public void UpdatePosChange()
        {
            BindingManagerBase Bnd = GetBinder();
            if ((Bnd != null))
            {
                txtStatus.Text = string.Format("{0} / {1}", Bnd.Position + 1, Bnd.Count);
            }
            else
            {
                txtStatus.Text = "";
            }
        }
        #endregion

        #region Button click events
        private void Button1Click(object sender, System.EventArgs e)
        {
            BindingManagerBase Bnd = GetBinder();
            if (Bnd != null)
            {
                Bnd.Position = 0;
                UpdatePosChange();
            }
        }

        private void Button2Click(object sender, System.EventArgs e)
        {
            BindingManagerBase Bnd = GetBinder();
            if (Bnd != null)
            {
                Bnd.Position = Math.Max(Bnd.Position - 1, 0);
                UpdatePosChange();
            }
        }

        private void Button3Click(object sender, System.EventArgs e)
        {
            BindingManagerBase Bnd = GetBinder();
            if (Bnd != null)
            {
                Bnd.Position = Math.Max(Bnd.Position + 1, Bnd.Count);
                UpdatePosChange();
            }
        }

        private void Button4Click(object sender, System.EventArgs e)
        {
            BindingManagerBase Bnd = GetBinder();
            if (Bnd != null)
            {
                Bnd.Position = Bnd.Count;
                UpdatePosChange();
            }
        }

        private void Button5Click(object sender, System.EventArgs e)
        {
            BindingManagerBase Bnd = GetBinder();
            if (Bnd != null)
            {
                Bnd.RemoveAt(Bnd.Position);
                UpdatePosChange();
            }
        }

        private void Button6Click(object sender, System.EventArgs e)
        {
            BindingManagerBase Bnd = GetBinder();
            if ((Bnd != null))
            {
                Bnd.AddNew();
                UpdatePosChange();
            }
        }

        private void Button7Click(object sender, System.EventArgs e)
        {
            CancelEdit();
        }
        #endregion

        #region Component Events
        private void UserControl1_Load(object sender, System.EventArgs e)
        {
            UpdatePosChange();
        }
        #endregion
    }
}
