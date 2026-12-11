# Proyecto Final: GestionProductos Pro (ASP.NET Core MVC + Selenium).

Aplicación web de gestión de inventario desarrollada de forma individual para el Proyecto Final de la asignatura **Programación III (ITLA)**. Implementa el **Release 1** en **ASP.NET Core MVC (.NET 9)** con base de datos local **SQLite**, gestionado bajo la metodología **Scrum** (4 Épicas, 2 Sprints y 10 Historias de Usuario) y validado con una suite de **30 pruebas automatizadas E2E**.

> **Nota técnica:** Toda la suite de pruebas está programada en código fuente C# con **Selenium WebDriver 4 + NUnit + ExtentReports** bajo el patrón **Page Object Model (POM)**. No utiliza Selenium IDE.

---

## Información General y Enlaces.

| Elemento | Detalles / Enlace |
| :--- | :--- |
| **Estudiante** | Omar Sterlyn Céspedes Ruiz – Matrícula: 2025-1164 |
| **Asignatura** | Programación III – Proyecto Final (ITLA) |
| **Repositorio GitHub** | https://github.com/Om-c1/P3-proyecto-final-gestion-productos |
| * Scrum em Jira** | https://omstcr.atlassian.net/jira/software/projects/GPP/boards/3/backlog?epics=visible&atlOrigin=eyJpIjoiYTBmNzBmNWJkMWE2NDRiN2EwZjE3OWQ0NTNlYTA2ZWUiLCJwIjoiaiJ9 |
| **Video Demostrativo (OneDrive ITLA)** | https://itlaedudo-my.sharepoint.com/:v:/g/personal/20251164_itla_edu_do/IQDARJiYu9zGR77stdgxrUEnAQmQ4pjR0eNLpbJm3g1PzBA?e=RpVVcf&nav=eyJyZWZlcnJhbEluZm8iOnsicmVmZXJyYWxBcHAiOiJTdHJlYW1XZWJBcHAiLCJyZWZlcnJhbFZpZXciOiJTaGFyZURpYWxvZy1MaW5rIiwicmVmZXJyYWxBcHBQbGF0Zm9ybSI6IldlYiIsInJlZmVycmFsTW9kZSI6InZpZXcifX0%3D |
| **Reporte HTML Generado** | [`reports/reporte.html`](./reports/reporte.html) |
| **Capturas Automáticas** | [`screenshots/`](./screenshots/) |

---

## Resumen de Alcance del Release 1.

| Componente | Implementación en este Repositorio |
| :--- | :--- |
| **Sprint 1 — Acceso y CRUD Base (`HU-01` a `HU-05`)** | Inicio de sesión por cookies (`/Account/Login`), protección de rutas con `[Authorize]` y operaciones completas de creación, consulta/búsqueda, actualización y eliminación con validaciones de unicidad, longitud y rango. |
| **Sprint 2 — Control Operativo y Reportes (`HU-06` a `HU-10`)** | Cierre de sesión con bloqueo de caché (`ResponseCache`), vista de detalle con valor en inventario (`Precio × Stock`), filtro por categoría y ordenamiento numérico, badges de estado de stock con filtro crítico (`≤ 5`), tarjetas KPI y exportación a CSV en UTF-8 con BOM. |
| **Gestión Scrum (Jira)** | 4 Épicas, 10 Historias de Usuario distribuidas en 2 Sprints con Story Points, criterios de aceptación, criterios de rechazo, subtareas y evidencias trazables a GitHub. |
| **Pruebas Automatizadas (30/30)** | 30 casos de prueba independientes en C# (`Selenium.WebDriver` 4 + `NUnit`), cubriendo camino feliz, prueba negativa y prueba de límites por cada una de las 10 historias. |
| **Reporte HTML y Evidencias** | Dashboard interactivo en `reports/reporte.html` (ExtentReports) con capturas en Base64 incrustadas y respaldos `.png` en `screenshots/`. |

---

## Estructura General del Repositorio.

```text
P3-proyecto-final-gestion-productos/
├── GestionProductosPro.sln         # Solución .NET (Aplicación Web + Suite QA)
├── README.md                       # Documentación y guía de evaluación
├── .gitignore                      # Excluye bin/, obj/ y archivos locales de SQLite
├── .gitattributes                  # Marca reports/ como documentación en GitHub
├── GestionProductosCRUD/           # Aplicación web ASP.NET Core MVC + SQLite
│   ├── Controllers/                # AccountController y ProductosController
│   ├── Data/                       # AppDbContext con 3 productos semilla
│   ├── Models/                     # Producto y LoginViewModel
│   ├── Repositories/               # IProductoRepository y ProductoRepository
│   └── Views/                      # Vistas Razor (Account, Home, Productos, Shared)
├── GestionProductosCRUD.Tests/     # Suite de pruebas automatizadas en C#
│   ├── Pages/                      # Page Object Model (LoginPage, ProductosPage)
│   ├── Tests/                      # 10 clases NUnit (HU01 a HU10 — 30 pruebas)
│   └── Utils/                      # BaseTest, ReportManager y TestSuiteSetup
├── reports/
│   └── reporte.html                # Reporte HTML interactivo generado tras dotnet test
└── screenshots/                    # Capturas automáticas (.png) por escenario
```

