using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class MarcaDAL
    {
        public List<Marca> Listar()
        {
            List<Marca> lista = new List<Marca>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "SELECT IdMarca, Nombre, Estado FROM Marcas WHERE Estado = 1 ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Marca
                        {
                            IdMarca = Convert.ToInt32(dr["IdMarca"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Insertar(Marca m)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "INSERT INTO Marcas (Nombre, Estado) VALUES (@Nombre, @Estado)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nombre", m.Nombre);
                cmd.Parameters.AddWithValue("@Estado", m.Estado);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Marca m)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "UPDATE Marcas SET Nombre = @Nombre, Estado = @Estado WHERE IdMarca = @IdMarca";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdMarca", m.IdMarca);
                cmd.Parameters.AddWithValue("@Nombre", m.Nombre);
                cmd.Parameters.AddWithValue("@Estado", m.Estado);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idMarca)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "UPDATE Marcas SET Estado = 0 WHERE IdMarca = @IdMarca";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdMarca", idMarca);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
