# Guía de Inicialización - BobPartsStock

## Flujo de Inicio de la Aplicación

### 1. Program.Main()
```
Program.cs → Main()
	↓
	ApplicationStartup.Initialize()
	↓
	Application.Run(new MainForm())
```

### 2. ApplicationStartup.Initialize()
- Activa estilos visuales modernos
- Establece el idioma a Español (es-ES)
- Configura manejo global de excepciones
- Prepara la aplicación para ejecutarse

### 3. MainForm Constructor
```
MainForm()
	↓
	InitializeComponent()    (desde Designer)
	↓
	gestor = new GestorInventario()    (carga datos de ejemplo)
	↓
	this.Load += MainForm_Load    (registra evento)
```

### 4. MainForm.Load
Cuando se abre la ventana:
```
MainForm_Load()
	↓
	Configura tamaño y posición
	↓
	CrearMenu()    (construye menú dinámicamente)
	↓
	MostrarPanelBienvenida()    (muestra pantalla inicial)
```

### 5. CrearMenu()
Crea dinámicamente los menús:
- **Archivo** → Salir
- **Productos** → Ver Todos, Agregar, Buscar
- **Almacén** → Stock Total, Bajo Stock
- **Reportes** → Resumen, Valor Total, Por Categoría
- **Ayuda** → Acerca de

### 6. GestorInventario
Se inicializa con datos de ejemplo:
- Resistencia 1K
- Capacitor 10µF
- LED Rojo

## Estructura de Archivos

```
BobPartsStock/
├── Program.cs                    (Punto de entrada)
├── ApplicationStartup.cs         (Inicialización global)
├── MainForm.cs                   (Formulario principal)
├── MainForm.Designer.cs          (Designer de MainForm)
├── Form1.cs                      (Heredado - no se usa)
├── Form1.Designer.cs             (Designer heredado)
├── Models/
│   ├── Producto.cs              (Modelo de datos)
│   └── GestorInventario.cs       (Gestor de datos)
└── Views/
	├── ProductosForm.cs          (Gestión de productos)
	├── EditarProductoForm.cs     (Formulario de edición)
	├── BuscarProductoForm.cs     (Búsqueda)
	├── StockForm.cs              (Stock total)
	├── BajoStockForm.cs          (Bajo stock)
	├── ResumenForm.cs            (Resumen)
	└── ReporteCategoriaForm.cs   (Reporte por categoría)
```

## Cómo Ejecutar

1. Abre Visual Studio
2. Presiona **F5** o selecciona Debug → Start Debugging
3. La aplicación se abrirá con el menú completo
4. Explora los menús para ver las funcionalidades

## Manejo de Errores

La aplicación está configurada para capturar:
- Excepciones en el hilo UI
- Excepciones no controladas del dominio
- Ambas muestran diálogos informativos

## Próximas Mejoras

Para mejorar aún más la aplicación, considera:

1. **Base de Datos**: Agregar persistencia con SQL Server o SQLite
2. **Validaciones Mejoradas**: Validaciones más robustas
3. **Exportación**: Excel, PDF
4. **Gráficas**: Visualización de datos
5. **Historial**: Registro de cambios
