# 🎬 Tutorial de Uso - BobPartsStock

## Video Tutorial en Texto - Paso a Paso

### Parte 1: Iniciar la Aplicación (2 min)

#### Paso 1: Abrir Visual Studio
1. Haz clic en el icono de **Visual Studio 2026** en el escritorio
2. O busca "Visual Studio" en el menú Inicio
3. Espera a que cargue completamente

#### Paso 2: Abrir el Proyecto
1. Archivo → Abrir → Proyecto/Solución
2. Navega a: `C:\Users\rober\source\repos\BobPartsStock\`
3. Selecciona `BobPartsStock.csproj` o `BobPartsStock.sln`
4. Haz clic en **Abrir**

#### Paso 3: Ejecutar la Aplicación
1. Presiona **F5** o
2. Haz clic en el botón **Start** (triángulo verde) en la barra de herramientas
3. Espera a que compile y se abra la ventana

**Resultado esperado**: Se abre una ventana con título "BobPartsStock - Sistema de Inventario"

---

### Parte 2: Explorar la Interfaz Principal (3 min)

#### Observar la Ventana
```
┌──────────────────────────────────────────┐
│ BobPartsStock - Sistema de Inventario   │  ← Título
├──────────────────────────────────────────┤
│ Archivo  Productos  Almacén  Reportes   │  ← Menú
├──────────────────────────────────────────┤
│                                          │
│  Bienvenido a BobPartsStock              │
│  Sistema de Gestión de Inventario        │
│                                          │
│  Usa los menús superiores para:          │
│  • Gestionar Productos                   │
│  • Administrar el Almacén                │
│  • Ver Reportes                          │
│                                          │
└──────────────────────────────────────────┘
```

#### Explorar Menús
1. Haz clic en **Archivo**
   - Verás: "Salir"
2. Haz clic en **Productos**
   - Verás: "Ver Todos", "Agregar Nuevo", "Buscar"
3. Haz clic en **Almacén**
   - Verás: "Stock Total", "Productos Bajo Stock"
4. Haz clic en **Reportes**
   - Verás: "Resumen", "Valor Total", "Por Categoría"

---

### Parte 3: Ver Productos (2 min)

#### Paso 1: Abrir Lista de Productos
1. Haz clic en **Productos** (en el menú)
2. Haz clic en **Ver Todos**

#### Paso 2: Observar la Lista
Deberías ver una tabla con 3 productos:

| ID | Código | Nombre | Categoría | Cantidad | Precio |
|----|--------|--------|-----------|----------|--------|
| 1  | RES001 | Resistencia 1K | Componentes Pasivos | 150 | $0.10 |
| 2  | CAP001 | Capacitor 10µF | Componentes Pasivos | 200 | $0.15 |
| 3  | LED001 | LED Rojo | Optoacopladores | 500 | $0.05 |

#### Paso 3: Interactuar con la Tabla
- **Selecciona una fila**: Haz clic en cualquier producto
- **Editar**: Click en "Editar" (si está seleccionado)
- **Eliminar**: Click en "Eliminar" (si está seleccionado)
- **Agregar**: Click en "Agregar"

---

### Parte 4: Agregar un Producto (5 min)

#### Paso 1: Abrir Formulario de Agregar
1. Haz clic en **Productos** → **Agregar Nuevo**
2. Se abre un nuevo formulario modal

#### Paso 2: Completar Formulario
Rellena los campos:

```
Nombre:      [Diodo 1N4007          ]
Código:      [DIO001                ]
Descripción: [Diodo rectificador     ]
Precio:      [0.02                  ]
Cantidad:    [1000                  ]
Categoría:   [Semiconductores ▼     ]

		[Guardar]  [Cancelar]
