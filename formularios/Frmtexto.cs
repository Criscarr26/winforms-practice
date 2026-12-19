using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;

namespace FDPSS06
{
    public partial class Frmtexto : Form
    {
        public Frmtexto()
        {
            InitializeComponent();
        }

        private void Frmtexto_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "Archivo de texto (log)";
        }

        private void Frmtexto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void txtNombreArchivo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtNombreArchivo.Text.Trim() != string.Empty)
                {
                    txtTexto.Focus();
                }
            }
        }

        private void txtTexto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtTexto.Text.Trim() != string.Empty)
                {
                    BtnCrearArchivo.Focus();
                }
            }
        }

        private static string GetDocumentPath(string fileName)
        {
            string safeName = Path.GetFileNameWithoutExtension(fileName.Trim());
            if (string.IsNullOrWhiteSpace(safeName))
            {
                throw new ArgumentException("Enter a valid file name.", nameof(fileName));
            }

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), safeName + ".txt");
        }
        private void CrearArchivoDeTexto(string NombreDelArchivo)
        {
            string rutaDelArchivo = GetDocumentPath(NombreDelArchivo);
            string _Escribir_texto = txtTexto.Text;

            using (StreamWriter ArchivoLog = File.AppendText(rutaDelArchivo))
            {
                DateTime _fechaDeHoy = new DateTime();

                _fechaDeHoy = DateTime.Now;

                string stFecha = Convert.ToDateTime(_fechaDeHoy).ToString("yyyyMMdd");

                ArchivoLog.WriteLine(_Escribir_texto + " " + stFecha);

                ArchivoLog.Close();
            }
        }

        private void BtnCrearArchivo_Click(object sender, EventArgs e)
        {
            if (txtNombreArchivo.Text.Trim() != string.Empty)
            {
               if (txtTexto.Text.Trim() != string.Empty)
                {
                    CrearArchivoDeTexto(txtNombreArchivo.Text);
                }
            }
        }


        private void btnDialogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Archivos txt (*.txt)|*.txt|Archivos csv (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog1.ShowDialog();

            if (openFileDialog1.FileName != null)
            {
                string ruta = openFileDialog1.FileName;
                
                txtNombreArchivo.Text = ruta;
            }    
        } 

        private void BtnAdicional_Click(object sender, EventArgs e)
        {
            if (txtNombreArchivo.Text.Trim() != string.Empty)
            {
                if (txtTexto.Text.Trim() != string.Empty)
                {
                    AdicionalTexto(txtNombreArchivo.Text);
                }
            }
        }

        private void BtnLeer_Click(object sender, EventArgs e)
        {
            if (txtNombreArchivo.Text.Trim() != string.Empty)
            {
                txtTexto.Clear();
                LeerArchivo(txtNombreArchivo.Text);
            }
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void CrearArchivoDeTexto(string NombreDelArchivo)
        //{
        //    string rutaDelArchivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "LOG" + NombreDelArchivo + ".txt");
        //    string _Escribir_texto = txtTexto.Text;

        //    using (StreamWriter ArchivoLog = File.AppendText(rutaDelArchivo))
        //    {
        //        DateTime _fechaDeHoy = new DateTime();

        //        _fechaDeHoy = DateTime.Now;

        //        string stFecha = Convert.ToDateTime(_fechaDeHoy).ToString("yyyyMMdd");

        //        ArchivoLog.WriteLine(_Escribir_texto + " --> " + stFecha);
        //        ArchivoLog.Close();
        //    }
        //}


        private void AdicionalTexto (string NombreDelArchivo)
        {
            string _rutaDelArchivo = GetDocumentPath(NombreDelArchivo);
            string _texto = txtTexto.Text;


            using (StreamWriter _file =new StreamWriter(_rutaDelArchivo, true))
            {
                DateTime _fechaDeHoy = new DateTime();

                _fechaDeHoy = DateTime.Now;

                string stFecha = Convert.ToDateTime(_fechaDeHoy).ToString("yyyyMMdd");

                _file.WriteLine(_texto + " --> " + stFecha);
                _file.Close();
            }
        }

        private void LeerArchivo(string NombreArchivo)
        {
            //string _rutaDelArchivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "LOG" + NombreArchivo + ".txt");
            string _rutaDelArchivo = NombreArchivo;
            string linea = " ";
            string texto = " ";

            using (StreamReader _file = new StreamReader(_rutaDelArchivo, true))
            {
                while ((linea = _file.ReadLine()) != null)
                {
                    texto = texto + linea + "\r\n";

                    Dgv.Rows.Add();
                    int xRows = Dgv.Rows.Count - 1;

                    Dgv[0, xRows].Value = linea;
                }
                txtTexto.Text = texto;
            }
        }        
    }
}
