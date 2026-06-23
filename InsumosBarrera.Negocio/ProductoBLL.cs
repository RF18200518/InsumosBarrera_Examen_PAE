using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class ProductoBLL
    {
        private readonly ProductoDAL dal = new ProductoDAL();

        // Solo productos activos (facturación, dashboard)
        public List<Producto> Listar()
        {
            return dal.Listar();
        }

        // TODOS (activos e inactivos) — para el inventario
        public List<Producto> ListarTodos()
        {
            return dal.Listar(soloActivos: false);
        }

        public List<Producto> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return dal.Listar();
            return dal.Buscar(texto.Trim());
        }

        public int ContarStockBajo()
        {
            return dal.ContarStockBajo();
        }

        public string Guardar(Producto p)
        {
            if (string.IsNullOrWhiteSpace(p.Codigo))
                return "El código es obligatorio";
            if (string.IsNullOrWhiteSpace(p.Nombre))
                return "El nombre es obligatorio";
            if (p.PrecioUnitario <= 0)
                return "El precio debe ser mayor a cero";
            if (p.PrecioMayoreo.HasValue && p.PrecioMayoreo.Value < 0)
                return "El precio de mayoreo no puede ser negativo";
            if (p.StockDisponible < 0)
                return "El stock no puede ser negativo";
            if (p.IdCategoria <= 0)
                return "Debe seleccionar una categoría";
            if (p.IdUnidad <= 0)
                return "Debe seleccionar una unidad de medida";

            return dal.Insertar(p) ? "OK" : "Error al guardar el producto";
        }

        public string Actualizar(Producto p)
        {
            if (p.IdProducto <= 0)
                return "Producto no válido";
            if (string.IsNullOrWhiteSpace(p.Codigo))
                return "El código es obligatorio";
            if (string.IsNullOrWhiteSpace(p.Nombre))
                return "El nombre es obligatorio";
            if (p.PrecioUnitario <= 0)
                return "El precio debe ser mayor a cero";
            if (p.IdCategoria <= 0)
                return "Debe seleccionar una categoría";
            if (p.IdUnidad <= 0)
                return "Debe seleccionar una unidad de medida";

            return dal.Actualizar(p) ? "OK" : "Error al actualizar el producto";
        }

        public string Eliminar(int idProducto)
        {
            if (idProducto <= 0)
                return "Producto no válido";
            return dal.Eliminar(idProducto) ? "OK" : "Error al eliminar el producto";
        }
    }
}
