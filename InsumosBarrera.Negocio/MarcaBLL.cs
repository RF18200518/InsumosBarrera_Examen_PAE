using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class MarcaBLL
    {
        private readonly MarcaDAL dal = new MarcaDAL();

        public List<Marca> Listar() => dal.Listar();

        public string Guardar(Marca m)
        {
            if (string.IsNullOrWhiteSpace(m.Nombre))
                return "El nombre de la marca es obligatorio";
            return dal.Insertar(m) ? "OK" : "Error al guardar la marca";
        }

        public string Actualizar(Marca m)
        {
            if (m.IdMarca <= 0) return "Marca no válida";
            if (string.IsNullOrWhiteSpace(m.Nombre))
                return "El nombre de la marca es obligatorio";
            return dal.Actualizar(m) ? "OK" : "Error al actualizar la marca";
        }

        public string Eliminar(int idMarca)
        {
            if (idMarca <= 0) return "Marca no válida";
            return dal.Eliminar(idMarca) ? "OK" : "Error al eliminar la marca";
        }
    }
}
