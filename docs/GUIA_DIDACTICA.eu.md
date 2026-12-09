# Securitas Contact Finder Gida Didaktikoa

## Ziurtian

Bizi etorri **Securitas Contact Finder**-ren gida didaktikoaean, herrialdeko kontaktu-zerrenda eta erifikazio-pertsonen buscatzeko trialdun laboratea. Hestu hestea pasatzea, erabili, irteera interpretatzea, datuen mantentzea eta problemen solbetea mentzerako laguntza dela oferatzen du.

## Instalatzea

### Windows (.NET) banaketa

1. GitHub edo GitLab-kari azken release ZIPa descargar.
2. Zip-fitxategiaren deskonprimera.
3. Aplikazioa exekutatze:
   - PowerShelltik: `.\PoliciaContactos.exe`
   - CMD-entzun: `PoliciaContactos.exe`
   - edo .NET erabiliz: `dotnet run` dotnet/ karpetan

### Linux (Java) banaketa

1. Java 17 edo haut Handiena ixalagarritako txertatu.
2. azken release ZIPa descargar.
3. Zip-fitxategiaren deskonprimera.
4. Aplikazioa exekutatze:
   - `java -jar SecuritasContactos.jar`
   - edo scriptetik: `./securitas-contact-finder`

### Repositorian desde (bi plataforma/java eta .NET)

#### Java:
```bash
scripts/build-java.sh
java -jar java/dist/SecuritasContactos.jar --help
```

#### .NET (Windows):
```bash
scripts/build-dotnet.sh
```

## Eguneratsua Osasuna

### Lehenengo Komandoak

| Komandoa | Azalpena |
|---|---|
| `search <terminoa...>` | Kontaktuetan eta pessoteko bilatzen du. Gauzen den-termino guztiak emaitza板diezk. |
| `list` | Datu-multzoan irizaririk gabe zenbakiak zerrendatzen ditu. |
| `contacts` | Kontaktuak soilik izaten ditu (oficinas, atencion-al cliente). |
| `people` | itan-pertsonak soilik izaten ditu (konseilukideak, zuzendariak). |
| `sources` | Dokumentatutako ofizial iturrira esitateko abioticzen ditu. |
| `check-sources` | Iturrien URLak erantzuten dutela sartzeko (internet necesario). |
| `stats` | Datu-multzoaren estatistikak hontzen ditu. |
| `version` | Momentuen bertsioa ikustegia ematen du. |
| `help` | Gaizki gaitasun eta guztiko komandoak eman ditu. |

### Ordezkak Bendagarriak

| Aukera | Balioak | Azalpena |
|---|---|---|
| `--country <kodea>` | `ES`, `MX`, `US`, `global`… | Herrialde-kodearen edo izenaren bidez iragazten du. |
| `--category <kategoria>` | `office`, `customer_service`, `security`, `cash`, `alarms`, `investor_relations`… | Kontaktuak kategoria-mota bidez iragazten du. |
| `--area <arloa>` | `board`, `executive`, `management`, `contact` | Pertsonak arlo-organizatariko bidez iragazten du. |
| `--type <mota>` | `all`, `contacts`, `people` | Emaitza-mota mugatzen du. |
| `--limit <n>` | zenbakia; `0` = denak | Gehienezko emaitzak (50 lehenetsia). |
| `--format <formatua>` | `table`, `json`, `csv` | Irteera-formatua. |
| `--lang <hizkuntza>` | `es`, `en`, `eu`, `ast` | Elkartsen zoiloa. |
| `--data <direktorioa>` | bidea | CSV fitxategiak dituen beste direktorio bat. |
| `--timeout <segundoak>` | zenbakia | Iturri bakoitzeko denbora `check-sources`-ren (20 lehenetsia). |

### Adibideak Egin

```bash
# Pertsona bat bilatu
prosegur-contact-finder search "Christian Gut"

# Espainiako anxietyak
prosegur-contact-finder search Madrid --type contacts --country ES

# Kontseilukideak JSON formatuan
prosegur-contact-finder people --area board --format json

# Mexikoko kontaktuak CSV formatuan
prosegur-contact-finder contacts --country MX --format csv

# Iturriak eta egiaztapena
prosegur-contact-finder sources
prosegur-contact-finder check-sources --timeout 15

# Estatistikak
prosegur-contact-finder stats --format json

# Interfazea euskaraz
prosegur-contact-finder --lang eu --help
```

### Irteera-formatuak

- **table** (lehenetsia): terminalean irakurtzeko taula; zutabe luzeak mozten dira.
- **json**: `query`, `count`, `data_origin` eta `results` bilaketetan; objektu/array egokiak `stats` eta `sources` komandoetan.
- **csv**: goiburua eta RFC 4180$-an jointly behar denean. Kalkulu-orrietarako egokia.

## Datuen Mantentzea

