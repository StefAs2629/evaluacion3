namespace registropemex
{
    partial class UserControl1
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnCargar = new Button();
            label1 = new Label();
            btnRegistro = new Button();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            txtTele = new TextBox();
            lblTel = new Label();
            cmbAdscri = new ComboBox();
            lblAdscripcion = new Label();
            lblApe = new Label();
            pbFoto = new PictureBox();
            lblApellidos = new Label();
            txtApel = new TextBox();
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblFolio = new Label();
            txtFolio = new TextBox();
            epError = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pbFoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)epError).BeginInit();
            SuspendLayout();
            // 
            // btnCargar
            // 
            btnCargar.Font = new Font("Segoe UI", 15F);
            btnCargar.Location = new Point(332, 234);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(139, 47);
            btnCargar.TabIndex = 33;
            btnCargar.Text = "...";
            btnCargar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(348, -6);
            label1.Name = "label1";
            label1.Size = new Size(105, 20);
            label1.TabIndex = 32;
            label1.Text = "Nuevo Ingreso";
            // 
            // btnRegistro
            // 
            btnRegistro.Location = new Point(283, 484);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(239, 29);
            btnRegistro.TabIndex = 31;
            btnRegistro.Text = "Registrar";
            btnRegistro.UseVisualStyleBackColor = true;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(313, 364);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(136, 20);
            lblCorreo.TabIndex = 30;
            lblCorreo.Text = "Correo Empresarial";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(507, 361);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(189, 27);
            txtCorreo.TabIndex = 29;
            // 
            // txtTele
            // 
            txtTele.Location = new Point(105, 361);
            txtTele.Name = "txtTele";
            txtTele.Size = new Size(189, 27);
            txtTele.TabIndex = 28;
            // 
            // lblTel
            // 
            lblTel.AutoSize = true;
            lblTel.Location = new Point(18, 364);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(67, 20);
            lblTel.TabIndex = 27;
            lblTel.Text = "Telefono";
            // 
            // cmbAdscri
            // 
            cmbAdscri.FormattingEnabled = true;
            cmbAdscri.Items.AddRange(new object[] { "Director", "Supervisor", "Tesoreria", "Limpieza", "Vigilante" });
            cmbAdscri.Location = new Point(507, 422);
            cmbAdscri.Name = "cmbAdscri";
            cmbAdscri.Size = new Size(189, 28);
            cmbAdscri.TabIndex = 26;
            // 
            // lblAdscripcion
            // 
            lblAdscripcion.AutoSize = true;
            lblAdscripcion.Location = new Point(362, 430);
            lblAdscripcion.Name = "lblAdscripcion";
            lblAdscripcion.Size = new Size(87, 20);
            lblAdscripcion.TabIndex = 25;
            lblAdscripcion.Text = "Adscripcion";
            // 
            // lblApe
            // 
            lblApe.AutoSize = true;
            lblApe.Location = new Point(377, 323);
            lblApe.Name = "lblApe";
            lblApe.Size = new Size(72, 20);
            lblApe.TabIndex = 24;
            lblApe.Text = "Apellidos";
            // 
            // pbFoto
            // 
            pbFoto.Image = Properties.Resources.Imagen1;
            pbFoto.Location = new Point(294, 17);
            pbFoto.Name = "pbFoto";
            pbFoto.Size = new Size(204, 211);
            pbFoto.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFoto.TabIndex = 23;
            pbFoto.TabStop = false;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(44, 293);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(13, 20);
            lblApellidos.TabIndex = 22;
            lblApellidos.Text = "l";
            // 
            // txtApel
            // 
            txtApel.Location = new Point(507, 320);
            txtApel.Name = "txtApel";
            txtApel.Size = new Size(189, 27);
            txtApel.TabIndex = 21;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(105, 320);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(189, 27);
            txtNombre.TabIndex = 20;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(21, 327);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 19;
            lblNombre.Text = "Nombre";
            // 
            // lblFolio
            // 
            lblFolio.AutoSize = true;
            lblFolio.Location = new Point(43, 422);
            lblFolio.Name = "lblFolio";
            lblFolio.Size = new Size(42, 20);
            lblFolio.TabIndex = 18;
            lblFolio.Text = "Folio";
            // 
            // txtFolio
            // 
            txtFolio.Location = new Point(217, 415);
            txtFolio.Name = "txtFolio";
            txtFolio.Size = new Size(77, 27);
            txtFolio.TabIndex = 17;
            // 
            // epError
            // 
            epError.ContainerControl = this;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            Controls.Add(btnCargar);
            Controls.Add(label1);
            Controls.Add(btnRegistro);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(txtTele);
            Controls.Add(lblTel);
            Controls.Add(cmbAdscri);
            Controls.Add(lblAdscripcion);
            Controls.Add(lblApe);
            Controls.Add(pbFoto);
            Controls.Add(lblApellidos);
            Controls.Add(txtApel);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblFolio);
            Controls.Add(txtFolio);
            Name = "UserControl1";
            Size = new Size(716, 536);
            ((System.ComponentModel.ISupportInitialize)pbFoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)epError).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCargar;
        private Label label1;
        private Button btnRegistro;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private TextBox txtTele;
        private Label lblTel;
        private ComboBox cmbAdscri;
        private Label lblAdscripcion;
        private Label lblApe;
        private PictureBox pbFoto;
        private Label lblApellidos;
        private TextBox txtApel;
        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblFolio;
        private TextBox txtFolio;
        private ErrorProvider epError;
    }
}
