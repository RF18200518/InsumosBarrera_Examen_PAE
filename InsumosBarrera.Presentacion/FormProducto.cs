using System.Globalization;
using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class FormProducto : Form
    {
        private readonly CategoriaBLL categoriaBLL = new CategoriaBLL();
        private readonly MarcaBLL marcaBLL = new MarcaBLL();
        private readonly UnidadMedidaBLL unidadBLL = new UnidadMedidaBLL();
        private readonly ProductoBLL productoBLL = new ProductoBLL();

        private readonly Producto? _producto;   // null = nuevo

        public FormProducto()
        {
            InitializeComponent();
        }

        public FormProducto(Producto producto) : this()
        {
            _producto = producto;
        }

        private void FormProducto_Load(object sender, EventArgs e)
        {
            CargarCombos();

            if (_producto != null)
            {
                lblTitulo.Text = "Editar Producto";
                this.Text = "Editar Producto";
                txtCodigo.Text = _producto.Codigo;
                txtNombre.Text = _producto.Nombre;
                txtDescripcion.Text = _producto.Descripcion;
                cboCategoria.SelectedValue = _producto.IdCategoria;
                if (_producto.IdMarca > 0) cboMarca.SelectedValue = _producto.IdMarca;
                cboUnidad.SelectedValue = _producto.IdUnidad;
                txtPrecio.Text = _producto.PrecioUnitario.ToString("0.00", CultureInfo.InvariantCulture);
                txtMayoreo.Text = _producto.PrecioMayoreo?.ToString("0.00", CultureInfo.InvariantCulture) ?? "";
                txtStock.Text = _producto.StockDisponible.ToString("0", CultureInfo.InvariantCulture);
                txtStockMin.Text = _producto.StockMinimo.ToString("0", CultureInfo.InvariantCulture);
            }
            else
            {
                txtStock.Text = "0";
                txtStockMin.Text = "5";
            }
        }

        private void CargarCombos()
        {
            // Categorías
            cboCategoria.DataSource = categoriaBLL.Listar();
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "IdCategoria";
            cboCategoria.SelectedIndex = -1;

            // Marcas (con opción "Sin marca")
            var marcas = marcaBLL.Listar();
            marcas.Insert(0, new Marca { IdMarca = 0, Nombre = "(Sin marca)" });
            cboMarca.DataSource = marcas;
            cboMarca.DisplayMember = "Nombre";
            cboMarca.ValueMember = "IdMarca";
            cboMarca.SelectedValue = 0;

            // Unidades
            cboUnidad.DataSource = unidadBLL.Listar();
            cboUnidad.DisplayMember = "Nombre";
            cboUnidad.ValueMember = "IdUnidad";
            cboUnidad.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio))
            {
                MessageBox.Show("El precio unitario no es válido. Use punto para decimales (ej: 100.50)", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal? mayoreo = null;
            if (!string.IsNullOrWhiteSpace(txtMayoreo.Text))
            {
                if (decimal.TryParse(txtMayoreo.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal m))
                    mayoreo = m;
            }

            decimal.TryParse(txtStock.Text.Trim(), out decimal stock);
            decimal.TryParse(txtStockMin.Text.Trim(), out decimal stockMin);

            var p = new Producto
            {
                IdProducto = _producto?.IdProducto ?? 0,
                Codigo = txtCodigo.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                IdCategoria = cboCategoria.SelectedValue is int ic ? ic : 0,
                IdMarca = cboMarca.SelectedValue is int im ? im : 0,
                IdUnidad = cboUnidad.SelectedValue is int iu ? iu : 0,
                PrecioUnitario = precio,
                PrecioMayoreo = mayoreo,
                StockDisponible = stock,
                StockMinimo = stockMin,
                Estado = true
            };

            string resultado = _producto == null
                ? productoBLL.Guardar(p)
                : productoBLL.Actualizar(p);

            if (resultado == "OK")
            {
                MessageBox.Show("Producto guardado correctamente", "Éxito",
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