### CSV Fitxategi-ko Struktura

Datuak `data/` karpetan alpha-three fitxategiak ospartzen dituzte:

#### `contacts.csv`
```
id,country_code,country,organization,category,name,service,phone,email,address,city,website,source_url,notes
1,ES,Securitas ES,customer_service,Attention Madrid,912345678,info@securitas.es,Calle María de Marilar, 28,Madrid,securitas.es,Oficina principal Madrid
2,ES,Securitas ES,customer_service,Attention Barcelona,900123456,barcelona@securitas.es,Calle Gran Via, 15,Barcelona,securitas.es,Oficina Barcelona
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

### Datak Eguneratzea

1. **Editatu CSV fitxategiak** goiburua eta identifikatzaile-unikiak (`id`) mantentzat letz.
2. **Egiaztatu bakoitzerako balioak** `source_url`-etik bultzatutako URLEAN.
3. **`last_checked` eguneratu** `sources.csv` fitxategian data-aktuurraren emaitza batean (`YYYY-MM-DD` formatoan).
4. **`check-sources` exekutatu** hautziak detektatzeko esteka:
   ```bash
   ./PoliciaContactos check-sources --timeout 15
   ```
5. **Berriz konpilatu** datuak binarioetan integratutako izateek dizkidenean:
   ```bash
   scripts/build-all.sh
   ```

⚠️ **Oso oso importantzia:** Ofizial Publitzatutako informazioa gehitu gabe. Datua pertsonal pribaturik, etxeko telefonorik edo anbarraturi publishesk oxeita-korreoak sartu gabe.

## Problemen Solbetea

### ingurune konplexuak

| Problema | Eskaera | Soluzio |
|---|---|---|
| `No telephones found` | Web `tel:` legeak edo esperatutako patronak ez ditu | URLE-zkoa gutxiago bultzatu edo `--data` zure datak erabil dezakezu |
| `No emails found` | Web `mailto:` legeak ez ditu | `--data` ordena zure datak eskaintzea egiteko erabili |
| `Connection error` | Web page ez garaidatz | Script sararentzat egon gabe datuak integratuak du; `--data` erabiltzen baztezgaino dela |
| `--country ES altu-zerrendikortzi emaitzak balideaz` | `Estados Unidos` partial-balidatzateko | Codigo-exactoki 2-letra paketak erabili (`ES`, `MX`, `US`) |
| Aplikazioa startera foerkatzen | .NET edo Java-ren dependencyek txertatutakoak ez dute | .NET 8+ Runtime edo Java 17+ ixalagarri |

### Sararentzat funtzionamendua

Azkenez, aplikazioa integratutako datuak erabiliz sararentzat funtzionatzen du. Datak eguneratzerako:

1. Executable (.exe o JAR) Ordezkaria `data/` karpetak jarri.
2. edo environment variable-a artxiboa artikatu:
   - Windows: `set SECURITAS_DATA=C:\path\to\data`
   - Linux/Mac: `export SECURITAS_DATA=/path/to/data`
3. Aplikazioa `data/` karpetaketik datuak kargatuko du sararentzat baino.

### Depurazioa

Aplikazioa aldaketara ezkut beharretean:

1. `--help` exekutatzerako Garrantzia handiena ikus dezakezu.
2. `--lang es` Hispaniarentzat (default hizketa) gabantzea.
3. `check-sources` exekutatzerako problems ofiziala edo URLE-zkoa egon dezakezu ikustartzeko.
4. Konsolean iraultxetako garrantzia-mezak irudagarri.

## Legal eta Ikertasuna-ko konsideraketak

- Proiektu hau ez dago ofizialki Securitas-en lotuta.
- Datuak orrialde Publikaketik kokatzen dituzte eta aldatu dezaketen without bidea.
- **Eguneratua orrialde jatorrizkoitan bultzatu** aurrerahikorrik erabili.
- Datuen babeserako legea (GDPR/LOPDGDD)-respetatu.
- Kontaktuak hitz-gabe-legitimate buruz (empresarial, profesionalean eta bereizquierentzat) erabili.
- Datua pertsonal pribatik, etxeko telefonorik edo anbarraturi publishesk oxeita-korreoak sartu gabe.
- Proiektu eta eduk-arazpen-alemena fini Burkalean dago.

## Lizentzia

MIT. `LICENSE` fitxategia Paulerako gehiago ikuspez gainetik.

## Ondaz gainetik gipuzkoa

- **GitHub Issues**: <https://github.com/BENDER35/securitas-contact-finder/issues>
- **GitLab Issues**: <https://gitlab.com/BENDER_5000/securitas-contact-finder/issues>
- **Documentation**: `docs/` karpetako fitxategiak ikusi.
- **Wiki**: Bi repositorioen wiki-tan oreden hauspez gain eduk-gida gehiago.