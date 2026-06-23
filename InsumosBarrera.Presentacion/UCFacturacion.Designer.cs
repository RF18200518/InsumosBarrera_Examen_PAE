namespace InsumosBarrera.Presentacion
{
    partial class UCFacturacion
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
            this.cardCliente = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloCliente = new System.Windows.Forms.Label();
            this.btnNuevoCliente = new Guna.UI2.WinForms.Guna2Button();
            this.cboCliente = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblRucT = new System.Windows.Forms.Label();
            this.txtRucCliente = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNombreT = new System.Windows.Forms.Label();
            this.txtNombreCliente = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDirT = new System.Windows.Forms.Label();
            this.txtDirCliente = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTelT = new System.Windows.Forms.Label();
            this.txtTelCliente = new Guna.UI2.WinForms.Guna2TextBox();

            this.cardAgregar = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloAgregar = new System.Windows.Forms.Label();
            this.txtBuscarProducto = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgvBusqueda = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAgregar = new Guna.UI2.WinForms.Guna2Button();

            this.cardTotales = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloTotales = new System.Windows.Forms.Label();
            this.lblSubtotalT = new System.Windows.Forms.Label();
            this.lblSubtotalVal = new System.Windows.Forms.Label();
            this.lblIvaT = new System.Windows.Forms.Label();
            this.lblIvaVal = new System.Windows.Forms.Label();
            this.lblTotalT = new System.Windows.Forms.Label();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblMetodoT = new System.Windows.Forms.Label();
            this.cboMetodo = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnFacturar = new Guna.UI2.WinForms.Guna2Button();

            this.cardDetalle = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTituloDetalle = new System.Windows.Forms.Label();
            this.dgvCarrito = new Guna.UI2.WinForms.Guna2DataGridView();

            this.cardCliente.SuspendLayout();
            this.cardAgregar.SuspendLayout();
            this.cardTotales.SuspendLayout();
            this.cardDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBusqueda)).BeginInit();
            this.SuspendLayout();

            // ===== CARD CLIENTE =====
            CardBlanca(this.cardCliente, 25, 80, 360, 310);
            this.cardCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.cardCliente.Controls.Add(this.lblTituloCliente);
            this.cardCliente.Controls.Add(this.btnNuevoCliente);
            this.cardCliente.Controls.Add(this.cboCliente);
            this.cardCliente.Controls.Add(this.lblRucT);
            this.cardCliente.Controls.Add(this.txtRucCliente);
            this.cardCliente.Controls.Add(this.lblNombreT);
            this.cardCliente.Controls.Add(this.txtNombreCliente);
            this.cardCliente.Controls.Add(this.lblDirT);
            this.cardCliente.Controls.Add(this.txtDirCliente);
            this.cardCliente.Controls.Add(this.lblTelT);
            this.cardCliente.Controls.Add(this.txtTelCliente);

            TituloCard(this.lblTituloCliente, "Datos del Cliente", 20, 15);

            this.btnNuevoCliente.BorderRadius = 8;
            this.btnNuevoCliente.FillColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.btnNuevoCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevoCliente.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.btnNuevoCliente.Text = "Nuevo Cliente";
            this.btnNuevoCliente.Location = new System.Drawing.Point(240, 12);
            this.btnNuevoCliente.Name = "btnNuevoCliente";
            this.btnNuevoCliente.Size = new System.Drawing.Size(105, 32);
            this.btnNuevoCliente.Click += new System.EventHandler(this.btnNuevoCliente_Click);

            this.cboCliente.BorderRadius = 8;
            this.cboCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCliente.Location = new System.Drawing.Point(20, 52);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new System.Drawing.Size(325, 36);
            this.cboCliente.SelectedIndexChanged += new System.EventHandler(this.cboCliente_SelectedIndexChanged);

            // Campos editables (cliente ocasional)
            EtiquetaInfo(this.lblRucT, "RUC/Cédula", 20, 102);
            CajaCliente(this.txtRucCliente, 130, 98, 215);
            EtiquetaInfo(this.lblNombreT, "Nombre", 20, 138);
            CajaCliente(this.txtNombreCliente, 130, 134, 215);
            EtiquetaInfo(this.lblDirT, "Dirección", 20, 174);
            CajaCliente(this.txtDirCliente, 130, 170, 215);
            EtiquetaInfo(this.lblTelT, "Teléfono", 20, 210);
            CajaCliente(this.txtTelCliente, 130, 206, 215);

            // ===== CARD AGREGAR PRODUCTOS (con barra de búsqueda + tabla) =====
            CardBlanca(this.cardAgregar, 405, 80, 380, 310);
            this.cardAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cardAgregar.Controls.Add(this.lblTituloAgregar);
            this.cardAgregar.Controls.Add(this.txtBuscarProducto);
            this.cardAgregar.Controls.Add(this.dgvBusqueda);
            this.cardAgregar.Controls.Add(this.lblCantidad);
            this.cardAgregar.Controls.Add(this.txtCantidad);
            this.cardAgregar.Controls.Add(this.btnAgregar);

            TituloCard(this.lblTituloAgregar, "Agregar Productos", 20, 15);

            // Label de estado de precio mayoreo
            this.lblEstadoMayoreo = new System.Windows.Forms.Label();
            this.lblEstadoMayoreo.AutoSize = true;
            this.lblEstadoMayoreo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoMayoreo.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblEstadoMayoreo.Location = new System.Drawing.Point(20, 242);
            this.lblEstadoMayoreo.Text = "";
            this.cardAgregar.Controls.Add(this.lblEstadoMayoreo);

            // Barra de búsqueda
            this.txtBuscarProducto.BorderRadius = 8;
            this.txtBuscarProducto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscarProducto.PlaceholderText = "🔍  Buscar producto por código o nombre...";
            this.txtBuscarProducto.Location = new System.Drawing.Point(20, 50);
            this.txtBuscarProducto.Name = "txtBuscarProducto";
            this.txtBuscarProducto.Size = new System.Drawing.Size(345, 38);
            this.txtBuscarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtBuscarProducto.TextChanged += new System.EventHandler(this.txtBuscarProducto_TextChanged);

            // Tabla de resultados de la búsqueda
            this.dgvBusqueda.BackgroundColor = System.Drawing.Color.White;
            this.dgvBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBusqueda.ColumnHeadersHeight = 32;
            this.dgvBusqueda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBusqueda.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvBusqueda.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvBusqueda.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.dgvBusqueda.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvBusqueda.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvBusqueda.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(214, 40, 40);
            this.dgvBusqueda.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvBusqueda.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvBusqueda.RowTemplate.Height = 30;
            this.dgvBusqueda.EnableHeadersVisualStyles = false;
            this.dgvBusqueda.Location = new System.Drawing.Point(20, 95);
            this.dgvBusqueda.Name = "dgvBusqueda";
            this.dgvBusqueda.RowHeadersVisible = false;
            this.dgvBusqueda.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBusqueda.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBusqueda.MultiSelect = false;
            this.dgvBusqueda.ReadOnly = true;
            this.dgvBusqueda.AllowUserToAddRows = false;
            this.dgvBusqueda.AllowUserToResizeRows = false;
            this.dgvBusqueda.GridColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.dgvBusqueda.Size = new System.Drawing.Size(345, 150);
            this.dgvBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvBusqueda.SelectionChanged += new System.EventHandler(this.dgvBusqueda_SelectionChanged);
            this.dgvBusqueda.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBusqueda_CellDoubleClick);

            EtiquetaInfo(this.lblCantidad, "Cantidad", 20, 255);
            this.txtCantidad.BorderRadius = 8;
            this.txtCantidad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCantidad.Location = new System.Drawing.Point(20, 270);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(90, 32);
            this.txtCantidad.Text = "1";

            this.btnAgregar.BorderRadius = 8;
            this.btnAgregar.FillColor = System.Drawing.Color.FromArgb(214, 40, 40);
            this.btnAgregar.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Text = "➕  Agregar al Carrito";
            this.btnAgregar.Location = new System.Drawing.Point(125, 267);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(240, 38);
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            // ===== CARD TOTALES =====
            CardBlanca(this.cardTotales, 805, 80, 300, 480);
            this.cardTotales.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            this.cardTotales.Controls.Add(this.lblTituloTotales);
            this.cardTotales.Controls.Add(this.lblSubtotalT);
            this.cardTotales.Controls.Add(this.lblSubtotalVal);
            this.cardTotales.Controls.Add(this.lblIvaT);
            this.cardTotales.Controls.Add(this.lblIvaVal);
            this.cardTotales.Controls.Add(this.lblTotalT);
            this.cardTotales.Controls.Add(this.lblTotalVal);
            this.cardTotales.Controls.Add(this.lblMetodoT);
            this.cardTotales.Controls.Add(this.cboMetodo);
            this.cardTotales.Controls.Add(this.btnFacturar);

            TituloCard(this.lblTituloTotales, "Resumen", 20, 15);

            EtiquetaInfo(this.lblSubtotalT, "Subtotal", 20, 60);
            this.lblSubtotalVal.AutoSize = false;
            this.lblSubtotalVal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSubtotalVal.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblSubtotalVal.Location = new System.Drawing.Point(120, 58);
            this.lblSubtotalVal.Size = new System.Drawing.Size(150, 22);
            this.lblSubtotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSubtotalVal.Text = "C$0.00";

            EtiquetaInfo(this.lblIvaT, "IVA 15%", 20, 92);
            this.lblIvaVal.AutoSize = false;
            this.lblIvaVal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIvaVal.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblIvaVal.Location = new System.Drawing.Point(120, 90);
            this.lblIvaVal.Size = new System.Drawing.Size(150, 22);
            this.lblIvaVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblIvaVal.Text = "C$0.00";

            this.lblTotalT.AutoSize = true;
            this.lblTotalT.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalT.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTotalT.Location = new System.Drawing.Point(20, 130);
            this.lblTotalT.Text = "TOTAL A PAGAR:";

            this.lblTotalVal.AutoSize = false;
            this.lblTotalVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalVal.ForeColor = System.Drawing.Color.FromArgb(214, 40, 40);
            this.lblTotalVal.Location = new System.Drawing.Point(20, 152);
            this.lblTotalVal.Size = new System.Drawing.Size(260, 40);
            this.lblTotalVal.Text = "C$0.00";
            this.lblTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            EtiquetaInfo(this.lblMetodoT, "Método de pago", 20, 185);
            this.cboMetodo.BorderRadius = 8;
            this.cboMetodo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMetodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMetodo.Location = new System.Drawing.Point(20, 210);
            this.cboMetodo.Name = "cboMetodo";
            this.cboMetodo.Size = new System.Drawing.Size(250, 38);
            this.cboMetodo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.btnFacturar.BorderRadius = 8;
            this.btnFacturar.FillColor = System.Drawing.Color.FromArgb(214, 40, 40);
            this.btnFacturar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnFacturar.ForeColor = System.Drawing.Color.White;
            this.btnFacturar.Text = "FACTURAR";
            this.btnFacturar.Location = new System.Drawing.Point(20, 345);
            this.btnFacturar.Name = "btnFacturar";
            this.btnFacturar.Size = new System.Drawing.Size(250, 55);
            this.btnFacturar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnFacturar.Click += new System.EventHandler(this.btnFacturar_Click);

            // ===== CARD DETALLE =====
            CardBlanca(this.cardDetalle, 25, 405, 760, 215);
            this.cardDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.cardDetalle.Controls.Add(this.lblTituloDetalle);
            this.cardDetalle.Controls.Add(this.dgvCarrito);

            TituloCard(this.lblTituloDetalle, "Detalle de la Factura", 20, 15);

            this.dgvCarrito.BackgroundColor = System.Drawing.Color.White;
            this.dgvCarrito.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCarrito.ColumnHeadersHeight = 38;
            this.dgvCarrito.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCarrito.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvCarrito.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvCarrito.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.dgvCarrito.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvCarrito.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvCarrito.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvCarrito.RowTemplate.Height = 36;
            this.dgvCarrito.EnableHeadersVisualStyles = false;
            this.dgvCarrito.Location = new System.Drawing.Point(20, 55);
            this.dgvCarrito.Name = "dgvCarrito";
            this.dgvCarrito.RowHeadersVisible = false;
            this.dgvCarrito.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCarrito.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarrito.MultiSelect = false;
            this.dgvCarrito.ReadOnly = true;
            this.dgvCarrito.AllowUserToAddRows = false;
            this.dgvCarrito.GridColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.dgvCarrito.Size = new System.Drawing.Size(720, 140);
            this.dgvCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvCarrito.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCarrito_CellContentClick);

            // ===== UCFacturacion =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.cardCliente);
            this.Controls.Add(this.cardAgregar);
            this.Controls.Add(this.cardTotales);
            this.Controls.Add(this.cardDetalle);
            this.Name = "UCFacturacion";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCFacturacion_Load);
            this.cardCliente.ResumeLayout(false);
            this.cardCliente.PerformLayout();
            this.cardAgregar.ResumeLayout(false);
            this.cardAgregar.PerformLayout();
            this.cardTotales.ResumeLayout(false);
            this.cardTotales.PerformLayout();
            this.cardDetalle.ResumeLayout(false);
            this.cardDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarrito)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBusqueda)).EndInit();
            this.ResumeLayout(false);
        }

        private void CardBlanca(Guna.UI2.WinForms.Guna2Panel card, int x, int y, int w, int h)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderRadius = 12;
            card.Location = new System.Drawing.Point(x, y);
            card.Size = new System.Drawing.Size(w, h);
            card.ShadowDecoration.Enabled = true;
            card.ShadowDecoration.Depth = 12;
            card.ShadowDecoration.Color = System.Drawing.Color.FromArgb(50, 200, 200, 200);
        }

        private void TituloCard(System.Windows.Forms.Label lbl, string texto, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Text = texto;
        }

        private void EtiquetaInfo(System.Windows.Forms.Label lbl, string texto, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lbl.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Text = texto;
        }

        private void CajaCliente(Guna.UI2.WinForms.Guna2TextBox txt, int x, int y, int ancho)
        {
            txt.BorderRadius = 6;
            txt.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            txt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txt.Location = new System.Drawing.Point(x, y);
            txt.Size = new System.Drawing.Size(ancho, 30);
        }

        private Guna.UI2.WinForms.Guna2Panel cardCliente;
        private System.Windows.Forms.Label lblTituloCliente;
        private Guna.UI2.WinForms.Guna2Button btnNuevoCliente;
        private Guna.UI2.WinForms.Guna2ComboBox cboCliente;
        private System.Windows.Forms.Label lblRucT;
        private Guna.UI2.WinForms.Guna2TextBox txtRucCliente;
        private System.Windows.Forms.Label lblNombreT;
        private Guna.UI2.WinForms.Guna2TextBox txtNombreCliente;
        private System.Windows.Forms.Label lblDirT;
        private Guna.UI2.WinForms.Guna2TextBox txtDirCliente;
        private System.Windows.Forms.Label lblTelT;
        private Guna.UI2.WinForms.Guna2TextBox txtTelCliente;
        private Guna.UI2.WinForms.Guna2Panel cardAgregar;
        private System.Windows.Forms.Label lblTituloAgregar;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscarProducto;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBusqueda;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblEstadoMayoreo;
        private Guna.UI2.WinForms.Guna2TextBox txtCantidad;
        private Guna.UI2.WinForms.Guna2Button btnAgregar;
        private Guna.UI2.WinForms.Guna2Panel cardTotales;
        private System.Windows.Forms.Label lblTituloTotales;
        private System.Windows.Forms.Label lblSubtotalT;
        private System.Windows.Forms.Label lblSubtotalVal;
        private System.Windows.Forms.Label lblIvaT;
        private System.Windows.Forms.Label lblIvaVal;
        private System.Windows.Forms.Label lblTotalT;
        private System.Windows.Forms.Label lblTotalVal;
        private System.Windows.Forms.Label lblMetodoT;
        private Guna.UI2.WinForms.Guna2ComboBox cboMetodo;
        private Guna.UI2.WinForms.Guna2Button btnFacturar;
        private Guna.UI2.WinForms.Guna2Panel cardDetalle;
        private System.Windows.Forms.Label lblTituloDetalle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCarrito;
    }
}
