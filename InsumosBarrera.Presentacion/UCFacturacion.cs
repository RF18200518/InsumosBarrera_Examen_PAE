using System.Globalization;
using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCFacturacion : UserControl
    {
        private readonly ProductoBLL productoBLL = new ProductoBLL();
        private readonly ClienteBLL clienteBLL = new ClienteBLL();
        private readonly MetodoPagoBLL metodoBLL = new MetodoPagoBLL();
        private readonly ConfiguracionBLL configBLL = new ConfiguracionBLL();
        private readonly VentaBLL ventaBLL = new VentaBLL();

        private List<Producto> _productos = new List<Producto>();
        private List<Cliente> _clientes = new List<Cliente>();
        private readonly List<DetalleVenta> _carrito = new List<DetalleVenta>();
        private decimal _porcentajeIVA = 15.00m;
        private Producto? _productoSeleccionado = null;
        private bool _usarPrecioMayoreo = false;

        public UCFacturacion()
        {
            InitializeComponent();
        }

        private void UCFacturacion_Load(object sender, EventArgs e)
        {
            try
            {
                var config = configBLL.Obtener();
                if (config != null) _porcentajeIVA = config.PorcentajeIVA;

                lblIvaT.Text = $"IVA {_porcentajeIVA:N0}%";

                // Clientes (agregamos opción para cliente ocasional al inicio)
                _clientes = clienteBLL.Listar();
                CargarComboClientes();

                // Productos
                _productos = productoBLL.Listar();
                CargarTablaBusqueda("");

                // Métodos de pago
                cboMetodo.DataSource = metodoBLL.Listar();
                cboMetodo.DisplayMember = "Nombre";
                cboMetodo.ValueMember = "IdMetodoPago";

                MostrarDatosCliente();
                RefrescarCarrito();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar facturación:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarComboClientes()
        {
            // Opción 0 = cliente ocasional (escribir a mano)
            var lista = new List<Cliente>
            {
                new Cliente { IdCliente = 0, NombreCompleto = "— Cliente ocasional (escribir) —" }
            };
            lista.AddRange(_clientes);

            cboCliente.DataSource = lista;
            cboCliente.DisplayMember = "NombreCompleto";
            cboCliente.ValueMember = "IdCliente";
            cboCliente.SelectedIndex = 0;
        }

        // Llena la tabla de búsqueda según el texto escrito
        private void CargarTablaBusqueda(string filtro)
        {
            IEnumerable<Producto> q = _productos.Where(p => p.StockDisponible > 0);

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.Trim().ToLower();
                q = q.Where(p => p.Codigo.ToLower().Contains(f) || p.Nombre.ToLower().Contains(f));
            }

            dgvBusqueda.DataSource = q.Select(p => new
            {
                p.IdProducto,
                Código = p.Codigo,
                Producto = p.Nombre,
                Precio = "C$" + p.PrecioUnitario.ToString("N2"),
                Stock = p.StockDisponible.ToString("N0")
            }).ToList();

            if (dgvBusqueda.Columns.Count > 0)
            {
                dgvBusqueda.Columns["IdProducto"]!.Visible = false;
                dgvBusqueda.Columns["Código"]!.FillWeight = 65;
                dgvBusqueda.Columns["Producto"]!.FillWeight = 135;
                dgvBusqueda.Columns["Precio"]!.FillWeight = 55;
                dgvBusqueda.Columns["Stock"]!.FillWeight = 40;
            }

            dgvBusqueda.ClearSelection();
            _productoSeleccionado = null;
        }

        // Al escribir en la barra de búsqueda, filtra la tabla
        private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
        {
            CargarTablaBusqueda(txtBuscarProducto.Text);
        }

        // Al seleccionar una fila, guarda el producto elegido
        private void dgvBusqueda_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBusqueda.CurrentRow == null || dgvBusqueda.CurrentRow.Cells["IdProducto"].Value == null)
            {
                _productoSeleccionado = null;
                return;
            }
            int id = Convert.ToInt32(dgvBusqueda.CurrentRow.Cells["IdProducto"].Value);
            _productoSeleccionado = _productos.FirstOrDefault(p => p.IdProducto == id);
        }

        // Doble clic = agregar directo al carrito
        private void dgvBusqueda_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnAgregar_Click(sender, e);
        }

        // ===== CLIENTE =====
        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarDatosCliente();
        }

        private void MostrarDatosCliente()
        {
            if (cboCliente.SelectedItem is Cliente c && c.IdCliente > 0)
            {
                txtRucCliente.Text = c.CedulaRUC;
                txtNombreCliente.Text = c.NombreCompleto;
                txtDirCliente.Text = c.Direccion;
                txtTelCliente.Text = c.Telefono;
                SetCajasReadOnly(true);

                // Activar precio mayoreo si el cliente es MAYORISTA
                _usarPrecioMayoreo = c.TipoCliente == "MAYORISTA";
                lblEstadoMayoreo.Text = _usarPrecioMayoreo
                    ? "✓ Precio Mayoreo activo"
                    : "";
            }
            else
            {
                txtRucCliente.Text = txtNombreCliente.Text = txtDirCliente.Text = txtTelCliente.Text = "";
                SetCajasReadOnly(false);
                _usarPrecioMayoreo = false;
                lblEstadoMayoreo.Text = "";
            }
        }

        private void SetCajasReadOnly(bool ro)
        {
            txtRucCliente.ReadOnly = ro;
            txtNombreCliente.ReadOnly = ro;
            txtDirCliente.ReadOnly = ro;
            txtTelCliente.ReadOnly = ro;

            Color fondo = ro ? Color.FromArgb(243, 244, 246) : Color.White;
            txtRucCliente.FillColor = fondo;
            txtNombreCliente.FillColor = fondo;
            txtDirCliente.FillColor = fondo;
            txtTelCliente.FillColor = fondo;
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCliente())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    _clientes = clienteBLL.Listar();
                    CargarComboClientes();
                }
            }
        }

        // ===== AGREGAR AL CARRITO =====
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Producto? prod = _productoSeleccionado;
            if (prod == null)
            {
                MessageBox.Show("Seleccione un producto de la lista de búsqueda", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtCantidad.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cantidad))
            {
                MessageBox.Show("Cantidad no válida. Use punto para decimales (ej: 1.5)", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existente = _carrito.FirstOrDefault(d => d.IdProducto == prod.IdProducto);
            decimal yaEnCarrito = existente?.Cantidad ?? 0;
            if (cantidad + yaEnCarrito > prod.StockDisponible)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {prod.StockDisponible:N0}",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal precioVenta = _usarPrecioMayoreo && prod.PrecioMayoreo.HasValue
                ? prod.PrecioMayoreo.Value : prod.PrecioUnitario;

            if (existente != null)
            {
                existente.Cantidad += cantidad;
                existente.PrecioVenta = precioVenta;
                existente.SubtotalLinea = existente.Cantidad * existente.PrecioVenta;
            }
            else
            {
                _carrito.Add(new DetalleVenta
                {
                    IdProducto = prod.IdProducto,
                    NombreProducto = prod.Nombre,
                    Cantidad = cantidad,
                    PrecioVenta = precioVenta,
                    SubtotalLinea = cantidad * precioVenta
                });
            }

            RefrescarCarrito();
            txtCantidad.Text = "1";
        }

        // ===== CARRITO / TABLA DETALLE =====
        private void RefrescarCarrito()
        {
            dgvCarrito.DataSource = null;
            dgvCarrito.Columns.Clear();

            dgvCarrito.DataSource = _carrito.Select(d => new
            {
                d.IdProducto,
                Código = _productos.FirstOrDefault(p => p.IdProducto == d.IdProducto)?.Codigo ?? "",
                Producto = d.NombreProducto,
                Cantidad = d.Cantidad.ToString("N0"),
                PrecioUnit = "C$" + d.PrecioVenta.ToString("N2"),
                Subtotal = "C$" + d.SubtotalLinea.ToString("N2")
            }).ToList();

            if (dgvCarrito.Columns.Count > 0)
            {
                dgvCarrito.Columns["IdProducto"]!.Visible = false;
                dgvCarrito.Columns["PrecioUnit"]!.HeaderText = "Precio Unit.";

                if (!dgvCarrito.Columns.Contains("btnQuitar"))
                {
                    dgvCarrito.Columns.Add(new DataGridViewButtonColumn
                    {
                        Name = "btnQuitar",
                        HeaderText = "Acciones",
                        Text = "🗑️",
                        UseColumnTextForButtonValue = true,
                        FlatStyle = FlatStyle.Flat,
                        FillWeight = 60
                    });
                }
            }

            ActualizarTotales();
        }

        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCarrito.Columns[e.ColumnIndex].Name == "btnQuitar")
            {
                int id = Convert.ToInt32(dgvCarrito.Rows[e.RowIndex].Cells["IdProducto"].Value);
                var item = _carrito.FirstOrDefault(d => d.IdProducto == id);
                if (item != null)
                {
                    _carrito.Remove(item);
                    RefrescarCarrito();
                }
            }
        }

        private void ActualizarTotales()
        {
            decimal subtotal = _carrito.Sum(d => d.SubtotalLinea);
            decimal iva = Math.Round(subtotal * (_porcentajeIVA / 100m), 2);
            decimal total = subtotal + iva;

            lblSubtotalVal.Text = $"C${subtotal:N2}";
            lblIvaVal.Text = $"C${iva:N2}";
            lblTotalVal.Text = $"C${total:N2}";
        }

        // ===== PROCESAR VENTA =====
        private void btnFacturar_Click(object sender, EventArgs e)
        {
            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMetodo.SelectedValue is not int idMetodo)
            {
                MessageBox.Show("Seleccione un método de pago", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Determinar datos del cliente (guardado o escrito a mano)
            int idCliente;
            string nombreCliente = txtNombreCliente.Text.Trim();
            string rucCliente = txtRucCliente.Text.Trim();
            string dirCliente = txtDirCliente.Text.Trim();

            if (cboCliente.SelectedItem is Cliente c && c.IdCliente > 0)
            {
                // Cliente registrado
                idCliente = c.IdCliente;
                if (string.IsNullOrWhiteSpace(nombreCliente)) nombreCliente = c.NombreCompleto;
            }
            else
            {
                // Cliente ocasional: usamos el "Cliente General" (Id=1) para integridad de BD,
                // pero guardamos el nombre/RUC que se escribió en la venta.
                idCliente = ObtenerIdClienteGeneral();
                if (string.IsNullOrWhiteSpace(nombreCliente))
                    nombreCliente = "Cliente Ocasional";
            }

            var venta = new Venta
            {
                TipoDocumento = "FACTURA",
                FechaRegistro = DateTime.Now,
                IdCliente = idCliente,
                NombreCliente = nombreCliente,
                RUC_Cliente = rucCliente,
                DireccionCliente = dirCliente,
                IdMetodoPago = idMetodo,
                NumReferencia = "",
                PorcentajeIVA = _porcentajeIVA,
                IdUsuario = FormLogin.UsuarioActual?.IdUsuario ?? 0,
                Estado = "ACTIVA",
                Detalles = new List<DetalleVenta>(_carrito)
            };

            if (cboMetodo.SelectedItem is MetodoPago mp)
                venta.MetodoPago = mp.Nombre;

            string resultado = ventaBLL.Registrar(venta);

            if (resultado == "OK")
            {
                MessageBox.Show(
                    $"✅ Venta registrada.\n\nDocumento: {venta.NumeroDocumento}\nTotal: C${venta.TotalPagar:N2}",
                    "Venta Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using (var frm = new FormComprobante(venta))
                    frm.ShowDialog();

                LimpiarVenta();

                // refrescar stock
                _productos = productoBLL.Listar();
                CargarTablaBusqueda(txtBuscarProducto.Text);
            }
            else
            {
                MessageBox.Show(resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObtenerIdClienteGeneral()
        {
            // Busca el cliente "GENERAL" (normalmente Id = 1). Si no, toma el primero.
            var general = _clientes.FirstOrDefault(c =>
                c.TipoCliente.Equals("GENERAL", StringComparison.OrdinalIgnoreCase));
            if (general != null) return general.IdCliente;
            return _clientes.Count > 0 ? _clientes[0].IdCliente : 1;
        }

        private void LimpiarVenta()
        {
            _carrito.Clear();
            RefrescarCarrito();
            txtCantidad.Text = "1";
            txtBuscarProducto.Clear();
            CargarTablaBusqueda("");
            if (cboCliente.Items.Count > 0) cboCliente.SelectedIndex = 0;
            MostrarDatosCliente();
        }
    }
}
