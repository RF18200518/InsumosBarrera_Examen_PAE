namespace InsumosBarrera.Presentacion
{
    partial class UCClientes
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
            this.txtBuscar = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnNuevo = new Guna.UI2.WinForms.Guna2Button();
            this.cardGrid = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvClientes = new Guna.UI2.WinForms.Guna2DataGridView();
            this.panelBarra.SuspendLayout();
            this.cardGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();

            // ===== panelBarra (arriba, ocupa todo el ancho) =====
            this.panelBarra.BackColor = System.Drawing.Color.Transparent;
            this.panelBarra.Controls.Add(this.txtBuscar);
            this.panelBarra.Controls.Add(this.btnNuevo);
            this.panelBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarra.Name = "panelBarra";
            this.panelBarra.Padding = new System.Windows.Forms.Padding(20, 15, 20, 10);
            this.panelBarra.Height = 70;

            this.txtBuscar.BorderRadius = 8;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBuscar.PlaceholderText = "🔍  Buscar por nombre o cédula/RUC...";
            this.txtBuscar.Location = new System.Drawing.Point(20, 15);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(420, 40);
            this.txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);

            this.btnNuevo.BorderRadius = 8;
            this.btnNuevo.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Text = "➕   Nuevo Cliente";
            this.btnNuevo.Size = new System.Drawing.Size(210, 40);
            this.btnNuevo.Location = new System.Drawing.Point(890, 15);
            this.btnNuevo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            // ===== cardGrid (rellena el resto) =====
            this.cardGrid.BackColor = System.Drawing.Color.White;
            this.cardGrid.BorderRadius = 12;
            this.cardGrid.Controls.Add(this.dgvClientes);
            this.cardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardGrid.Name = "cardGrid";
            this.cardGrid.Padding = new System.Windows.Forms.Padding(15);
            this.cardGrid.Margin = new System.Windows.Forms.Padding(20);
            this.cardGrid.ShadowDecoration.Enabled = true;
            this.cardGrid.ShadowDecoration.Depth = 12;
            this.cardGrid.ShadowDecoration.Color = System.Drawing.Color.FromArgb(50, 200, 200, 200);

            // ===== dgvClientes =====
            this.dgvClientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvClientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvClientes.ColumnHeadersHeight = 42;
            this.dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.dgvClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvClientes.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.dgvClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.dgvClientes.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvClientes.EnableHeadersVisualStyles = false;
            this.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.RowTemplate.Height = 38;
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvClientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientes_CellContentClick);

            // ===== UCClientes =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.Controls.Add(this.cardGrid);
            this.Controls.Add(this.panelBarra);
            this.Name = "UCClientes";
            this.Size = new System.Drawing.Size(1140, 650);
            this.Load += new System.EventHandler(this.UCClientes_Load);
            this.panelBarra.ResumeLayout(false);
            this.cardGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel panelBarra;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private Guna.UI2.WinForms.Guna2Panel cardGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvClientes;
    }
}