---

## Stack Tecnológico y Requisitos Previos.

- **.NET SDK 9.0** o superior (`dotnet --version`).
- **Navegador instalado:** Google Chrome, Microsoft Edge (preinstalado en Windows) o Mozilla Firefox.
- **Controladores de navegador:** Gestionados automáticamente por **Selenium Manager** (incluido en `Selenium.WebDriver` 4). No requiere descargar `chromedriver.exe` ni `msedgedriver.exe` manualmente.
- **Base de datos:** **SQLite** embebida (`productos.db`). Se crea automáticamente al iniciar la aplicación mediante `EnsureCreated()`, sin requerir SQL Server ni cadenas de conexión externas.

---

## Credenciales, Reglas de Negocio y Datos Semilla.

### Acceso al Sistema.
- **URL local configurada:** `http://localhost:5250`
- **Usuario válido:** `admin`
- **Contraseña válida:** `Admin123`
- **Protección de rutas:** Acceder a `/Productos`, `/Productos/Create` o `/Productos/ExportarCsv` sin sesión activa redirige automáticamente a `/Account/Login`.

### Reglas de Validación del Modelo `Producto`.
- **Nombre:** Obligatorio, único, máximo `100` caracteres.
- **Categoría:** Obligatoria, máximo `50` caracteres.
- **Precio:** Obligatorio, rango de `0.01` a `999,999.99`.
- **Stock:** Obligatorio, entero de `0` a `100,000` (`0` = *Agotado*, `1–5` = *Stock bajo*, `> 5` = *Disponible*).

### Datos Base.
1. `Laptop Dell Inspiron` — Categoría: `Tecnología` | Precio: `RD$ 42,500.00` | Stock: `8`
2. `Mouse Inalámbrico Logitech` — Categoría: `Accesorios` | Precio: `RD$ 1,450.00` | Stock: `25`
3. `Monitor Samsung 24 pulgadas` — Categoría: `Tecnología` | Precio: `RD$ 9,800.00` | Stock: `12`

---

## Matriz de Trazabilidad: 10 Historias de Usuario y 30 Casos de Prueba.

Cada historia cuenta con 3 pruebas automatizadas independientes (**Camino Feliz**, **Prueba Negativa** y **Prueba de Límites**) con limpieza de datos en bloques `finally`:

