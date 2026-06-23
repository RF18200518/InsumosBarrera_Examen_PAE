namespace InsumosBarrera.Presentacion
{
    partial class FormLogin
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panelIzquierdo = new Guna.UI2.WinForms.Guna2Panel();
            lblSistema = new Label();
            lblLogo = new Label();
            panelDerecho = new Guna.UI2.WinForms.Guna2Panel();
            lblFooter = new Label();
            btnIniciarSesion = new Guna.UI2.WinForms.Guna2Button();
            lblOlvidoContrasena = new Label();
            chkRecordarme = new Guna.UI2.WinForms.Guna2CheckBox();
            txtClave = new Guna.UI2.WinForms.Guna2TextBox();
            txtUsuario = new Guna.UI2.WinForms.Guna2TextBox();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            panelIzquierdo.SuspendLayout();
            panelDerecho.SuspendLayout();
            SuspendLayout();
            // 
            // panelIzquierdo
            // 
            panelIzquierdo.BackColor = Color.FromArgb(30, 47, 77);
            panelIzquierdo.Controls.Add(lblSistema);
            panelIzquierdo.Controls.Add(lblLogo);
            panelIzquierdo.CustomizableEdges = customizableEdges1;
            panelIzquierdo.Dock = DockStyle.Left;
            panelIzquierdo.Location = new Point(0, 0);
            panelIzquierdo.Margin = new Padding(3, 4, 3, 4);
            panelIzquierdo.Name = "panelIzquierdo";
            panelIzquierdo.ShadowDecoration.CustomizableEdges = customizableEdges2;
            panelIzquierdo.Size = new Size(571, 867);
            panelIzquierdo.TabIndex = 0;
            // 
            // lblSistema
            // 
            lblSistema.Font = new Font("Segoe UI", 14F);
            lblSistema.ForeColor = Color.White;
            lblSistema.Location = new Point(57, 600);
            lblSistema.Name = "lblSistema";
            lblSistema.Size = new Size(457, 40);
            lblSistema.TabIndex = 1;
            lblSistema.Text = "Sistema de Facturación";
            lblSistema.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Brush Script MT", 60F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(214, 40, 40);
            lblLogo.Location = new Point(57, 267);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(457, 240);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Insumos\r\nBarrera";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelDerecho
            // 
            panelDerecho.BackColor = Color.White;
            panelDerecho.Controls.Add(lblFooter);
            panelDerecho.Controls.Add(btnIniciarSesion);
            panelDerecho.Controls.Add(lblOlvidoContrasena);
            panelDerecho.Controls.Add(chkRecordarme);
            panelDerecho.Controls.Add(txtClave);
            panelDerecho.Controls.Add(txtUsuario);
            panelDerecho.Controls.Add(lblSubtitulo);
            panelDerecho.Controls.Add(lblTitulo);
            panelDerecho.CustomizableEdges = customizableEdges9;
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Location = new Point(571, 0);
            panelDerecho.Margin = new Padding(3, 4, 3, 4);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.ShadowDecoration.CustomizableEdges = customizableEdges10;
            panelDerecho.Size = new Size(572, 867);
            panelDerecho.TabIndex = 1;
            // 
            // lblFooter
            // 
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(107, 114, 128);
            lblFooter.Location = new Point(131, 740);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(366, 27);
            lblFooter.TabIndex = 7;
            lblFooter.Text = "© 2026 Insumos Barrera v1.0";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.BorderRadius = 22;
            btnIniciarSesion.CustomizableEdges = customizableEdges3;
            btnIniciarSesion.FillColor = Color.FromArgb(214, 40, 40);
            btnIniciarSesion.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnIniciarSesion.ForeColor = Color.White;
            btnIniciarSesion.HoverState.FillColor = Color.FromArgb(185, 28, 28);
            btnIniciarSesion.Location = new Point(131, 560);
            btnIniciarSesion.Margin = new Padding(3, 4, 3, 4);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnIniciarSesion.Size = new Size(366, 73);
            btnIniciarSesion.TabIndex = 6;
            btnIniciarSesion.Text = "INICIAR SESIÓN";
            btnIniciarSesion.Click += btnIniciarSesion_Click;
            // 
            // lblOlvidoContrasena
            // 
            lblOlvidoContrasena.AutoSize = true;
            lblOlvidoContrasena.Cursor = Cursors.Hand;
            lblOlvidoContrasena.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
            lblOlvidoContrasena.ForeColor = Color.FromArgb(37, 99, 235);
            lblOlvidoContrasena.Location = new Point(326, 489);
            lblOlvidoContrasena.Name = "lblOlvidoContrasena";
            lblOlvidoContrasena.Size = new Size(186, 23);
            lblOlvidoContrasena.TabIndex = 5;
            lblOlvidoContrasena.Text = "¿Olvidó su contraseña?";
            // 
            // chkRecordarme
            // 
            chkRecordarme.CheckedState.BorderColor = Color.FromArgb(214, 40, 40);
            chkRecordarme.CheckedState.BorderRadius = 3;
            chkRecordarme.CheckedState.BorderThickness = 0;
            chkRecordarme.CheckedState.FillColor = Color.FromArgb(214, 40, 40);
            chkRecordarme.Font = new Font("Segoe UI", 10F);
            chkRecordarme.ForeColor = Color.FromArgb(75, 85, 99);
            chkRecordarme.Location = new Point(131, 487);
            chkRecordarme.Margin = new Padding(3, 4, 3, 4);
            chkRecordarme.Name = "chkRecordarme";
            chkRecordarme.Size = new Size(137, 32);
            chkRecordarme.TabIndex = 4;
            chkRecordarme.Text = "Recordarme";
            chkRecordarme.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            chkRecordarme.UncheckedState.BorderRadius = 3;
            chkRecordarme.UncheckedState.BorderThickness = 0;
            chkRecordarme.UncheckedState.FillColor = Color.Transparent;
            // 
            // txtClave
            // 
            txtClave.BorderColor = Color.FromArgb(209, 213, 219);
            txtClave.BorderRadius = 22;
            txtClave.BorderThickness = 2;
            txtClave.CustomizableEdges = customizableEdges5;
            txtClave.DefaultText = "";
            txtClave.FocusedState.BorderColor = Color.FromArgb(214, 40, 40);
            txtClave.Font = new Font("Segoe UI", 12F);
            txtClave.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtClave.Location = new Point(131, 393);
            txtClave.Margin = new Padding(3, 5, 3, 5);
            txtClave.Name = "txtClave";
            txtClave.PasswordChar = '●';
            txtClave.PlaceholderText = "🔒  Contraseña";
            txtClave.SelectedText = "";
            txtClave.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtClave.Size = new Size(366, 67);
            txtClave.TabIndex = 3;
            // 
            // txtUsuario
            // 
            txtUsuario.BorderColor = Color.FromArgb(209, 213, 219);
            txtUsuario.BorderRadius = 22;
            txtUsuario.BorderThickness = 2;
            txtUsuario.CustomizableEdges = customizableEdges7;
            txtUsuario.DefaultText = "";
            txtUsuario.FocusedState.BorderColor = Color.FromArgb(214, 40, 40);
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtUsuario.Location = new Point(131, 307);
            txtUsuario.Margin = new Padding(3, 5, 3, 5);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "👤  Usuario";
            txtUsuario.SelectedText = "";
            txtUsuario.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtUsuario.Size = new Size(366, 67);
            txtUsuario.TabIndex = 2;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 12F);
            lblSubtitulo.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitulo.Location = new Point(131, 220);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(217, 28);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Ingresa tus credenciales";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 47, 77);
            lblTitulo.Location = new Point(126, 133);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(318, 62);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Iniciar Sesión";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1143, 867);
            Controls.Add(panelDerecho);
            Controls.Add(panelIzquierdo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Insumos Barrera - Iniciar Sesión";
            panelIzquierdo.ResumeLayout(false);
            panelDerecho.ResumeLayout(false);
            panelDerecho.PerformLayout();
            ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel panelIzquierdo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSistema;
        private Guna.UI2.WinForms.Guna2Panel panelDerecho;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2TextBox txtUsuario;
        private Guna.UI2.WinForms.Guna2TextBox txtClave;
        private Guna.UI2.WinForms.Guna2Button btnIniciarSesion;
        private System.Windows.Forms.Label lblFooter;
        private Guna.UI2.WinForms.Guna2CheckBox chkRecordarme;
        private System.Windows.Forms.Label lblOlvidoContrasena;
    }
}