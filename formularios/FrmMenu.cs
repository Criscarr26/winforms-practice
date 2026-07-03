using DocumentFormat.OpenXml.ExtendedProperties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Application = System.Windows.Forms.Application;

namespace FDPSS06
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            this.Text = "Menu General";
            this.KeyPreview = true;
        }

        private void FrmMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCalcularEdad frm = new FrmCalcularEdad();
            frm.Show();
        }

        private void transferenciaDeLlamadasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTransferir frm = new FrmTransferir();
            frm.Show();
        }      
                
        private void manejoDeImagenesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmImagen frm = new FrmImagen();
            frm.Show();
        }

        private void archivoLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frmtexto frm = new Frmtexto();
            frm.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
