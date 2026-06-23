namespace InsumosBarrera.Presentacion
{
    partial class UCReportes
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
            this.lblTipo = new System.Windows.Forms.Label();
            this.cboTipoReporte = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btnGenerar = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportar = new Guna.UI2.WinForms.Guna2Button();
            this.cardResumen = new Guna.UI2.WinForms.Guna2Panel();
            this.lblResumen = new System.Windows.Forms.Label();
            this.cardGrid = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvReporte = new Guna.UI2.WinForms.Guna2DataGridView();
            this.panelBarra.SuspendLayout();
            this.cardResumen.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).BeginInit();
            this.SuspendLayout();

            // ===== panelBarra (Top) =====
            this.panelBarra.BackColor = System.Drawing.Color.Transparent;
            this.panelBarra.Controls.Add(this.lblTipo);
            this.panelBarra.Controls.Add(this.cboTipoReporte);
            this.panelBarra.Controls.Add(this.lblDesde);
            this.panelBarra.Controls.Add(this.dtpDesde);
            this.panelBarra.Controls.Add(this.lblHasta);
            this.panelBarra.Controls.Add(this.dtpHasta);
            this.panelBarra.Controls.Add(this.btnGenerar);
            this.panelBarra.Controls.Add(this.btnExportar);
            this.panelBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarra.Name = "panelBarra";
            this.panelBarra.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.panelBarra.Height = 75;

            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblTipo.Location = new System.Drawing.Point(20, 10);
            this.lblTipo.Text = "Tipo de Reporte:";

            this.cboTipoReporte.BorderRadius = 8;
            this.cboTipoReporte.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTipoReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoReporte.Location = new System.Drawing.Point(20, 33);
            this.cboTipoReporte.Name = "cboTipoReporte";
            this.cboTipoReporte.Size = new System.Drawing.Size(260, 36);

            this.lblDesde.AutoSize = true;
            this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblDesde.Location = new System.Drawing.Point(300, 10);
            this.lblDesde.Text = "Desde:";

            this.dtpDesde.BorderRadius = 8;
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(300, 33);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(140, 36);

            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblHasta.Location = new System.Drawing.Point(455, 10);
            this.lblHasta.Text = "Hasta:";

            this.dtpHasta.BorderRadius = 8;
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(455, 33);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(140, 36);

            this.btnGenerar.BorderRadius = 8;
            this.btnGenerar.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnGenerar.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerar.ForeColor = System.Drawing.Color.White;
            this.btnGenerar.Text = "📊  Generar";
            this.btnGenerar.Location = new System.Drawing.Point(615, 33);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(140, 36);
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);

            this.btnExportar.BorderRadius = 8;
            this.btnExportar.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportar.ForeColor = System.Drawing.Color.White;
            this.btnExportar.Text = "📥  Exportar CSV";
            this.btnExportar.Location = new System.Drawing.Point(765, 33);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(160, 36);
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);

            // ===== cardResumen (Top, debajo de la barra) =====
            this.cardResumen.BackColor = System.Drawing.Color.White;
            this.cardResumen.BorderRadius = 12;
            this.cardResumen.Controls.Add(this.lblResumen);
            this.cardResumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardResumen.Name = "cardResumen";
            this.cardResumen.Height = 70;
            this.cardResumen.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.cardResumen.ShadowDecoration.Enabled = true;
            this.cardResumen.ShadowDecoration.Depth = 10;

            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblResumen.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResumen.Text = "Seleccione un tipo de reporte y presione Generar.";

            // ===== cardGrid (Fill) =====
            this.cardGrid.BackColor = System.Drawing.Color.White;
            this.cardGrid.BorderRadius = 12;
            this.cardGrid.Controls.Add(this.dgvReporte);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(15);
            this.cardGrid.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.cardGrid.ShadowDecoration.Enabled = true;
            this.cardGrid.ShadowDecoration.Depth = 12;

            this.dgvReporte.BackgroundColor = System.Drawing.Color.White;
            this.dgvReporte.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReporte.ColumnHeadersHeight = 42;
            this.dgvReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReporte.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvReporte.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvReporte.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvReporte.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvReporte.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvReporte.EnableHeadersVisualStyles = false;
            this.dgvReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReporte.Name = "dgvReporte";
            this.dgvReporte.RowHeadersVisible = false;
            this.dgvReporte.RowTemplate.Height = 36;
            this.dgvReporte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReporte.ReadOnly = true;
            this.dgvReporte.AllowUserToAddRows = false;
            this.dgvReporte.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);

            // ===== UCReportes =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.cardResumen);
            this.Controls.Add(this.panelBarra);
            this.Name = "UCReportes";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCReportes_Load);
            this.panelBarra.ResumeLayout(false);
            this.panelBarra.PerformLayout();
            this.cardResumen.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).EndInit();
            this.ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel panelBarra;
        private System.Windows.Forms.Label lblTipo;
        private Guna.UI2.WinForms.Guna2ComboBox cboTipoReporte;
        private System.Windows.Forms.Label lblDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHasta;
        private Guna.UI2.WinForms.Guna2Button btnGenerar;
        private Guna.UI2.WinForms.Guna2Button btnExportar;
        private Guna.UI2.WinForms.Guna2Panel cardResumen;
        private System.Windows.Forms.Label lblResumen;
        private Guna.UI2.WinForms.Guna2Panel cardGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReporte;
    }
}
