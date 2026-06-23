using Guna.UI2.WinForms;

namespace InsumosBarrera.Presentacion
{
    public partial class FormMenuPrincipal : Form
    {
        private Guna2Button? _botonActivo;

        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void FormMenuPrincipal_Load(object sender, EventArgs e)
        {
            // Cargar info del usuario
            if (FormLogin.UsuarioActual != null)
            {
                lblNombreUsuario.Text = FormLogin.UsuarioActual.Rol;

                // Obtener iniciales (ej: "Administrador General" → "AG")
                var partes = FormLogin.UsuarioActual.NombreCompleto.Split(' ',
                    StringSplitOptions.RemoveEmptyEntries);
                string iniciales = "";
                if (partes.Length >= 2)
                    iniciales = $"{partes[0][0]}{partes[1][0]}";
                else if (partes.Length == 1 && partes[0].Length > 0)
                    iniciales = partes[0].Substring(0, Math.Min(2, partes[0].Length));
                lblIniciales.Text = iniciales.ToUpper();

                // Restringir opciones según rol
                AplicarPermisos(FormLogin.UsuarioActual.Rol);
            }

            // Mostrar Dashboard por defecto
            _botonActivo = btnDashboard;
            CargarModulo(new UCDashboard(), "Dashboard", btnDashboard);
        }

        private void AplicarPermisos(string rol)
        {
            // Solo el Administrador ve Configuración y Reportes
            bool esAdmin = rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);
            btnConfiguracion.Visible = esAdmin;
            btnReportes.Visible = esAdmin;
        }

        // ===== Cargar un UserControl en el panel de contenido =====
        private void CargarModulo(UserControl control, string titulo, Guna2Button boton)
        {
            panelContenido.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(control);
            control.BringToFront();

            lblTituloModulo.Text = titulo;
            ResaltarBoton(boton);
        }

        // Resalta visualmente el botón del módulo activo
        private void ResaltarBoton(Guna2Button boton)
        {
            // Restaurar el botón anterior
            if (_botonActivo != null && _botonActivo != boton)
            {
                _botonActivo.FillColor = Color.Transparent;
                _botonActivo.ForeColor = Color.White;
                _botonActivo.HoverState.FillColor = Color.FromArgb(50, 67, 97);
            }

            // Activar el nuevo
            boton.FillColor = Color.White;
            boton.ForeColor = Color.FromArgb(30, 47, 77);
            boton.HoverState.FillColor = Color.White;
            _botonActivo = boton;
        }

        // ===== EVENTOS DE LOS BOTONES DEL MENÚ =====
        private void btnDashboard_Click(object sender, EventArgs e)
            => CargarModulo(new UCDashboard(), "Dashboard", btnDashboard);

        private void btnFacturacion_Click(object sender, EventArgs e)
            => CargarModulo(new UCFacturacion(), "Facturación", btnFacturacion);

        private void btnProductos_Click(object sender, EventArgs e)
            => CargarModulo(new UCProductos(), "Productos", btnProductos);

        private void btnClientes_Click(object sender, EventArgs e)
            => CargarModulo(new UCClientes(), "Clientes", btnClientes);

        private void btnHistorial_Click(object sender, EventArgs e)
            => CargarModulo(new UCHistorialVentas(), "Historial de Ventas", btnHistorial);

        private void btnReportes_Click(object sender, EventArgs e)
            => CargarModulo(new UCReportes(), "Reportes", btnReportes);

        private void btnConfiguracion_Click(object sender, EventArgs e)
            => CargarModulo(new UCConfiguracion(), "Configuración", btnConfiguracion);

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("¿Está seguro de cerrar sesión?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
            {
                FormLogin.UsuarioActual = null;
                this.Hide();
                FormLogin login = new FormLogin();
                login.ShowDialog();
                this.Close();
            }
        }
    }
}
