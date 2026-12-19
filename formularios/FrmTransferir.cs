using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FDPSS06
{
    public partial class FrmTransferir : Form
    {
        public FrmTransferir()
        {
            InitializeComponent();
        }

        private void FrmTransferir_Load(object sender, EventArgs e)
        {
            this.Text = "Transferir llamadas";
            this.KeyPreview = true;
        }

        private void FrmTransferir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void TxtExtension_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter) 
            {
                e.Handled = true;
                if(TxtExtension.Text.Trim() != string.Empty)
                {
                    btnTransferir.Focus();
                }
            }
        }

        private void btnTransferir_Click(object sender, EventArgs e)
        {
            Transferida_Hacia(TxtExtension.Text);
        }
        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            TxtExtension.Clear();
            lblExtension.Text = "";
            TxtExtension.Focus();
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Transferida_Hacia(string numExtension)
        {
            int extension;
            if (!int.TryParse(numExtension, out extension) || extension < 0 || extension > 9)
            {
                MessageBox.Show("Enter an extension from 0 to 9.", "Invalid extension", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtExtension.Focus();
                return;
            }

            string[] departments =
            {
                "Main switchboard", "Sales", "Billing", "Marketing", "Distribution and dispatch",
                "Accounting", "Finance", "Operations", "Warehouse", "Production"
            };
            lblExtension.Text = "Transfer to " + departments[extension];
        }
    }
}
