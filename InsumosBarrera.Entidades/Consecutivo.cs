namespace InsumosBarrera.Entidades
{
    public class Consecutivo
    {
        public int IdConsecutivo { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;
        public string Prefijo { get; set; } = string.Empty;
        public int UltimoValor { get; set; }
    }
}
