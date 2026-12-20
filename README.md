# Securitas Contact Finder

Buscador de datos de contacto y personas de referencia de Securitas, con dos implementaciones equivalentes:

- **Windows:** aplicación de consola .NET, autocontenida y de un solo archivo (`.exe`).
- **Linux/macOS:** aplicación de consola Java, distribuida como JAR ejecutable.

Los datos proceden de páginas oficiales y públicas de Securitas. La aplicación funciona sin conexión: el conjunto de datos va incluido en ambos ejecutables. El comando `check-sources` permite comprobar, de forma opcional, que las URLs de las fuentes siguen respondiendo.

> Documentación disponible en: **Español** · [English](docs/README.en.md) · [Euskara](docs/README.eu.md) · [Asturianu](docs/README.ast.md)

## Contenido

- 72 contactos de organizaciones, oficinas y canales de atención.
- 24 personas de referencia (consejos de administración, dirección y contactos públicos).
- 32 fuentes oficiales documentadas.
- 17 países/ámbitos, incluidos los contactos corporativos globales.
- Búsqueda sin tildes ni mayúsculas, filtros, salida en tabla, JSON y CSV.
- Interfaz en español, inglés, euskera y bable (asturiano).

## Inicio rápido

### Windows

Descarga el ZIP de la última release, descomprímelo y ejecuta desde PowerShell o CMD:

```powershell
.\PoliciaContactos.exe --help
.\PoliciaContactos.exe search "Securitas"
.\PoliciaContactos.exe contacts --country ES
```

No hace falta instalar .NET. Si quieres usar tus propios datos, coloca una carpeta `data` junto al `.exe` o indica la ruta con `--data`.

### Linux/macOS

Requiere **Java 17 o superior**. Con el ZIP de la release:

```bash
cd prosegur-contact-finder-1.0.1/linux
./PoliciaContactos --help
./PoliciaContactos search "Securitas"
./PoliciaContactos contacts --country ES
```

También puedes ejecutar el JAR directamente:

```bash
java -jar SecuritasContactos.jar search "Madrid" --country ES
```

### Desde el repositorio

```bash
# Java
scripts/build-java.sh
java -jar java/dist/SecuritasContactos.jar --help

# .NET para Windows (requiere SDK de .NET 8+)
scripts/build-dotnet.sh
```

## Comandos

| Comando | Descripción |
|---|---|
| `search <término...>` | Busca en contactos y personas. Todos los términos deben aparecer. |
| `list` | Lista todos los registros. |
| `contacts` | Lista o busca solo contactos. |
| `people` | Lista o busca solo personas de referencia. |
| `sources` | Muestra las fuentes oficiales documentadas. |
| `check-sources` | Comprueba por red que las URLs de las fuentes responden. |
| `stats` | Estadísticas del conjunto de datos. |
| `version` | Muestra la versión. |
| `help` | Muestra la ayuda. |

## Opciones

| Opción | Valores | Descripción |
|---|---|---|
| `--country <código>` | `ES`, `MX`, `US`, `global`… | Filtra por código o nombre de país. |
| `--category <categoría>` | `office`, `customer_service`, `security`, `cash`, `alarms`, `investor_relations`… | Filtra contactos por categoría. |
| `--area <área>` | `board`, `executive`, `management`, `contact` | Filtra personas por área. |
| `--type <tipo>` | `all`, `contacts`, `people` | Restringe el tipo de resultado. |
| `--limit <n>` | número; `0` = todos | Máximo de resultados (50 por defecto). |
| `--format <formato>` | `table`, `json`, `csv` | Formato de salida. |
| `--lang <idioma>` | `es`, `en`, `eu`, `ast` | Idioma de la interfaz. |
| `--data <directorio>` | ruta | Directorio alternativo con los CSV. |
| `--timeout <segundos>` | número | Tiempo máximo por fuente en `check-sources` (20 por defecto). |
| `--help`, `-h` | | Muestra la ayuda. |
| `--version`, `-V` | | Muestra la versión. |

Las opciones admiten tanto `--opcion valor` como `--opcion=valor`.

## Ejemplos

