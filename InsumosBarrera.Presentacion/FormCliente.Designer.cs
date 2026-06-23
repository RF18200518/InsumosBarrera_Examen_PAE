namespace InsumosBarrera.Presentacion
{
    partial class FormCliente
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.cboTipo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtCedula = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNombre = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDireccion = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTelefono = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCorreo = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Text = "Nuevo Cliente";

            ConfigurarEtiqueta(this.lblTipo, "Tipo de Cliente *", 30, 75);
            ConfigurarCombo(this.cboTipo, 30, 98, 250);

            ConfigurarEtiqueta(this.lblCedula, "Cédula / RUC", 300, 75);
            ConfigurarCaja(this.txtCedula, 300, 98, 270);

            ConfigurarEtiqueta(this.lblNombre, "Nombre Completo *", 30, 150);
            ConfigurarCaja(this.txtNombre, 30, 173, 540);

            ConfigurarEtiqueta(this.lblDireccion, "Dirección", 30, 225);
            ConfigurarCaja(this.txtDireccion, 30, 248, 540);

            ConfigurarEtiqueta(this.lblTelefono, "Teléfono", 30, 300);
            ConfigurarCaja(this.txtTelefono, 30, 323, 250);

            ConfigurarEtiqueta(this.lblCorreo, "Correo", 300, 300);
            ConfigurarCaja(this.txtCorreo, 300, 323, 270);

            // btnGuardar
            this.btnGuardar.BorderRadius = 8;
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Text = "💾  Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(320, 400);
            this.btnGuardar.Size = new System.Drawing.Size(140, 45);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.BorderRadius = 8;
            this.btnCancelar.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnCancelar.BorderThickness = 1;
            this.btnCancelar.FillColor = System.Drawing.Color.White;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(470, 400);
            this.btnCancelar.Size = new System.Drawing.Size(120, 45);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // FormCliente
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(620, 470);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.cboTipo);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.txtCedula);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblCorreo);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cliente";
            this.Load += new System.EventHandler(this.FormCliente_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigurarEtiqueta(System.Windows.Forms.Label lbl, string texto, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Text = texto;
        }

        private void ConfigurarCaja(Guna.UI2.WinForms.Guna2TextBox txt, int x, int y, int ancho)
        {
            txt.BorderRadius = 8;
            txt.Font = new System.Drawing.Font("Segoe UI", 11F);
            txt.Location = new System.Drawing.Point(x, y);
            txt.Size = new System.Drawing.Size(ancho, 40);
            txt.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
        }

        private void ConfigurarCombo(Guna.UI2.WinForms.Guna2ComboBox cbo, int x, int y, int ancho)
        {
            cbo.BorderRadius = 8;
            cbo.Font = new System.Drawing.Font("Segoe UI", 11F);
            cbo.Location = new System.Drawing.Point(x, y);
            cbo.Size = new System.Drawing.Size(ancho, 40);
            cbo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        }

        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2ComboBox cboTipo;
        private Guna.UI2.WinForms.Guna2TextBox txtCedula;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private Guna.UI2.WinForms.Guna2TextBox txtDireccion;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefono;
        private Guna.UI2.WinForms.Guna2TextBox txtCorreo;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblCorreo;
    }
}
