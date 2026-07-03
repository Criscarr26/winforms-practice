namespace FDPSS06
{
    partial class FrmImagen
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
            this.label1 = new System.Windows.Forms.Label();
            this.BtnBimagen = new System.Windows.Forms.Button();
            this.BtnSeleccionar = new System.Windows.Forms.Button();
            this.BtnLimpiar = new System.Windows.Forms.Button();
            this.BtnAImagen = new System.Windows.Forms.Button();
            this.BtnGimagen = new System.Windows.Forms.Button();
            this.BtnBorrar = new System.Windows.Forms.Button();
            this.BtnInormal = new System.Windows.Forms.Button();
            this.lblRuta = new System.Windows.Forms.Label();
            this.Dgv = new System.Windows.Forms.DataGridView();
            this.PicImagen = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicImagen)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Crimson;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1348, 117);
            this.label1.TabIndex = 0;
            this.label1.Text = "Manejo de imagenes";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnBimagen
            // 
            this.BtnBimagen.Location = new System.Drawing.Point(19, 142);
            this.BtnBimagen.Name = "BtnBimagen";
            this.BtnBimagen.Size = new System.Drawing.Size(209, 86);
            this.BtnBimagen.TabIndex = 1;
            this.BtnBimagen.Text = "Buscar imagen";
            this.BtnBimagen.UseVisualStyleBackColor = true;
            this.BtnBimagen.Click += new System.EventHandler(this.BtnBimagen_Click);
            // 
            // BtnSeleccionar
            // 
            this.BtnSeleccionar.Location = new System.Drawing.Point(5, 562);
            this.BtnSeleccionar.Name = "BtnSeleccionar";
            this.BtnSeleccionar.Size = new System.Drawing.Size(211, 66);
            this.BtnSeleccionar.TabIndex = 2;
            this.BtnSeleccionar.Text = "Seleccionar";
            this.BtnSeleccionar.UseVisualStyleBackColor = true;
            this.BtnSeleccionar.Click += new System.EventHandler(this.BtnSeleccionar_Click);
            // 
            // BtnLimpiar
            // 
            this.BtnLimpiar.Location = new System.Drawing.Point(222, 562);
            this.BtnLimpiar.Name = "BtnLimpiar";
            this.BtnLimpiar.Size = new System.Drawing.Size(211, 66);
            this.BtnLimpiar.TabIndex = 3;
            this.BtnLimpiar.Text = "Limpiar";
            this.BtnLimpiar.UseVisualStyleBackColor = true;
            this.BtnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // BtnAImagen
            // 
            this.BtnAImagen.Location = new System.Drawing.Point(656, 562);
            this.BtnAImagen.Name = "BtnAImagen";
            this.BtnAImagen.Size = new System.Drawing.Size(211, 66);
            this.BtnAImagen.TabIndex = 5;
            this.BtnAImagen.Text = "Ajustar Imagen";
            this.BtnAImagen.UseVisualStyleBackColor = true;
            this.BtnAImagen.Click += new System.EventHandler(this.BtnAImagen_Click);
            // 
            // BtnGimagen
            // 
            this.BtnGimagen.Location = new System.Drawing.Point(439, 562);
            this.BtnGimagen.Name = "BtnGimagen";
            this.BtnGimagen.Size = new System.Drawing.Size(211, 66);
            this.BtnGimagen.TabIndex = 4;
            this.BtnGimagen.Text = "Girar Imagen";
            this.BtnGimagen.UseVisualStyleBackColor = true;
            this.BtnGimagen.Click += new System.EventHandler(this.BtnGimagen_Click);
            // 
            // BtnBorrar
            // 
            this.BtnBorrar.Location = new System.Drawing.Point(1158, 562);
            this.BtnBorrar.Name = "BtnBorrar";
            this.BtnBorrar.Size = new System.Drawing.Size(211, 66);
            this.BtnBorrar.TabIndex = 7;
            this.BtnBorrar.Text = "Borrar";
            this.BtnBorrar.UseVisualStyleBackColor = true;
            this.BtnBorrar.Click += new System.EventHandler(this.BtnBorrar_Click);
            // 
            // BtnInormal
            // 
            this.BtnInormal.Location = new System.Drawing.Point(873, 562);
            this.BtnInormal.Name = "BtnInormal";
            this.BtnInormal.Size = new System.Drawing.Size(211, 66);
            this.BtnInormal.TabIndex = 6;
            this.BtnInormal.Text = "Imagen normal";
            this.BtnInormal.UseVisualStyleBackColor = true;
            this.BtnInormal.Click += new System.EventHandler(this.BtnInormal_Click);
            // 
            // lblRuta
            // 
            this.lblRuta.BackColor = System.Drawing.Color.White;
            this.lblRuta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRuta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRuta.Location = new System.Drawing.Point(234, 156);
            this.lblRuta.Name = "lblRuta";
            this.lblRuta.Size = new System.Drawing.Size(683, 72);
            this.lblRuta.TabIndex = 8;
            this.lblRuta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Dgv
            // 
            this.Dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dgv.Location = new System.Drawing.Point(21, 240);
            this.Dgv.Name = "Dgv";
            this.Dgv.RowHeadersWidth = 62;
            this.Dgv.RowTemplate.Height = 28;
            this.Dgv.Size = new System.Drawing.Size(896, 306);
            this.Dgv.TabIndex = 9;
            // 
            // PicImagen
            // 
            this.PicImagen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PicImagen.Location = new System.Drawing.Point(941, 142);
            this.PicImagen.Name = "PicImagen";
            this.PicImagen.Size = new System.Drawing.Size(428, 404);
            this.PicImagen.TabIndex = 10;
            this.PicImagen.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // FrmImagen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1381, 649);
            this.Controls.Add(this.PicImagen);
            this.Controls.Add(this.Dgv);
            this.Controls.Add(this.lblRuta);
            this.Controls.Add(this.BtnBorrar);
            this.Controls.Add(this.BtnInormal);
            this.Controls.Add(this.BtnAImagen);
            this.Controls.Add(this.BtnGimagen);
            this.Controls.Add(this.BtnLimpiar);
            this.Controls.Add(this.BtnSeleccionar);
            this.Controls.Add(this.BtnBimagen);
            this.Controls.Add(this.label1);
            this.Name = "FrmImagen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmImagen";
            this.Load += new System.EventHandler(this.FrmImagen_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmImagen_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.Dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicImagen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnBimagen;
        private System.Windows.Forms.Button BtnSeleccionar;
        private System.Windows.Forms.Button BtnLimpiar;
        private System.Windows.Forms.Button BtnAImagen;
        private System.Windows.Forms.Button BtnGimagen;
        private System.Windows.Forms.Button BtnBorrar;
        private System.Windows.Forms.Button BtnInormal;
        private System.Windows.Forms.Label lblRuta;
        private System.Windows.Forms.DataGridView Dgv;
        private System.Windows.Forms.PictureBox PicImagen;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}