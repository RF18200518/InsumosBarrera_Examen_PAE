/* ============================================================================
   SISTEMA DE FACTURACIÓN - INSUMOS BARRERA
   Script COMPLETO de creación de base de datos
   C# .NET 10 | Windows Forms | ADO.NET | SQL Server
   ----------------------------------------------------------------------------
   Giro del negocio: Tienda de insumos para panadería y repostería.
   Ejecutar este script COMPLETO en SQL Server (SSMS) una sola vez.
   ============================================================================ */

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'InsumosBarreraDB')
BEGIN
    CREATE DATABASE InsumosBarreraDB;
END
GO

USE InsumosBarreraDB;
GO

/* ============================================================
   TABLAS DE CATÁLOGO
   ============================================================ */
CREATE TABLE Categorias (
    IdCategoria INT           PRIMARY KEY IDENTITY(1,1),
    Nombre      NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(255) NULL,
    Estado      BIT           NOT NULL DEFAULT 1
);
GO

CREATE TABLE Marcas (
    IdMarca INT           PRIMARY KEY IDENTITY(1,1),
    Nombre  NVARCHAR(100) NOT NULL,
    Estado  BIT           NOT NULL DEFAULT 1
);
GO

CREATE TABLE UnidadesMedida (
    IdUnidad    INT          PRIMARY KEY IDENTITY(1,1),
    Nombre      NVARCHAR(50) NOT NULL,
    Abreviatura NVARCHAR(10) NOT NULL,
    Estado      BIT          NOT NULL DEFAULT 1
);
GO

CREATE TABLE Usuarios (
    IdUsuario      INT           PRIMARY KEY IDENTITY(1,1),
    NombreCompleto NVARCHAR(150) NOT NULL,
    NombreUsuario  NVARCHAR(50)  NOT NULL UNIQUE,
    Clave          NVARCHAR(255) NOT NULL,
    Rol            NVARCHAR(50)  NOT NULL DEFAULT 'Vendedor',
    Estado         BIT           NOT NULL DEFAULT 1
);
GO

/* ============================================================
   PRODUCTOS (con Marca y Descripción)
   ============================================================ */
CREATE TABLE Productos (
    IdProducto      INT           PRIMARY KEY IDENTITY(1,1),
    Codigo          NVARCHAR(20)  NOT NULL UNIQUE,
    Nombre          NVARCHAR(150) NOT NULL,
    Descripcion     NVARCHAR(255) NULL,
    IdCategoria     INT           NOT NULL,
    IdMarca         INT           NULL,
    IdUnidad        INT           NOT NULL,
    PrecioUnitario  DECIMAL(18,2) NOT NULL,
    PrecioMayoreo   DECIMAL(18,2) NULL,
    StockDisponible DECIMAL(18,2) NOT NULL DEFAULT 0,
    StockMinimo     DECIMAL(18,2) NOT NULL DEFAULT 5,
    Estado          BIT           NOT NULL DEFAULT 1,

    CONSTRAINT FK_Productos_Categoria
        FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
    CONSTRAINT FK_Productos_Marca
        FOREIGN KEY (IdMarca) REFERENCES Marcas(IdMarca),
    CONSTRAINT FK_Productos_Unidad
        FOREIGN KEY (IdUnidad) REFERENCES UnidadesMedida(IdUnidad)
);
GO

/* ============================================================
   CLIENTES
   ============================================================ */
CREATE TABLE Clientes (
    IdCliente      INT           PRIMARY KEY IDENTITY(1,1),
    TipoCliente    NVARCHAR(20)  NOT NULL DEFAULT 'GENERAL',
    CedulaRUC      NVARCHAR(20)  NULL,
    NombreCompleto NVARCHAR(150) NOT NULL,
    Direccion      NVARCHAR(255) NULL,
    Telefono       NVARCHAR(20)  NULL,
    Correo         NVARCHAR(100) NULL,
    Estado         BIT           NOT NULL DEFAULT 1
);
GO

/* ============================================================
   MÉTODOS DE PAGO
   ============================================================ */
CREATE TABLE MetodosPago (
    IdMetodoPago INT          PRIMARY KEY IDENTITY(1,1),
    Nombre       NVARCHAR(50) NOT NULL,
    Estado       BIT          NOT NULL DEFAULT 1
);
GO

/* ============================================================
   VENTAS (cabecera)
   ============================================================ */
