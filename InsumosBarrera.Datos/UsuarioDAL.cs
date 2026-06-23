using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class UsuarioDAL
    {
        public Usuario? ObtenerPorUsuario(string nombreUsuario)
        {
            Usuario? usuario = null;

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT IdUsuario, NombreCompleto, NombreUsuario, Clave, Rol, Estado 
                                 FROM Usuarios 
                                 WHERE NombreUsuario = @NombreUsuario 
                                 AND Estado = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuario = LeerUsuario(dr);
                    }
                }
            }
            return usuario;
        }

        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT IdUsuario, NombreCompleto, NombreUsuario, Clave, Rol, Estado
                                 FROM Usuarios WHERE Estado = 1 ORDER BY NombreCompleto";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(LeerUsuario(dr));
                    }
                }
            }
            return lista;
        }

        private Usuario LeerUsuario(SqlDataReader dr)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                NombreCompleto = dr["NombreCompleto"].ToString()!,
                NombreUsuario = dr["NombreUsuario"].ToString()!,
                Clave = dr["Clave"].ToString()!,
                Rol = dr["Rol"].ToString()!,
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }

        public bool Insertar(Usuario u)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"INSERT INTO Usuarios (NombreCompleto, NombreUsuario, Clave, Rol, Estado)
                                 VALUES (@NombreCompleto, @NombreUsuario, @Clave, @Rol, @Estado)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
                cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", u.Clave);
                cmd.Parameters.AddWithValue("@Rol", u.Rol);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Usuario u)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"UPDATE Usuarios SET
                                    NombreCompleto = @NombreCompleto,
                                    NombreUsuario = @NombreUsuario,
                                    Clave = @Clave,
                                    Rol = @Rol,
                                    Estado = @Estado
                                 WHERE IdUsuario = @IdUsuario";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdUsuario", u.IdUsuario);
                cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
                cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", u.Clave);
                cmd.Parameters.AddWithValue("@Rol", u.Rol);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idUsuario)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "UPDATE Usuarios SET Estado = 0 WHERE IdUsuario = @IdUsuario";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
