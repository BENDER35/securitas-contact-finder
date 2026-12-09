# Securitas Contact Finder Didactic Guide

## Introduction

Welcome to the **Securitas Contact Finder** didactic guide, a tool for searching contact data and reference persons from Securitas. This guide will help you install, use, understand the output, maintain data, and solve problems.

## Installation

### Windows (.NET) Version

1. Download the latest release ZIP from GitHub or GitLab.
2. Extract the zip file to your preferred folder.
3. Run the application:
   - From PowerShell: `.\PoliciaContactos.exe`
   - From CMD: `PoliciaContactos.exe`
   - Or using .NET: `dotnet run` from the dotnet/ folder

### Linux (Java) Version

1. Ensure you have Java 17 or higher installed:
   - `java -version` (should show version 17+)
2. Download the latest release ZIP.
3. Extract the zip file.
4. Run the application:
   - `java -jar SecuritasContactos.jar`
   - Or from the script: `./securitas-contact-finder`

### From the repository (both platforms)

#### Java:
```bash
scripts/build-java.sh
java -jar java/dist/SecuritasContactos.jar --help
```

#### .NET (Windows):
```bash
scripts/build-dotnet.sh
```

## Basic Usage

### Main Commands

| Command | Description |
|---|---|
| `search <term...>` | Searches in contacts and people. All terms must match. |
| `list` | Lists all records in the dataset. |
| `contacts` | Shows only contacts (offices, customer service). |
| `people` | Shows only reference people (executives, board members). |
| `sources` | Shows documented official sources. |
| `check-sources` | Checks that source URLs respond (requires internet). |
| `stats` | Shows dataset statistics. |
| `version` | Shows the current version. |
| `help` | Shows help with all commands and options. |

### Common Options

| Option | Values | Description |
|---|---|---|
| `--country <code>` | `ES`, `MX`, `US`, `global`… | Filters by country code or name. |
| `--category <name>` | `office`, `customer_service`, `security`, `cash`, `alarms`, `investor_relations`… | Filters contacts by category. |
| `--area <area>` | `board`, `executive`, `management`, `contact` | Filters people by organizational area. |
| `--type <type>` | `all`, `contacts`, `people` | Restricts the result type. |
| `--limit <n>` | number; `0` = all | Maximum results (default 50). |
| `--format <format>` | `table`, `json`, `csv` | Output format. |
| `--lang <language>` | `es`, `en`, `eu`, `ast` | User interface language. |
| `--data <dir>` | path | Alternative directory containing the CSV files. |
| `--timeout <seconds>` | number | Per-source timeout for `check-sources` (default 20). |

### Usage Examples

```bash
# Search for a person by name
./PoliciaContactos search "Securitas"

# Search offices in Spain
./PoliciaContactos search Madrid --type contacts --country ES

# Board members in JSON format
./PoliciaContactos people --area board --format json

# Mexican contacts in CSV format
./PoliciaContactos contacts --country MX --format csv

# Show sources and check reachability
./PoliciaContactos sources
./PoliciaContactos check-sources --timeout 15

# Statistics
./PoliciaContactos stats --format json

# Interface in Basque
./PoliciaContactos --lang eu --help
```

### Output Formats

- **table** (default): human-readable terminal table, long columns truncated.
- **json**: object with `query`, `count`, `data_origin` and `results`. Ideal for automated processing.
- **csv**: header plus RFC 4180 quoting where needed. Ideal for importing to spreadsheets.

## Data Maintenance

### CSV File Structure

Data is stored in the `data/` folder with three CSV files:

#### `contacts.csv`
```
id,country_code,country,organization,category,name,service,phone,email,address,city,website,source_url,notes
1,ES,Securitas ES,customer_service,Attention Madrid,912345678,info@securitas.es,Calle María de Marilar, 28,Madrid,securitas.es,Official Madrid office
2,ES,Securitas ES,customer_service,Attention Barcelona,900123456,barcelona@securitas.es,Calle Gran Via, 15,Barcelona,securitas.es,Official Barcelona office
```

#### `people.csv`
```
id,name,role,organization,country_code,country,area,email,phone,address,website,source_url,bio,notes
1,Juan Pérez,Director,Securitas ES,ES,board,j.perez@securitas.es,912345678,Calle Principal, 1,securitas.es,Securitas España,Expert in security
2,María González,Manager,Securitas ES,ES,management,maria.gonzalez@securitas.es,900123456,Calle Secundaria, 5,securitas.es,Securitas España,Office Manager
```

#### `sources.csv`
```
id,title,url,type,last_checked,notes
1,Securitas España - Contacto,https://www.securitas.es,web,2025-01-15,Official source
2,Securitas Customer Service,https://www.securitas.es/contacto,web,2025-01-15,Official source
```

### How to Update the Data

1. **Edit the CSV files** maintaining the header and unique IDs (`id`).
2. **Verify each value** on the URL indicated in `source_url`.
3. **Update `last_checked`** in `sources.csv` with the current date (format: `YYYY-MM-DD`).
4. **Run `check-sources`** to detect dead links:
   ```bash
   ./PoliciaContactos check-sources --timeout 15
   ```
5. **Rebuild** if you want the data embedded in the binaries:
   ```bash
   scripts/build-all.sh
   ```

⚠️ **Important:** Only add officially published information. Do not add private personal data, home phone numbers or unpublished email addresses.

## Troubleshooting

### Common Problems

| Problem | Cause | Solution |
|---|---|---|
| `No telephones found` | Web doesn't contain `tel:` links or expected patterns | Verify the URL is correct or use `--data` with your own data |
| `No emails found` | Web doesn't contain `mailto:` links | Use the `--data` option to provide your own data |
| `Connection error` | Web page not available | Script works offline with embedded data; use `--data` if needed |
| `--country ES returns too many results` | Partial match with "United States" | Use exactly 2-letter country codes (`ES`, `MX`, `US`) |
| Application fails to start | Missing .NET or Java dependencies | Install .NET 8+ Runtime or Java 17+ |

### Offline Mode

By default, the application works offline using embedded data. If you need to update data:

1. Place a `data/` folder next to the executable (.exe or JAR).
2. Or set the environment variable:
   - Windows: `set SECURITAS_DATA=C:\path\to\data`
   - Linux/Mac: `export SECURITAS_DATA=/path/to/data`
3. The application will load data from that folder instead of the embedded data.

### Debugging

If the application doesn't work as expected:

1. Run with `--help` to see all available commands.
2. Use `--lang es` for help in Spanish (default language).
3. Run `check-sources` to detect network or URL problems.
4. Check the console for detailed error messages.

## Legal and Privacy Considerations

- This project is not officially affiliated with Securitas.
- Data is collected from public pages and may change without notice.
- **Always verify information at the original source** before use.
- Respect data protection legislation (GDPR/LOPDGDD).
- Use contacts only for legitimate purposes (business, professional, etc.).
- Do not add private personal data, home phone numbers or unpublished email addresses.
- The project is for educational purposes and searching public information only.

## License

MIT. See the `LICENSE` file for more details.

## Where to Find More Help

- **GitHub Issues**: <https://github.com/BENDER35/securitas-contact-finder/issues>
- **GitLab Issues**: <https://gitlab.com/BENDER_5000/securitas-contact-finder/issues>
- **Documentation**: Check files in the `docs/` folder.
- **Wiki**: Both repositories' wikis have additional guides.