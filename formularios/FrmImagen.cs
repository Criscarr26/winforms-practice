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
    public partial class FrmImagen : Form
    {
        Bitmap bmp;
        private Image imageOriginal;
        PictureBox pb;

        string ruta = Application.StartupPath;
        string path = System.IO.Path.Combine(Application.StartupPath, "itla.png");

        public FrmImagen()
        {
            InitializeComponent();
            Estilodgv();
        }

        private void FrmImagen_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "Imagenes";
        }

        private void FrmImagen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void BtnBimagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|All files (*.*)|*.*";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (Image loaded = Image.FromFile(dialog.FileName))
                    {
                        if (PicImagen.Image != null) PicImagen.Image.Dispose();
                        PicImagen.Image = new Bitmap(loaded);
                    }

                    bmp = new Bitmap(PicImagen.Image);
                    lblRuta.Text = dialog.FileName;
                    Escribedgv();
                }
                catch (ArgumentException)
                {
                    MessageBox.Show("The selected file is not a supported image.", "Invalid image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (IOException exception)
                {
                    MessageBox.Show(exception.Message, "Could not open image", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void BtnAImagen_Click(object sender, EventArgs e)
        {
            PicImagen.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void BtnInormal_Click(object sender, EventArgs e)
        {
            PicImagen.SizeMode = PictureBoxSizeMode.Normal;
        }

        private void BtnGimagen_Click(object sender, EventArgs e)
        {
            if(bmp != null)
            {
                Image img = PicImagen.Image;
                img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                PicImagen.Image = img;                
            }
        }

        private void Estilodgv()
        {
            this.Dgv.EnableHeadersVisualStyles = false;
            this.Dgv.AllowUserToAddRows = false;
            this.Dgv.AllowUserToDeleteRows = false;
            this.Dgv.ColumnHeadersVisible = true;
            this.Dgv.RowHeadersVisible = false;

            this.Dgv.Columns.Add("C00", "Ruta Imagen");

            DataGridViewColumn
            column = Dgv.Columns[0]; column.Width = 600;

            this.Dgv.BorderStyle = BorderStyle.FixedSingle;
            this.Dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSalmon;
            this.Dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.Dgv.DefaultCellStyle.SelectionBackColor = Color.White;
            this.Dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            this.Dgv.BackgroundColor = Color.LightBlue;
            this.Dgv.EnableHeadersVisualStyles = false;
            this.Dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.Dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.Dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightCoral;
            this.Dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

        }

        private void Escribedgv()
        {
            Dgv.Rows.Add();
            int xRows = Dgv.Rows.Count - 1;

            Dgv[0, xRows].Value = lblRuta.Text;
        }

        private void BtnSeleccionar_Click(object sender, EventArgs e)
        {
            if (Dgv.RowCount > 0)
            {
                lblRuta.Text = "";

                if (PicImagen.Image != null)
                {
                    PicImagen.Image.Dispose();
                    PicImagen.Image = null;
                }

                lblRuta.Text = Dgv.CurrentRow.Cells[0].Value.ToString();
                PicImagen.Image = Image.FromFile(lblRuta.Text);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            if (PicImagen.Image != null)
            {
                PicImagen.Image.Dispose();
                PicImagen.Image = null;
            }

            lblRuta.Text = "";

            this.Dgv.Rows.Clear();
            this.Dgv.Refresh();
        }

        private void BtnBorrar_Click(object sender, EventArgs e)
        {
            if (Dgv.RowCount == 0) return;

            int CuantaslineasTieneDgv = Dgv.RowCount;

            if (CuantaslineasTieneDgv == 1)
            {
                Dgv.Rows.RemoveAt(Dgv.RowCount - 1);
                BtnLimpiar.PerformClick();
            }                    
            else
            {
                Dgv.Rows.Remove(Dgv.CurrentRow);
            }
        }
    }
}
