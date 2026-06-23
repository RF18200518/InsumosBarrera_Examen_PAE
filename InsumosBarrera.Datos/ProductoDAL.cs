using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;
using System.Data;

namespace InsumosBarrera.Datos
{
    public class ProductoDAL
    {
        // LISTAR PRODUCTOS.
        // soloActivos = true  -> solo activos (facturación, dashboard)
        // soloActivos = false -> todos (activos e inactivos, para el inventario)
        public List<Producto> Listar(bool soloActivos = true)
        {
            List<Producto> lista = new List<Producto>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    SELECT p.IdProducto, p.Codigo, p.Nombre, ISNULL(p.Descripcion,'') AS Descripcion,
                           p.IdCategoria, c.Nombre AS Categoria,
                           p.IdMarca, ISNULL(m.Nombre, '') AS Marca,
                           p.IdUnidad, u.Nombre AS Unidad, u.Abreviatura,
                           p.PrecioUnitario, p.PrecioMayoreo,
                           p.StockDisponible, p.StockMinimo, p.Estado
                    FROM Productos p
                    INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
                    LEFT JOIN Marcas m ON p.IdMarca = m.IdMarca
                    INNER JOIN UnidadesMedida u ON p.IdUnidad = u.IdUnidad";

                if (soloActivos) query += " WHERE p.Estado = 1";
                query += " ORDER BY p.Nombre";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        lista.Add(LeerProducto(dr));
                }
            }
            return lista;
        }

        // BUSCAR POR TEXTO (código o nombre) — solo activos
        public List<Producto> Buscar(string texto)
        {
            List<Producto> lista = new List<Producto>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    SELECT p.IdProducto, p.Codigo, p.Nombre, ISNULL(p.Descripcion,'') AS Descripcion,
                           p.IdCategoria, c.Nombre AS Categoria,
                           p.IdMarca, ISNULL(m.Nombre, '') AS Marca,
                           p.IdUnidad, u.Nombre AS Unidad, u.Abreviatura,
                           p.PrecioUnitario, p.PrecioMayoreo,
                           p.StockDisponible, p.StockMinimo, p.Estado
                    FROM Productos p
                    INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
                    LEFT JOIN Marcas m ON p.IdMarca = m.IdMarca
                    INNER JOIN UnidadesMedida u ON p.IdUnidad = u.IdUnidad
                    WHERE p.Estado = 1 AND (p.Codigo LIKE @Texto OR p.Nombre LIKE @Texto)
                    ORDER BY p.Nombre";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        lista.Add(LeerProducto(dr));
                }
            }
            return lista;
        }

        private Producto LeerProducto(SqlDataReader dr)
        {
            return new Producto
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Codigo = dr["Codigo"].ToString()!,
                Nombre = dr["Nombre"].ToString()!,
                Descripcion = dr["Descripcion"].ToString()!,
                IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                Categoria = dr["Categoria"].ToString()!,
                IdMarca = dr["IdMarca"] != DBNull.Value ? Convert.ToInt32(dr["IdMarca"]) : 0,
                Marca = dr["Marca"].ToString()!,
                IdUnidad = Convert.ToInt32(dr["IdUnidad"]),
                Unidad = dr["Unidad"].ToString()!,
                Abreviatura = dr["Abreviatura"].ToString()!,
                PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                PrecioMayoreo = dr["PrecioMayoreo"] != DBNull.Value ? Convert.ToDecimal(dr["PrecioMayoreo"]) : null,
                StockDisponible = Convert.ToDecimal(dr["StockDisponible"]),
                StockMinimo = Convert.ToDecimal(dr["StockMinimo"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }

        // INSERTAR PRODUCTO
        public bool Insertar(Producto p)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    INSERT INTO Productos
                    (Codigo, Nombre, Descripcion, IdCategoria, IdMarca, IdUnidad,
                     PrecioUnitario, PrecioMayoreo, StockDisponible, StockMinimo, Estado)
                    VALUES
                    (@Codigo, @Nombre, @Descripcion, @IdCategoria, @IdMarca, @IdUnidad,
                     @PrecioUnitario, @PrecioMayoreo, @StockDisponible, @StockMinimo, @Estado)";

                SqlCommand cmd = new SqlCommand(query, con);
                CargarParametros(cmd, p);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ACTUALIZAR PRODUCTO
        public bool Actualizar(Producto p)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    UPDATE Productos SET
                        Codigo = @Codigo, Nombre = @Nombre, Descripcion = @Descripcion,
                        IdCategoria = @IdCategoria, IdMarca = @IdMarca, IdUnidad = @IdUnidad,
                        PrecioUnitario = @PrecioUnitario, PrecioMayoreo = @PrecioMayoreo,
                        StockDisponible = @StockDisponible, StockMinimo = @StockMinimo, Estado = @Estado
                    WHERE IdProducto = @IdProducto";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                CargarParametros(cmd, p);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void CargarParametros(SqlCommand cmd, Producto p)
        {
            cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
            cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)p.Descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdCategoria", p.IdCategoria);
            cmd.Parameters.AddWithValue("@IdMarca", p.IdMarca > 0 ? p.IdMarca : (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@IdUnidad", p.IdUnidad);
            cmd.Parameters.AddWithValue("@PrecioUnitario", p.PrecioUnitario);
            cmd.Parameters.AddWithValue("@PrecioMayoreo", (object?)p.PrecioMayoreo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StockDisponible", p.StockDisponible);
            cmd.Parameters.AddWithValue("@StockMinimo", p.StockMinimo);
            cmd.Parameters.AddWithValue("@Estado", p.Estado);
        }

        // ELIMINAR PRODUCTO (lógico - cambia estado)
        public bool Eliminar(int idProducto)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "UPDATE Productos SET Estado = 0 WHERE IdProducto = @IdProducto";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // CONTAR PRODUCTOS CON STOCK BAJO (para dashboard)
        public int ContarStockBajo()
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "SELECT COUNT(*) FROM Productos WHERE Estado = 1 AND StockDisponible <= StockMinimo";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
