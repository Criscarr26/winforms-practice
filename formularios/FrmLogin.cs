using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Nest;
namespace FDPSS06
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        string password;

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            this.Text = "login";
            this.KeyPreview = true;
        }

        private void FrmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Application.Exit();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    if (txtPassword.Text.Trim() == password)
                    {
                        FrmMenu frm = new FrmMenu();
                        frm.Show();
                    }                   
                }
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true; ;
                if (txtUsuario.Text.Trim() != string.Empty)
                {
                    txtPassword.Focus();
                }
            }
        }

        private void txtUsuario_Leave(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() != string.Empty)
            {
                BuscarUsuario(txtUsuario.Text);
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true; ;
                if (txtPassword.Text.Trim() != string.Empty)
                {
                    btnAceptar.Focus();
                }
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            btnAceptar.PerformClick();
        }

        private void BuscarUsuario(string CualUsuario)
        {
            // Consulta parametrizada para evitar inyeccion SQL
            string miQuery = "SELECT CLAVE FROM USUARIO WHERE NOMBRECORTO = @usuario";

            using (SqlConnection cnx = new SqlConnection(cnn.db))
            using (SqlCommand cmd = new SqlCommand(miQuery, cnx))
            {
                cmd.Parameters.AddWithValue("@usuario", CualUsuario);
                cnx.Open();

                using (SqlDataReader rcd = cmd.ExecuteReader())
                {
                    if (rcd.Read())
                    {
                        password = rcd["CLAVE"].ToString();
                    }
                }
            }
        }
    }
}