CREATE TABLE Ventas (
    IdVenta          INT           PRIMARY KEY IDENTITY(1,1),
    NumeroDocumento  NVARCHAR(20)  NOT NULL UNIQUE,
    TipoDocumento    NVARCHAR(20)  NOT NULL DEFAULT 'TICKET',
    FechaRegistro    DATETIME      NOT NULL DEFAULT GETDATE(),
    IdCliente        INT           NOT NULL,
    NombreCliente    NVARCHAR(150) NOT NULL,
    RUC_Cliente      NVARCHAR(20)  NULL,
    DireccionCliente NVARCHAR(255) NULL,
    IdMetodoPago     INT           NOT NULL,
    NumReferencia    NVARCHAR(100) NULL,
    SubtotalGeneral  DECIMAL(18,2) NOT NULL,
    PorcentajeIVA    DECIMAL(5,2)  NOT NULL DEFAULT 15.00,
    MontoIVA         DECIMAL(18,2) NOT NULL,
    TotalPagar       DECIMAL(18,2) NOT NULL,
    Observacion      NVARCHAR(255) NULL,
    Estado           NVARCHAR(20)  NOT NULL DEFAULT 'ACTIVA',
    IdUsuario        INT           NOT NULL,

    CONSTRAINT FK_Ventas_Cliente
        FOREIGN KEY (IdCliente)    REFERENCES Clientes(IdCliente),
    CONSTRAINT FK_Ventas_Metodo
        FOREIGN KEY (IdMetodoPago) REFERENCES MetodosPago(IdMetodoPago),
    CONSTRAINT FK_Ventas_Usuario
        FOREIGN KEY (IdUsuario)    REFERENCES Usuarios(IdUsuario)
);
GO

/* ============================================================
   DETALLE DE VENTAS
   ============================================================ */
CREATE TABLE DetalleVentas (
    IdDetalle      INT           PRIMARY KEY IDENTITY(1,1),
    IdVenta        INT           NOT NULL,
    IdProducto     INT           NOT NULL,
    NombreProducto NVARCHAR(150) NOT NULL,
    Cantidad       DECIMAL(18,2) NOT NULL,
    PrecioVenta    DECIMAL(18,2) NOT NULL,
    SubtotalLinea  DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_Detalle_Venta
        FOREIGN KEY (IdVenta)    REFERENCES Ventas(IdVenta),
    CONSTRAINT FK_Detalle_Producto
        FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);
GO

/* ============================================================
   CONFIGURACIÓN DEL SISTEMA
   ============================================================ */
CREATE TABLE Configuracion (
    IdConfiguracion  INT           PRIMARY KEY IDENTITY(1,1),
    NombreNegocio    NVARCHAR(150) NOT NULL,
    RUC              NVARCHAR(20)  NULL,
    Direccion        NVARCHAR(255) NULL,
    Telefono         NVARCHAR(20)  NULL,
    Correo           NVARCHAR(100) NULL,
    PorcentajeIVA    DECIMAL(5,2)  NOT NULL DEFAULT 15.00,
    PrefijoTicket    NVARCHAR(10)  NOT NULL DEFAULT 'T',
    PrefijoFactura   NVARCHAR(10)  NOT NULL DEFAULT 'F',
    MensajePie       NVARCHAR(255) NULL
);
GO

/* ============================================================
   CONSECUTIVOS (para números de documento thread-safe)
   ============================================================ */
CREATE TABLE Consecutivos (
    IdConsecutivo  INT          PRIMARY KEY IDENTITY(1,1),
    TipoDocumento  NVARCHAR(20) NOT NULL UNIQUE,
    Prefijo        NVARCHAR(10) NOT NULL,
    UltimoValor    INT          NOT NULL DEFAULT 0
);
GO

/* ============================================================================
   DATOS DE PRUEBA (SEED)
   ============================================================================ */

INSERT INTO Categorias (Nombre, Descripcion) VALUES
('Harinas',      'Harinas de trigo, maíz e integral'),
('Levaduras',    'Levaduras secas, frescas e instantáneas'),
('Lácteos',      'Leche, mantequilla, Queso Crema'),
('Azúcares',     'Azúcar blanca, morena, glass'),
('Coberturas',   'Chocolate, fondant y glaseados'),
('Colorantes',   'Colorantes en gel, polvo y líquido'),
('Saborizantes', 'Esencias y sabores naturales'),
('Utensilios',   'Moldes, espátulas, mangas, boquillas'),
('Empaques',     'Cajas, bolsas y papel para repostería'),
('Otros',        'Productos varios de panadería');
GO

