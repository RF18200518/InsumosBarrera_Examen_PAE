using System.Data;
using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class VentaBLL
    {
        private readonly VentaDAL dal = new VentaDAL();
        private readonly ProductoDAL _productoDAL = new ProductoDAL();

        // Registra la venta. Devuelve "OK" o un mensaje de error.
        // El IdVenta y NumeroDocumento generados quedan en el objeto 'venta'.
        public string Registrar(Venta venta)
        {
            if (venta.Detalles == null || venta.Detalles.Count == 0)
                return "Debe agregar al menos un producto a la venta";

            if (venta.IdCliente <= 0)
                return "Debe seleccionar un cliente";

            if (venta.IdMetodoPago <= 0)
                return "Debe seleccionar un método de pago";

            if (venta.IdUsuario <= 0)
                return "Usuario no válido (debe iniciar sesión)";

            foreach (var d in venta.Detalles)
            {
                if (d.Cantidad <= 0)
                    return $"La cantidad del producto '{d.NombreProducto}' debe ser mayor a cero";
                if (d.PrecioVenta < 0)
                    return $"El precio del producto '{d.NombreProducto}' no es válido";
            }

            // Validar stock disponible contra la BD (no confiar solo en la UI)
            var productos = _productoDAL.Listar(soloActivos: true);
            foreach (var d in venta.Detalles)
            {
                var prod = productos.FirstOrDefault(p => p.IdProducto == d.IdProducto);
                if (prod == null)
                    return $"El producto '{d.NombreProducto}' no existe o está inactivo";
                if (d.Cantidad > prod.StockDisponible)
                    return $"Stock insuficiente para '{d.NombreProducto}'. Disponible: {prod.StockDisponible:N0}";
            }

            // Recalcular totales por seguridad (no confiar solo en la UI)
            CalcularTotales(venta);

            try
            {
                int id = dal.RegistrarVenta(venta);
                return id > 0 ? "OK" : "Error al registrar la venta";
            }
            catch (Exception ex)
            {
                Logger.Error("VentaBLL.Registrar", ex);
                return "Error al registrar la venta: " + ex.Message;
            }
        }

        // Calcula Subtotal, IVA y Total a partir de los detalles
        public void CalcularTotales(Venta venta)
        {
            decimal subtotal = 0m;
            foreach (var d in venta.Detalles)
            {
                d.SubtotalLinea = Math.Round(d.Cantidad * d.PrecioVenta, 2);
                subtotal += d.SubtotalLinea;
            }

            venta.SubtotalGeneral = Math.Round(subtotal, 2);
            venta.MontoIVA = Math.Round(subtotal * (venta.PorcentajeIVA / 100m), 2);
            venta.TotalPagar = Math.Round(venta.SubtotalGeneral + venta.MontoIVA, 2);
        }

        public List<Venta> Listar(DateTime? desde = null, DateTime? hasta = null, string? texto = null)
            => dal.Listar(desde, hasta, texto);

        public List<DetalleVenta> ObtenerDetalles(int idVenta) => dal.ObtenerDetalles(idVenta);

        public string Anular(int idVenta)
        {
            if (idVenta <= 0) return "Venta no válida";
            try
            {
                return dal.Anular(idVenta) ? "OK" : "No se pudo anular (puede que ya esté anulada)";
            }
            catch (Exception ex)
            {
                Logger.Error("VentaBLL.Anular", ex);
                return "Error al anular la venta: " + ex.Message;
            }
        }

        // ===== Dashboard / Reportes =====
        public (int cantidad, decimal total) ResumenDelDia(DateTime fecha) => dal.ResumenDelDia(fecha);
        public int ContarFacturasDelDia(DateTime fecha) => dal.ContarFacturasDelDia(fecha);
        public DataTable ProductosMasVendidos(DateTime desde, DateTime hasta) => dal.ProductosMasVendidos(desde, hasta);
        public DataTable VentasPorDia(DateTime desde, DateTime hasta) => dal.VentasPorDia(desde, hasta);
    }
}
