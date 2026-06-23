using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class MetodoPagoBLL
    {
        private readonly MetodoPagoDAL dal = new MetodoPagoDAL();

        public List<MetodoPago> Listar() => dal.Listar();
    }
}
