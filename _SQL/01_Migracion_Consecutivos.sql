/* ============================================================================
   Migración: Agregar tabla Consecutivos para números de documento thread-safe
   ----------------------------------------------------------------------------
   Ejecutar este script si ya tenés la base de datos creada con el script
   original (00_CrearBaseDatos_Completo.sql) y querés actualizarla.
   ============================================================================ */

USE InsumosBarreraDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Consecutivos')
BEGIN
    CREATE TABLE Consecutivos (
        IdConsecutivo  INT          PRIMARY KEY IDENTITY(1,1),
        TipoDocumento  NVARCHAR(20) NOT NULL UNIQUE,
        Prefijo        NVARCHAR(10) NOT NULL,
        UltimoValor    INT          NOT NULL DEFAULT 0
    );

    -- Inicializar con valores basados en MAX(IdVenta) existente
    DECLARE @ultimoTicket INT, @ultimoFactura INT;
    SELECT @ultimoTicket = ISNULL(MAX(IdVenta), 0) FROM Ventas WHERE TipoDocumento = 'TICKET';
    SELECT @ultimoFactura = ISNULL(MAX(IdVenta), 0) FROM Ventas WHERE TipoDocumento = 'FACTURA';

    INSERT INTO Consecutivos (TipoDocumento, Prefijo, UltimoValor) VALUES
        ('TICKET',  (SELECT ISNULL(PrefijoTicket, 'T')  FROM Configuracion), @ultimoTicket),
        ('FACTURA', (SELECT ISNULL(PrefijoFactura, 'F') FROM Configuracion), @ultimoFactura);

    PRINT '✅ Tabla Consecutivos creada e inicializada.';
END
ELSE
BEGIN
    PRINT 'ℹ️  La tabla Consecutivos ya existe.';
END
GO
