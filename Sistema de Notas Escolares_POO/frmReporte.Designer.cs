namespace Sistema_de_Notas_Escolares_POO
{
    partial class frmReporte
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReporte));
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvAlumnosCargar = new System.Windows.Forms.DataGridView();
            this.txtBuscarNombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbMateria = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rtbDescripcionReporte = new System.Windows.Forms.RichTextBox();
            this.btnGuardarTXT = new System.Windows.Forms.Button();
            this.btnCancelarInicio = new System.Windows.Forms.Button();
            this.btnGuardarPDF = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlumnosCargar)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::Sistema_de_Notas_Escolares_POO.Properties.Resources.Captura_de_pantalla_2026_11_10_083622;
            this.panel1.Controls.Add(this.dgvAlumnosCargar);
            this.panel1.Controls.Add(this.txtBuscarNombre);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbMateria);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(2, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(689, 232);
            this.panel1.TabIndex = 0;
            // 
            // dgvAlumnosCargar
            // 
            this.dgvAlumnosCargar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlumnosCargar.Location = new System.Drawing.Point(6, 33);
            this.dgvAlumnosCargar.Name = "dgvAlumnosCargar";
            this.dgvAlumnosCargar.ReadOnly = true;
            this.dgvAlumnosCargar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlumnosCargar.Size = new System.Drawing.Size(679, 183);
            this.dgvAlumnosCargar.TabIndex = 4;
            // 
            // txtBuscarNombre
            // 
            this.txtBuscarNombre.Location = new System.Drawing.Point(172, 6);
            this.txtBuscarNombre.Multiline = true;
            this.txtBuscarNombre.Name = "txtBuscarNombre";
            this.txtBuscarNombre.Size = new System.Drawing.Size(180, 25);
            this.txtBuscarNombre.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "Filtrar Por Nombre:";
            // 
            // cmbMateria
            // 
            this.cmbMateria.FormattingEnabled = true;
            this.cmbMateria.Location = new System.Drawing.Point(537, 5);
            this.cmbMateria.Name = "cmbMateria";
            this.cmbMateria.Size = new System.Drawing.Size(152, 21);
            this.cmbMateria.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(371, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Materia del Reporte:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackgroundImage = global::Sistema_de_Notas_Escolares_POO.Properties.Resources.Captura_de_pantalla_2026_11_10_083622;
            this.groupBox1.Controls.Add(this.rtbDescripcionReporte);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 241);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(689, 152);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Reporte General";
            // 
            // rtbDescripcionReporte
            // 
            this.rtbDescripcionReporte.Location = new System.Drawing.Point(6, 26);
            this.rtbDescripcionReporte.Name = "rtbDescripcionReporte";
            this.rtbDescripcionReporte.Size = new System.Drawing.Size(677, 120);
            this.rtbDescripcionReporte.TabIndex = 0;
            this.rtbDescripcionReporte.Text = "";
            // 
            // btnGuardarTXT
            // 
            this.btnGuardarTXT.BackColor = System.Drawing.Color.PowderBlue;
            this.btnGuardarTXT.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGuardarTXT.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardarTXT.Image")));
            this.btnGuardarTXT.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardarTXT.Location = new System.Drawing.Point(232, 450);
            this.btnGuardarTXT.Name = "btnGuardarTXT";
            this.btnGuardarTXT.Size = new System.Drawing.Size(210, 45);
            this.btnGuardarTXT.TabIndex = 2;
            this.btnGuardarTXT.Text = "Guardar Como TXT";
            this.btnGuardarTXT.UseVisualStyleBackColor = false;
            // 
            // btnCancelarInicio
            // 
            this.btnCancelarInicio.BackColor = System.Drawing.Color.PowderBlue;
            this.btnCancelarInicio.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelarInicio.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelarInicio.Image")));
            this.btnCancelarInicio.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancelarInicio.Location = new System.Drawing.Point(522, 450);
            this.btnCancelarInicio.Name = "btnCancelarInicio";
            this.btnCancelarInicio.Size = new System.Drawing.Size(169, 45);
            this.btnCancelarInicio.TabIndex = 3;
            this.btnCancelarInicio.Text = "Cancelar";
            this.btnCancelarInicio.UseVisualStyleBackColor = false;
            this.btnCancelarInicio.Click += new System.EventHandler(this.btnCancelarInicio_Click);
            // 
            // btnGuardarPDF
            // 
            this.btnGuardarPDF.BackColor = System.Drawing.Color.PowderBlue;
            this.btnGuardarPDF.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGuardarPDF.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardarPDF.Image")));
            this.btnGuardarPDF.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardarPDF.Location = new System.Drawing.Point(16, 459);
            this.btnGuardarPDF.Name = "btnGuardarPDF";
            this.btnGuardarPDF.Size = new System.Drawing.Size(210, 36);
            this.btnGuardarPDF.TabIndex = 4;
            this.btnGuardarPDF.Text = "Exportar como PDF";
            this.btnGuardarPDF.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.PowderBlue;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGuardar.Location = new System.Drawing.Point(16, 423);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(210, 30);
            this.btnGuardar.TabIndex = 5;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            // 
            // frmReporte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Sistema_de_Notas_Escolares_POO.Properties.Resources._39528156_child_blue_background_with_school_supplies_globe_paints_and_brushes_books_hand_drawn;
            this.ClientSize = new System.Drawing.Size(703, 507);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnGuardarPDF);
            this.Controls.Add(this.btnCancelarInicio);
            this.Controls.Add(this.btnGuardarTXT);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmReporte";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reportes";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlumnosCargar)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox rtbDescripcionReporte;
        private System.Windows.Forms.Button btnGuardarTXT;
        private System.Windows.Forms.Button btnCancelarInicio;
        private System.Windows.Forms.Button btnGuardarPDF;
        private System.Windows.Forms.ComboBox cmbMateria;
        private System.Windows.Forms.TextBox txtBuscarNombre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAlumnosCargar;
        private System.Windows.Forms.Button btnGuardar;
    }
}