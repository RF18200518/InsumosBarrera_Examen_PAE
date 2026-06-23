namespace InsumosBarrera.Presentacion
{
    partial class UCDashboard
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
            this.cardVentas = new Guna.UI2.WinForms.Guna2Panel();
            this.iconVentas = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblIconVentas = new System.Windows.Forms.Label();
            this.lblVentasTitulo = new System.Windows.Forms.Label();
            this.lblVentasNum = new System.Windows.Forms.Label();

            this.cardRecaudado = new Guna.UI2.WinForms.Guna2Panel();
            this.iconRecaudado = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblIconRecaudado = new System.Windows.Forms.Label();
            this.lblRecaudadoTitulo = new System.Windows.Forms.Label();
            this.lblRecaudadoNum = new System.Windows.Forms.Label();

            this.cardStock = new Guna.UI2.WinForms.Guna2Panel();
            this.iconStock = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblIconStock = new System.Windows.Forms.Label();
            this.lblStockTitulo = new System.Windows.Forms.Label();
            this.lblStockNum = new System.Windows.Forms.Label();

            this.cardFacturas = new Guna.UI2.WinForms.Guna2Panel();
            this.iconFacturas = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblIconFacturas = new System.Windows.Forms.Label();
            this.lblFacturasTitulo = new System.Windows.Forms.Label();
            this.lblFacturasNum = new System.Windows.Forms.Label();

            this.cardTabla = new Guna.UI2.WinForms.Guna2Panel();
            this.lblVentasRecientes = new System.Windows.Forms.Label();
            this.lblVerTodas = new System.Windows.Forms.Label();
            this.dgvVentasRecientes = new Guna.UI2.WinForms.Guna2DataGridView();

            this.cardVentas.SuspendLayout();
            this.cardRecaudado.SuspendLayout();
            this.cardStock.SuspendLayout();
            this.cardFacturas.SuspendLayout();
            this.cardTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconVentas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconRecaudado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconFacturas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentasRecientes)).BeginInit();
            this.SuspendLayout();

            // ===== CARD VENTAS (rojo) =====
            ConfigurarCard(this.cardVentas, 25, 20);
            this.cardVentas.Controls.Add(this.lblVentasNum);
            this.cardVentas.Controls.Add(this.lblVentasTitulo);
            this.cardVentas.Controls.Add(this.iconVentas);
            ConfigurarIconoCard(this.iconVentas, this.lblIconVentas, System.Drawing.Color.FromArgb(214, 40, 40), "🛒");
            ConfigurarTituloCard(this.lblVentasTitulo, "Ventas del Día");
            ConfigurarNumeroCard(this.lblVentasNum);
            this.lblVentasNum.Text = "0";

            // ===== CARD RECAUDADO (verde) =====
            ConfigurarCard(this.cardRecaudado, 295, 20);
            this.cardRecaudado.Controls.Add(this.lblRecaudadoNum);
            this.cardRecaudado.Controls.Add(this.lblRecaudadoTitulo);
            this.cardRecaudado.Controls.Add(this.iconRecaudado);
            ConfigurarIconoCard(this.iconRecaudado, this.lblIconRecaudado, System.Drawing.Color.FromArgb(22, 163, 74), "💵");
            ConfigurarTituloCard(this.lblRecaudadoTitulo, "Total Recaudado");
            ConfigurarNumeroCard(this.lblRecaudadoNum);
            this.lblRecaudadoNum.Text = "C$0.00";

            // ===== CARD STOCK (amarillo) =====
            ConfigurarCard(this.cardStock, 565, 20);
            this.cardStock.Controls.Add(this.lblStockNum);
            this.cardStock.Controls.Add(this.lblStockTitulo);
            this.cardStock.Controls.Add(this.iconStock);
            ConfigurarIconoCard(this.iconStock, this.lblIconStock, System.Drawing.Color.FromArgb(245, 183, 49), "⚠️");
            ConfigurarTituloCard(this.lblStockTitulo, "Productos Bajo Stock");
            ConfigurarNumeroCard(this.lblStockNum);
            this.lblStockNum.Text = "0";

            // ===== CARD FACTURAS (azul) =====
            ConfigurarCard(this.cardFacturas, 835, 20);
            this.cardFacturas.Controls.Add(this.lblFacturasNum);
            this.cardFacturas.Controls.Add(this.lblFacturasTitulo);
            this.cardFacturas.Controls.Add(this.iconFacturas);
            ConfigurarIconoCard(this.iconFacturas, this.lblIconFacturas, System.Drawing.Color.FromArgb(37, 99, 235), "📄");
            ConfigurarTituloCard(this.lblFacturasTitulo, "Facturas Emitidas");
            ConfigurarNumeroCard(this.lblFacturasNum);
            this.lblFacturasNum.Text = "0";

            // ===== CARD TABLA =====
            this.cardTabla.BackColor = System.Drawing.Color.White;
            this.cardTabla.BorderRadius = 12;
            this.cardTabla.Controls.Add(this.lblVerTodas);
            this.cardTabla.Controls.Add(this.lblVentasRecientes);
            this.cardTabla.Controls.Add(this.dgvVentasRecientes);
            this.cardTabla.Location = new System.Drawing.Point(25, 190);
            this.cardTabla.Name = "cardTabla";
            this.cardTabla.ShadowDecoration.Enabled = true;
            this.cardTabla.ShadowDecoration.Depth = 15;
            this.cardTabla.ShadowDecoration.Color = System.Drawing.Color.FromArgb(50, 200, 200, 200);
            this.cardTabla.Size = new System.Drawing.Size(1050, 430);

            // lblVentasRecientes
            this.lblVentasRecientes.AutoSize = true;
            this.lblVentasRecientes.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblVentasRecientes.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblVentasRecientes.Location = new System.Drawing.Point(25, 20);
            this.lblVentasRecientes.Name = "lblVentasRecientes";
            this.lblVentasRecientes.Text = "Ventas Recientes";

            // lblVerTodas
            this.lblVerTodas.AutoSize = true;
            this.lblVerTodas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblVerTodas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVerTodas.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblVerTodas.Location = new System.Drawing.Point(960, 28);
            this.lblVerTodas.Name = "lblVerTodas";
            this.lblVerTodas.Text = "Ver Todas";

            // dgvVentasRecientes
            this.dgvVentasRecientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvVentasRecientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVentasRecientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVentasRecientes.ColumnHeadersHeight = 42;
            this.dgvVentasRecientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvVentasRecientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvVentasRecientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.dgvVentasRecientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvVentasRecientes.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvVentasRecientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvVentasRecientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvVentasRecientes.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvVentasRecientes.RowTemplate.Height = 40;
            this.dgvVentasRecientes.EnableHeadersVisualStyles = false;
            this.dgvVentasRecientes.Location = new System.Drawing.Point(25, 65);
            this.dgvVentasRecientes.Name = "dgvVentasRecientes";
            this.dgvVentasRecientes.RowHeadersVisible = false;
            this.dgvVentasRecientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentasRecientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVentasRecientes.MultiSelect = false;
            this.dgvVentasRecientes.AllowUserToAddRows = false;
            this.dgvVentasRecientes.AllowUserToDeleteRows = false;
            this.dgvVentasRecientes.ReadOnly = true;
            this.dgvVentasRecientes.Size = new System.Drawing.Size(1000, 345);
            this.dgvVentasRecientes.GridColor = System.Drawing.Color.FromArgb(240, 242, 245);

            // ===== UCDashboard =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Controls.Add(this.cardTabla);
            this.Controls.Add(this.cardFacturas);
            this.Controls.Add(this.cardStock);
            this.Controls.Add(this.cardRecaudado);
            this.Controls.Add(this.cardVentas);
            this.Name = "UCDashboard";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCDashboard_Load);
            this.cardVentas.ResumeLayout(false);
            this.cardRecaudado.ResumeLayout(false);
            this.cardStock.ResumeLayout(false);
            this.cardFacturas.ResumeLayout(false);
            this.cardTabla.ResumeLayout(false);
            this.cardTabla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconVentas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconRecaudado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconFacturas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentasRecientes)).EndInit();
            this.ResumeLayout(false);
        }

        private void ConfigurarCard(Guna.UI2.WinForms.Guna2Panel card, int x, int y)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderRadius = 12;
            card.Location = new System.Drawing.Point(x, y);
            card.Size = new System.Drawing.Size(250, 150);
            card.ShadowDecoration.Enabled = true;
            card.ShadowDecoration.Depth = 15;
            card.ShadowDecoration.Color = System.Drawing.Color.FromArgb(50, 200, 200, 200);
        }

        private void ConfigurarIconoCard(Guna.UI2.WinForms.Guna2CirclePictureBox icon, System.Windows.Forms.Label lbl, System.Drawing.Color color, string emoji)
        {
            icon.FillColor = color;
            icon.Location = new System.Drawing.Point(20, 20);
            icon.Size = new System.Drawing.Size(50, 50);
            icon.TabStop = false;

            lbl.Font = new System.Drawing.Font("Segoe UI Emoji", 16F);
            lbl.ForeColor = System.Drawing.Color.White;
            lbl.BackColor = System.Drawing.Color.Transparent;
            lbl.Text = emoji;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lbl.Parent = icon;
            lbl.Dock = System.Windows.Forms.DockStyle.Fill;
            lbl.BringToFront();
        }

        private void ConfigurarTituloCard(System.Windows.Forms.Label lbl, string texto)
        {
            lbl.AutoSize = false;
            lbl.Font = new System.Drawing.Font("Segoe UI", 11F);
            lbl.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lbl.Location = new System.Drawing.Point(85, 20);
            lbl.Size = new System.Drawing.Size(150, 50);
            lbl.Text = texto;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        }

        private void ConfigurarNumeroCard(System.Windows.Forms.Label lbl)
        {
            lbl.AutoSize = false;
            lbl.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            lbl.Location = new System.Drawing.Point(20, 85);
            lbl.Size = new System.Drawing.Size(220, 50);
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        }

        private Guna.UI2.WinForms.Guna2Panel cardVentas;
        private Guna.UI2.WinForms.Guna2CirclePictureBox iconVentas;
        private System.Windows.Forms.Label lblIconVentas;
        private System.Windows.Forms.Label lblVentasTitulo;
        private System.Windows.Forms.Label lblVentasNum;
        private Guna.UI2.WinForms.Guna2Panel cardRecaudado;
        private Guna.UI2.WinForms.Guna2CirclePictureBox iconRecaudado;
        private System.Windows.Forms.Label lblIconRecaudado;
        private System.Windows.Forms.Label lblRecaudadoTitulo;
        private System.Windows.Forms.Label lblRecaudadoNum;
        private Guna.UI2.WinForms.Guna2Panel cardStock;
        private Guna.UI2.WinForms.Guna2CirclePictureBox iconStock;
        private System.Windows.Forms.Label lblIconStock;
        private System.Windows.Forms.Label lblStockTitulo;
        private System.Windows.Forms.Label lblStockNum;
        private Guna.UI2.WinForms.Guna2Panel cardFacturas;
        private Guna.UI2.WinForms.Guna2CirclePictureBox iconFacturas;
        private System.Windows.Forms.Label lblIconFacturas;
        private System.Windows.Forms.Label lblFacturasTitulo;
        private System.Windows.Forms.Label lblFacturasNum;
        private Guna.UI2.WinForms.Guna2Panel cardTabla;
        private System.Windows.Forms.Label lblVentasRecientes;
        private System.Windows.Forms.Label lblVerTodas;
        private Guna.UI2.WinForms.Guna2DataGridView dgvVentasRecientes;
    }
}
