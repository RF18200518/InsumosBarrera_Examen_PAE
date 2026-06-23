namespace InsumosBarrera.Entidades
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = "TICKET";
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string RUC_Cliente { get; set; } = string.Empty;
        public string DireccionCliente { get; set; } = string.Empty;

        public int IdMetodoPago { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string NumReferencia { get; set; } = string.Empty;

        public decimal SubtotalGeneral { get; set; }
        public decimal PorcentajeIVA { get; set; } = 15.00m;
        public decimal MontoIVA { get; set; }
        public decimal TotalPagar { get; set; }

        public string Observacion { get; set; } = string.Empty;
        public string Estado { get; set; } = "ACTIVA";

        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;

        // Lista de líneas de la venta (usado al registrar)
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
