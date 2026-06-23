namespace InsumosBarrera.Presentacion
{
    partial class UCHistorialVentas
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
            this.panelBarra = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtBuscar = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnFiltrar = new Guna.UI2.WinForms.Guna2Button();
            this.cardGrid = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvVentas = new Guna.UI2.WinForms.Guna2DataGridView();
            this.panelInferior = new Guna.UI2.WinForms.Guna2Panel();
            this.btnVerDetalle = new Guna.UI2.WinForms.Guna2Button();
            this.btnAnular = new Guna.UI2.WinForms.Guna2Button();
            this.lblTotalReg = new System.Windows.Forms.Label();
            this.panelBarra.SuspendLayout();
            this.cardGrid.SuspendLayout();
            this.panelInferior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();

            // ===== panelBarra (Top) =====
            this.panelBarra.BackColor = System.Drawing.Color.Transparent;
            this.panelBarra.Controls.Add(this.lblDesde);
            this.panelBarra.Controls.Add(this.dtpDesde);
            this.panelBarra.Controls.Add(this.lblHasta);
            this.panelBarra.Controls.Add(this.dtpHasta);
            this.panelBarra.Controls.Add(this.txtBuscar);
            this.panelBarra.Controls.Add(this.btnFiltrar);
            this.panelBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarra.Name = "panelBarra";
            this.panelBarra.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.panelBarra.Height = 70;

            this.lblDesde.AutoSize = true;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblDesde.Location = new System.Drawing.Point(20, 8);
            this.lblDesde.Text = "Desde:";

            this.dtpDesde.BorderRadius = 8;
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(20, 28);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(150, 36);

            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblHasta.Location = new System.Drawing.Point(190, 8);
            this.lblHasta.Text = "Hasta:";

            this.dtpHasta.BorderRadius = 8;
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(190, 28);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(150, 36);

            this.txtBuscar.BorderRadius = 8;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBuscar.PlaceholderText = "🔍  N° documento o cliente...";
            this.txtBuscar.Location = new System.Drawing.Point(365, 28);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(300, 36);

            this.btnFiltrar.BorderRadius = 8;
            this.btnFiltrar.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnFiltrar.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.Text = "🔎  Filtrar";
            this.btnFiltrar.Location = new System.Drawing.Point(685, 28);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(130, 36);
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);

            // ===== panelInferior (Bottom) =====
            this.panelInferior.BackColor = System.Drawing.Color.Transparent;
            this.panelInferior.Controls.Add(this.lblTotalReg);
            this.panelInferior.Controls.Add(this.btnVerDetalle);
            this.panelInferior.Controls.Add(this.btnAnular);
            this.panelInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInferior.Name = "panelInferior";
            this.panelInferior.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.panelInferior.Height = 58;

            this.lblTotalReg.AutoSize = true;
            this.lblTotalReg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalReg.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblTotalReg.Location = new System.Drawing.Point(20, 18);
            this.lblTotalReg.Text = "Total: 0 ventas";

            this.btnVerDetalle.BorderRadius = 8;
            this.btnVerDetalle.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnVerDetalle.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnVerDetalle.ForeColor = System.Drawing.Color.White;
            this.btnVerDetalle.Text = "👁️  Ver Detalle";
            this.btnVerDetalle.Size = new System.Drawing.Size(160, 40);
            this.btnVerDetalle.Location = new System.Drawing.Point(740, 9);
            this.btnVerDetalle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnVerDetalle.Name = "btnVerDetalle";
            this.btnVerDetalle.Click += new System.EventHandler(this.btnVerDetalle_Click);

            this.btnAnular.BorderRadius = 8;
            this.btnAnular.FillColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnAnular.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnular.ForeColor = System.Drawing.Color.White;
            this.btnAnular.Text = "🚫  Anular Venta";
            this.btnAnular.Size = new System.Drawing.Size(170, 40);
            this.btnAnular.Location = new System.Drawing.Point(910, 9);
            this.btnAnular.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);

            // ===== cardGrid (Fill) =====
            this.cardGrid.BackColor = System.Drawing.Color.White;
            this.cardGrid.BorderRadius = 12;
            this.cardGrid.Controls.Add(this.dgvVentas);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(15);
            this.cardGrid.ShadowDecoration.Enabled = true;
            this.cardGrid.ShadowDecoration.Depth = 12;

            this.dgvVentas.BackgroundColor = System.Drawing.Color.White;
            this.dgvVentas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVentas.ColumnHeadersHeight = 42;
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvVentas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvVentas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvVentas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvVentas.EnableHeadersVisualStyles = false;
            this.dgvVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.RowHeadersVisible = false;
            this.dgvVentas.RowTemplate.Height = 36;
            this.dgvVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVentas.MultiSelect = false;
            this.dgvVentas.ReadOnly = true;
            this.dgvVentas.AllowUserToAddRows = false;
            this.dgvVentas.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvVentas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVentas_CellDoubleClick);

            // ===== UCHistorialVentas =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.panelInferior);
            this.Controls.Add(this.panelBarra);
            this.Name = "UCHistorialVentas";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCHistorialVentas_Load);
            this.panelBarra.ResumeLayout(false);
            this.panelBarra.PerformLayout();
            this.cardGrid.ResumeLayout(false);
            this.panelInferior.ResumeLayout(false);
            this.panelInferior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel panelBarra;
        private System.Windows.Forms.Label lblDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHasta;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2Button btnFiltrar;
        private Guna.UI2.WinForms.Guna2Panel cardGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvVentas;
        private Guna.UI2.WinForms.Guna2Panel panelInferior;
        private Guna.UI2.WinForms.Guna2Button btnVerDetalle;
        private Guna.UI2.WinForms.Guna2Button btnAnular;
        private System.Windows.Forms.Label lblTotalReg;
    }
}
