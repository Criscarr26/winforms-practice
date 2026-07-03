namespace FDPSS06
{
    partial class Frmtexto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Dgv = new System.Windows.Forms.DataGridView();
            this.BtnBimagen = new System.Windows.Forms.Button();
            this.lblManejoDeArchivoDeTexto = new System.Windows.Forms.Label();
            this.txtNombreArchivo = new System.Windows.Forms.TextBox();
            this.txtTexto = new System.Windows.Forms.TextBox();
            this.btnDialogo = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.BtnSalir = new System.Windows.Forms.Button();
            this.BtnLeer = new System.Windows.Forms.Button();
            this.BtnAdicional = new System.Windows.Forms.Button();
            this.BtnCrearArchivo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // Dgv
            // 
            this.Dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dgv.Location = new System.Drawing.Point(11, 261);
            this.Dgv.Name = "Dgv";
            this.Dgv.RowHeadersWidth = 62;
            this.Dgv.RowTemplate.Height = 28;
            this.Dgv.Size = new System.Drawing.Size(1179, 286);
            this.Dgv.TabIndex = 12;
            // 
            // BtnBimagen
            // 
            this.BtnBimagen.Location = new System.Drawing.Point(11, 74);
            this.BtnBimagen.Name = "BtnBimagen";
            this.BtnBimagen.Size = new System.Drawing.Size(249, 35);
            this.BtnBimagen.TabIndex = 11;
            this.BtnBimagen.Text = "Cual es el nombre del Archivo";
            this.BtnBimagen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnBimagen.UseVisualStyleBackColor = true;
            // 
            // lblManejoDeArchivoDeTexto
            // 
            this.lblManejoDeArchivoDeTexto.BackColor = System.Drawing.Color.Khaki;
            this.lblManejoDeArchivoDeTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManejoDeArchivoDeTexto.Location = new System.Drawing.Point(12, 9);
            this.lblManejoDeArchivoDeTexto.Name = "lblManejoDeArchivoDeTexto";
            this.lblManejoDeArchivoDeTexto.Size = new System.Drawing.Size(1179, 62);
            this.lblManejoDeArchivoDeTexto.TabIndex = 10;
            this.lblManejoDeArchivoDeTexto.Text = "Manejo de Archivo de Texto";
            this.lblManejoDeArchivoDeTexto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNombreArchivo
            // 
            this.txtNombreArchivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombreArchivo.Location = new System.Drawing.Point(267, 79);
            this.txtNombreArchivo.Multiline = true;
            this.txtNombreArchivo.Name = "txtNombreArchivo";
            this.txtNombreArchivo.Size = new System.Drawing.Size(798, 30);
            this.txtNombreArchivo.TabIndex = 13;
            this.txtNombreArchivo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombreArchivo_KeyPress);
            // 
            // txtTexto
            // 
            this.txtTexto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTexto.Location = new System.Drawing.Point(12, 120);
            this.txtTexto.Multiline = true;
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.Size = new System.Drawing.Size(1179, 135);
            this.txtTexto.TabIndex = 14;
            this.txtTexto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTexto_KeyPress);
            // 
            // btnDialogo
            // 
            this.btnDialogo.Location = new System.Drawing.Point(1071, 79);
            this.btnDialogo.Name = "btnDialogo";
            this.btnDialogo.Size = new System.Drawing.Size(120, 30);
            this.btnDialogo.TabIndex = 19;
            this.btnDialogo.Text = "q";
            this.btnDialogo.UseVisualStyleBackColor = true;
            this.btnDialogo.Click += new System.EventHandler(this.btnDialogo_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // BtnSalir
            // 
            this.BtnSalir.Image = global::FDPSS06.Properties.Resources.exit;
            this.BtnSalir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnSalir.Location = new System.Drawing.Point(980, 553);
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Size = new System.Drawing.Size(211, 82);
            this.BtnSalir.TabIndex = 18;
            this.BtnSalir.Text = "Salir";
            this.BtnSalir.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.BtnSalir.UseVisualStyleBackColor = true;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // BtnLeer
            // 
            this.BtnLeer.Image = global::FDPSS06.Properties.Resources.contents;
            this.BtnLeer.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnLeer.Location = new System.Drawing.Point(505, 553);
            this.BtnLeer.Name = "BtnLeer";
            this.BtnLeer.Size = new System.Drawing.Size(211, 82);
            this.BtnLeer.TabIndex = 17;
            this.BtnLeer.Text = "Leer Archivo";
            this.BtnLeer.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.BtnLeer.UseVisualStyleBackColor = true;
            this.BtnLeer.Click += new System.EventHandler(this.BtnLeer_Click);
            // 
            // BtnAdicional
            // 
            this.BtnAdicional.Image = global::FDPSS06.Properties.Resources.build;
            this.BtnAdicional.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnAdicional.Location = new System.Drawing.Point(255, 553);
            this.BtnAdicional.Name = "BtnAdicional";
            this.BtnAdicional.Size = new System.Drawing.Size(211, 82);
            this.BtnAdicional.TabIndex = 16;
            this.BtnAdicional.Text = "Agregar Archivo";
            this.BtnAdicional.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.BtnAdicional.UseVisualStyleBackColor = true;
            this.BtnAdicional.Click += new System.EventHandler(this.BtnAdicional_Click);
            // 
            // BtnCrearArchivo
            // 
            this.BtnCrearArchivo.Image = global::FDPSS06.Properties.Resources.edit;
            this.BtnCrearArchivo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnCrearArchivo.Location = new System.Drawing.Point(11, 553);
            this.BtnCrearArchivo.Name = "BtnCrearArchivo";
            this.BtnCrearArchivo.Size = new System.Drawing.Size(211, 82);
            this.BtnCrearArchivo.TabIndex = 15;
            this.BtnCrearArchivo.Text = "Crear Archivo";
            this.BtnCrearArchivo.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.BtnCrearArchivo.UseVisualStyleBackColor = true;
            this.BtnCrearArchivo.Click += new System.EventHandler(this.BtnCrearArchivo_Click);
            // 
            // Frmtexto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1203, 642);
            this.Controls.Add(this.btnDialogo);
            this.Controls.Add(this.BtnSalir);
            this.Controls.Add(this.BtnLeer);
            this.Controls.Add(this.BtnAdicional);
            this.Controls.Add(this.BtnCrearArchivo);
            this.Controls.Add(this.txtTexto);
            this.Controls.Add(this.txtNombreArchivo);
            this.Controls.Add(this.Dgv);
            this.Controls.Add(this.BtnBimagen);
            this.Controls.Add(this.lblManejoDeArchivoDeTexto);
            this.Name = "Frmtexto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frmtexto";
            this.Load += new System.EventHandler(this.Frmtexto_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Frmtexto_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.Dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView Dgv;
        private System.Windows.Forms.Button BtnBimagen;
        private System.Windows.Forms.Label lblManejoDeArchivoDeTexto;
        private System.Windows.Forms.TextBox txtNombreArchivo;
        private System.Windows.Forms.TextBox txtTexto;
        private System.Windows.Forms.Button BtnSalir;
        private System.Windows.Forms.Button BtnLeer;
        private System.Windows.Forms.Button BtnAdicional;
        private System.Windows.Forms.Button BtnCrearArchivo;
        private System.Windows.Forms.Button btnDialogo;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}