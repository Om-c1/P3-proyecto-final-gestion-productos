# Tarea 4: Pruebas Automatizadas con Selenium – GestionProductosCRUD.

Proyecto individual de automatización de pruebas funcionales End-to-End (E2E) para la asignatura **Programación III**. Automatiza el flujo completo de **Inicio de Sesión** y operaciones **CRUD (Crear, Leer/Buscar, Actualizar y Eliminar)** sobre la aplicación web **GestionProductosCRUD**, implementada en **ASP.NET Core MVC (.NET 9)** con base de datos local **SQLite**.

> **Nota de cumplimiento:** Toda la suite está programada en código fuente real con **C# + Selenium WebDriver 4 + NUnit** bajo el patrón **Page Object Model (POM)**. No utiliza Selenium IDE.

---

## Información General y Enlaces de Entrega.

| Elemento | Detalles / Enlace |
| :--- | :--- |
| **Estudiante** | Omar Céspedes – Matrícula: 2025-1164 |
| **Asignatura** | Programación III – Módulo 6. Pruebas de Software (Tarea 4 - Pruebas Automatizadas con Selenium) |
| **Repositorio GitHub** | https://github.com/Om-c1/P3-tarea4-selenium |
| **Tablero de Historias (Jira)** | https://omstcr.atlassian.net/jira/software/projects/KAN/boards/2?filter=&groupBy=none&atlOrigin=eyJpIjoiMzAwMjAyZDU3NzcyNDU5ZGFhNmNjYWZlM2Y3NjBlODEiLCJwIjoiaiJ9 |
| **Video Demostrativo** | https://youtu.be/GWdakGCHNOo |
| **Reporte HTML Generado** | [`reports/reporte.html`](./reports/reporte.html) |
| **Capturas Automáticas** | [`screenshots/`](./screenshots/) |

---

## Resumen de Cumplimiento de la Rúbrica.

| Criterio Evaluado | Implementación en este Repositorio |
| :--- | :--- |
| **Pruebas automatizadas en Selenium (50%)** | 15 casos de prueba en C# (`Selenium.WebDriver` 4 + `NUnit`) cubriendo Login y CRUD completo (camino feliz, prueba negativa y prueba de límites por cada flujo). |
| **Documentación en Jira (15%)** | 5 Historias de Usuario (`HU-01` a `HU-05`) con criterios de aceptación y criterios de rechazo explícitos, alineadas 1:1 con los casos de prueba. |
| **Reporte HTML + Capturas (15%)** | Dashboard interactivo generado automáticamente con **ExtentReports** en `reports/reporte.html` con capturas en Base64 incrustadas y respaldos `.png` en `screenshots/`. |
| **Calidad general (20%)** | Arquitectura **Page Object Model (POM)**, sincronización explícita (`WebDriverWait`), soporte multi-navegador (**Chrome / Edge / Firefox** con respaldo automático), limpieza y restauración automática de datos de prueba. |

---

## Stack Tecnológico y Requisitos Previos.

* **.NET SDK 9.0** o superior (`dotnet --version`).
* **Navegador instalado:** Google Chrome, Microsoft Edge (preinstalado en Windows) o Mozilla Firefox.
* **Controladores de navegador:** Gestionados automáticamente por **Selenium Manager** (incluido en `Selenium.WebDriver` 4). **No requiere descargar `chromedriver.exe` ni `msedgedriver.exe` manualmente.**
* **Base de datos:** **SQLite** embebida (`productos.db`). Se crea automáticamente al iniciar la aplicación con `EnsureCreated()`, sin necesidad de configurar SQL Server ni cadenas de conexión externas.

---

## Credenciales y Reglas de Negocio Validadas.

### Acceso al Sistema.
* **URL local configurada:** `http://localhost:5250`
* **Usuario válido:** `admin`
* **Contraseña válida:** `Admin123`
* **Protección de rutas:** Acceder a `/Productos` sin sesión activa redirige automáticamente a `/Account/Login`.

