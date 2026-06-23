namespace InsumosBarrera.Presentacion
{
    partial class FormMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLateral = new Guna.UI2.WinForms.Guna2Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.btnConfiguracion = new Guna.UI2.WinForms.Guna2Button();
            this.btnReportes = new Guna.UI2.WinForms.Guna2Button();
            this.btnHistorial = new Guna.UI2.WinForms.Guna2Button();
            this.btnClientes = new Guna.UI2.WinForms.Guna2Button();
            this.btnProductos = new Guna.UI2.WinForms.Guna2Button();
            this.btnFacturacion = new Guna.UI2.WinForms.Guna2Button();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.panelSuperior = new Guna.UI2.WinForms.Guna2Panel();
            this.btnCerrarSesion = new Guna.UI2.WinForms.Guna2Button();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.picAvatar = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblIniciales = new System.Windows.Forms.Label();
            this.lblTituloModulo = new System.Windows.Forms.Label();
            this.panelContenido = new Guna.UI2.WinForms.Guna2Panel();
            this.panelLateral.SuspendLayout();
            this.panelSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.SuspendLayout();

            // ========== PANEL LATERAL ==========
            this.panelLateral.BackColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.panelLateral.Controls.Add(this.lblVersion);
            this.panelLateral.Controls.Add(this.btnConfiguracion);
            this.panelLateral.Controls.Add(this.btnReportes);
            this.panelLateral.Controls.Add(this.btnHistorial);
            this.panelLateral.Controls.Add(this.btnClientes);
            this.panelLateral.Controls.Add(this.btnProductos);
            this.panelLateral.Controls.Add(this.btnFacturacion);
            this.panelLateral.Controls.Add(this.btnDashboard);
            this.panelLateral.Controls.Add(this.lblLogo);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(260, 760);

            // lblLogo
            this.lblLogo.Font = new System.Drawing.Font("Brush Script MT", 26F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(214, 40, 40);
            this.lblLogo.Location = new System.Drawing.Point(20, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(220, 90);
            this.lblLogo.Text = "Insumos\r\nBarrera";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnDashboard (ACTIVO) - 🏠
            ConfigurarBotonActivo(this.btnDashboard, "🏠   Dashboard", 140);
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);

            // btnFacturacion - 📄
            ConfigurarBotonMenu(this.btnFacturacion, "📄   Facturación", 198);
            this.btnFacturacion.Click += new System.EventHandler(this.btnFacturacion_Click);

            // btnProductos - 📦
            ConfigurarBotonMenu(this.btnProductos, "📦   Productos", 256);
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);

            // btnClientes - 👥
            ConfigurarBotonMenu(this.btnClientes, "👥   Clientes", 314);
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);

            // btnHistorial - 🕒
            ConfigurarBotonMenu(this.btnHistorial, "🕒   Historial de Ventas", 372);
            this.btnHistorial.Click += new System.EventHandler(this.btnHistorial_Click);

            // btnReportes - 📊
            ConfigurarBotonMenu(this.btnReportes, "📊   Reportes", 430);
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);

            // btnConfiguracion - ⚙️
            ConfigurarBotonMenu(this.btnConfiguracion, "⚙️   Configuración", 488);
            this.btnConfiguracion.Click += new System.EventHandler(this.btnConfiguracion_Click);

            // lblVersion
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(150, 160, 180);
            this.lblVersion.Location = new System.Drawing.Point(15, 720);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(230, 20);
            this.lblVersion.Text = "v1.0";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ========== PANEL SUPERIOR ==========
            this.panelSuperior.BackColor = System.Drawing.Color.White;
            this.panelSuperior.Controls.Add(this.btnCerrarSesion);
            this.panelSuperior.Controls.Add(this.lblNombreUsuario);
            this.panelSuperior.Controls.Add(this.picAvatar);
            this.panelSuperior.Controls.Add(this.lblTituloModulo);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Location = new System.Drawing.Point(260, 0);
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Size = new System.Drawing.Size(1140, 110);

            // lblTituloModulo
            this.lblTituloModulo.AutoSize = true;
            this.lblTituloModulo.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTituloModulo.Location = new System.Drawing.Point(30, 35);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Text = "Dashboard";

            // picAvatar
            this.picAvatar.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.picAvatar.Location = new System.Drawing.Point(780, 35);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(50, 50);
            this.picAvatar.TabStop = false;

            // lblIniciales
            this.lblIniciales.BackColor = System.Drawing.Color.Transparent;
            this.lblIniciales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblIniciales.ForeColor = System.Drawing.Color.White;
            this.lblIniciales.Text = "AD";
            this.lblIniciales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIniciales.Parent = this.picAvatar;
            this.lblIniciales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIniciales.BringToFront();

            // lblNombreUsuario
            this.lblNombreUsuario.AutoSize = false;
            this.lblNombreUsuario.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblNombreUsuario.Location = new System.Drawing.Point(840, 48);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(140, 25);
            this.lblNombreUsuario.Text = "Admin";
            this.lblNombreUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnCerrarSesion - 🚪
            this.btnCerrarSesion.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnCerrarSesion.BorderRadius = 8;
            this.btnCerrarSesion.BorderThickness = 1;
            this.btnCerrarSesion.FillColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.btnCerrarSesion.HoverState.FillColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.btnCerrarSesion.HoverState.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnCerrarSesion.Location = new System.Drawing.Point(985, 40);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(135, 42);
            this.btnCerrarSesion.Text = "🚪   Cerrar Sesión";
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnCerrarSesion_Click);

            // ========== PANEL CONTENIDO (host de UserControls) ==========
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(260, 110);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(1140, 650);
            this.panelContenido.AutoScroll = true;

            // ========== FORM ==========
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelSuperior);
            this.Controls.Add(this.panelLateral);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "FormMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Insumos Barrera - Sistema de Facturación";
            this.Load += new System.EventHandler(this.FormMenuPrincipal_Load);
            this.panelLateral.ResumeLayout(false);
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.ResumeLayout(false);
        }

        // ===== MÉTODOS HELPER =====
        private void ConfigurarBotonMenu(Guna.UI2.WinForms.Guna2Button btn, string texto, int y)
        {
            btn.BorderRadius = 8;
            btn.FillColor = System.Drawing.Color.Transparent;
            btn.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.HoverState.FillColor = System.Drawing.Color.FromArgb(50, 67, 97);
            btn.Location = new System.Drawing.Point(15, y);
            btn.Size = new System.Drawing.Size(230, 48);
            btn.Text = texto;
            btn.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            btn.TextOffset = new System.Drawing.Point(15, 0);
        }

        private void ConfigurarBotonActivo(Guna.UI2.WinForms.Guna2Button btn, string texto, int y)
        {
            btn.BorderRadius = 8;
            btn.FillColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            btn.HoverState.FillColor = System.Drawing.Color.White;
            btn.Location = new System.Drawing.Point(15, y);
            btn.Size = new System.Drawing.Size(230, 48);
            btn.Text = texto;
            btn.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            btn.TextOffset = new System.Drawing.Point(15, 0);
        }

        private Guna.UI2.WinForms.Guna2Panel panelLateral;
        private System.Windows.Forms.Label lblLogo;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private Guna.UI2.WinForms.Guna2Button btnFacturacion;
        private Guna.UI2.WinForms.Guna2Button btnProductos;
        private Guna.UI2.WinForms.Guna2Button btnClientes;
        private Guna.UI2.WinForms.Guna2Button btnHistorial;
        private Guna.UI2.WinForms.Guna2Button btnReportes;
        private Guna.UI2.WinForms.Guna2Button btnConfiguracion;
        private System.Windows.Forms.Label lblVersion;
        private Guna.UI2.WinForms.Guna2Panel panelSuperior;
        private System.Windows.Forms.Label lblTituloModulo;
        private Guna.UI2.WinForms.Guna2CirclePictureBox picAvatar;
        private System.Windows.Forms.Label lblIniciales;
        private System.Windows.Forms.Label lblNombreUsuario;
        private Guna.UI2.WinForms.Guna2Button btnCerrarSesion;
        private Guna.UI2.WinForms.Guna2Panel panelContenido;
    }
}
