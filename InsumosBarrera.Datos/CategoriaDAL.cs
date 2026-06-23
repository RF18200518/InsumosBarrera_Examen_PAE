using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class CategoriaDAL
    {
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "SELECT IdCategoria, Nombre, ISNULL(Descripcion,'') AS Descripcion, Estado FROM Categorias WHERE Estado = 1 ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Categoria
                        {
                            IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Descripcion = dr["Descripcion"].ToString()!,
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Insertar(Categoria c)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"INSERT INTO Categorias (Nombre, Descripcion, Estado)
                                 VALUES (@Nombre, @Descripcion, @Estado)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)c.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", c.Estado);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Categoria c)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"UPDATE Categorias SET
                                    Nombre = @Nombre,
                                    Descripcion = @Descripcion,
                                    Estado = @Estado
                                 WHERE IdCategoria = @IdCategoria";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdCategoria", c.IdCategoria);
                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)c.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", c.Estado);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idCategoria)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "UPDATE Categorias SET Estado = 0 WHERE IdCategoria = @IdCategoria";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdCategoria", idCategoria);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
