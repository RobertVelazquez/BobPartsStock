# 🔧 Información Técnica - BobPartsStock

## Arquitectura General

### Patrón de Diseño
- **Patrón Principal**: MVC (Model-View-Controller)
- **Acceso a Datos**: In-Memory (listo para extensión a BD)
- **UI Pattern**: Observer (eventos de Windows Forms)

### Capas de la Aplicación

```
┌─────────────────────────────────┐
│     Presentación (Views)         │
│  - Formularios Windows Forms     │
│  - Menú principal               │
│  - Diálogos modales             │
└────────────┬────────────────────┘
			 │
┌────────────▼────────────────────┐
│  Lógica de Negocio (Models)     │
│  - GestorInventario             │
│  - Validaciones                 │
│  - Cálculos                     │
└────────────┬────────────────────┘
			 │
┌────────────▼────────────────────┐
│   Almacenamiento de Datos       │
│  - En memoria (actualmente)     │
│  - Preparado para BD            │
└─────────────────────────────────┘
```

---

## Stack Tecnológico

| Componente | Versión | Propósito |
|-----------|---------|----------|
| .NET Framework | 4.7.2 | Runtime |
| C# | 7.0+ | Lenguaje |
| Windows Forms | 4.7.2 | Framework UI |
| Visual Studio | 2026 | IDE |
| IEnumerable/LINQ | - | Queries |
| DateTime | - | Gestión de fechas |

---

## Componentes Principales

### 1. Punto de Entrada (Program.cs)
```csharp
[STAThread]  // Single Threaded Apartment
static void Main()
{
	ApplicationStartup.Initialize();
	Application.Run(new MainForm());
}
```
- Inicializa la aplicación
- Carga el formulario principal
- STAThread: Necesario para COM

### 2. Inicialización (ApplicationStartup.cs)
```csharp
- EnableVisualStyles() → Estilos modernos
- SetCompatibleTextRenderingDefault() → Rendering consistente
- Manejo global de excepciones
- Configuración de idioma (es-ES)
```

### 3. Modelo de Datos (Producto.cs)
```csharp
public class Producto
{
	public int Id { get; set; }              // Identificador único
	public string Nombre { get; set; }       // Nombre del producto
	public string Codigo { get; set; }       // Código único
	public string Descripcion { get; set; }  // Descripción
	public decimal Precio { get; set; }      // Precio unitario
	public int Cantidad { get; set; }        // Cantidad en stock
	public string Categoria { get; set; }    // Categoría
	public DateTime FechaCreacion { get; set; } // Fecha de creación
}
```

### 4. Gestor de Inventario (GestorInventario.cs)
```
Operaciones CRUD:
- AgregarProducto()
- ObtenerTodos()
- ObtenerPorId()
- ActualizarProducto()
- EliminarProducto()

Búsquedas:
- BuscarPorNombre()
- BuscarPorCategoria()

Análisis:
- ObtenerValorTotalInventario()
- ObtenerCantidadTotalProductos()
- ObtenerCategorias()
```

### 5. Formularios (Views)

#### MainForm
- Contenedor principal
- Menú dinámico generado en tiempo de ejecución
- Panel de bienvenida
- Inyector de formularios secundarios

#### ProductosForm
- DataGridView con lista de productos
- Botones: Editar, Eliminar, Agregar
- Binding automático de datos

#### EditarProductoForm
- Formulario modal
- Validación de campos
- Nuevo o edición existente
- ComboBox para categorías

#### Otros Formularios
- BuscarProductoForm: Campo de texto + búsqueda
- StockForm: Resumen con estadísticas
- BajoStockForm: NumericUpDown para configurar límite
- ResumenForm: Solo lectura con Labels
- ReporteCategoriaForm: ComboBox de categorías

---

## Flujo de Datos

### Crear Producto
```
Usuario → MainForm → AbreditarProductoForm
		 ↓
	 Completa datos
		 ↓
	 Valida (ValidarFormulario)
		 ↓
	 gestor.AgregarProducto()
		 ↓
	 Se agrega a lista en memoria
		 ↓
	 Mensaje de éxito
		 ↓
	 Actualiza ProductosForm
```

### Buscar Producto
```
Usuario → MainForm → BuscarProductoForm
		 ↓
	 Escribe término
		 ↓
	 Click Buscar
		 ↓
	 gestor.BuscarPorNombre()
		 ↓
	 LINQ: IndexOf + Where
		 ↓
	 DataGridView muestra resultados
```

### Ver Stock
```
Usuario → MainForm → StockForm
		 ↓
	 Load del formulario
		 ↓
	 gestor.ObtenerTodos()
		 ↓
	 gestor.ObtenerCantidadTotalProductos()
		 ↓
	 gestor.ObtenerValorTotalInventario()
		 ↓
	 Muestra labels con valores
```

---

## Validaciones Implementadas

