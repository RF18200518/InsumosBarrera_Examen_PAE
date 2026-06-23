using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class FormLogin : Form
    {
        private readonly UsuarioBLL usuarioBLL = new UsuarioBLL();

        public static Usuario? UsuarioActual { get; set; }

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Usuario? usuarioValidado = usuarioBLL.ValidarLogin(usuario, clave);

                if (usuarioValidado != null)
                {
                    UsuarioActual = usuarioValidado;

                    MessageBox.Show($"Bienvenido {usuarioValidado.NombreCompleto}\nRol: {usuarioValidado.Rol}",
                        "Acceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 👇 ESTA PARTE ABRE EL MENÚ PRINCIPAL
                    this.Hide();
                    FormMenuPrincipal menu = new FormMenuPrincipal();
                    menu.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}