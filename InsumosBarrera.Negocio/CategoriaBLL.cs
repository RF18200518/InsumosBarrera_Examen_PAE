using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class CategoriaBLL
    {
        private readonly CategoriaDAL dal = new CategoriaDAL();

        public List<Categoria> Listar()
        {
            return dal.Listar();
        }

        public string Guardar(Categoria c)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre))
                return "El nombre de la categoría es obligatorio";

            bool ok = dal.Insertar(c);
            return ok ? "OK" : "Error al guardar la categoría";
        }

        public string Actualizar(Categoria c)
        {
            if (c.IdCategoria <= 0)
                return "Categoría no válida";
            if (string.IsNullOrWhiteSpace(c.Nombre))
                return "El nombre de la categoría es obligatorio";

            bool ok = dal.Actualizar(c);
            return ok ? "OK" : "Error al actualizar la categoría";
        }

        public string Eliminar(int idCategoria)
        {
            if (idCategoria <= 0)
                return "Categoría no válida";

            bool ok = dal.Eliminar(idCategoria);
            return ok ? "OK" : "Error al eliminar la categoría";
        }
    }
}
