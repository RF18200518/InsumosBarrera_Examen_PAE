using InsumosBarrera.Datos;
using InsumosBarrera.Entidades;

namespace InsumosBarrera.Negocio
{
    public class ClienteBLL
    {
        private readonly ClienteDAL dal = new ClienteDAL();

        public List<Cliente> Listar() => dal.Listar();

        public List<Cliente> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return dal.Listar();
            return dal.Buscar(texto.Trim());
        }

        public string Guardar(Cliente c)
        {
            string? error = Validar(c);
            if (error != null) return error;
            return dal.Insertar(c) ? "OK" : "Error al guardar el cliente";
        }

        public string Actualizar(Cliente c)
        {
            if (c.IdCliente <= 0) return "Cliente no válido";
            string? error = Validar(c);
            if (error != null) return error;
            return dal.Actualizar(c) ? "OK" : "Error al actualizar el cliente";
        }

        public string Eliminar(int idCliente)
        {
            if (idCliente <= 0) return "Cliente no válido";
            return dal.Eliminar(idCliente) ? "OK" : "Error al eliminar el cliente";
        }

        private string? Validar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.NombreCompleto))
                return "El nombre del cliente es obligatorio";

            if (string.IsNullOrWhiteSpace(c.TipoCliente))
                c.TipoCliente = "GENERAL";

            // Para clientes facturados/mayoristas se recomienda RUC
            if ((c.TipoCliente == "FACTURADO" || c.TipoCliente == "MAYORISTA")
                && string.IsNullOrWhiteSpace(c.CedulaRUC))
                return "Para clientes facturados o mayoristas la Cédula/RUC es obligatoria";

            if (!string.IsNullOrWhiteSpace(c.Correo) && !c.Correo.Contains('@'))
                return "El correo no tiene un formato válido";

            return null;
        }
    }
}
