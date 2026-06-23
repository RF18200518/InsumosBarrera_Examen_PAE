using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCClientes : UserControl
    {
        private readonly ClienteBLL clienteBLL = new ClienteBLL();
        private List<Cliente> _clientes = new List<Cliente>();

        public UCClientes()
        {
            InitializeComponent();
        }

        private void UCClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void CargarClientes(string filtro = "")
        {
            try
            {
                _clientes = string.IsNullOrWhiteSpace(filtro)
                    ? clienteBLL.Listar()
                    : clienteBLL.Buscar(filtro);

                dgvClientes.DataSource = null;
                dgvClientes.Columns.Clear();

                dgvClientes.DataSource = _clientes.Select(c => new
                {
                    c.IdCliente,
                    Tipo = c.TipoCliente,
                    c.CedulaRUC,
                    Nombre = c.NombreCompleto,
                    c.Telefono,
                    c.Correo,
                    c.Direccion
                }).ToList();

                FormatearGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatearGrid()
        {
            if (dgvClientes.Columns.Count == 0) return;

            dgvClientes.Columns["IdCliente"]!.Visible = false;
            dgvClientes.Columns["CedulaRUC"]!.HeaderText = "Cédula/RUC";

            if (!dgvClientes.Columns.Contains("btnEditar"))
            {
                dgvClientes.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "btnEditar",
                    HeaderText = "",
                    Text = "✏️ Editar",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat
                });
                dgvClientes.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "btnEliminar",
                    HeaderText = "",
                    Text = "🗑️ Eliminar",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat
                });
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(txtBuscar.Text.Trim());
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCliente())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarClientes(txtBuscar.Text.Trim());
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["IdCliente"].Value);
            var cliente = _clientes.FirstOrDefault(c => c.IdCliente == id);
            if (cliente == null) return;

            string colName = dgvClientes.Columns[e.ColumnIndex].Name;

            if (colName == "btnEditar")
            {
                using (var frm = new FormCliente(cliente))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        CargarClientes(txtBuscar.Text.Trim());
                }
            }
            else if (colName == "btnEliminar")
            {
                if (cliente.TipoCliente == "GENERAL")
                {
                    MessageBox.Show("El cliente General no se puede eliminar.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resp = MessageBox.Show(
                    $"¿Eliminar el cliente '{cliente.NombreCompleto}'?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resp == DialogResult.Yes)
                {
                    string r = clienteBLL.Eliminar(id);
                    if (r == "OK")
                    {
                        MessageBox.Show("Cliente eliminado correctamente",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarClientes(txtBuscar.Text.Trim());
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
