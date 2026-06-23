# 📦 Insumos Barrera — Sistema de Facturación

Proyecto en **C# / Windows Forms (.NET 10)** con arquitectura en **4 capas**
(Presentación, Negocio, Datos, Entidades), **ADO.NET** y **SQL Server**.
Controles visuales con **Guna.UI2.WinForms**.

> ✅ Compila sin errores ni warnings. Cumple los requisitos de la evaluación
> (CRUD Productos, CRUD Clientes, Facturación con IVA y descuento de stock,
> Historial con filtros, Reportes, separación estricta de capas).

---

## ▶️ PASOS PARA EJECUTAR

### PASO 1 — Crear la base de datos
1. Abre **SQL Server Management Studio (SSMS)**.
2. Abre el archivo **`_SQL/00_CrearBaseDatos_Completo.sql`**.
3. Ejecútalo (**F5**). Crea la BD `InsumosBarreraDB`, todas las tablas y datos de prueba.

### PASO 2 — Configurar la conexión
Abre `InsumosBarrera.Datos/ConexionDB.cs` y ajusta el **Server** a tu instancia:
```csharp
"Server=TU-PC\\SQLEXPRESS;Database=InsumosBarreraDB;Integrated Security=True;TrustServerCertificate=True;"
```

### PASO 3 — Abrir y ejecutar
1. Abre `InsumosBarrera.slnx` en **Visual Studio 2022/2025**.
2. Acepta restaurar los paquetes NuGet (`Guna.UI2.WinForms`, `Microsoft.Data.SqlClient`).
3. Proyecto de inicio: **InsumosBarrera.Presentacion** → **F5**.

**Usuarios de prueba:**
- `admin` / `1234` → Administrador (ve todo)
- `barrera` / `1234` → Vendedor (sin Configuración ni Reportes)

---

## 🎨 Pantallas (diseño)
- **Login** con panel dividido (navy + formulario, ojo de contraseña, recordarme).
- **Dashboard** con 4 tarjetas de colores + tabla de ventas recientes.
- **Facturación** con toggle TICKET / FACTURA COMERCIAL, 3 columnas
  (Datos del Cliente / Agregar Productos / Resumen) y detalle de factura.
- **Productos** con toolbar (búsqueda + filtros Categoría/Estado) y fila de stats.

---

## 🧱 Estructura

```
InsumosBarrera/
├── InsumosBarrera.slnx
├── LEEME.md
├── DOCUMENTO_PROYECTO.md      ← documento de 1 página (giro + diagrama BD)
├── _SQL/
│   └── 00_CrearBaseDatos_Completo.sql
├── InsumosBarrera.Entidades/
├── InsumosBarrera.Datos/      (ConexionDB + *DAL con ADO.NET)
├── InsumosBarrera.Negocio/    (*BLL)
└── InsumosBarrera.Presentacion/ (FormLogin, FormMenuPrincipal, UC* y Form*)
```

---

## 🔎 Notas
- Las contraseñas se guardan en texto plano (igual que el diseño base). Si lo necesitas
  para producción, se puede agregar hashing (BCrypt).
- El número de documento es correlativo con prefijo (T para ticket, F para factura),
  configurable desde el módulo de Configuración.
- Solo el Administrador puede anular ventas (devuelve stock automáticamente).