INSERT INTO Marcas (Nombre) VALUES
('Genérica'),
('La Especial'),
('Doña Blanca'),
('Selecta'),
('Premium');
GO

INSERT INTO UnidadesMedida (Nombre, Abreviatura) VALUES
('Kilogramo', 'Kg'),
('Libra',     'Lb'),
('Litro',     'Lt'),
('Unidad',    'Un'),
('Saco',      'Sc'),
('Caja',      'Cj'),
('Paquete',   'Pq'),
('Botella',   'Bt');
GO

INSERT INTO MetodosPago (Nombre) VALUES
('Efectivo'),
('Transferencia'),
('Tarjeta');
GO

INSERT INTO Clientes (TipoCliente, NombreCompleto) VALUES
('GENERAL', 'Cliente General');
GO

INSERT INTO Clientes (TipoCliente, CedulaRUC, NombreCompleto, Direccion, Telefono) VALUES
('FACTURADO', '0801-1990-12345', 'Panadería El Buen Pan',    'Barrio La Paz, Calle 3', '9988-1122'),
('FACTURADO', '0801-1985-67890', 'Repostería Dulce Sueño',  'Col. Kennedy',           '8877-3344'),
('FACTURADO', '0501-1992-11111', 'Pastelería La Esperanza', 'Mercado Central L-14',   '7766-5566'),
('MAYORISTA', '0301-1988-22222', 'Distribuidora Pan Feliz', 'Zona Industrial',        '9911-7788'),
('MAYORISTA', '0401-1995-33333', 'Grupo Repostero S.A',     'Col. Palmira L-22',      '8800-4455');
GO

INSERT INTO Productos
(Codigo, Nombre, IdCategoria, IdMarca, IdUnidad, PrecioUnitario, PrecioMayoreo, StockDisponible, StockMinimo)
VALUES
('HARI001', 'Harina de Trigo Especial 50Lb',    1, 3, 5, 420.00, 390.00, 80,  10),
('HARI002', 'Harina Integral 25Lb',             1, 3, 5, 210.00, 190.00, 40,   5),
('LEVA001', 'Levadura Seca Instantánea 500g',   2, 2, 4,  55.00,  48.00, 120, 20),
('LACT001', 'Mantequilla Sin Sal 1Kg',          3, 4, 1, 140.00, 125.00, 60,  10),
('LACT002', 'Leche en Polvo 1Kg',               3, 4, 1,  95.00,  85.00, 50,  10),
('AZUC001', 'Azúcar Blanca Refinada 2Kg',       4, 3, 1,  80.00,  72.00, 100, 15),
('AZUC002', 'Azúcar Glass 1Kg',                 4, 3, 1,  65.00,  58.00, 70,  10),
('COBE001', 'Cobertura de Chocolate Negro 1Kg', 5, 5, 1, 195.00, 175.00,  4,   5),
('COBE002', 'Fondant Blanco 1Kg',               5, 5, 1, 175.00, 158.00, 30,   5),
('COLO001', 'Colorante en Gel Rojo 30g',        6, 1, 4,  35.00,  30.00, 200, 30),
('SABO001', 'Esencia de Vainilla 500ml',        7, 1, 3,  75.00,  68.00, 80,  10),
('UTEN001', 'Molde Redondo 26cm',               8, 1, 4,  90.00,  80.00,  3,   5),
('EMPA001', 'Caja para Torta N°10',             9, 1, 6,  25.00,  20.00, 150, 20);
GO

INSERT INTO Usuarios (NombreCompleto, NombreUsuario, Clave, Rol) VALUES
('Administrador General', 'admin',   '1234', 'Administrador'),
('Carlos Barrera',        'barrera', '1234', 'Vendedor');
GO

INSERT INTO Configuracion (NombreNegocio, RUC, Direccion, Telefono, Correo, PorcentajeIVA, MensajePie)
VALUES ('Insumos Barrera', '0801-1990-99999', 'Jinotepe, Nicaragua', '5635-8967',
        'insumosbarrera@gmail.com', 15.00, 'Gracias por su compra');
GO

PRINT '✅ Base de datos InsumosBarreraDB creada correctamente con datos de prueba.';
GO
