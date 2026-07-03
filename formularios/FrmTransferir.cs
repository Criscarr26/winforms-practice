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
            int extension = Convert.ToInt32(numExtension);

            switch (extension)
            {
                case 0:
                    lblExtension.Text = "transferir a la Central telefonica";
                    break;

                case 1:
                    lblExtension.Text = "transferir a Departamento de Ventas";
                    break;

                case 2:
                    lblExtension.Text = "transferir a Departamento de Cobro";
                    break;

                case 3:
                    lblExtension.Text = "transferir a Departamento de Mercadeo";
                    break;

                case 4:
                    lblExtension.Text = "transferir a Distribucion y Despacho";
                    break;

                case 5:
                    lblExtension.Text = "transferir a contabilidad";
                    break;

                case 6:
                    lblExtension.Text = "transferir a Finanzas";
                    break;

                case 7:
                    lblExtension.Text = "transferir a Operaciones";
                    break;

                case 8:
                    lblExtension.Text = "transferir a Almacen";
                    break;

                case 9:
                    lblExtension.Text = "transferir a Produccion";
                    break;
            }
        }                
    }
}
