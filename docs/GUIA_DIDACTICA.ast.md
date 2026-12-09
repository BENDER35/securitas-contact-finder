# Securitas Contact Finder Guía Didáctica Asturiana

## Introducción

Bienvenue a la **Securitas Contact Finder** guía didáctica asturiana, una ferramienta pa buscar datos de contactu y personas de referencia de Securitas. Esta guía va ayudar a ta installar, usar, entendir la salida, mantener os datos y resolver problemas.

## Instal·lació

### Versión Windows (.NET)

1. Descarga el ZIP de la última release.
2. Descomprime el fitxer.
3. Executar l'aplicación:
   - Poder Shell: `.\PoliciaContactos.exe`
   - Símbolu del sistema: `PoliciaContactos.exe`
   - o usando .NET: `dotnet run` dal la carpeta dotnet/

### Versión Linux (Java)

1. Asegúrate de tener Java 17 o superior instaláu.
2. Descarga el ZIP de la última release.
3. Descomprime l'archivu.
4. Executar l'aplicación:
   - `java -jar SecuritasContactos.jar`
   - o dal l script: `./securitas-contact-finder`

### Dal l repositoriu (ambas plataformas)

#### Java:
```bash
scripts/build-java.sh
java -jar java/dist/SecuritasContactos.jar --help
```

#### .NET Windows:
```bash
scripts/build-dotnet.sh
```

## Usu Basic

### Komando Principales

| Komando | Descripción |
|---|---|
| `search <terminoa...>` | Busca en contactos y personas. Todos los términos deben aparecer. |
| `list` | Lista toos los registros del xuntu de datos. |
| `contacts` | Muestra solo los contactos (oficines, atención al cliente). |
| `people` | Muestra solo les persones de referencia (diretivus, consejos). |
| `sources` | Muestra les fonts oficiales documentaes. |
| `check-sources` | Comprueba que les URLs de les fonts responden (requiere internet). |
| `stats` | Muestra les estatístiques del xuntu de datos. |
| `version` | Muestra la versión actual. |
| `help` | Muestra la ayuda con toos os komando y os opcions. |

### Ordezkas Comunes

| Opción | Valores | Descripción |
|---|---|---|
| `--country <código>` | `ES`, `MX`, `US`, `global`… | Filtra por código o nome de país. |
| `--category <categoría>` | `office`, `customer_service`, `security`, `cash`, `alarms`, `investor_relations`… | Filtra los contactos por categoria. |
| `--area <área>` | `board`, `executive`, `management`, `contact` | Filtra os persones por área organizativa. |
| `--type <tipo>` | `all`, `contacts`, `people` | Restringe o tipo de resultado. |
| `--limit <n>` | número; `0` = toos | Máximos de resultados (50 por defectu). |
| `--format <formato>` | `table`, `json`, `csv` | Formatu de salida. |
| `--lang <idioma>` | `es`, `en`, `eu`, `ast` | Interfaz de usuariu. |
| `--data <directorio>` | ruta | Directori alternativu con os fitxeros CSV. |
| `--timeout <segundos>` | número | Temps máximu por font en `check-sources` (20 por defectu). |

### Ejemplos de Usu

```bash
# Buscar una persona por nome
./PoliciaContactos search "Securitas"

# Buscar oficines en España
./PoliciaContactos search Madrid --type contacts --country ES

# Conseyeros en formatu JSON
./PoliciaContactos people --area board --format json

# Contactos de México en formatu CSV
./PoliciaContactos contacts --country MX --format csv

# Mostrar les fonts y comprobar que responden
./PoliciaContactos sources
./PoliciaContactos check-sources --timeout 15

# Estatístiques
./PoliciaContactos stats --format json

# Interfaz en euskera
./PoliciaContactos --lang eu --help
```

### Formatos de Salida

- **table** (por defecto): tabla lletible pa terminal, zutabres llargues morten.
- **json**: obxectu con `query`, `count`, `data_origin` y `results`. Ideal pa procesamientu automatizáu.
- **csv**: cabecera y campos entecomillau segun RFC 4180. Ideal pa importar a haxetos de cálculu.

