using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class ConfiguracionBLL
    {
        private readonly ConfiguracionDAL dal = new ConfiguracionDAL();

        public Configuracion? Obtener() => dal.Obtener();

        public string Actualizar(Configuracion c)
        {
            if (c.IdConfiguracion <= 0)
                return "Configuración no válida";

            if (string.IsNullOrWhiteSpace(c.NombreNegocio))
                return "El nombre del negocio es obligatorio";

            if (c.PorcentajeIVA < 0 || c.PorcentajeIVA > 100)
                return "El porcentaje de IVA debe estar entre 0 y 100";

            if (string.IsNullOrWhiteSpace(c.PrefijoTicket))
                c.PrefijoTicket = "T";
            if (string.IsNullOrWhiteSpace(c.PrefijoFactura))
                c.PrefijoFactura = "F";

            return dal.Actualizar(c) ? "OK" : "Error al actualizar la configuración";
        }
    }
}
