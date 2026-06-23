using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class MetodoPagoDAL
    {
        public List<MetodoPago> Listar()
        {
            List<MetodoPago> lista = new List<MetodoPago>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "SELECT IdMetodoPago, Nombre, Estado FROM MetodosPago WHERE Estado = 1 ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new MetodoPago
                        {
                            IdMetodoPago = Convert.ToInt32(dr["IdMetodoPago"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Estado = Convert.ToBoolean(dr["Estado"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}
