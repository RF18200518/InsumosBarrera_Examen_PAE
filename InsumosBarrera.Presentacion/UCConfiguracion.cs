using System.Globalization;
using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCConfiguracion : UserControl
    {
        private readonly ConfiguracionBLL configBLL = new ConfiguracionBLL();
        private readonly UsuarioBLL usuarioBLL = new UsuarioBLL();
        private Configuracion? _config;
        private List<Usuario> _usuarios = new List<Usuario>();

        public UCConfiguracion()
        {
            InitializeComponent();
        }

        private void UCConfiguracion_Load(object sender, EventArgs e)
        {
            CargarConfiguracion();
            CargarUsuarios();
        }

        private void CargarConfiguracion()
        {
            try
            {
                _config = configBLL.Obtener();
                if (_config == null)
                {
                    MessageBox.Show("No hay configuración registrada en la base de datos.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtNombreNegocio.Text = _config.NombreNegocio;
                txtRUC.Text = _config.RUC;
                txtDireccion.Text = _config.Direccion;
                txtTelefono.Text = _config.Telefono;
                txtCorreo.Text = _config.Correo;
                txtIVA.Text = _config.PorcentajeIVA.ToString("0.##", CultureInfo.InvariantCulture);
                txtPrefijoTicket.Text = _config.PrefijoTicket;
                txtPrefijoFactura.Text = _config.PrefijoFactura;
                txtMensajePie.Text = _config.MensajePie;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la configuración:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarConfig_Click(object sender, EventArgs e)
        {
            if (_config == null) return;

            if (!decimal.TryParse(txtIVA.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal iva))
            {
                MessageBox.Show("El % de IVA no es válido. Use punto para decimales (ej: 15.00)", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _config.NombreNegocio = txtNombreNegocio.Text.Trim();
            _config.RUC = txtRUC.Text.Trim();
            _config.Direccion = txtDireccion.Text.Trim();
            _config.Telefono = txtTelefono.Text.Trim();
            _config.Correo = txtCorreo.Text.Trim();
            _config.PorcentajeIVA = iva;
            _config.PrefijoTicket = txtPrefijoTicket.Text.Trim();
            _config.PrefijoFactura = txtPrefijoFactura.Text.Trim();
            _config.MensajePie = txtMensajePie.Text.Trim();

            string r = configBLL.Actualizar(_config);
            if (r == "OK")
                MessageBox.Show("Configuración guardada correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(r, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void CargarUsuarios()
        {
            try
            {
                _usuarios = usuarioBLL.Listar();

                dgvUsuarios.DataSource = null;
                dgvUsuarios.Columns.Clear();

                dgvUsuarios.DataSource = _usuarios.Select(u => new
                {
                    u.IdUsuario,
                    Nombre = u.NombreCompleto,
                    Usuario = u.NombreUsuario,
                    u.Rol
                }).ToList();

                if (dgvUsuarios.Columns.Contains("IdUsuario"))
                    dgvUsuarios.Columns["IdUsuario"]!.Visible = false;

                if (!dgvUsuarios.Columns.Contains("btnEditar"))
                {
                    dgvUsuarios.Columns.Add(new DataGridViewButtonColumn
                    {
                        Name = "btnEditar",
                        HeaderText = "",
                        Text = "✏️",
                        UseColumnTextForButtonValue = true,
                        FlatStyle = FlatStyle.Flat,
                        FillWeight = 40
                    });
                    dgvUsuarios.Columns.Add(new DataGridViewButtonColumn
                    {
                        Name = "btnEliminar",
                        HeaderText = "",
                        Text = "🗑️",
                        UseColumnTextForButtonValue = true,
                        FlatStyle = FlatStyle.Flat,
                        FillWeight = 40
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoUsuario_Click(object sender, EventArgs e)
        {
            using (var frm = new FormUsuario())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarUsuarios();
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["IdUsuario"].Value);
            var usuario = _usuarios.FirstOrDefault(u => u.IdUsuario == id);
            if (usuario == null) return;

            string colName = dgvUsuarios.Columns[e.ColumnIndex].Name;

            if (colName == "btnEditar")
            {
                using (var frm = new FormUsuario(usuario))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        CargarUsuarios();
                }
            }
            else if (colName == "btnEliminar")
            {
                if (id == FormLogin.UsuarioActual?.IdUsuario)
                {
                    MessageBox.Show("No puede eliminar el usuario con el que inició sesión.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var resp = MessageBox.Show(
                    $"¿Eliminar el usuario '{usuario.NombreCompleto}'?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resp == DialogResult.Yes)
                {
                    string r = usuarioBLL.Eliminar(id);
                    if (r == "OK")
                    {
                        MessageBox.Show("Usuario eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarUsuarios();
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
