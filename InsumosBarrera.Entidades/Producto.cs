namespace InsumosBarrera.Entidades
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int IdMarca { get; set; }
        public string Marca { get; set; } = string.Empty;
        public int IdUnidad { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string Abreviatura { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public decimal? PrecioMayoreo { get; set; }
        public decimal StockDisponible { get; set; }
        public decimal StockMinimo { get; set; }
        public bool Estado { get; set; } = true;
    }
}
