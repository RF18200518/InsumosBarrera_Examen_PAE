using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class UnidadMedidaBLL
    {
        private readonly UnidadMedidaDAL dal = new UnidadMedidaDAL();

        public List<UnidadMedida> Listar() => dal.Listar();
    }
}
