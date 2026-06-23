namespace InsumosBarrera.Presentacion
{
    partial class UCConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cardNegocio = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloNegocio = new System.Windows.Forms.Label();
            this.txtNombreNegocio = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtRUC = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDireccion = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTelefono = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCorreo = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtIVA = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPrefijoTicket = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPrefijoFactura = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMensajePie = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnGuardarConfig = new Guna.UI2.WinForms.Guna2Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblRUC = new System.Windows.Forms.Label();
            this.lblDir = new System.Windows.Forms.Label();
            this.lblTel = new System.Windows.Forms.Label();
            this.lblCor = new System.Windows.Forms.Label();
            this.lblIVA = new System.Windows.Forms.Label();
            this.lblPT = new System.Windows.Forms.Label();
            this.lblPF = new System.Windows.Forms.Label();
            this.lblPie = new System.Windows.Forms.Label();

            this.cardUsuarios = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloUsuarios = new System.Windows.Forms.Label();
            this.btnNuevoUsuario = new Guna.UI2.WinForms.Guna2Button();
            this.dgvUsuarios = new Guna.UI2.WinForms.Guna2DataGridView();

            this.cardNegocio.SuspendLayout();
            this.cardUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();

            // ===== CARD NEGOCIO =====
            this.cardNegocio.BackColor = System.Drawing.Color.White;
            this.cardNegocio.BorderRadius = 12;
            this.cardNegocio.Controls.Add(this.lblTituloNegocio);
            this.cardNegocio.Controls.Add(this.lblNombre);
            this.cardNegocio.Controls.Add(this.txtNombreNegocio);
            this.cardNegocio.Controls.Add(this.lblRUC);
            this.cardNegocio.Controls.Add(this.txtRUC);
            this.cardNegocio.Controls.Add(this.lblDir);
            this.cardNegocio.Controls.Add(this.txtDireccion);
            this.cardNegocio.Controls.Add(this.lblTel);
            this.cardNegocio.Controls.Add(this.txtTelefono);
            this.cardNegocio.Controls.Add(this.lblCor);
            this.cardNegocio.Controls.Add(this.txtCorreo);
            this.cardNegocio.Controls.Add(this.lblIVA);
            this.cardNegocio.Controls.Add(this.txtIVA);
            this.cardNegocio.Controls.Add(this.lblPT);
            this.cardNegocio.Controls.Add(this.txtPrefijoTicket);
            this.cardNegocio.Controls.Add(this.lblPF);
            this.cardNegocio.Controls.Add(this.txtPrefijoFactura);
            this.cardNegocio.Controls.Add(this.lblPie);
            this.cardNegocio.Controls.Add(this.txtMensajePie);
            this.cardNegocio.Controls.Add(this.btnGuardarConfig);
            this.cardNegocio.Location = new System.Drawing.Point(20, 15);
            this.cardNegocio.Name = "cardNegocio";
            this.cardNegocio.ShadowDecoration.Enabled = true;
            this.cardNegocio.ShadowDecoration.Depth = 12;
            this.cardNegocio.Size = new System.Drawing.Size(560, 620);

            this.lblTituloNegocio.AutoSize = true;
            this.lblTituloNegocio.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloNegocio.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTituloNegocio.Location = new System.Drawing.Point(20, 15);
            this.lblTituloNegocio.Text = "🏢  Datos del Negocio";

            Etiqueta(this.lblNombre, "Nombre del Negocio *", 20, 55);
            Caja(this.txtNombreNegocio, 20, 78, 520);

            Etiqueta(this.lblRUC, "RUC", 20, 125);
            Caja(this.txtRUC, 20, 148, 250);

            Etiqueta(this.lblTel, "Teléfono", 290, 125);
            Caja(this.txtTelefono, 290, 148, 250);

            Etiqueta(this.lblDir, "Dirección", 20, 195);
            Caja(this.txtDireccion, 20, 218, 520);

            Etiqueta(this.lblCor, "Correo", 20, 265);
            Caja(this.txtCorreo, 20, 288, 520);

            Etiqueta(this.lblIVA, "% IVA *", 20, 335);
            Caja(this.txtIVA, 20, 358, 150);

            Etiqueta(this.lblPT, "Prefijo Ticket", 190, 335);
            Caja(this.txtPrefijoTicket, 190, 358, 150);

            Etiqueta(this.lblPF, "Prefijo Factura", 360, 335);
            Caja(this.txtPrefijoFactura, 360, 358, 150);

            Etiqueta(this.lblPie, "Mensaje al pie del comprobante", 20, 405);
            Caja(this.txtMensajePie, 20, 428, 520);

            this.btnGuardarConfig.BorderRadius = 8;
            this.btnGuardarConfig.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnGuardarConfig.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardarConfig.ForeColor = System.Drawing.Color.White;
            this.btnGuardarConfig.Text = "💾  Guardar Configuración";
            this.btnGuardarConfig.Location = new System.Drawing.Point(20, 490);
            this.btnGuardarConfig.Name = "btnGuardarConfig";
            this.btnGuardarConfig.Size = new System.Drawing.Size(520, 48);
            this.btnGuardarConfig.Click += new System.EventHandler(this.btnGuardarConfig_Click);

            // ===== CARD USUARIOS =====
            this.cardUsuarios.BackColor = System.Drawing.Color.White;
            this.cardUsuarios.BorderRadius = 12;
            this.cardUsuarios.Controls.Add(this.lblTituloUsuarios);
            this.cardUsuarios.Controls.Add(this.btnNuevoUsuario);
            this.cardUsuarios.Controls.Add(this.dgvUsuarios);
            this.cardUsuarios.Location = new System.Drawing.Point(600, 15);
            this.cardUsuarios.Name = "cardUsuarios";
            this.cardUsuarios.ShadowDecoration.Enabled = true;
            this.cardUsuarios.ShadowDecoration.Depth = 12;
            this.cardUsuarios.Size = new System.Drawing.Size(520, 620);

            this.lblTituloUsuarios.AutoSize = true;
            this.lblTituloUsuarios.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloUsuarios.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTituloUsuarios.Location = new System.Drawing.Point(20, 15);
            this.lblTituloUsuarios.Text = "👥  Usuarios del Sistema";

            this.btnNuevoUsuario.BorderRadius = 8;
            this.btnNuevoUsuario.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnNuevoUsuario.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnNuevoUsuario.ForeColor = System.Drawing.Color.White;
            this.btnNuevoUsuario.Text = "➕  Nuevo Usuario";
            this.btnNuevoUsuario.Location = new System.Drawing.Point(300, 50);
            this.btnNuevoUsuario.Name = "btnNuevoUsuario";
            this.btnNuevoUsuario.Size = new System.Drawing.Size(200, 40);
            this.btnNuevoUsuario.Click += new System.EventHandler(this.btnNuevoUsuario_Click);

            this.dgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsuarios.ColumnHeadersHeight = 40;
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvUsuarios.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvUsuarios.EnableHeadersVisualStyles = false;
            this.dgvUsuarios.Location = new System.Drawing.Point(20, 105);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.RowHeadersVisible = false;
            this.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.MultiSelect = false;
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvUsuarios.Size = new System.Drawing.Size(480, 490);
            this.dgvUsuarios.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellContentClick);

            // UCConfiguracion
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.cardNegocio);
            this.Controls.Add(this.cardUsuarios);
            this.Name = "UCConfiguracion";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCConfiguracion_Load);
            this.cardNegocio.ResumeLayout(false);
            this.cardNegocio.PerformLayout();
            this.cardUsuarios.ResumeLayout(false);
            this.cardUsuarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);
        }

        private void Etiqueta(System.Windows.Forms.Label lbl, string texto, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Text = texto;
        }

        private void Caja(Guna.UI2.WinForms.Guna2TextBox txt, int x, int y, int ancho)
        {
            txt.BorderRadius = 8;
            txt.Font = new System.Drawing.Font("Segoe UI", 11F);
            txt.Location = new System.Drawing.Point(x, y);
            txt.Size = new System.Drawing.Size(ancho, 40);
            txt.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
        }

        private Guna.UI2.WinForms.Guna2Panel cardNegocio;
        private System.Windows.Forms.Label lblTituloNegocio;
        private Guna.UI2.WinForms.Guna2TextBox txtNombreNegocio;
        private Guna.UI2.WinForms.Guna2TextBox txtRUC;
        private Guna.UI2.WinForms.Guna2TextBox txtDireccion;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefono;
        private Guna.UI2.WinForms.Guna2TextBox txtCorreo;
        private Guna.UI2.WinForms.Guna2TextBox txtIVA;
        private Guna.UI2.WinForms.Guna2TextBox txtPrefijoTicket;
        private Guna.UI2.WinForms.Guna2TextBox txtPrefijoFactura;
        private Guna.UI2.WinForms.Guna2TextBox txtMensajePie;
        private Guna.UI2.WinForms.Guna2Button btnGuardarConfig;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblRUC;
        private System.Windows.Forms.Label lblDir;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Label lblCor;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.Label lblPT;
        private System.Windows.Forms.Label lblPF;
        private System.Windows.Forms.Label lblPie;
        private Guna.UI2.WinForms.Guna2Panel cardUsuarios;
        private System.Windows.Forms.Label lblTituloUsuarios;
        private Guna.UI2.WinForms.Guna2Button btnNuevoUsuario;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsuarios;
    }
}