```bash
# Buscar una persona por nombre
prosegur-contact-finder search "Christian Gut"

# Buscar oficinas en España
prosegur-contact-finder search Madrid --type contacts --country ES

# Consejeros en JSON
prosegur-contact-finder people --area board --format json

# Contactos de México en CSV
prosegur-contact-finder contacts --country MX --format csv

# Ver las fuentes y comprobar que responden
prosegur-contact-finder sources
prosegur-contact-finder check-sources

# Estadísticas
prosegur-contact-finder stats --format json

# Interfaz en euskera
prosegur-contact-finder --lang eu --help
```

## Formatos de salida

- **table** (por defecto): tabla legible para terminal. Trunca las columnas largas.
- **json**: objeto con `query`, `count`, `data_origin` y `results` (o el objeto/array correspondiente en `stats` y `sources`).
- **csv**: cabecera y campos entrecomillados según RFC 4180 cuando es necesario. Ideal para hojas de cálculo.

## Datos

Los archivos están en `data/`:

| Archivo | Campos principales |
|---|---|
| `contacts.csv` | `id`, `country_code`, `country`, `organization`, `category`, `name`, `service`, `phone`, `email`, `address`, `city`, `website`, `source_url`, `notes` |
| `people.csv` | `id`, `name`, `role`, `organization`, `country_code`, `country`, `area`, `email`, `phone`, `address`, `website`, `source_url`, `bio`, `notes` |
| `sources.csv` | `id`, `title`, `url`, `type`, `last_checked`, `notes` |

### Prioridad de carga

1. `--data <directorio>` (si contiene `contacts.csv`).
2. Variable de entorno `SECURITAS_DATA`.
3. Carpeta `data/` junto al ejecutable o en directorios superiores.
4. Datos integrados dentro del ejecutable/JAR.

Así puedes actualizar los CSV sin recompilar: coloca tu carpeta `data` junto al binario.

### Actualizar los datos

1. Edita los CSV manteniendo la cabecera y los identificadores únicos.
2. Verifica cada dato en la URL indicada en `source_url`.
3. Actualiza `last_checked` en `sources.csv`.
4. Ejecuta `check-sources` para detectar enlaces caídos.
5. Recompila si quieres que los datos queden integrados en los binarios.

Usa únicamente información publicada oficialmente. No añadas datos personales privados, teléfonos particulares ni correos no publicados por la empresa.

## Comprobar fuentes

```bash
prosegur-contact-finder check-sources --timeout 15
```

El comando hace peticiones HTTP GET en paralelo y muestra `[OK (200)]` o el error correspondiente. Requiere conexión a internet; el resto de comandos funcionan sin red.

## Compilar y probar

Requisitos: JDK 17+ para Java y SDK de .NET 8+ para Windows. Los scripts se han probado con Java 25, .NET 10 y Maven no es necesario.

```bash
scripts/build-all.sh          # Java + Windows
scripts/test.sh               # pruebas funcionales (sin red)
scripts/test.sh --network     # incluye check-sources
scripts/package-release.sh    # ZIP en dist/release/
```

El flujo de compilación de .NET genera un ejecutable autocontenido `win-x64`. Para otra arquitectura:

```bash
RID=win-arm64 scripts/build-dotnet.sh
```

## Estructura del proyecto

```
.
├── data/                  # CSV de contactos, personas y fuentes
├── dotnet/                # implementación .NET (Windows)
├── java/                  # implementación Java (Linux/macOS)
├── linux/                 # lanzador de shell para el JAR
├── scripts/               # compilación, pruebas y empaquetado
├── docs/                  # README y guía didáctica en 4 idiomas
└── .github/               # workflow de espejo GitHub → GitLab
```

## Guía didáctica

La [guía didáctica en español](docs/GUIA_DIDACTICA.md) explica paso a paso cómo instalar, usar, interpretar la salida, mantener los datos y resolver problemas. También está disponible en [inglés](docs/GUIA_DIDACTICA.en.md), [euskera](docs/GUIA_DIDACTICA.eu.md) y [asturiano](docs/GUIA_DIDACTICA.ast.md).

## Repositorios y espejo

- GitHub: <https://github.com/BENDER35/securitas-contact-finder>
- GitLab: <https://gitlab.com/BENDER_5000/securitas-contact-finder>

