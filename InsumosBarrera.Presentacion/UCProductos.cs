using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCProductos : UserControl
    {
        private readonly ProductoBLL productoBLL = new ProductoBLL();
        private readonly CategoriaBLL categoriaBLL = new CategoriaBLL();
        private List<Producto> _todos = new List<Producto>();

        public UCProductos()
        {
            InitializeComponent();
        }

        private void UCProductos_Load(object sender, EventArgs e)
        {
            CargarFiltroCategorias();

            cboEstado.Items.AddRange(new object[] { "Activos", "Inactivos", "Todos" });
            cboEstado.SelectedIndex = 0;

            CargarProductos();
        }

        private void CargarFiltroCategorias()
        {
            var cats = categoriaBLL.Listar();
            cats.Insert(0, new Categoria { IdCategoria = 0, Nombre = "Todas" });
            cboCategoria.DataSource = cats;
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "IdCategoria";
            cboCategoria.SelectedIndex = 0;
        }

        private void CargarProductos()
        {
            try
            {
                _todos = productoBLL.ListarTodos();
                AplicarFiltros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filtros_Changed(object sender, EventArgs e) => AplicarFiltros();

        private void AplicarFiltros()
        {
            IEnumerable<Producto> q = _todos;

            // Búsqueda
            string texto = txtBuscar.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(texto))
                q = q.Where(p => p.Nombre.ToLower().Contains(texto) || p.Codigo.ToLower().Contains(texto));

            // Categoría
            if (cboCategoria.SelectedValue is int idCat && idCat > 0)
                q = q.Where(p => p.IdCategoria == idCat);

            // Estado
            string estado = cboEstado.SelectedItem?.ToString() ?? "Activos";
            if (estado == "Activos") q = q.Where(p => p.Estado);
            else if (estado == "Inactivos") q = q.Where(p => !p.Estado);

            var lista = q.ToList();
            PintarGrid(lista);
            ActualizarStats();
        }

        private void PintarGrid(List<Producto> lista)
        {
            dgvProductos.DataSource = null;
            dgvProductos.Columns.Clear();

            dgvProductos.DataSource = lista.Select(p => new
            {
                p.IdProducto,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Categoria = p.Categoria,
                Unidad = p.Unidad,
                PrecioUnit = "C$" + p.PrecioUnitario.ToString("N2"),
                PrecioMayoreo = p.PrecioMayoreo.HasValue ? "C$" + p.PrecioMayoreo.Value.ToString("N2") : "-",
                Stock = p.StockDisponible.ToString("N0"),
                Estado = p.Estado ? "Activo" : "Inactivo"
            }).ToList();

            if (dgvProductos.Columns.Count == 0) return;

            dgvProductos.Columns["IdProducto"]!.Visible = false;
            dgvProductos.Columns["Codigo"]!.HeaderText = "Código";
            dgvProductos.Columns["PrecioUnit"]!.HeaderText = "Precio Unit.";
            dgvProductos.Columns["PrecioMayoreo"]!.HeaderText = "Precio Mayoreo";

            if (!dgvProductos.Columns.Contains("btnEditar"))
            {
                dgvProductos.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "btnEditar",
                    HeaderText = "Acciones",
                    Text = "✏️",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    FillWeight = 45
                });
                dgvProductos.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "",
                    Text = "🗑️",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    FillWeight = 45
                });
            }

            // Pintar stock bajo en rojo + estado inactivo en gris
            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                if (row.Cells["IdProducto"].Value == null) continue;
                int id = Convert.ToInt32(row.Cells["IdProducto"].Value);
                var prod = lista.FirstOrDefault(p => p.IdProducto == id);
                if (prod == null) continue;

                if (prod.StockDisponible <= prod.StockMinimo)
                {
                    row.Cells["Stock"].Style.ForeColor = Color.FromArgb(214, 40, 40);
                    row.Cells["Stock"].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                if (!prod.Estado)
                    row.Cells["Estado"].Style.ForeColor = Color.FromArgb(156, 163, 175);
                else
                    row.Cells["Estado"].Style.ForeColor = Color.FromArgb(22, 163, 74);
            }
        }

        private void ActualizarStats()
        {
            int total = _todos.Count;
            int activos = _todos.Count(p => p.Estado);
            int stockBajo = _todos.Count(p => p.Estado && p.StockDisponible <= p.StockMinimo);

            lblStat1.Text = $"Total Productos: {total}";
            lblStat2.Text = $"Productos Activos: {activos}";
            lblStat3.Text = $"Stock Bajo: {stockBajo}";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FormProducto())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarProductos();
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["IdProducto"].Value);
            var producto = _todos.FirstOrDefault(p => p.IdProducto == id);
            if (producto == null) return;

            string colName = dgvProductos.Columns[e.ColumnIndex].Name;

            if (colName == "btnEditar")
            {
                using (var frm = new FormProducto(producto))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        CargarProductos();
                }
            }
            else if (colName == "btnEliminar")
            {
                var resp = MessageBox.Show(
                    $"¿Eliminar el producto '{producto.Nombre}'?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resp == DialogResult.Yes)
                {
                    string r = productoBLL.Eliminar(id);
                    if (r == "OK")
                    {
                        MessageBox.Show("Producto eliminado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarProductos();
                    }
                    else
                    {
                        MessageBox.Show(r, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
