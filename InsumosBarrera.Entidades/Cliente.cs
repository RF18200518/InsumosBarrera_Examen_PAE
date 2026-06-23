namespace InsumosBarrera.Entidades
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string TipoCliente { get; set; } = "GENERAL";
        public string CedulaRUC { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public bool Estado { get; set; } = true;
    }
}