| Historia | Tipo de Prueba | Método Automatizado (NUnit) | Escenario Verificado |
| :--- | :--- | :--- | :--- |
| **HU-01: Login** | Camino Feliz | `HU01_CaminoFeliz_LoginValido` | Autenticación con `admin`/`Admin123`, redirección a `/Productos` y botón `Cerrar sesión` visible. |
| **HU-01: Login** | Negativa | `HU01_PruebaNegativa_CredencialesInvalidasYProteccionRuta` | Bloqueo de acceso directo a `/Productos` sin sesión y error `"Credenciales inválidas."` con clave errónea. |
| **HU-01: Login** | Límites | `HU01_PruebaLimites_CamposVaciosYLongitudesExtremas` | Validación de campos vacíos, usuario de 2 caracteres y contraseña de 51 caracteres. |
| **HU-02: Crear** | Camino Feliz | `HU02_CaminoFeliz_CrearProductoValido` | Registro válido, alerta `"Producto creado correctamente."` y presencia en la tabla. |
| **HU-02: Crear** | Negativa | `HU02_PruebaNegativa_CamposVaciosNegativosYDuplicado` | Bloqueo de campos vacíos, precio/stock negativos y nombre duplicado (`Laptop Dell Inspiron`). |
| **HU-02: Crear** | Límites | `HU02_PruebaLimites_FronterasValidasEInvalidas` | Rechaza 101/51 chars, precio `0` y stock `100001`; guarda bordes válidos (`100`/`50` chars, `0.01`, `0`). |
| **HU-03: Consultar** | Camino Feliz | `HU03_CaminoFeliz_ListarBuscarYLimpiar` | Carga inicial de la tabla, filtrado por `"Mouse"` y restauración completa con `"Limpiar"`. |
| **HU-03: Consultar** | Negativa | `HU03_PruebaNegativa_BusquedaSinCoincidencias` | Búsqueda inexistente oculta la tabla y muestra `"No se encontraron productos para mostrar."`. |
| **HU-03: Consultar** | Límites | `HU03_PruebaLimites_UnCaracterEspaciosYEspeciales` | Búsqueda con 1 carácter, solo espacios en blanco y cadena de 100 símbolos especiales sin errores. |
| **HU-04: Actualizar** | Camino Feliz | `HU04_CaminoFeliz_EditarProductoExistente` | Verifica precarga de campos, guarda cambios y muestra `"Producto actualizado correctamente."`. |
| **HU-04: Actualizar** | Negativa | `HU04_PruebaNegativa_EditarConDatosInvalidosYDuplicado` | Impide actualizar con nombre vacío, números negativos o nombre duplicado de otro producto. |
| **HU-04: Actualizar** | Límites | `HU04_PruebaLimites_EditarValoresFrontera` | Rechaza 101/51 chars y stock `100001`; guarda bordes máximos (`100` chars, `999999.99`, `100000`). |
| **HU-05: Eliminar** | Camino Feliz | `HU05_CaminoFeliz_EliminarProductoConfirmado` | Confirma eliminación, verifica alerta `"Producto eliminado correctamente."` y persistencia tras recargar. |
| **HU-05: Eliminar** | Negativa | `HU05_PruebaNegativa_CancelarEliminacion` | Presionar `"Cancelar"` en la pantalla de confirmación conserva el producto intacto. |
| **HU-05: Eliminar** | Límites | `HU05_PruebaLimites_EliminarUltimoProductoMuestraEstadoVacio` | Elimina todos los registros comprobando el estado vacío sin fallos y restaura los 3 productos base en `finally`. |
| **HU-06: Logout** | Camino Feliz | `HU06_CaminoFeliz_CerrarSesionMuestraConfirmacion` | Cierra sesión, redirige a `/Account/Login`, oculta botón de salida y muestra `"Sesión cerrada correctamente."`. |
| **HU-06: Logout** | Negativa | `HU06_PruebaNegativa_BloqueoRutasYAtrasTrasLogout` | Bloquea el botón Atrás del navegador (sin caché) y redirige a Login al intentar abrir rutas protegidas. |
| **HU-06: Logout** | Límites | `HU06_PruebaLimites_LogoutSinSesionNoFalla` | Acceder a `/Account/Logout` sin sesión activa redirige limpiamente a Login sin excepciones. |
| **HU-07: Detalle** | Camino Feliz | `HU07_CaminoFeliz_VerDetalleYValorInventario` | Muestra ficha completa del producto, calcula `Precio × Stock`, expone Editar/Volver y regresa al listado. |
| **HU-07: Detalle** | Negativa | `HU07_PruebaNegativa_IdInexistenteYIdNulo` | Acceder a `/Productos/Details/99999` o sin ID redirige al listado mostrando alerta de error controlada. |
| **HU-07: Detalle** | Límites | `HU07_PruebaLimites_StockCeroYValoresMaximos` | Calcula `0.00` con stock en cero y formatea `999,999.99 × 100,000` sin desbordamiento. |
| **HU-08: Filtro y Orden** | Camino Feliz | `HU08_CaminoFeliz_FiltrarPorCategoriaYOrdenar` | Filtra por categoría y ordena numéricamente (`precio_asc`, `stock_desc`) conservando los filtros activos. |
| **HU-08: Filtro y Orden** | Negativa | `HU08_PruebaNegativa_CategoriaYBusquedaSinCoincidencias` | Combinar categoría y texto sin coincidencias oculta la tabla y despliega alerta de estado vacío. |
| **HU-08: Filtro y Orden** | Límites | `HU08_PruebaLimites_OrdenInvalidoYTodasLasCategorias` | Parámetro `?orden=invalido` cae al orden por defecto en `< 2 s` sin errores y restaura todas las categorías. |
| **HU-09: Stock Crítico** | Camino Feliz | `HU09_CaminoFeliz_BadgesYFiltroSoloCritico` | Muestra badges `Agotado`, `Stock bajo` y `Disponible`, y filtra exclusivamente los productos con stock `≤ 5`. |
| **HU-09: Stock Crítico** | Negativa | `HU09_PruebaNegativa_FiltroCriticoSinResultados` | Activar filtro crítico en una categoría con stock normal muestra alerta de estado vacío sin filas erróneas. |
| **HU-09: Stock Crítico** | Límites | `HU09_PruebaLimites_FronterasCeroUnoCincoSeis` | Valida las fronteras exactas de stock `0` (*Agotado*), `1` y `5` (*Stock bajo*) y `6` (*Disponible*). |
| **HU-10: KPIs y CSV** | Camino Feliz | `HU10_CaminoFeliz_KpisYExportarCsvValido` | Valida las 4 tarjetas KPI filtradas y descarga CSV en UTF-8 con BOM, encabezados y montos exactos. |
| **HU-10: KPIs y CSV** | Negativa | `HU10_PruebaNegativa_ExportarCsvSinSesionRedirigeALogin` | Solicitar `/Productos/ExportarCsv` sin sesión redirige a Login y no entrega archivo `text/csv`. |
| **HU-10: KPIs y CSV** | Límites | `HU10_PruebaLimites_CatalogoVacioYComasEnCsv` | Muestra KPIs en `0` sin resultados (CSV solo encabezado) y escapa nombres con comas entre comillas dobles. |

