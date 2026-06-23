using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class UnidadMedidaDAL
    {
        public List<UnidadMedida> Listar()
        {
            List<UnidadMedida> lista = new List<UnidadMedida>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = "SELECT IdUnidad, Nombre, Abreviatura FROM UnidadesMedida ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new UnidadMedida
                        {
                            IdUnidad = Convert.ToInt32(dr["IdUnidad"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Abreviatura = dr["Abreviatura"].ToString()!
                        });
                    }
                }
            }
            return lista;
        }
    }
}