## Mantención de Datos

### Estructura de los Fitxeros CSV

Los datos tán almacenao na carpeta `data/` con trés fitxeros CSV:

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
1,Securitas España - Contacto,https://www.securitas.es,web,2025-01-15,Font oficial
2,Securitas Atención al Cliente,https://www.securitas.es/contacto,web,2025-01-15,Font oficial
```

### Como Actualizar los Datos

1. **Editá los fitxeros CSV** manteniendo la cabecera y los identificadores únicos (`id`).
2. **Verifica cada valor** na URL indicada en `source_url`.
3. **Actualiza `last_checked`** en `sources.csv` con la fecha actual (formatu: `YYYY-MM-DD`).
4. **Ejecuta `check-sources`** pa detectar enlaces caíos:
   ```bash
   ./PoliciaContactos check-sources --timeout 15
   ```
5. **Vuelve a compilar** si quieres que los datos quedaren integrao en os binarios:
   ```bash
   scripts/build-all.sh
   ```

⚠️ **Importantisimamente:** Soli añadi informaciá publizialmente. No añadas datos personals privados, teléfonos particulares nin correos non publiquéu pola empresa.

## Solución de Problemas

### Problemas Comuns

| Problema | Causa | Solución |
|---|---|---|
| `No se encontraron números de teléfono` | La web nun contién enlaces `tel:` o patrones espeutau | Verifica que l'URLE sea correcta o usa `--data` con tus propios datos |
| `No se encontraron correos electrónicos` | La web nun contién enlaces `mailto:` | Usa la opción `--data` pa proveder os propios datos |
| `Error de conexión` | La páina web nun está disponible | El script trabai ente fuercia cola datos integralos. Usa `--data` si ye necesario |
| `--country ES torna muchos resultadez` | Coincidencia parcial cola "Estados Unidos" | Usa códigos de exactamente 2 lletres (`ES`, `MX`, `US`) |
| Aplicación ye pa faicira al arranque | Faltan dependencies .NET o Java | Instala .NET 8+ Runtime o Java 17+ |

### Modu sine Conexón

Pa defectu, l'aplicación trabai sine conexión cola datos integralos. Si ye necesario actualizar os datos:

1. Coloca un fitxer `data/` ben al executable (.exe o JAR).
2. O establece la variable d'ambiente:
   - Windows: `set SECURITAS_DATA=C:\ruta\a\dato`
   - Linux/Mac: `export SECURITAS_DATA=/ruta/a/datos`
3. L'aplicación cargará os datos desta carpeta en llugar de los integralos.

### Depuración

Si l'aplicación nun ye pa faicira como ye d'esperáu:

1. Ejecutá con `--help` pa ver toos os komando disponibles.
2. Usa `--lang es` pa ver l'aiuda en español (l'idioma por defectu).
3. Ejecutá `check-sources` pa detectar problemas de red o URLs incorrectos.
4. Revisa la consola pa ver mensaxes d'error detallau.

## Legaleta y de Privacidá

- Proiektu ye nun ofizialku Securitas.
- Los datos tán kokatina de páines publics y pueden cambia sin aviso.
- **Sempre verifica la información na fonte original** abans de l'usu.
- Respeta la llei de protección de datos (GDPR/LOPDGDD).
- Utiliza los contactos solo pa fins lítimos (empresariales, profesionales, etc.).
- No añadas datos personals privados, teléfonos particulares nin correos non publiquéos pola empresa.
- El proyeutu ye pa fins educativos y buscando información pública nun.

## Llicencia

MIT. Consulta el fitxer `LICENSE` pa más detalhes.

## On Encontrar Ayuda Más

- **GitHub Issues**: <https://github.com/BENDER35/securitas-contact-finder/issues>
- **GitLab Issues**: <https://gitlab.com/BENDER_5000/securitas-contact-finder/issues>
- **Documentation**: Revisa los fitxeros na carpeta `docs/`.
- **Wiki**: Los wiki-tos de ambos repositorios tien guios addicionau.