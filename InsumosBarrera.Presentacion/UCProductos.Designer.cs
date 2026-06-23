namespace InsumosBarrera.Presentacion
{
    partial class UCProductos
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
            this.cardToolbar = new Guna.UI2.WinForms.Guna2Panel();
            this.txtBuscar = new Guna.UI2.WinForms.Guna2TextBox();
            this.cboCategoria = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboEstado = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.panelStats = new Guna.UI2.WinForms.Guna2Panel();
            this.cardTotal = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat1 = new System.Windows.Forms.Label();
            this.cardActivos = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat2 = new System.Windows.Forms.Label();
            this.cardStockBajo = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStat3 = new System.Windows.Forms.Label();
            this.cardGrid = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvProductos = new Guna.UI2.WinForms.Guna2DataGridView();
            this.cardToolbar.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.cardActivos.SuspendLayout();
            this.cardStockBajo.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            // ===== TOOLBAR (Top) =====
            this.cardToolbar.BackColor = System.Drawing.Color.White;
            this.cardToolbar.BorderRadius = 12;
            this.cardToolbar.Controls.Add(this.txtBuscar);
            this.cardToolbar.Controls.Add(this.cboCategoria);
            this.cardToolbar.Controls.Add(this.cboEstado);
            this.cardToolbar.Controls.Add(this.btnNuevo);
            this.cardToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardToolbar.Name = "cardToolbar";
            this.cardToolbar.Padding = new System.Windows.Forms.Padding(15);
            this.cardToolbar.Height = 75;
            this.cardToolbar.ShadowDecoration.Enabled = true;
            this.cardToolbar.ShadowDecoration.Depth = 8;

            this.txtBuscar.BorderRadius = 8;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBuscar.PlaceholderText = "🔍  Buscar producto...";
            this.txtBuscar.Location = new System.Drawing.Point(20, 18);
            this.txtBuscar.Size = new System.Drawing.Size(420, 40);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtBuscar.TextChanged += new System.EventHandler(this.Filtros_Changed);

            this.cboCategoria.BorderRadius = 8;
            this.cboCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.Location = new System.Drawing.Point(455, 18);
            this.cboCategoria.Size = new System.Drawing.Size(230, 40);
            this.cboCategoria.Name = "cboCategoria";
            this.cboCategoria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cboCategoria.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);

            this.cboEstado.BorderRadius = 8;
            this.cboEstado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.Location = new System.Drawing.Point(700, 18);
            this.cboEstado.Size = new System.Drawing.Size(170, 40);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cboEstado.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);

            this.btnNuevo.BorderRadius = 8;
            this.btnNuevo.FillColor = System.Drawing.Color.FromArgb(214, 40, 40);
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Text = "➕  NUEVO PRODUCTO";
            this.btnNuevo.Size = new System.Drawing.Size(200, 40);
            this.btnNuevo.Location = new System.Drawing.Point(880, 18);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            // ===== STATS (Top) =====
            this.panelStats.BackColor = System.Drawing.Color.Transparent;
            this.panelStats.Controls.Add(this.cardTotal);
            this.panelStats.Controls.Add(this.cardActivos);
            this.panelStats.Controls.Add(this.cardStockBajo);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.panelStats.Height = 80;

            EstiloStat(this.cardTotal, this.lblStat1, 0, 12, 350);
            this.cardTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            EstiloStat(this.cardActivos, this.lblStat2, 372, 12, 350);
            this.cardActivos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            EstiloStat(this.cardStockBajo, this.lblStat3, 745, 12, 355);
            this.cardStockBajo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;

            // ===== TABLA (Fill) =====
            this.cardGrid.BackColor = System.Drawing.Color.White;
            this.cardGrid.BorderRadius = 12;
            this.cardGrid.Controls.Add(this.dgvProductos);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(15);
            this.cardGrid.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.cardGrid.ShadowDecoration.Enabled = true;
            this.cardGrid.ShadowDecoration.Depth = 12;

            this.dgvProductos.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductos.ColumnHeadersHeight = 42;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvProductos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.dgvProductos.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvProductos.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvProductos.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.dgvProductos.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvProductos.RowTemplate.Height = 40;
            this.dgvProductos.EnableHeadersVisualStyles = false;
            this.dgvProductos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.RowHeadersVisible = false;
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.MultiSelect = false;
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellContentClick);

            // ===== UCProductos =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.cardToolbar);
            this.Name = "UCProductos";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCProductos_Load);
            this.cardToolbar.ResumeLayout(false);
            this.panelStats.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false);
            this.cardActivos.ResumeLayout(false);
            this.cardStockBajo.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
        }

        private void EstiloStat(Guna.UI2.WinForms.Guna2Panel card, System.Windows.Forms.Label lbl, int x, int y, int w)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderRadius = 12;
            card.Location = new System.Drawing.Point(x, y);
            card.Size = new System.Drawing.Size(w, 60);
            card.ShadowDecoration.Enabled = true;
            card.ShadowDecoration.Depth = 8;
            card.ShadowDecoration.Color = System.Drawing.Color.FromArgb(50, 200, 200, 200);
            card.Controls.Add(lbl);

            lbl.AutoSize = false;
            lbl.BackColor = System.Drawing.Color.Transparent;
            lbl.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            lbl.Location = new System.Drawing.Point(20, 0);
            lbl.Size = new System.Drawing.Size(w - 30, 60);
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lbl.BringToFront();
        }
        
        private Guna.UI2.WinForms.Guna2Panel cardToolbar;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2ComboBox cboCategoria;
        private Guna.UI2.WinForms.Guna2ComboBox cboEstado;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private Guna.UI2.WinForms.Guna2Panel panelStats;
        private Guna.UI2.WinForms.Guna2Panel cardTotal;
        private System.Windows.Forms.Label lblStat1;
        private Guna.UI2.WinForms.Guna2Panel cardActivos;
        private System.Windows.Forms.Label lblStat2;
        private Guna.UI2.WinForms.Guna2Panel cardStockBajo;
        private System.Windows.Forms.Label lblStat3;
        private Guna.UI2.WinForms.Guna2Panel cardGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProductos;
    }
}
