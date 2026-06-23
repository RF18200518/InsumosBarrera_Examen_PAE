using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCHistorialVentas : UserControl
    {
        private readonly VentaBLL ventaBLL = new VentaBLL();
        private List<Venta> _ventas = new List<Venta>();

        public UCHistorialVentas()
        {
            InitializeComponent();
        }

        private void UCHistorialVentas_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            CargarVentas();
        }

        private void CargarVentas()
        {
            try
            {
                string? texto = string.IsNullOrWhiteSpace(txtBuscar.Text) ? null : txtBuscar.Text.Trim();
                _ventas = ventaBLL.Listar(dtpDesde.Value, dtpHasta.Value, texto);

                dgvVentas.DataSource = null;
                dgvVentas.Columns.Clear();

                dgvVentas.DataSource = _ventas.Select(v => new
                {
                    v.IdVenta,
                    Documento = v.NumeroDocumento,
                    Fecha = v.FechaRegistro.ToString("dd/MM/yyyy HH:mm"),
                    Cliente = v.NombreCliente,
                    Tipo = v.TipoDocumento,
                    Total = "C$" + v.TotalPagar.ToString("N2"),
                    Pago = v.MetodoPago,
                    v.Estado,
                    Usuario = v.NombreUsuario
                }).ToList();

                if (dgvVentas.Columns.Contains("IdVenta"))
                    dgvVentas.Columns["IdVenta"]!.Visible = false;

                // Colorear anuladas
                foreach (DataGridViewRow row in dgvVentas.Rows)
                {
                    if (row.Cells["Estado"].Value?.ToString() == "ANULADA")
                    {
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
                    }
                }

                decimal totalActivas = _ventas.Where(v => v.Estado == "ACTIVA").Sum(v => v.TotalPagar);
                lblTotalReg.Text = $"Total: {_ventas.Count} ventas   |   Recaudado (activas): C${totalActivas:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el historial:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e) => CargarVentas();

        private Venta? VentaSeleccionada()
        {
            if (dgvVentas.CurrentRow == null) return null;
            int id = Convert.ToInt32(dgvVentas.CurrentRow.Cells["IdVenta"].Value);
            return _ventas.FirstOrDefault(v => v.IdVenta == id);
        }

        private void btnVerDetalle_Click(object sender, EventArgs e) => MostrarDetalle();

        private void dgvVentas_CellDoubleClick(object sender, DataGridViewCellEventArgs e) => MostrarDetalle();

        private void MostrarDetalle()
        {
            var venta = VentaSeleccionada();
            if (venta == null)
            {
                MessageBox.Show("Seleccione una venta", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            venta.Detalles = ventaBLL.ObtenerDetalles(venta.IdVenta);
            using (var frm = new FormComprobante(venta))
                frm.ShowDialog();
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            var venta = VentaSeleccionada();
            if (venta == null)
            {
                MessageBox.Show("Seleccione una venta", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (venta.Estado == "ANULADA")
            {
                MessageBox.Show("Esta venta ya está anulada", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Solo administradores pueden anular
            if (FormLogin.UsuarioActual?.Rol != "Administrador")
            {
                MessageBox.Show("Solo un Administrador puede anular ventas.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resp = MessageBox.Show(
                $"¿Anular la venta {venta.NumeroDocumento}?\nSe devolverá el stock de los productos.",
                "Confirmar Anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                string r = ventaBLL.Anular(venta.IdVenta);
                if (r == "OK")
                {
                    MessageBox.Show("Venta anulada correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarVentas();
                }
                else
                {
                    MessageBox.Show(r, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
