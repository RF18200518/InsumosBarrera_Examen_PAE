using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class FormCliente : Form
    {
        private readonly ClienteBLL clienteBLL = new ClienteBLL();
        private readonly Cliente? _cliente;   // null = nuevo

        public FormCliente()
        {
            InitializeComponent();
        }

        public FormCliente(Cliente cliente) : this()
        {
            _cliente = cliente;
        }

        private void FormCliente_Load(object sender, EventArgs e)
        {
            cboTipo.Items.AddRange(new object[] { "GENERAL", "FACTURADO", "MAYORISTA" });
            cboTipo.SelectedIndex = 0;

            if (_cliente != null)
            {
                lblTitulo.Text = "Editar Cliente";
                this.Text = "Editar Cliente";
                cboTipo.SelectedItem = _cliente.TipoCliente;
                txtCedula.Text = _cliente.CedulaRUC;
                txtNombre.Text = _cliente.NombreCompleto;
                txtDireccion.Text = _cliente.Direccion;
                txtTelefono.Text = _cliente.Telefono;
                txtCorreo.Text = _cliente.Correo;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var c = new Cliente
            {
                IdCliente = _cliente?.IdCliente ?? 0,
                TipoCliente = cboTipo.SelectedItem?.ToString() ?? "GENERAL",
                CedulaRUC = txtCedula.Text.Trim(),
                NombreCompleto = txtNombre.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Estado = true
            };

            string resultado = _cliente == null
                ? clienteBLL.Guardar(c)
                : clienteBLL.Actualizar(c);

            if (resultado == "OK")
            {
                MessageBox.Show("Cliente guardado correctamente", "Éxito",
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
