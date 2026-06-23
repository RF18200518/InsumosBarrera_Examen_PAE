using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class ConfiguracionDAL
    {
        // Obtiene la configuración (siempre el primer registro)
        public Configuracion? Obtener()
        {
            Configuracion? config = null;

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT TOP 1 IdConfiguracion, NombreNegocio, ISNULL(RUC,'') AS RUC,
                                        ISNULL(Direccion,'') AS Direccion, ISNULL(Telefono,'') AS Telefono,
                                        ISNULL(Correo,'') AS Correo, PorcentajeIVA,
                                        PrefijoTicket, PrefijoFactura, ISNULL(MensajePie,'') AS MensajePie
                                 FROM Configuracion
                                 ORDER BY IdConfiguracion";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        config = new Configuracion
                        {
                            IdConfiguracion = Convert.ToInt32(dr["IdConfiguracion"]),
                            NombreNegocio = dr["NombreNegocio"].ToString()!,
                            RUC = dr["RUC"].ToString()!,
                            Direccion = dr["Direccion"].ToString()!,
                            Telefono = dr["Telefono"].ToString()!,
                            Correo = dr["Correo"].ToString()!,
                            PorcentajeIVA = Convert.ToDecimal(dr["PorcentajeIVA"]),
                            PrefijoTicket = dr["PrefijoTicket"].ToString()!,
                            PrefijoFactura = dr["PrefijoFactura"].ToString()!,
                            MensajePie = dr["MensajePie"].ToString()!
                        };
                    }
                }
            }
            return config;
        }

        public bool Actualizar(Configuracion c)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"UPDATE Configuracion SET
                                    NombreNegocio = @NombreNegocio,
                                    RUC = @RUC,
                                    Direccion = @Direccion,
                                    Telefono = @Telefono,
                                    Correo = @Correo,
                                    PorcentajeIVA = @PorcentajeIVA,
                                    PrefijoTicket = @PrefijoTicket,
                                    PrefijoFactura = @PrefijoFactura,
                                    MensajePie = @MensajePie
                                 WHERE IdConfiguracion = @IdConfiguracion";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdConfiguracion", c.IdConfiguracion);
                cmd.Parameters.AddWithValue("@NombreNegocio", c.NombreNegocio);
                cmd.Parameters.AddWithValue("@RUC", (object?)c.RUC ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object?)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object?)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object?)c.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PorcentajeIVA", c.PorcentajeIVA);
                cmd.Parameters.AddWithValue("@PrefijoTicket", c.PrefijoTicket);
                cmd.Parameters.AddWithValue("@PrefijoFactura", c.PrefijoFactura);
                cmd.Parameters.AddWithValue("@MensajePie", (object?)c.MensajePie ?? DBNull.Value);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
