using InsumosBarrera.Entidades;
using Microsoft.Data.SqlClient;
using System.Data;

namespace InsumosBarrera.Datos
{
    public class VentaDAL
    {
        private readonly ConsecutivoDAL _consecutivoDAL = new ConsecutivoDAL();

        // REGISTRAR VENTA COMPLETA (cabecera + detalle + descontar stock) en una transacción
        // Devuelve el IdVenta generado, o 0 si falla.
        public int RegistrarVenta(Venta venta)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        // 1) Generar número de documento correlativo (atómico, thread-safe)
                        string prefijoTicket, prefijoFactura;
                        ObtenerPrefijos(con, tran, out prefijoTicket, out prefijoFactura);

                        string prefijo = venta.TipoDocumento.Equals("FACTURA", StringComparison.OrdinalIgnoreCase)
                            ? prefijoFactura : prefijoTicket;

                        int consecutivo = _consecutivoDAL.ObtenerSiguiente(
                            con, tran, venta.TipoDocumento.ToUpper(), prefijo);
                        venta.NumeroDocumento = $"{prefijo}{consecutivo:D8}";

                        // 2) Insertar cabecera
                        string queryVenta = @"
                            INSERT INTO Ventas
                            (NumeroDocumento, TipoDocumento, FechaRegistro, IdCliente, NombreCliente,
                             RUC_Cliente, DireccionCliente, IdMetodoPago, NumReferencia,
                             SubtotalGeneral, PorcentajeIVA, MontoIVA, TotalPagar, Observacion, Estado, IdUsuario)
                            VALUES
                            (@NumeroDocumento, @TipoDocumento, GETDATE(), @IdCliente, @NombreCliente,
                             @RUC_Cliente, @DireccionCliente, @IdMetodoPago, @NumReferencia,
                             @SubtotalGeneral, @PorcentajeIVA, @MontoIVA, @TotalPagar, @Observacion, @Estado, @IdUsuario);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        SqlCommand cmdVenta = new SqlCommand(queryVenta, con, tran);
                        cmdVenta.Parameters.AddWithValue("@NumeroDocumento", venta.NumeroDocumento);
                        cmdVenta.Parameters.AddWithValue("@TipoDocumento", venta.TipoDocumento);
                        cmdVenta.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
                        cmdVenta.Parameters.AddWithValue("@NombreCliente", venta.NombreCliente);
                        cmdVenta.Parameters.AddWithValue("@RUC_Cliente", (object?)NullSiVacio(venta.RUC_Cliente) ?? DBNull.Value);
                        cmdVenta.Parameters.AddWithValue("@DireccionCliente", (object?)NullSiVacio(venta.DireccionCliente) ?? DBNull.Value);
                        cmdVenta.Parameters.AddWithValue("@IdMetodoPago", venta.IdMetodoPago);
                        cmdVenta.Parameters.AddWithValue("@NumReferencia", (object?)NullSiVacio(venta.NumReferencia) ?? DBNull.Value);
                        cmdVenta.Parameters.AddWithValue("@SubtotalGeneral", venta.SubtotalGeneral);
                        cmdVenta.Parameters.AddWithValue("@PorcentajeIVA", venta.PorcentajeIVA);
                        cmdVenta.Parameters.AddWithValue("@MontoIVA", venta.MontoIVA);
                        cmdVenta.Parameters.AddWithValue("@TotalPagar", venta.TotalPagar);
                        cmdVenta.Parameters.AddWithValue("@Observacion", (object?)NullSiVacio(venta.Observacion) ?? DBNull.Value);
                        cmdVenta.Parameters.AddWithValue("@Estado", venta.Estado);
                        cmdVenta.Parameters.AddWithValue("@IdUsuario", venta.IdUsuario);

                        int idVenta = Convert.ToInt32(cmdVenta.ExecuteScalar());

                        // 3) Insertar detalles + descontar stock
                        foreach (var d in venta.Detalles)
                        {
                            string queryDet = @"
                                INSERT INTO DetalleVentas
                                (IdVenta, IdProducto, NombreProducto, Cantidad, PrecioVenta, SubtotalLinea)
                                VALUES (@IdVenta, @IdProducto, @NombreProducto, @Cantidad, @PrecioVenta, @SubtotalLinea)";

                            SqlCommand cmdDet = new SqlCommand(queryDet, con, tran);
                            cmdDet.Parameters.AddWithValue("@IdVenta", idVenta);
                            cmdDet.Parameters.AddWithValue("@IdProducto", d.IdProducto);
                            cmdDet.Parameters.AddWithValue("@NombreProducto", d.NombreProducto);
                            cmdDet.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                            cmdDet.Parameters.AddWithValue("@PrecioVenta", d.PrecioVenta);
                            cmdDet.Parameters.AddWithValue("@SubtotalLinea", d.SubtotalLinea);
                            cmdDet.ExecuteNonQuery();

                            // Descontar stock
                            string queryStock = @"UPDATE Productos
                                                  SET StockDisponible = StockDisponible - @Cantidad
                                                  WHERE IdProducto = @IdProducto";
                            SqlCommand cmdStock = new SqlCommand(queryStock, con, tran);
                            cmdStock.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                            cmdStock.Parameters.AddWithValue("@IdProducto", d.IdProducto);
                            cmdStock.ExecuteNonQuery();
                        }