### En EditarProductoForm
```csharp
private bool ValidarFormulario(...)
{
	// Nombre requerido
	if (string.IsNullOrWhiteSpace(txtNombre.Text))
		return false;

	// Precio debe ser decimal válido
	if (!decimal.TryParse(txtPrecio.Text, out _))
		return false;

	// Cantidad debe ser int válido
	if (!int.TryParse(txtCantidad.Text, out _))
		return false;

	return true;
}
```

### En GestorInventario
```csharp
// Previene IDs duplicados
if (producto.Id == 0)
	producto.Id = proximoId++;

// Búsqueda case-insensitive
IndexOf(nombre, StringComparison.OrdinalIgnoreCase)
```

---

## Manejo de Errores

### Global (ApplicationStartup.cs)
```csharp
Application.ThreadException += handler;
AppDomain.CurrentDomain.UnhandledException += handler;
```
Captura cualquier excepción no manejada

### Local (Formularios)
```csharp
try
{
	// Operación
}
catch (Exception ex)
{
	MessageBox.Show(ex.Message, "Error", 
		MessageBoxButtons.OK, MessageBoxIcon.Error);
}
```

---

## Patrones LINQ Usados

### Where + FirstOrDefault
```csharp
var producto = productos.FirstOrDefault(p => p.Id == id);
```

### Select + Distinct
```csharp
var categorias = productos.Select(p => p.Categoria).Distinct().ToList();
```

### Where + Sum
```csharp
decimal total = productos.Sum(p => p.Precio * p.Cantidad);
```

### Where + FindAll
```csharp
var bajoStock = productos.FindAll(p => p.Cantidad < limite);
```

---

## Optimizaciones Futuras

### Performance
- [ ] Índices en búsquedas
- [ ] Caché de categorías
- [ ] Lazy loading
- [ ] Paginación en listas grandes

### Escalabilidad
- [ ] Migrar a Entity Framework
- [ ] Conexión a base de datos
- [ ] API REST
- [ ] Sincronización multi-usuario

### Mantenimiento
- [ ] Logging estructurado
- [ ] Unit tests
- [ ] Integration tests
- [ ] Documentación XML

---

## Extensiones Planeadas

### Corto Plazo
1. Base de datos SQLite
2. Persistencia en archivos JSON
3. Exportación a CSV/Excel
4. Búsqueda avanzada con filtros

### Mediano Plazo
1. Sistema de usuarios
2. Historial de cambios (auditoría)
3. Gráficas de inventario
4. Reportes PDF

### Largo Plazo
1. API REST
2. Web app (ASP.NET)
3. Mobile app
4. Cloud sync

---

## Notas de Configuración

### App.config
```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
	<startup> 
		<supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.7.2" />
	</startup>
</configuration>
```

### Properties (AssemblyInfo.cs)
```csharp
[assembly: AssemblyTitle("BobPartsStock")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
```

---

## Guía de Contribución

### Para agregar una nueva funcionalidad:

1. **Crear el modelo** (Models/)
   ```csharp
   public class NuevaEntidad { }
   ```

2. **Agregar lógica** (GestorInventario)
   ```csharp
   public void NuevaOperacion() { }
   ```

3. **Crear formulario** (Views/)
   ```csharp
   public class NuevaForm : Form { }
   ```

4. **Conectar en MainForm**
   ```csharp
   menuNuevo.DropDownItems.Add("Opción", 
	   null, (s, e) => AbrirFormulario(new NuevaForm(gestor)));
   ```

5. **Documentar cambios**
   - Actualizar README.md
   - Agregar ejemplos
   - Documentar nuevos métodos

---

## Debugging

### Para depurar la aplicación:

1. Presiona **F5** o **Ctrl+F5**
2. Visual Studio abrirá la aplicación
3. Usa **Breakpoints** (click en margen izquierdo)
4. Presiona **F10** para avanzar línea a línea
5. Usa **Watch window** para ver valores
6. Presiona **F5** para continuar

### Lugares comunes para depurar:
- Constructor de MainForm
- Método CrearMenu()
- Validación de formularios
- Operaciones del gestor

---

## Testing Manual

### Casos de Prueba Básicos:

1. **Iniciar aplicación**
   - Verifica que se abra sin errores
   - Verifica que se muestre bienvenida

2. **CRUD de productos**
   - Crear → Verifica que aparezca en lista
   - Leer → Verifica que se muestre correctamente
   - Actualizar → Verifica que se guarde
   - Eliminar → Verifica que se quite

3. **Búsquedas**
   - Búsqueda exacta
   - Búsqueda parcial
   - Búsqueda sin resultados
   - Búsqueda case-insensitive

4. **Reportes**
   - Valores calculados correctamente
   - Categorías listadas
   - Estadísticas precisas

5. **Validaciones**
   - Campo vacío
   - Tipo incorrecto
   - Confirmación de eliminación

---

**Última actualización**: Diciembre 2024
**Versión técnica**: 1.0
**Soporte**: .NET Framework 4.7.2
