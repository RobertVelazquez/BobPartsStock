# Guía Rápida de Uso - BobPartsStock

## 🚀 Inicio Rápido

### 1. Abrir la Aplicación
- Presiona **F5** en Visual Studio o 
- Haz clic en el botón **Start** (play)
- Espera a que cargue el formulario principal

### 2. Pantalla Principal
Verás la bienvenida con un menú en la parte superior con opciones:
- **Archivo** - Para salir
- **Productos** - Gestionar productos
- **Almacén** - Ver stock
- **Reportes** - Análisis
- **Ayuda** - Información

---

## 📦 Trabajar con Productos

### Ver Todos los Productos
```
Productos → Ver Todos
```
- Se muestra tabla con todos los productos
- Columnas: ID, Código, Nombre, Categoría, Cantidad, Precio

### Agregar Nuevo Producto
```
Productos → Agregar Nuevo
```
- Completa los campos:
  - **Nombre** (requerido)
  - **Código** (requerido)
  - **Descripción**
  - **Precio** (número decimal)
  - **Cantidad** (número entero)
  - **Categoría** (seleccionar de lista)
- Click en **Guardar**

### Editar Producto
```
Productos → Ver Todos
Selecciona un producto
Click en botón "Editar"
```

### Eliminar Producto
```
Productos → Ver Todos
Selecciona un producto
Click en "Eliminar"
Confirma en el diálogo
```

### Buscar Producto
```
Productos → Buscar
Escribe el nombre (o parte del nombre)
Click en "Buscar"
```

---

## 📊 Gestionar Almacén

### Ver Stock Total
```
Almacén → Stock Total
```
Muestra:
- Total de productos (tipos)
- Cantidad total en stock
- Valor total del inventario

### Ver Productos con Bajo Stock
```
Almacén → Productos Bajo Stock
```
- Por defecto, muestra productos con cantidad < 50
- Ajusta el número en el campo para cambiar el límite
- Click en "Actualizar"

---

## 📈 Reportes

### Resumen de Inventario
```
Reportes → Resumen de Inventario
```
Muestra estadísticas:
- Total de tipos de productos
- Cantidad total en unidades
- Valor total
- Desglose por categoría

### Valor Total del Inventario
```
Reportes → Valor Total
```
Muestra un diálogo con el valor total calculado

### Reporte por Categoría
```
Reportes → Por Categoría
Selecciona categoría
Click en "Filtrar"
```
Lista todos los productos de esa categoría

---

## 💡 Consejos

### Categorías Disponibles
- Componentes Pasivos
- Semiconductores
- Conectores
- Herramientas
- Otros

### Búsquedas
- Las búsquedas son sin distinción de mayúsculas/minúsculas
- Busca por nombre completo o parcial

### Validaciones
- Los campos requeridos deben estar rellenados
- El precio debe ser un número decimal (Ej: 10.50)
- La cantidad debe ser un número entero (Ej: 100)

### Datos de Prueba
La aplicación inicia con 3 productos:
1. **Resistencia 1K** (RES001) - 150 unidades
2. **Capacitor 10µF** (CAP001) - 200 unidades
3. **LED Rojo** (LED001) - 500 unidades

Puedes agregar, editar o eliminar cualquiera de ellos.

---

## ⌨️ Atajos de Teclado (Menú)

- **Alt + A** - Archivo
- **Alt + P** - Productos
- **Alt + L** - Almacén
- **Alt + R** - Reportes
- **Alt + Y** - Ayuda

---

## ❌ Solución de Problemas

### "La aplicación no abre"
- Verifica que Visual Studio está ejecutando el proyecto correctamente
- Compila nuevamente (Build → Build Solution)

### "Los datos no persisten"
- La aplicación guarda datos en memoria durante la sesión
- Al cerrar, los datos se pierden
- Para persistencia, necesitas agregar base de datos

### "Error al guardar producto"
- Verifica que todos los campos requeridos estén completos
- Verifica que los números sean válidos

---

## 🔧 Próximas Funcionalidades

Planificado para futuras versiones:
- Base de datos SQL
- Exportación a Excel/PDF
- Historial de cambios
- Sistema de usuarios
- Gráficas estadísticas
