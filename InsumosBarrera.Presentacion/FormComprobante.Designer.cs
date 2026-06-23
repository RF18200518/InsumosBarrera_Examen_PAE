namespace InsumosBarrera.Presentacion
{
    partial class FormComprobante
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
            this.txtComprobante = new System.Windows.Forms.TextBox();
            this.btnImprimir = new Guna.UI2.WinForms.Guna2Button();
            this.btnCerrar = new Guna.UI2.WinForms.Guna2Button();
            this.printDocument = new System.Drawing.Printing.PrintDocument();
            this.SuspendLayout();

            // txtComprobante
            this.txtComprobante.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtComprobante.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtComprobante.Location = new System.Drawing.Point(20, 20);
            this.txtComprobante.Multiline = true;
            this.txtComprobante.Name = "txtComprobante";
            this.txtComprobante.ReadOnly = true;
            this.txtComprobante.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComprobante.BackColor = System.Drawing.Color.White;
            this.txtComprobante.Size = new System.Drawing.Size(380, 480);

            // btnImprimir
            this.btnImprimir.BorderRadius = 8;
            this.btnImprimir.FillColor = System.Drawing.Color.FromArgb(30, 47, 77);
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI Emoji", 10F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Text = "🖨️  Imprimir";
            this.btnImprimir.Location = new System.Drawing.Point(20, 515);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(180, 42);
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);

            // btnCerrar
            this.btnCerrar.BorderRadius = 8;
            this.btnCerrar.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnCerrar.BorderThickness = 1;
            this.btnCerrar.FillColor = System.Drawing.Color.White;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Location = new System.Drawing.Point(220, 515);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(180, 42);
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            // printDocument
            this.printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument_PrintPage);

            // FormComprobante
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 575);
            this.Controls.Add(this.txtComprobante);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnCerrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormComprobante";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Comprobante";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtComprobante;
        private Guna.UI2.WinForms.Guna2Button btnImprimir;
        private Guna.UI2.WinForms.Guna2Button btnCerrar;
        private System.Drawing.Printing.PrintDocument printDocument;
    }
}