### Datos Semilla (Precargados automáticamente).
1. `Laptop Dell Inspiron` (Categoría: Tecnología)
2. `Mouse Inalámbrico Logitech` (Categoría: Accesorios)
3. `Monitor Samsung 24 pulgadas` (Categoría: Tecnología)

---

## Matriz de Trazabilidad: 5 Historias de Usuario y 15 Casos de Prueba.

Cada historia cuenta con 3 pruebas automatizadas independientes (**Camino Feliz**, **Prueba Negativa** y **Prueba de Límites**):

| Historia | Tipo de Prueba | Método Automatizado (NUnit) | Escenario Verificado |
| :--- | :--- | :--- | :--- |
| **HU-01: Login** | Camino Feliz | `HU01_CaminoFeliz_LoginValido` | Autenticación con `admin`/`Admin123`, redirección a `/Productos` y botón `Cerrar sesión` visible. |
| **HU-01: Login** | Negativa | `HU01_PruebaNegativa_CredencialesInvalidasYProteccionRuta` | Bloqueo de acceso directo a `/Productos` sin sesión y error `"Credenciales inválidas."` con clave errónea. |
| **HU-01: Login** | Límites | `HU01_PruebaLimites_CamposVaciosYLongitudesExtremas` | Validación de campos vacíos, usuario de 2 caracteres y contraseña de 51 caracteres.

| **HU-02: Crear** | Camino Feliz | `HU02_CaminoFeliz_CrearProductoValido` | Registro válido, alerta `"Producto creado correctamente."` y presencia en la tabla. |
| **HU-02: Crear** | Negativa | `HU02_PruebaNegativa_CamposVaciosNegativosYDuplicado` | Bloqueo de campos vacíos, precio/stock negativos y nombre duplicado (`Laptop Dell Inspiron`). |
| **HU-02: Crear** | Límites | `HU02_PruebaLimites_FronterasValidasEInvalidas` | Rechaza 101/51 chars, precio `0` y stock `100001`; guarda bordes válidos (100/50 chars, `0.01`, `0`). 

| **HU-03: Consultar** | Camino Feliz | `HU03_CaminoFeliz_ListarBuscarYLimpiar` | Carga inicial de la tabla, filtrado por `"Mouse"` y restauración completa con `"Limpiar"`. |
| **HU-03: Consultar** | Negativa | `HU03_PruebaNegativa_BusquedaSinCoincidencias` | Búsqueda inexistente oculta la tabla y muestra `"No se encontraron productos para mostrar."`. |
| **HU-03: Consultar** | Límites | `HU03_PruebaLimites_UnCaracterEspaciosYEspeciales` | Búsqueda con 1 carácter, solo espacios en blanco y cadena de 100 caracteres especiales sin errores. 

| **HU-04: Actualizar** | Camino Feliz | `HU04_CaminoFeliz_EditarProductoExistente` | Verifica precarga de campos, guarda cambios, muestra `"Producto actualizado correctamente."`. |
| **HU-04: Actualizar** | Negativa | `HU04_PruebaNegativa_EditarConDatosInvalidosYDuplicado` | Impide actualizar con nombre vacío, números negativos o nombre duplicado de otro producto. |
| **HU-04: Actualizar** | Límites | `HU04_PruebaLimites_EditarValoresFrontera` | Rechaza 101/51 chars y stock `100001`; guarda bordes máximos (`100` chars, `999999.99`, `100000`). 

| **HU-05: Eliminar** | Camino Feliz | `HU05_CaminoFeliz_EliminarProductoConfirmado` | Confirma eliminación, verifica alerta `"Producto eliminado correctamente."` y persistencia tras recargar. |
| **HU-05: Eliminar** | Negativa | `HU05_PruebaNegativa_CancelarEliminacion` | Presionar `"Cancelar"` en la pantalla de confirmación conserva el producto intacto. |
| **HU-05: Eliminar** | Límites | `HU05_PruebaLimites_EliminarUltimoProductoMuestraEstadoVacio` | Elimina todos los registros comprobando el estado vacío sin fallos y restaura los 3 productos base en `finally`. |

