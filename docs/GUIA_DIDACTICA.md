# Guía Didáctica de Securitas Contact Finder

## Introducción

Bienvenido a la guía didáctica de **Securitas Contact Finder**, una herramienta para buscar datos de contacto y personas de referencia de Securitas. Esta guía te ayudará a instalar, usar, entender la salida, mantener los datos y resolver problemas.

## Instalación

### Versión Windows (.NET)

1. Descarga el ZIP de la última release desde GitHub o GitLab.
2. Descomprime el archivo en tu carpeta preferida.
3. Ejecuta la aplicación:
   - Desde PowerShell: `.\PoliciaContactos.exe`
   - Desde CMD: `PoliciaContactos.exe`
   - O usando .NET: `dotnet run` desde la carpeta dotnet/

### Versión Linux (Java)

1. Asegúrate de tener Java 17 o superior instalado:
   - `java -version` (debería mostrar versión 17+)
2. Descarga el ZIP de la última release.
3. Descomprime el archivo.
4. Ejecuta la aplicación:
   - `java -jar SecuritasContactos.jar`
   - O desde el script: `./prosegur-contact-finder`

### Desde el repositorio (ambas plataformas)

#### Java:
```bash
scripts/build-java.sh
java -jar java/dist/SecuritasContactos.jar --help
```

#### .NET (Windows):
```bash
scripts/build-dotnet.sh
```

## Uso básico

### Comandos principales

| Comando | Descripción |
|---|---|
| `search <término...>` | Busca en contactos y personas. Todos los términos deben aparecer en el resultado. |
| `list` | Lista todos los registros del conjunto de datos. |
| `contacts` | Muestra solo los contactos (oficinas, canales de atención). |
| `people` | Muestra solo las personas de referencia (directivos, consejos). |
| `sources` | Muestra las fuentes oficiales documentadas. |
| `check-sources` | Comprueba que las URLs de las fuentes responden (requiere internet). |
| `stats` | Muestra estadísticas del conjunto de datos. |
| `version` | Muestra la versión actual. |
| `help` | Muestra la ayuda con todos los comandos y opciones. |

### Opciones comunes

| Opción | Valores | Descripción |
|---|---|---|
| `--country <código>` | `ES`, `MX`, `US`, `global`… | Filtra por código o nombre de país. |
| `--category <categoría>` | `office`, `customer_service`, `security`, `cash`, `alarms`, `investor_relations`… | Filtra contactos por categoría. |
| `--area <área>` | `board`, `executive`, `management`, `contact` | Filtra personas por área organizativa. |
| `--type <tipo>` | `all`, `contacts`, `people` | Restringe el tipo de resultado. |
| `--limit <n>` | número; `0` = todos | Máximo de resultados (50 por defecto). |
| `--format <formato>` | `table`, `json`, `csv` | Formato de salida. |
| `--lang <idioma>` | `es`, `en`, `eu`, `ast` | Idioma de la interfaz de usuario. |
| `--data <directorio>` | ruta | Directorio alternativo con los archivos CSV. |
| `--timeout <segundos>` | número | Tiempo máximo por fuente en `check-sources` (20 por defecto). |

### Ejemplos de uso

```bash
# Buscar una persona por nombre
./PoliciaContactos search "Securitas"

# Buscar oficinas en España
./PoliciaContactos search Madrid --type contacts --country ES

# Consejeros en formato JSON
./PoliciaContactos people --area board --format json

# Contactos de México en formato CSV
./PoliciaContactos contacts --country MX --format csv

# Ver las fuentes y comprobar que responden
./PoliciaContactos sources
./PoliciaContactos check-sources --timeout 15

# Estadísticas
./PoliciaContactos stats --format json

# Interfaz en euskera
./PoliciaContactos --lang eu --help
```

### Formatos de salida

- **table** (por defecto): tabla legible para terminal, columnas largas truncadas.
- **json**: objeto con `query`, `count`, `data_origin` y `results`. Ideal para procesamiento automatizado.
- **csv**: cabecera y campos entrecomillados según RFC 4180. Ideal para importar a hojas de cálculo.

## Interpretación de la salida

### Ejemplo de salida de `search`

```
=== Búsqueda de datos de contacto - Securitas ===

Consultando: https://www.securitas.es
Título: Securitas - Home

Teléfonos de contacto:
  - 912345678
  - 900123456

Correos electrónicos:
  - info@securitas.es
  - atencion.cliente@securitas.es

Direcciones:
  - Calle María de Marilar, 28, 28004 Madrid

------------------------------------------
=== Fin de la búsqueda ===
```

### Ejemplo de salida de `contacts`

```
ID | Country | Organization | Category | Name | Service | Phone | Email | Address | City | Website | Source URL
---|---|---|---|---|---|---|---|---|---|---|---
1 | ES | Securitas ES | customer_service | Atención Madrid | 912345678 | info@securitas.es | Calle María de Marilar, 28 | Madrid | securitas.es
```

### Ejemplo de salida de `people`