```

#### Paso 3: Guardar Producto
1. Haz clic en **Guardar**
2. Verás un mensaje: "Producto guardado correctamente"
3. El formulario se cierra

#### Paso 4: Verificar
1. Haz clic en **Productos** → **Ver Todos**
2. Deberías ver el nuevo producto al final de la lista

---

### Parte 5: Editar un Producto (3 min)

#### Paso 1: Seleccionar Producto
1. Abre **Productos** → **Ver Todos**
2. Selecciona cualquier fila (haz clic en ella)
3. Haz clic en el botón **Editar**

#### Paso 2: Modificar Datos
1. El formulario se abre con los datos actuales
2. Cambia los valores que desees
3. Por ejemplo, cambia la cantidad a 150

#### Paso 3: Guardar Cambios
1. Haz clic en **Guardar**
2. Mensaje de confirmación
3. La lista se actualiza

---

### Parte 6: Buscar Productos (2 min)

#### Paso 1: Abrir Búsqueda
1. Haz clic en **Productos** → **Buscar**

#### Paso 2: Ingresar Término
1. Verás un campo de texto
2. Escribe: "resistencia"
3. Haz clic en **Buscar**

#### Paso 3: Ver Resultados
- Muestra solo los productos que contienen "resistencia"
- Prueba buscando otros términos

---

### Parte 7: Gestionar Almacén (3 min)

#### Paso 1: Ver Stock Total
1. Haz clic en **Almacén** → **Stock Total**

#### Paso 2: Observar Información
Verás:
- **Cantidad Total de Productos**: 1850 (suma de todas las cantidades)
- **Valor Total del Inventario**: $96.50 (o más si agregaste productos)
- Tabla con detalles

#### Paso 3: Ver Bajo Stock
1. Haz clic en **Almacén** → **Productos Bajo Stock**
2. Verás un campo que dice "Mostrar productos con cantidad menor que: 50"
3. Cambia el número a 200 y haz clic en **Actualizar**
4. Verá los productos con cantidad < 200

---

### Parte 8: Consultar Reportes (3 min)

#### Paso 1: Resumen General
1. Haz clic en **Reportes** → **Resumen de Inventario**
2. Verás:
   - Total de tipos de productos
   - Cantidad total en stock
   - Valor total
   - Desglose por categoría

#### Paso 2: Valor Total
1. Haz clic en **Reportes** → **Valor Total**
2. Se abre un diálogo mostrando el valor total: $96.50

#### Paso 3: Reporte por Categoría
1. Haz clic en **Reportes** → **Por Categoría**
2. Selecciona una categoría del desplegable
3. Haz clic en **Filtrar**
4. Ve los productos de esa categoría

---

### Parte 9: Pruebas Avanzadas (5 min)

#### Test 1: Eliminar Producto
1. Productos → Ver Todos
2. Selecciona un producto que agregaste
3. Click en **Eliminar**
4. Confirma en el diálogo
5. El producto desaparece

#### Test 2: Validación de Datos
1. Productos → Agregar Nuevo
2. Intenta dejar campos vacíos
3. Click en **Guardar**
4. Ver mensajes de error de validación

#### Test 3: Búsqueda Vacía
1. Productos → Buscar
2. Deja el campo vacío
3. Click en **Buscar**
4. Ver mensaje de advertencia

#### Test 4: Navegación
1. Abre diferentes formularios
2. Cambia entre Productos, Almacén, Reportes
3. Verifica que funciona todo

---

### Parte 10: Casos de Uso Completos (10 min)

#### Caso 1: Actualizar Stock Tras Compra
```
Escenario: Recibiste una compra de 100 resistencias

1. Productos → Ver Todos
2. Selecciona "Resistencia 1K"
3. Editar
4. Cantidad: 150 → 250
5. Guardar
6. Almacén → Stock Total
7. Verifica que aumentó el total
```

#### Caso 2: Buscar Producto por Código
```
Escenario: Necesitas encontrar el capacitor

1. Productos → Buscar
2. Escribe: "CAP"
3. Click Buscar
4. Verifica que aparezca

También prueba:
- "10µF"
- "electrolítico"
```

#### Caso 3: Crear Reporte de Bajo Stock
```
Escenario: Quieres ver qué productos están bajos

1. Almacén → Productos Bajo Stock
2. Cambia el límite a 100
3. Click Actualizar
4. Verás productos con < 100 unidades
```

#### Caso 4: Análisis de Valor
```
Escenario: Quieres saber el valor del inventario

1. Reportes → Valor Total
2. Ver el monto total
3. Reportes → Por Categoría
4. Ver el desglose de categorías
```

---

## 🎓 Puntos Clave para Recordar

### Funcionalidades Principales
✓ Ver productos en tabla
✓ Agregar nuevos productos
✓ Editar existentes
✓ Eliminar productos
✓ Buscar por nombre
✓ Alertas de bajo stock
✓ Reportes varios

### Validaciones
- Los campos requeridos deben completarse
- Números deben ser válidos
- Búsquedas sin distinción de mayúsculas

### Datos Persistentes
**IMPORTANTE**: Los datos se pierden al cerrar la aplicación
Para guardar permanentemente, necesita base de datos

### Próximas Mejoras
- Guardar en base de datos
- Exportar a Excel
- Más reportes

---

## ✅ Checklist de Aprendizaje

- [ ] Iniciar la aplicación
- [ ] Navegar por menús
- [ ] Ver lista de productos
- [ ] Agregar un producto nuevo
- [ ] Editar un producto
- [ ] Buscar productos
- [ ] Ver stock total
- [ ] Configurar alertas de bajo stock
- [ ] Ver resumen de inventario
- [ ] Generar reportes
- [ ] Entender validaciones
- [ ] Conocer las limitaciones actuales

---

## 🎬 Resumen del Tutorial

| Sección | Tiempo | Aprendiste |
|---------|--------|-----------|
| Iniciar App | 2 min | Cómo ejecutar |
| Interfaz | 3 min | Estructura general |
| Ver Productos | 2 min | CRUD - Read |
| Agregar | 5 min | CRUD - Create |
| Editar | 3 min | CRUD - Update |
| Buscar | 2 min | Búsquedas |
| Almacén | 3 min | Stock y alertas |
| Reportes | 3 min | Análisis |
| Pruebas | 5 min | Validaciones |
| Casos Complejos | 10 min | Flujos reales |
| **TOTAL** | **38 min** | Dominas la aplicación |

---

## 🎉 ¡Ya Eres Experto!

Completaste el tutorial. Ahora puedes:
- ✅ Usar la aplicación en su totalidad
- ✅ Agregar y gestionar productos
- ✅ Ver reportes
- ✅ Entender cómo funciona

**Próximo paso**: Leer documentación técnica si quieres extender la aplicación.

---

**Última actualización**: Diciembre 2024
**Tiempo total de aprendizaje**: 30-40 minutos
**Nivel**: Principiante → Intermedio
