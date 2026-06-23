using System.Data;
using System.Text;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCReportes : UserControl
    {
        private readonly VentaBLL ventaBLL = new VentaBLL();

        public UCReportes()
        {
            InitializeComponent();
        }

        private void UCReportes_Load(object sender, EventArgs e)
        {
            cboTipoReporte.Items.AddRange(new object[]
            {
                "Ventas por día",
                "Productos más vendidos"
            });
            cboTipoReporte.SelectedIndex = 0;

            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt;
                if (cboTipoReporte.SelectedIndex == 1)
                {
                    dt = ventaBLL.ProductosMasVendidos(dtpDesde.Value, dtpHasta.Value);
                    dgvReporte.DataSource = dt;
                    FormatearProductos();

                    decimal totalVendido = dt.AsEnumerable()
                        .Sum(r => r.Field<decimal?>("TotalVendido") ?? 0);
                    lblResumen.Text = $"🏆  Productos vendidos: {dt.Rows.Count}   |   Total facturado: C${totalVendido:N2}";
                }
                else
                {
                    dt = ventaBLL.VentasPorDia(dtpDesde.Value, dtpHasta.Value);
                    dgvReporte.DataSource = dt;
                    FormatearVentasDia();

                    int numVentas = dt.AsEnumerable().Sum(r => r.Field<int>("NumVentas"));
                    decimal total = dt.AsEnumerable().Sum(r => r.Field<decimal?>("Total") ?? 0);
                    lblResumen.Text = $"📅  Días con ventas: {dt.Rows.Count}   |   Ventas: {numVentas}   |   Total: C${total:N2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearVentasDia()
        {
            if (dgvReporte.Columns.Contains("Fecha"))
                dgvReporte.Columns["Fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvReporte.Columns.Contains("NumVentas"))
                dgvReporte.Columns["NumVentas"]!.HeaderText = "N° Ventas";
            if (dgvReporte.Columns.Contains("Total"))
                dgvReporte.Columns["Total"]!.DefaultCellStyle.Format = "\"C$\"#,##0.00";
        }

        private void FormatearProductos()
        {
            if (dgvReporte.Columns.Contains("CantidadVendida"))
            {
                dgvReporte.Columns["CantidadVendida"]!.HeaderText = "Cantidad Vendida";
                dgvReporte.Columns["CantidadVendida"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvReporte.Columns.Contains("TotalVendido"))
            {
                dgvReporte.Columns["TotalVendido"]!.HeaderText = "Total Vendido";
                dgvReporte.Columns["TotalVendido"]!.DefaultCellStyle.Format = "\"C$\"#,##0.00";
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReporte.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("Genere un reporte primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Separador ";" porque Excel en español lo usa por defecto.
                const string sep = ";";
                var sb = new StringBuilder();

                // Encabezados
                sb.AppendLine(string.Join(sep, dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                // Filas
                foreach (DataRow row in dt.Rows)
                {
                    sb.AppendLine(string.Join(sep, row.ItemArray.Select(f =>
                    {
                        string val;
                        // Formatear fechas y números de forma legible
                        if (f is DateTime fecha)
                            val = fecha.ToString("dd/MM/yyyy");
                        else if (f is decimal dec)
                            val = dec.ToString("N2");
                        else
                            val = f?.ToString() ?? "";

                        val = val.Replace("\"", "\"\"");
                        // Si contiene el separador o saltos de línea, lo encerramos en comillas
                        return (val.Contains(sep) || val.Contains('\n')) ? $"\"{val}\"" : val;
                    })));
                }

                // BOM UTF-8 para que Excel muestre bien los acentos
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Reporte exportado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
