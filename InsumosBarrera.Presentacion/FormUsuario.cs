using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class FormUsuario : Form
    {
        private readonly UsuarioBLL usuarioBLL = new UsuarioBLL();
        private readonly Usuario? _usuario;   // null = nuevo

        public FormUsuario()
        {
            InitializeComponent();
        }

        public FormUsuario(Usuario usuario) : this()
        {
            _usuario = usuario;
        }

        private void FormUsuario_Load(object sender, EventArgs e)
        {
            cboRol.Items.AddRange(new object[] { "Administrador", "Vendedor" });
            cboRol.SelectedIndex = 1;

            if (_usuario != null)
            {
                lblTitulo.Text = "Editar Usuario";
                this.Text = "Editar Usuario";
                txtNombreCompleto.Text = _usuario.NombreCompleto;
                txtUsuario.Text = _usuario.NombreUsuario;
                txtClave.Text = _usuario.Clave;
                cboRol.SelectedItem = _usuario.Rol;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var u = new Usuario
            {
                IdUsuario = _usuario?.IdUsuario ?? 0,
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                NombreUsuario = txtUsuario.Text.Trim(),
                Clave = txtClave.Text.Trim(),
                Rol = cboRol.SelectedItem?.ToString() ?? "Vendedor",
                Estado = true
            };

            string resultado = _usuario == null
                ? usuarioBLL.Guardar(u)
                : usuarioBLL.Actualizar(u);

            if (resultado == "OK")
            {
                MessageBox.Show("Usuario guardado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(resultado, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