---

## Guía para Ejecutar y Evaluar el Proyecto.

> Si prefiere revisar los resultados sin ejecutar las pruebas localmente, puede abrir directamente [`reports/reporte.html`](./reports/reporte.html) o explorar las capturas `.png` dentro de [`screenshots/`](./screenshots/).

### 1. Clonar el repositorio y compilar.
```powershell
git clone [https://github.com/Om-c1/P3-proyecto-final-gestion-productos.git](https://github.com/Om-c1/P3-proyecto-final-gestion-productos.git)
cd P3-proyecto-final-gestion-productos
dotnet build
```
*Resultado esperado:* Compilación limpia (`Build succeeded`, `0 Error(s)`) tanto para `GestionProductosCRUD` como para `GestionProductosCRUD.Tests`.

### 2. Iniciar la aplicación web (Terminal 1).
Ejecute el servidor en el puerto fijo `5250` (configurado por defecto en `BaseTest.cs`):
```powershell
dotnet run --project GestionProductosCRUD --urls "http://localhost:5250"
```
*Resultado esperado:* La consola muestra `Now listening on: http://localhost:5250`. Mantenga esta terminal abierta.

### 3. Ejecutar las 30 pruebas automatizadas con Selenium (Terminal 2).
Abra una segunda terminal en la raíz `P3-proyecto-final-gestion-productos` y ejecute:
```powershell
dotnet test
```
*Resultado esperado:* El navegador se abrirá automáticamente para ejecutar los 30 escenarios en orden (`HU-01` a `HU-10`) y la consola mostrará al finalizar:
`Test summary: total: 30, failed: 0, succeeded: 30, skipped: 0`.

### 4. Opciones avanzadas (Multi-navegador, puerto y filtro por historia).
`BaseTest.cs` intenta abrir **Google Chrome** por defecto y, si no está instalado en el equipo, cambia automáticamente a **Microsoft Edge**. También permite seleccionar navegador, puerto o una historia específica mediante PowerShell:

```powershell
# Se ejecuta explícitamente en Microsoft Edge, Firefox o Chrome.
$env:BROWSER="edge"; dotnet test
$env:BROWSER="firefox"; dotnet test
$env:BROWSER="chrome"; dotnet test

# Usar otro puerto local si el 5250 está ocupado.
$env:BASE_URL="http://localhost:5260"; dotnet test

# Ejecutar solo una historia puntual (ejemplo: la HU-10).
dotnet test --filter "FullyQualifiedName~HU10_KpiExportCsvTests"
```

---

## Visualización del Reporte HTML y Capturas Automáticas.

Cada ejecución completa limpia evidencias previas (`TestSuiteSetup.cs`), genera las capturas en `screenshots/` y actualiza el reporte en `reports/reporte.html`.

Para abrir el reporte directamente desde PowerShell:
```powershell
start .\reports\reporte.html
```

Dentro del reporte HTML se puede verificar:
- **Lista de 30 pruebas** con estado `Pass`, duración exacta y categoría (`HU-01` a `HU-10`).
- **Capturas automáticas incrustadas (`base64 img`):** Al hacer clic sobre cada etiqueta `base64 img` se despliega la captura tomada durante el flujo y al cierre del escenario, sin depender de rutas externas.
- **Dashboard de métricas:** Disponible en el tercer ícono de la barra lateral izquierda de ExtentReports (gráficos de aprobación por prueba y por historia).

---

## Solución Rápida de Incidencias Comunes

- **La base de datos quedó modificada tras cancelar una prueba a mitad de ejecución:** Detenga la Terminal 1 (`Ctrl + C`), elimine el archivo SQLite y reinicie el servidor para regenerar automáticamente los 3 productos iniciales:
  ```powershell
  Remove-Item .\productos.db*, .\GestionProductosCRUD\productos.db* -Force -ErrorAction SilentlyContinue
  dotnet run --project GestionProductosCRUD --urls "http://localhost:5250"
  ```
- **El puerto `5250` está en uso:** Inicie la aplicación en otro puerto (por ejemplo `--urls "http://localhost:5260"`) y ejecute las pruebas con `$env:BASE_URL="http://localhost:5260"; dotnet test`.