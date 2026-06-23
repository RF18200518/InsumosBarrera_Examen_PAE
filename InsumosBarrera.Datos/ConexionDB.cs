using Microsoft.Data.SqlClient;

namespace InsumosBarrera.Datos
{
    public class ConexionDB
    {
        // 🔧 Ajusta el "Server" al nombre de tu instancia de SQL Server.
        private static readonly string cadenaConexion =
            "Server=DESKTOP-2DPQC0C\\SQLEXPRESS;Database=InsumosBarreraDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