                        tran.Commit();
                        venta.IdVenta = idVenta;
                        return idVenta;
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("VentaDAL.RegistrarVenta", ex);
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        private void ObtenerPrefijos(SqlConnection con, SqlTransaction tran, out string prefijoTicket, out string prefijoFactura)
        {
            string query = "SELECT TOP 1 PrefijoTicket, PrefijoFactura FROM Configuracion ORDER BY IdConfiguracion";
            SqlCommand cmd = new SqlCommand(query, con, tran);
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    prefijoTicket = dr["PrefijoTicket"]?.ToString() ?? "T";
                    prefijoFactura = dr["PrefijoFactura"]?.ToString() ?? "F";
                }
                else
                {
                    prefijoTicket = "T";
                    prefijoFactura = "F";
                }
            }
        }

        private static string? NullSiVacio(string valor) => string.IsNullOrWhiteSpace(valor) ? null : valor;

        // LISTAR VENTAS (con filtro de fechas opcional) - para Historial
        public List<Venta> Listar(DateTime? desde = null, DateTime? hasta = null, string? texto = null)
        {
            List<Venta> lista = new List<Venta>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    SELECT v.IdVenta, v.NumeroDocumento, v.TipoDocumento, v.FechaRegistro,
                           v.IdCliente, v.NombreCliente, ISNULL(v.RUC_Cliente,'') AS RUC_Cliente,
                           ISNULL(v.DireccionCliente,'') AS DireccionCliente,
                           v.IdMetodoPago, mp.Nombre AS MetodoPago, ISNULL(v.NumReferencia,'') AS NumReferencia,
                           v.SubtotalGeneral, v.PorcentajeIVA, v.MontoIVA, v.TotalPagar,
                           ISNULL(v.Observacion,'') AS Observacion, v.Estado,
                           v.IdUsuario, us.NombreCompleto AS NombreUsuario
                    FROM Ventas v
                    INNER JOIN MetodosPago mp ON v.IdMetodoPago = mp.IdMetodoPago
                    INNER JOIN Usuarios us ON v.IdUsuario = us.IdUsuario
                    WHERE 1 = 1";

                if (desde.HasValue) query += " AND v.FechaRegistro >= @Desde";
                if (hasta.HasValue) query += " AND v.FechaRegistro < @Hasta";
                if (!string.IsNullOrWhiteSpace(texto))
                    query += " AND (v.NumeroDocumento LIKE @Texto OR v.NombreCliente LIKE @Texto)";

                query += " ORDER BY v.FechaRegistro DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                if (desde.HasValue) cmd.Parameters.AddWithValue("@Desde", desde.Value.Date);
                if (hasta.HasValue) cmd.Parameters.AddWithValue("@Hasta", hasta.Value.Date.AddDays(1));
                if (!string.IsNullOrWhiteSpace(texto)) cmd.Parameters.AddWithValue("@Texto", "%" + texto + "%");

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Venta
                        {
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            NumeroDocumento = dr["NumeroDocumento"].ToString()!,
                            TipoDocumento = dr["TipoDocumento"].ToString()!,
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            NombreCliente = dr["NombreCliente"].ToString()!,
                            RUC_Cliente = dr["RUC_Cliente"].ToString()!,
                            DireccionCliente = dr["DireccionCliente"].ToString()!,
                            IdMetodoPago = Convert.ToInt32(dr["IdMetodoPago"]),
                            MetodoPago = dr["MetodoPago"].ToString()!,
                            NumReferencia = dr["NumReferencia"].ToString()!,
                            SubtotalGeneral = Convert.ToDecimal(dr["SubtotalGeneral"]),
                            PorcentajeIVA = Convert.ToDecimal(dr["PorcentajeIVA"]),
                            MontoIVA = Convert.ToDecimal(dr["MontoIVA"]),
                            TotalPagar = Convert.ToDecimal(dr["TotalPagar"]),
                            Observacion = dr["Observacion"].ToString()!,
                            Estado = dr["Estado"].ToString()!,
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NombreUsuario = dr["NombreUsuario"].ToString()!
                        });
                    }
                }
            }
            return lista;
        }

        // OBTENER DETALLES DE UNA VENTA
        public List<DetalleVenta> ObtenerDetalles(int idVenta)
        {
            List<DetalleVenta> lista = new List<DetalleVenta>();

            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT IdDetalle, IdVenta, IdProducto, NombreProducto,
                                        Cantidad, PrecioVenta, SubtotalLinea
                                 FROM DetalleVentas WHERE IdVenta = @IdVenta";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DetalleVenta
                        {
                            IdDetalle = Convert.ToInt32(dr["IdDetalle"]),
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            NombreProducto = dr["NombreProducto"].ToString()!,
                            Cantidad = Convert.ToDecimal(dr["Cantidad"]),
                            PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]),
                            SubtotalLinea = Convert.ToDecimal(dr["SubtotalLinea"])
                        });
                    }
                }
            }
            return lista;
        }

        // ANULAR VENTA (estado ANULADA + devolver stock)
        public bool Anular(int idVenta)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                con.Open();
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        // Verificar que esté activa
                        SqlCommand cmdCheck = new SqlCommand(
                            "SELECT Estado FROM Ventas WHERE IdVenta = @IdVenta", con, tran);
                        cmdCheck.Parameters.AddWithValue("@IdVenta", idVenta);
                        object? estado = cmdCheck.ExecuteScalar();
                        if (estado == null || estado.ToString() == "ANULADA")
                        {
                            tran.Rollback();
                            return false;
                        }

                        // Devolver stock
                        string queryRestaurar = @"
                            UPDATE p SET p.StockDisponible = p.StockDisponible + d.Cantidad
                            FROM Productos p
                            INNER JOIN DetalleVentas d ON p.IdProducto = d.IdProducto
                            WHERE d.IdVenta = @IdVenta";
                        SqlCommand cmdRest = new SqlCommand(queryRestaurar, con, tran);
                        cmdRest.Parameters.AddWithValue("@IdVenta", idVenta);
                        cmdRest.ExecuteNonQuery();

                        // Marcar como anulada
                        SqlCommand cmdAnular = new SqlCommand(
                            "UPDATE Ventas SET Estado = 'ANULADA' WHERE IdVenta = @IdVenta", con, tran);
                        cmdAnular.Parameters.AddWithValue("@IdVenta", idVenta);
                        cmdAnular.ExecuteNonQuery();

                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Logger.Error("VentaDAL.Anular", ex);
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // ====== MÉTODOS PARA DASHBOARD / REPORTES ======

        // Resumen de un día: cantidad de ventas y total recaudado (solo ACTIVAS)
        public (int cantidad, decimal total) ResumenDelDia(DateTime fecha)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT COUNT(*) AS Cantidad, ISNULL(SUM(TotalPagar),0) AS Total
                                 FROM Ventas
                                 WHERE Estado = 'ACTIVA'
                                   AND FechaRegistro >= @Fecha AND FechaRegistro < @FechaFin";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                cmd.Parameters.AddWithValue("@FechaFin", fecha.Date.AddDays(1));
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        return (Convert.ToInt32(dr["Cantidad"]), Convert.ToDecimal(dr["Total"]));
                }
            }
            return (0, 0m);
        }

        // Contar facturas (TipoDocumento = FACTURA) en un día
        public int ContarFacturasDelDia(DateTime fecha)
        {
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"SELECT COUNT(*) FROM Ventas
                                 WHERE Estado = 'ACTIVA' AND TipoDocumento = 'FACTURA'
                                   AND FechaRegistro >= @Fecha AND FechaRegistro < @FechaFin";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                cmd.Parameters.AddWithValue("@FechaFin", fecha.Date.AddDays(1));
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Reporte: productos más vendidos en un rango
        public DataTable ProductosMasVendidos(DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    SELECT d.NombreProducto AS Producto,
                           SUM(d.Cantidad) AS CantidadVendida,
                           SUM(d.SubtotalLinea) AS TotalVendido
                    FROM DetalleVentas d
                    INNER JOIN Ventas v ON d.IdVenta = v.IdVenta
                    WHERE v.Estado = 'ACTIVA'
                      AND v.FechaRegistro >= @Desde AND v.FechaRegistro < @Hasta
                    GROUP BY d.NombreProducto
                    ORDER BY CantidadVendida DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@Desde", desde.Date);
                da.SelectCommand.Parameters.AddWithValue("@Hasta", hasta.Date.AddDays(1));
                da.Fill(dt);
            }
            return dt;
        }

        // Reporte: ventas agrupadas por día en un rango
        public DataTable VentasPorDia(DateTime desde, DateTime hasta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = ConexionDB.ObtenerConexion())
            {
                string query = @"
                    SELECT CAST(v.FechaRegistro AS DATE) AS Fecha,
                           COUNT(*) AS NumVentas,
                           ISNULL(SUM(v.TotalPagar),0) AS Total
                    FROM Ventas v
                    WHERE v.Estado = 'ACTIVA'
                      AND v.FechaRegistro >= @Desde AND v.FechaRegistro < @Hasta
                    GROUP BY CAST(v.FechaRegistro AS DATE)
                    ORDER BY Fecha DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@Desde", desde.Date);
                da.SelectCommand.Parameters.AddWithValue("@Hasta", hasta.Date.AddDays(1));
                da.Fill(dt);
            }
            return dt;
        }
    }
}