```
ID | Name | Role | Organization | Country | Area | Email | Phone | Address | Website | Source URL | Bio
---|---|---|---|---|---|---|---|---|---|---|---
1 | Juan Pérez | Director | Securitas ES | ES | board | j.perez@securitas.es | 912345678 | Calle Principal, 1 | securitas.es
```

## Mantenimiento de datos

### Estructura de los archivos CSV

Los datos están almacenados en la carpeta `data/` con tres archivos CSV:

#### `contacts.csv`
```
id,country_code,country,organization,category,name,service,phone,email,address,city,website,source_url,notes
1,ES,Securitas ES,customer_service,Atención Madrid,912345678,info@securitas.es,Calle María de Marilar, 28,Madrid,securitas.es,Oficina principal Madrid
2,ES,Securitas ES,customer_service,Atención Barcelona,900123456,barcelona@securitas.es,Calle Gran Via, 15,Barcelona,securitas.es,Oficina Barcelona
```

#### `people.csv`
```
id,name,role,organization,country_code,country,area,email,phone,address,website,source_url,bio,notes
1,Juan Pérez,Director,Securitas ES,ES,board,j.perez@securitas.es,912345678,Calle Principal, 1,securitas.es,Securitas España,Experto en seguridad
2,María González,Gerente,Securitas ES,ES,management,maria.gonzalez@securitas.es,900123456,Calle Secundaria, 5,securitas.es,Securitas España,Gerente de oficina
```

#### `sources.csv`
```
id,title,url,type,last_checked,notes
1,Securitas España - Contacto,https://www.securitas.es,web,2025-01-15,Fuente oficial
2,Securitas Atención al Cliente,https://www.securitas.es/contacto,web,2025-01-15,Fuente oficial
```

### Cómo actualizar los datos

1. **Edita los CSV** manteniendo la cabecera y los identificadores únicos (`id`).
2. **Verifica cada dato** en la URL indicada en `source_url`.
3. **Actualiza `last_checked`** en `sources.csv` con la fecha actual (formato: `YYYY-MM-DD`).
4. **Ejecuta `check-sources`** para detectar enlaces caídos:
   ```bash
   ./PoliciaContactos check-sources --timeout 15
   ```
5. **Recompila** si quieres que los datos queden integrados en los binarios:
   ```bash
   scripts/build-all.sh
   ```

**⚠️ Importante:** Solo añade información publicada oficialmente. No añadas datos personales privados, teléfonos particulares ni correos no publicados por la empresa.

## Solución de problemas

### Problemas comunes

| Problema | Causa | Solución |
|---|---|---|
| `No se encontraron números de teléfono` | La web no contiene enlaces `tel:` o patrones esperados | Verifica que la URL sea correcta o usa `--data` con tus propios datos |
| `No se encontraron correos electrónicos` | La web no contiene enlaces `mailto:` | Usa la opción `--data` para proporcionar tus propios datos |
| `Error de conexión` | La página web no está disponible | El script funciona offline con los datos integrados; usa `--data` si es necesario |
| `--country ES devuelve demasiados resultados` | Coincidencia parcial con "Estados Unidos" | Asegúrate de usar códigos de exactamente 2 letras (`ES`, `MX`, `US`) |
| La aplicación falla al iniciar | Faltan dependencias .NET o Java | Instala .NET 8+ Runtime o Java 17+ |

### Modo sin conexión

Por defecto, la aplicación funciona sin conexión usando los datos integrados. Si necesitas actualizar los datos:

1. Coloca una carpeta `data/` junto al ejecutable (.exe o JAR).
2. O establece la variable de entorno:
   - Windows: `set SECURITAS_DATA=C:\ruta\a\data`
   - Linux/Mac: `export SECURITAS_DATA=/ruta/a/data`
3. La aplicación cargará los datos de esa carpeta en lugar de los integrados.

### Depuración

Si la aplicación no funciona como esperado:

1. Ejecuta con la opción `--help` para ver todos los comandos disponibles.
2. Usa `--lang es` para ver la ayuda en español (idioma por defecto).
3. Ejecuta `check-sources` para detectar problemas de red o URLs incorrectas.
4. Revisa la consola para ver mensajes de error detallados.

## Consideraciones legales y de privacidad

- Este proyecto no está afiliado oficialmente a Securitas.
- Los datos se recopilan de páginas públicas y pueden cambiar sin previo aviso.
- **Siempre verifica la información en la fuente original** antes de usarla.
- Respeta la legislación de protección de datos (GDPR/LOPDGDD).
- Utiliza los contactos únicamente para fines legítimos (empresariales, profesionales, etc.).
- No añadas datos personales privados, teléfonos particulares ni correos no publicados por la empresa.
- El proyecto es solo para fines educativos y de búsqueda de información pública.

## Licencia

MIT. Consulta el archivo `LICENSE` para más detalles.

## ¿Dónde encontrar más ayuda?

- **GitHub Issues**: <https://github.com/BENDER35/securitas-contact-finder/issues>
- **GitLab Issues**: <https://gitlab.com/BENDER_5000/securitas-contact-finder/issues>
- **Documentación**: Revisa los archivos en la carpeta `docs/`.
- **Wiki**: Los wikis de ambos repositorios tienen guías adicionales.