Ambos repositorios se sincronizan automáticamente en ambas direcciones: GitHub Actions envía los cambios de GitHub a GitLab y revisa GitLab cada 5 minutos para traer los cambios contrarios; además, el espejo de push nativo de GitLab replica en GitHub los cambios hechos en GitLab. Los conflictos de fusión detienen el proceso para resolverlos a mano.

## Aviso

Este proyecto no está afiliado oficialmente a Securitas. Los datos se recopilan de páginas públicas y pueden cambiar. Verifica siempre la información en la fuente original antes de usarla. Respeta la legislación de protección de datos y utiliza los contactos únicamente para fines legítimos.

## Licencia

MIT. Consulta [LICENSE](LICENSE).# Securitas Contact Finder test

---

## Aviso legal

- **Carácter no oficial:** Este proyecto es una iniciativa ciudadana e informativa, sin vinculación con la administración, organismo o empresa cuyos datos se recopilan. No es un canal oficial de atención ni de tramitación.
- **Veracidad y actualización:** Los datos proceden de fuentes públicas y oficiales cuando así se indica, pero pueden contener errores o quedar desactualizados sin previo aviso. Verifica siempre la información en la fuente oficial antes de cualquier uso oficial o relevante.
- **Datos personales:** Solo se incluyen datos de contacto públicos (cargos, teléfonos de centralita/servicios y webs institucionales). Si eres una persona afectada y quieres solicitar la corrección, actualización o eliminación de tus datos, abre un *issue* en este repositorio o contacta con la persona titular del proyecto. El tratamiento se realiza conforme al Reglamento (UE) 2016/679 (RGPD) y la Ley Orgánica 3/2018 (LOPDGDD).
- **Propiedad intelectual y reutilización:** El código se distribuye bajo la licencia indicada en `LICENSE`, si existe. Los datos y contenidos de terceros pertenecen a sus respectivos titulares y deben reutilizarse respetando las condiciones publicadas por cada fuente (por ejemplo, términos de *open data* o licencia ODbL cuando proceda).
- **Responsabilidad:** La persona autora no responde del uso que se haga de la información ni de los daños derivados de decisiones tomadas basándose en ella, ni de los contenidos de los sitios enlazados. El uso de este proyecto implica aceptar este aviso.
- **Emergencias y envío de currículums:** No utilices los teléfonos, correos electrónicos ni direcciones de este directorio para casos de emergencia ni para enviar tu currículum al departamento de recursos humanos de ningún organismo o empresa. En caso de emergencia llama al 112 o contacta directamente con el servicio oficial correspondiente, y para enviar tu currículum utiliza únicamente los canales oficiales de empleo de cada organismo o empresa. Este proyecto es solo un directorio informativo y no es un canal oficial de atención, tramitación ni selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Búsqueda por correo y LinkedIn (v1.1.0, 2026-12-13)

Todas las bases de datos de esta serie aceptan búsqueda por correo electrónico y por cuenta de LinkedIn. Herramienta común sin dependencias:

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` indica el estado de cada correo (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contiene la página corporativa verificada cuando existe. Detalle por repositorio: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Artefactos (según el proyecto)
- `*-linux-portable.zip` / `.tar.gz`: paquete portable para Linux (scripts/JAR/binarios incluidos cuando aplica).
- `*_all.deb` / `*_amd64.deb`: paquete Debian/Ubuntu.
- `*-windows-x64.zip`: ejecutable/paquete para Windows x64 (cuando aplica).
- `*-linux-x64.zip`, `*-linux-arm64.zip`, `*-linux-armhf.zip`: binarios Linux (cuando aplica).
- `*.jar`: ejecutable Java (requiere JRE 8+), opción ligera para equipos antiguos.

### Recomendaciones para equipos antiguos / bajos recursos
- Preferir el binario/script/ JAR más simple (menor RAM/CPU).
- En Linux usar `.deb` o el paquete portable `.tar.gz`.
- Evitar modos con historial completo o ejecución paralela masiva; usar opciones de límite cuando existan.
- No requiere GPU ni servicios en segundo plano.
