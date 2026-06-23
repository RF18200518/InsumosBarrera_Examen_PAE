namespace InsumosBarrera.Entidades
{
    public class Configuracion
    {
        public int IdConfiguracion { get; set; }
        public string NombreNegocio { get; set; } = string.Empty;
        public string RUC { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public decimal PorcentajeIVA { get; set; } = 15.00m;
        public string PrefijoTicket { get; set; } = "T";
        public string PrefijoFactura { get; set; } = "F";
        public string MensajePie { get; set; } = string.Empty;
    }
}
