using System.Data;
using InsumosBarrera.Negocio;

namespace InsumosBarrera.Presentacion
{
    public partial class UCDashboard : UserControl
    {
        private readonly VentaBLL ventaBLL = new VentaBLL();
        private readonly ProductoBLL productoBLL = new ProductoBLL();

        public UCDashboard()
        {
            InitializeComponent();
        }

        private void UCDashboard_Load(object sender, EventArgs e)
        {
            CargarEstadisticas();
            CargarVentasRecientes();
        }

        private void CargarEstadisticas()
        {
            try
            {
                var (cantidad, total) = ventaBLL.ResumenDelDia(DateTime.Today);
                lblVentasNum.Text = cantidad.ToString();
                lblRecaudadoNum.Text = "C$" + total.ToString("N2");
                lblStockNum.Text = productoBLL.ContarStockBajo().ToString();
                lblFacturasNum.Text = ventaBLL.ContarFacturasDelDia(DateTime.Today).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las estadísticas:\n" + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblVentasNum.Text = "0";
                lblRecaudadoNum.Text = "C$0.00";
                lblStockNum.Text = "0";
                lblFacturasNum.Text = "0";
            }
        }

        private void CargarVentasRecientes()
        {
            try
            {
                var ventas = ventaBLL.Listar();

                DataTable dt = new DataTable();
                dt.Columns.Add("N° Documento");
                dt.Columns.Add("Cliente");
                dt.Columns.Add("Tipo");
                dt.Columns.Add("Total");
                dt.Columns.Add("Método de Pago");
                dt.Columns.Add("Estado");

                foreach (var v in ventas.Take(10))
                {
                    dt.Rows.Add(
                        v.NumeroDocumento,
                        v.NombreCliente,
                        v.TipoDocumento,
                        "C$" + v.TotalPagar.ToString("N2"),
                        v.MetodoPago,
                        v.Estado);
                }

                dgvVentasRecientes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las ventas recientes:\n" + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
