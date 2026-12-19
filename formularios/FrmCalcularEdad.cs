using System;
using System.Windows.Forms;

namespace FDPSS06 
{
    public partial class FrmCalcularEdad : Form
    {
        public FrmCalcularEdad()
        {
            InitializeComponent();
        }

        private void FrmCalcularEdad_Load(object sender, EventArgs e)
        {
            this.Text = "Calcular Edad"; // cambio del titulo del formulario ejecutado, nunca en desarrollo, solo cambia en ejecucion
            this.KeyPreview = true; // activacion de las teclas de funciones,(solo si es true), para que ESC (en este caso) funcione, pero se activan todas
        }

        private void FrmCalcularEdad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) // Aqui pregunta si la letra ESC fue presionada
            {
                this.Close(); // El formulario cierra
            }

        }
            
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularEdad(TxtFecha.Text);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            TxtFecha.Clear();
            LblEdad.Text = "";
            TxtFecha.Focus();
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CalcularEdad(string data)
        {
            try
            {
                LblEdad.Text = AgeCalculator.Calculate(data.Trim(), DateTime.Today).ToString();
            }
            catch (Exception exception) when (exception is FormatException || exception is ArgumentOutOfRangeException)
            {
                MessageBox.Show(exception.Message, "Invalid date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtFecha.Focus();
            }
        }

        private void TxtFecha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (TxtFecha.Text.Trim() != string.Empty)
                {
                    btnCalcular.Focus();
                }
            }
        }              
    }
}
