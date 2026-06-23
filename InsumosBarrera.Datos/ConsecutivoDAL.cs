using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class ConsecutivoDAL
    {
        public int ObtenerSiguiente(SqlConnection con, SqlTransaction tran, string tipoDocumento, string prefijo)
        {
            string query = @"
                MERGE Consecutivos AS target
                USING (SELECT @TipoDocumento AS TipoDocumento) AS source
                ON target.TipoDocumento = source.TipoDocumento
                WHEN MATCHED THEN
                    UPDATE SET UltimoValor = UltimoValor + 1
                WHEN NOT MATCHED THEN
                    INSERT (TipoDocumento, Prefijo, UltimoValor)
                    VALUES (@TipoDocumento, @Prefijo, 1)
                OUTPUT INSERTED.UltimoValor;";

            SqlCommand cmd = new SqlCommand(query, con, tran);
            cmd.Parameters.AddWithValue("@TipoDocumento", tipoDocumento);
            cmd.Parameters.AddWithValue("@Prefijo", prefijo);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
