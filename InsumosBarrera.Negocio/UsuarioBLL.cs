using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL dal = new UsuarioDAL();

        public Usuario? ValidarLogin(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
                return null;

            var usuario = dal.ObtenerPorUsuario(nombreUsuario.Trim());
            if (usuario == null) return null;

            // Si la contraseña almacenada no es un hash BCrypt, es texto plano (migración)
            if (!usuario.Clave.StartsWith("$2"))
            {
                if (usuario.Clave != clave.Trim()) return null;
                // Migrar a BCrypt en el primer login exitoso
                usuario.Clave = BCrypt.Net.BCrypt.HashPassword(clave.Trim());
                dal.Actualizar(usuario);
                return usuario;
            }

            return BCrypt.Net.BCrypt.Verify(clave.Trim(), usuario.Clave) ? usuario : null;
        }

        public List<Usuario> Listar() => dal.Listar();

        public string Guardar(Usuario u)
        {
            string? error = Validar(u, esNuevo: true);
            if (error != null) return error;
            u.Clave = BCrypt.Net.BCrypt.HashPassword(u.Clave);
            return dal.Insertar(u) ? "OK" : "Error al guardar el usuario";
        }

        public string Actualizar(Usuario u)
        {
            if (u.IdUsuario <= 0) return "Usuario no válido";
            string? error = Validar(u, esNuevo: false);
            if (error != null) return error;
            if (!string.IsNullOrWhiteSpace(u.Clave) && !u.Clave.StartsWith("$2"))
                u.Clave = BCrypt.Net.BCrypt.HashPassword(u.Clave);
            return dal.Actualizar(u) ? "OK" : "Error al actualizar el usuario";
        }

        public string Eliminar(int idUsuario)
        {
            if (idUsuario <= 0) return "Usuario no válido";
            return dal.Eliminar(idUsuario) ? "OK" : "Error al eliminar el usuario";
        }

        private string? Validar(Usuario u, bool esNuevo)
        {
            if (string.IsNullOrWhiteSpace(u.NombreCompleto))
                return "El nombre completo es obligatorio";
            if (string.IsNullOrWhiteSpace(u.NombreUsuario))
                return "El nombre de usuario es obligatorio";
            if (string.IsNullOrWhiteSpace(u.Clave))
                return "La clave es obligatoria";
            if (string.IsNullOrWhiteSpace(u.Rol))
                u.Rol = "Vendedor";
            return null;
        }
    }
}
