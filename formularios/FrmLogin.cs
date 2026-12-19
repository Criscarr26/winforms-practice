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
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Enter both username and password.", "Login required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text == password)
            {
                FrmMenu frm = new FrmMenu();
                frm.Show();
            }
            else
            {
                MessageBox.Show("The username or password is incorrect.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            password = null;
            if (string.IsNullOrWhiteSpace(cnn.db))
            {
                MessageBox.Show("Set the FDPSS06_SQL_CONNECTION environment variable to enable login.", "Database not configured", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            const string query = "SELECT CLAVE FROM USUARIO WHERE NOMBRECORTO = @usuario";
            try
            {
                using (SqlConnection connection = new SqlConnection(cnn.db))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@usuario", CualUsuario.Trim());
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) password = reader["CLAVE"].ToString();
                    }
                }
            }
            catch (SqlException exception)
            {
                MessageBox.Show("Could not connect to the configured login database. " + exception.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException exception)
            {
                MessageBox.Show(exception.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
