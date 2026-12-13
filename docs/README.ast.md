# Securitas Contact Finder

Buscador de datos de contacto y personas de referencia de Securitas, con dos implementaciones equivalentes:

- **Windows:** ejecutable en framework .NET 8
- **Linux/macOS:** aplicación de consola Java, ejecutable como JAR

Los datos proceden de páginas oficiales y públicas de Securitas. La aplicación funciona sin conexión: el conjunto de datos está integrado en ambos ejecutables. El comando `check-sources` permite comprobar, de forma opcional, que las URLs de las fuentes siguen respondiendo.

> Documentación: [Español](README.md) · [English](README.en.md) · [Euskara](README.eu.md) · **Asturiano** (asturiano)

## Educia

- 72 contactos (oficinas, rakamientas y canales de atención).
- 24 personas de referencia (consejos de administración, dirección y contactos públicos).
- 32 fuentes oficiales documentadas.
- 17 países/ámbitos, incluyendo contactos corporativos globales.
- Búsqueda sin tilde ni mayúsculas, filtros, salida en tabla, JSON y CSV.
- Interfaz en español, inglés, euskera y asturiano.

## Hasiera azkarra

### Windows

Descarca el ZIP de la última release, descomprímelo y ejecútalo desde PowerShell o Símbolo del sistema:

```powershell
.\PoliciaContactos.exe --help
.\PoliciaContactos search "Securitas"
.\PoliciaContactos contacts --country ES
```

No es necesario instalar .NET. Si quieres usar tus propios datos, coloca una carpeta `data` junto al `.exe` o indica la ruta con `--data`.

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

Las opciones admiten tanto `--opción valor` como `--opción=valor`.

## Ejemplos

```bash
# Buscar una persona por nombre
prosegur-contact-finder search "Christian Gut"

# Oficinas en España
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

# Interfaz en asturiano
prosegur-contact-finder --lang ast --help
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

La [guía didáctica en español](GUIA_DIDACTICA.md) explica paso a paso cómo instalar, usar, interpretar la salida, mantener los datos y resolver problemas. También está disponible en [inglés](GUIA_DIDACTICA.en.md), [euskera](GUIA_DIDACTICA.eu.md) y [asturiano](GUIA_DIDACTICA.ast.md).

## Repositorios y espejo

- GitHub: <https://github.com/BENDER35/securitas-contact-finder>
- GitLab: <https://gitlab.com/BENDER_5000/securitas-contact-finder>

Ambos repositorios se sincronizan automáticamente en ambas direcciones: GitHub Actions envía los cambios de GitHub a GitLab y revisa GitLab cada 5 minutos para traer los cambios contrarios; además, el espejo de push nativo de GitLab replica en GitHub los cambios hechos en GitLab. Los conflictos de fusión detestan el proceso para resolverlos a mano.

## Aviso

Este proyecto no está afiliado oficialmente a Securitas. Los datos se recopilan de páginas públicas y pueden cambiar. Verifica siempre la información en la fuente original antes de usarla. Respeta la legislación de protección de datos y utiliza los contactos únicamente para fines legítimos.

## Licencia

MIT. Consulta [LICENSE](LICENSE).

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
