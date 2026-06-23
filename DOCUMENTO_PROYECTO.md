# Documento del Proyecto — Sistema de Facturación "Insumos Barrera"

**Asignatura:** Programación de Aplicaciones de Escritorio
**Tecnología:** C# con .NET 10 — Windows Forms + ADO.NET — SQL Server
**Estudiante:** Carlos Barrera

---

## 1. Giro del negocio

**Insumos Barrera** es una **tienda de insumos para panadería y repostería**, ubicada en
Jinotepe, Nicaragua. Vende harinas, levaduras, lácteos, azúcares, coberturas, colorantes,
saborizantes, utensilios y empaques, tanto al detalle como a clientes mayoristas
(panaderías y reposterías).

**Justificación:** Este giro maneja un inventario amplio con control de stock, precios
diferenciados (unitario y mayoreo), distintos tipos de cliente (general, facturado,
mayorista) y necesita emitir tickets y facturas con IVA — un escenario ideal para un
sistema de facturación completo.

---

## 2. Descripción del sistema

Sistema de escritorio que permite:

- **Autenticación** de usuarios con roles (Administrador / Vendedor).
- **Dashboard** con indicadores del día (ventas, recaudado, stock bajo, facturas).
- **CRUD de Productos** (inventario) con categoría, marca, unidad, precios y stock.
- **CRUD de Clientes** con tipos y datos fiscales.
- **Facturación** (POS): selección de cliente, agregado de productos, cálculo
  automático de subtotal, IVA (15%) y total, validación de stock, registro de la
  venta y descuento automático de inventario, con comprobante imprimible.
- **Historial de ventas** con filtros por fecha/cliente, ver detalle y anular.
- **Reportes**: total vendido por rango de fechas y producto más vendido.
- **Configuración** del negocio y gestión de usuarios.

---

## 3. Arquitectura en capas

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| Presentación (UI) | `InsumosBarrera.Presentacion` | Formularios y UserControls. Sin SQL ni reglas de negocio. |
| Negocio (BLL) | `InsumosBarrera.Negocio` | Validaciones, cálculo de IVA, verificación de stock. |
| Datos (DAL) | `InsumosBarrera.Datos` | ADO.NET puro: `SqlConnection`, `SqlCommand`, `SqlDataReader`. |
| Entidades | `InsumosBarrera.Entidades` | Clases POCO (modelos). |

---

## 4. Diagrama de la base de datos (relaciones)

```
Categorias 1───∞ Productos ∞───1 UnidadesMedida
Marcas     1───∞ Productos
Clientes   1───∞ Ventas
Usuarios   1───∞ Ventas
MetodosPago 1──∞ Ventas
Ventas     1───∞ DetalleVentas ∞───1 Productos
Configuracion (tabla única de parámetros)
```

**Tablas:** Categorias, Marcas, UnidadesMedida, Usuarios, Productos, Clientes,
MetodosPago, Ventas, DetalleVentas, Configuracion.

El script completo está en `_SQL/00_CrearBaseDatos_Completo.sql`.
