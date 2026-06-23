namespace InsumosBarrera.Presentacion
{
    partial class FormProducto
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
            this.txtCodigo = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNombre = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDescripcion = new Guna.UI2.WinForms.Guna2TextBox();
            this.cboCategoria = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboMarca = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboUnidad = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtPrecio = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMayoreo = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtStock = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtStockMin = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblUnidad = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblMayoreo = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblStockMin = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Text = "Nuevo Producto";

            // Helpers de etiqueta y caja
            ConfigurarEtiqueta(this.lblCodigo, "Código *", 30, 75);
            ConfigurarCaja(this.txtCodigo, 30, 98, 250);

            ConfigurarEtiqueta(this.lblNombre, "Nombre *", 300, 75);
            ConfigurarCaja(this.txtNombre, 300, 98, 340);

            ConfigurarEtiqueta(this.lblDescripcion, "Descripción", 30, 150);
            ConfigurarCaja(this.txtDescripcion, 30, 173, 610);

            ConfigurarEtiqueta(this.lblCategoria, "Categoría *", 30, 225);
            ConfigurarCombo(this.cboCategoria, 30, 248, 290);

            ConfigurarEtiqueta(this.lblMarca, "Marca", 340, 225);
            ConfigurarCombo(this.cboMarca, 340, 248, 300);

            ConfigurarEtiqueta(this.lblUnidad, "Unidad de Medida *", 30, 300);
            ConfigurarCombo(this.cboUnidad, 30, 323, 290);

            ConfigurarEtiqueta(this.lblPrecio, "Precio Unitario *", 340, 300);
            ConfigurarCaja(this.txtPrecio, 340, 323, 140);

            ConfigurarEtiqueta(this.lblMayoreo, "Precio Mayoreo", 500, 300);
            ConfigurarCaja(this.txtMayoreo, 500, 323, 140);

            ConfigurarEtiqueta(this.lblStock, "Stock Disponible *", 30, 375);
            ConfigurarCaja(this.txtStock, 30, 398, 140);

            ConfigurarEtiqueta(this.lblStockMin, "Stock Mínimo *", 190, 375);
            ConfigurarCaja(this.txtStockMin, 190, 398, 130);

            // btnGuardar
            this.btnGuardar.BorderRadius = 8;
            this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Text = "💾  Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(390, 470);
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
            this.btnCancelar.Location = new System.Drawing.Point(540, 470);
            this.btnCancelar.Size = new System.Drawing.Size(120, 45);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // FormProducto
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(690, 540);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.cboCategoria);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.cboMarca);
            this.Controls.Add(this.lblUnidad);
            this.Controls.Add(this.cboUnidad);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.lblMayoreo);
            this.Controls.Add(this.txtMayoreo);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.lblStockMin);
            this.Controls.Add(this.txtStockMin);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormProducto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Producto";
            this.Load += new System.EventHandler(this.FormProducto_Load);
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
        private Guna.UI2.WinForms.Guna2TextBox txtCodigo;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private Guna.UI2.WinForms.Guna2TextBox txtDescripcion;
        private Guna.UI2.WinForms.Guna2ComboBox cboCategoria;
        private Guna.UI2.WinForms.Guna2ComboBox cboMarca;
        private Guna.UI2.WinForms.Guna2ComboBox cboUnidad;
        private Guna.UI2.WinForms.Guna2TextBox txtPrecio;
        private Guna.UI2.WinForms.Guna2TextBox txtMayoreo;
        private Guna.UI2.WinForms.Guna2TextBox txtStock;
        private Guna.UI2.WinForms.Guna2TextBox txtStockMin;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblUnidad;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblMayoreo;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblStockMin;
    }
}
