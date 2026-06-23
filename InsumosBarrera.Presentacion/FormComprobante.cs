using System.Text;
using System.Drawing.Printing;
using InsumosBarrera.Entidades;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class FormComprobante : Form
    {
        private readonly Venta _venta;
        private readonly ConfiguracionBLL configBLL = new ConfiguracionBLL();
        private readonly VentaBLL ventaBLL = new VentaBLL();
        private Configuracion? _config;

        public FormComprobante(Venta venta)
        {
            InitializeComponent();
            _venta = venta;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _config = configBLL.Obtener();

            // Si la venta no trae detalles cargados, traerlos de BD
            if (_venta.Detalles == null || _venta.Detalles.Count == 0)
                _venta.Detalles = ventaBLL.ObtenerDetalles(_venta.IdVenta);

            txtComprobante.Text = GenerarTexto();
        }

        private string GenerarTexto()
        {
            const int ancho = 42;
            var sb = new StringBuilder();

            string nombreNegocio = _config?.NombreNegocio ?? "Insumos Barrera";
            string ruc = _config?.RUC ?? "";
            string dir = _config?.Direccion ?? "";
            string tel = _config?.Telefono ?? "";
            string pie = _config?.MensajePie ?? "Gracias por su compra";

            sb.AppendLine(Centrar(nombreNegocio.ToUpper(), ancho));
            if (!string.IsNullOrWhiteSpace(ruc)) sb.AppendLine(Centrar("RUC: " + ruc, ancho));
            if (!string.IsNullOrWhiteSpace(dir)) sb.AppendLine(Centrar(dir, ancho));
            if (!string.IsNullOrWhiteSpace(tel)) sb.AppendLine(Centrar("Tel: " + tel, ancho));
            sb.AppendLine(new string('=', ancho));
            sb.AppendLine($"{_venta.TipoDocumento}: {_venta.NumeroDocumento}");
            sb.AppendLine($"Fecha: {_venta.FechaRegistro:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Cliente: {_venta.NombreCliente}");
            if (!string.IsNullOrWhiteSpace(_venta.RUC_Cliente))
                sb.AppendLine($"Ced/RUC: {_venta.RUC_Cliente}");
            sb.AppendLine($"Atendido por: {FormLogin.UsuarioActual?.NombreCompleto ?? ""}");
            sb.AppendLine(new string('-', ancho));
            sb.AppendLine("Cant  Producto                 Subtotal");
            sb.AppendLine(new string('-', ancho));

            foreach (var d in _venta.Detalles)
            {
                string nombre = d.NombreProducto.Length > 22
                    ? d.NombreProducto.Substring(0, 22) : d.NombreProducto;
                sb.AppendLine($"{d.Cantidad,4:N0}  {nombre,-22} {d.SubtotalLinea,9:N2}");
                sb.AppendLine($"      @ C${d.PrecioVenta:N2}");
            }

            sb.AppendLine(new string('-', ancho));
            sb.AppendLine($"{"Subtotal:",-32}{_venta.SubtotalGeneral,9:N2}");
            sb.AppendLine($"{"IVA (" + _venta.PorcentajeIVA.ToString("N0") + "%):",-32}{_venta.MontoIVA,9:N2}");
            sb.AppendLine(new string('=', ancho));
            sb.AppendLine($"{"TOTAL C$:",-32}{_venta.TotalPagar,9:N2}");
            sb.AppendLine(new string('=', ancho));
            sb.AppendLine($"Método de pago: {_venta.MetodoPago}");
            if (!string.IsNullOrWhiteSpace(_venta.NumReferencia))
                sb.AppendLine($"Referencia: {_venta.NumReferencia}");
            sb.AppendLine();
            sb.AppendLine(Centrar(pie, ancho));
            sb.AppendLine();

            return sb.ToString();
        }

        private static string Centrar(string texto, int ancho)
        {
            if (texto.Length >= ancho) return texto;
            int espacios = (ancho - texto.Length) / 2;
            return new string(' ', espacios) + texto;
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new PrintDialog())
                {
                    dlg.Document = printDocument;
                    if (dlg.ShowDialog() == DialogResult.OK)
                        printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo imprimir:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;
            using var fuente = new Font("Consolas", 9F);
            e.Graphics.DrawString(txtComprobante.Text, fuente, Brushes.Black,
                new RectangleF(10, 10, e.PageBounds.Width - 20, e.PageBounds.Height - 20));
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