---

## Guía Paso a Paso para Ejecutar y Evaluar el Proyecto.
Si prefiere no ejecutar el proyecto de pruebas, puede abrir directamente reports/reporte.html o revisar las imágenes .png dentro de screenshots/

### 1. Clonar el repositorio y restaurar dependencias.
```powershell
git clone [https://github.com/Om-c1/P3-tarea4-selenium.git](https://github.com/Om-c1/P3-tarea4-selenium.git)
cd P3-tarea4-selenium
dotnet build
```
*Resultado esperado:* Compilación limpia (`Build succeeded`, `0 Error(s)`) tanto para la aplicación web como para el proyecto de pruebas.

### 2. Iniciar la aplicación web.
Ejecute el servidor en el puerto fijo `5250` (puerto configurado por defecto en `BaseTest.cs`):
```powershell
dotnet run --project GestionProductosCRUD --urls "http://localhost:5250"
```
*Resultado esperado:* La consola muestra `Now listening on: http://localhost:5250`.

### 3. Ejecutar las 15 pruebas automatizadas con Selenium.

Abra una segunda terminal en la raíz `P3-tarea4-selenium` y ejecute:
```powershell
dotnet test
```
*Resultado esperado:* El navegador se abrirá automáticamente para ejecutar los 15 escenarios en orden (`HU-01` a `HU-05`) y al finalizar la terminal mostrará:
`Test summary: total: 15, failed: 0, succeeded: 15, skipped: 0`.

### 4. Opciones avanzadas (Multi-navegador y URL personalizada)
`BaseTest.cs` intente abrir **Google Chrome** por defecto y, si no está instalado en el equipo, cambia automáticamente a **Microsoft Edge**. También permite forzar el navegador o el puerto mediante variables de entorno en PowerShell:

```powershell
# Ejecutar explícitamente en Microsoft Edge
$env:BROWSER="edge"; dotnet test

# Ejecutar en Mozilla Firefox
$env:BROWSER="firefox"; dotnet test

# Ejecutar en Google Chrome
$env:BROWSER="chrome"; dotnet test

# Usar otro puerto local si el 5250 está ocupado
$env:BASE_URL="http://localhost:5260"; dotnet test
```
---

## Visualización del Reporte HTML y Capturas Automáticas.

Cada ejecución completa limpia evidencias anteriores (`TestSuiteSetup.cs`), genera nuevas capturas en `screenshots/` y actualiza el dashboard en `reports/reporte.html`.

Para abrir el reporte directamente desde PowerShell:
```powershell
start .\reports\reporte.html
```

Dentro del reporte HTML se puede verificar:
* **Lista de 15 pruebas** con estado `Pass`, duración exacta y categoría (`HU-01` a `HU-05`).
* **Capturas automáticas incrustadas (`base64 img`):** Al hacer clic sobre cada etiqueta `base64 img` se despliega la captura tomada durante el flujo y en el estado final, sin depender de rutas externas.
* **Dashboard de métricas:** Disponible en el tercer ícono de la barra lateral izquierda de ExtentReports (gráficos de aprobación por prueba y por categoría).

---

## Solución Rápida de Incidencias Comunes.

* **La base de datos quedó modificada tras cancelar una prueba a mitad de ejecución:** Detenga la Terminal 1 (`Ctrl + C`), borre el archivo SQLite y reinicie el servidor para regenerar los 3 productos iniciales automáticamente:
  ```powershell
  Remove-Item .\productos.db*, .\GestionProductosCRUD\productos.db* -Force -ErrorAction SilentlyContinue
  dotnet run --project GestionProductosCRUD --urls "http://localhost:5250"
  ```
* **El puerto `5250` está en uso en el equipo evaluador:** Inicie la app en otro puerto (por ejemplo `--urls "http://localhost:5260"`) y corra las pruebas con `$env:BASE_URL="http://localhost:5260"; dotnet test`.