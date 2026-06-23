using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class ClienteDAL
    {
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT IdCliente, TipoCliente, ISNULL(CedulaRUC,'') AS CedulaRUC,
                                        NombreCompleto, ISNULL(Direccion,'') AS Direccion,
                                        ISNULL(Telefono,'') AS Telefono, ISNULL(Correo,'') AS Correo, Estado
                                 FROM Clientes
                                 WHERE Estado = 1
                                 ORDER BY NombreCompleto";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(LeerCliente(dr));
                    }
                }
            }
            return lista;
        }

        public List<Cliente> Buscar(string texto)
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT IdCliente, TipoCliente, ISNULL(CedulaRUC,'') AS CedulaRUC,
                                        NombreCompleto, ISNULL(Direccion,'') AS Direccion,
                                        ISNULL(Telefono,'') AS Telefono, ISNULL(Correo,'') AS Correo, Estado
                                 FROM Clientes
                                 WHERE Estado = 1 AND (NombreCompleto LIKE @Texto OR CedulaRUC LIKE @Texto)
                                 ORDER BY NombreCompleto";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(LeerCliente(dr));
                    }
                }
            }
            return lista;
        }

        private Cliente LeerCliente(SqlDataReader dr)
        {
            return new Cliente
            {
                IdCliente = Convert.ToInt32(dr["IdCliente"]),
                TipoCliente = dr["TipoCliente"].ToString()!,
                CedulaRUC = dr["CedulaRUC"].ToString()!,
                NombreCompleto = dr["NombreCompleto"].ToString()!,
                Direccion = dr["Direccion"].ToString()!,
                Telefono = dr["Telefono"].ToString()!,
                Correo = dr["Correo"].ToString()!,
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }

        public bool Insertar(Cliente c)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"INSERT INTO Clientes
                                    (TipoCliente, CedulaRUC, NombreCompleto, Direccion, Telefono, Correo, Estado)
                                 VALUES
                                    (@TipoCliente, @CedulaRUC, @NombreCompleto, @Direccion, @Telefono, @Correo, @Estado)";
                SqlCommand cmd = new SqlCommand(query, con);
                AgregarParametros(cmd, c);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Cliente c)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"UPDATE Clientes SET
                                    TipoCliente = @TipoCliente,
                                    CedulaRUC = @CedulaRUC,
                                    NombreCompleto = @NombreCompleto,
                                    Direccion = @Direccion,
                                    Telefono = @Telefono,
                                    Correo = @Correo,
                                    Estado = @Estado
                                 WHERE IdCliente = @IdCliente";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdCliente", c.IdCliente);
                AgregarParametros(cmd, c);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void AgregarParametros(SqlCommand cmd, Cliente c)
        {
            cmd.Parameters.AddWithValue("@TipoCliente", c.TipoCliente);
            cmd.Parameters.AddWithValue("@CedulaRUC", (object?)NullSiVacio(c.CedulaRUC) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NombreCompleto", c.NombreCompleto);
            cmd.Parameters.AddWithValue("@Direccion", (object?)NullSiVacio(c.Direccion) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono", (object?)NullSiVacio(c.Telefono) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Correo", (object?)NullSiVacio(c.Correo) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", c.Estado);
        }

        private static string? NullSiVacio(string valor) => string.IsNullOrWhiteSpace(valor) ? null : valor;

        public bool Eliminar(int idCliente)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "UPDATE Clientes SET Estado = 0 WHERE IdCliente = @IdCliente";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
