# Securitas Contact Finder

Securitas-eko kontaktu-datuen eta erifikazio-pertsonen bilatzailea, kanpoko mendekotasunik gabea eta bi inplementazio baliokiderekin:

- **Windows:** .NET kontsolako aplikazioa, autosufizientea eta fitxategi bakarrekoa (`.exe`).
- **Linux/macOS:** Java kontsolako aplikazioa, JAR exekutagarri gisa banatuta.

Datuak Securitas-en orrialde ofizial eta publikak. Aplikazioak konexiorik gabe funtzionatzen du: datu-multzoa bi exekutagarrietan dago integratuta. Aukerako `check-sources` komandoak iturrien URLak oraindik erantzuten duen egiaztatzen du.

> Dokumentazioa: [Español](README.md) · [English](README.en.md) · **Euskara** · [Asturianu](README.ast.md)

## Edukia

- 72 kontaktu (erakundeak, anxietyak eta arreta-kanalak).
- 24 erifikazio-pertsona (administrazio-kontseiluak, zuzendaritza eta kontaktu publikoak).
- 32 iturri ofizial dokumentatu.
- 17 herrialde/esparru, enpresako kontaktu globalak barne.
- Azenturik eta maiuskulari-kontrakorik gabea, iragazkiak, taula/JSON/CSV irteera.
- Interfazea gaztelaniaz, ingelesez, euskaraz eta asturieraz.

## Hasiera azkarra

### Windows

Deskargatu azken release-aren ZIPa, deskonprimitu eta exekutatu PowerShell edo CMDtik:

```powershell
.\PoliciaContactos.exe --help
.\PoliciaContactos search "Securitas"
.\PoliciaContactos contacts --country ES
```

Ez da .NET instalatu behar. Zure datuak erabili nahi badituzu, jarri `data` karpeta `.exe`-aren ondoan edo erabili `--data`.

### Linux/macOS

**Java 17 edo berriagoa** behar da. Release-aren ZIPetik:

```bash
cd prosegur-contact-finder-1.0.1/linux
./PoliciaContactos --help
./PoliciaContactos search "Securitas"
./PoliciaContactos contacts --country ES
```

JARa zuzenean ere exekuta dezakezu:

```bash
java -jar SecuritasContactos.jar search "Madrid" --country ES
```

### Biltegitik

```bash
scripts/build-java.sh
java -jar java/dist/SecuritasContactos.jar --help

scripts/build-dotnet.sh   # .NET SDK 8+ behar da
```

## Komandoak

| Komandoa | Azalpena |
|---|---|
| `search <terminoa...>` | Kontaktuetan eta pessoateko bilatzen du. Termino guztiek bat etorri behar dute. |
| `list` | Erregistro guztiak zerrendatzen ditu. |
| `contacts` | Kontaktuak soilik zerrendatu edo bilatu. |
| `people` | itan-pertsonak soilik zerrendatu edo bilatu. |
| `sources` | Dokumentatutako iturri ofizialak erakusten ditu. |
| `check-sources` | Sarearen bidez egiaztatzen du iturrien URLek erantzuten dutela. |
| `stats` | Datu-multzoaren estatistikak. |
| `version` | Bertsioa erakusten du. |
| `help` | Laguntza erakusten du. |

## Aukerak

| Aukera | Balioak | Azalpena |
|---|---|---|
| `--country <kodea>` | `ES`, `MX`, `US`, `global`… | Herrialde-kodearen edo izenaren arabera iragazten du. |
| `--category <kategoria>` | `office`, `customer_service`, `security`, `cash`, `alarms`, `investor_relations`… | Kontaktuak kategoriaren arabera iragazten du. |
| `--area <arloa>` | `board`, `executive`, `management`, `contact` | Pertsonak arloaren arabera iragazten du. |
| `--type <mota>` | `all`, `contacts`, `people` | Emaitza-mota mugatzen du. |
| `--limit <n>` | zenbakia; `0` = denak | Gehienezko emaitzak (50 lehenetsia). |
| `--format <formatua>` | `table`, `json`, `csv` | Irteera-formatua. |
| `--lang <hizkuntza>` | `es`, `en`, `eu`, `ast` | Interfazearen hizkuntza. |
| `--data <direktorioa>` | bidea | CSV fitxategiak dituen beste direktorio bat. |
| `--timeout <segundoak>` | zenbakia | Iturri bakoitzeko denbora `check-sources`-en (20 lehenetsia). |
| `--help`, `-h` | | Laguntza erakusten du. |
| `--version`, `-V` | | Bertsioa testeratu. |

Aukerk `--aukera balioa` eta `--aukera=balioa` onartzen dituzte.

## Adibideak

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
prosegur-contact-finder check-sources

# Estatistikak
prosegur-contact-finder stats --format json

# Interfazea euskaraz
prosegur-contact-finder --lang eu --help
```

## Irteera-formatuak

- **table** (lehenetsia): terminalean irakurtzeko taula; zutabe luzeak mozten dira.
- **json**: `query`, `count`, `data_origin` eta `results` bilaketetan; objektu/array egokiak `stats` eta `sources` komandoetan.
- **csv**: goiburua eta RFC 4180}\)-an zehar behar denean. Kalkulu-orrietarako egokia.

## Datuak

Fitxategiak `data/` karpetan dagoen:

| Fitxategia | Eremu nagusiak |
|---|---|
| `contacts.csv` | `id`, `country_code`, `country`, `organization`, `category`, `name`, `service`, `phone`, `email`, `address`, `city`, `website`, `source_url`, `notes` |
| `people.csv` | `id`, `name`, `role`, `organization`, `country_code`, `country`, `area`, `email`, `phone`, `address`, `website`, `source_url`, `bio`, `notes` |
| `sources.csv` | `id`, `title`, `url`, `type`, `last_checked`, `notes` |

### Karga-lehentasuna

1. `--data <direktorioa>` (`contacts.csv` badu).
2. `SECURITAS_DATA` ingurune-aldagaia.
3. `data/` exekutagarriaren ondoan edo goiko direktorioetan.
4. Exekutagarriaren/JAR-aren barruan integratutako datuak.

CSVak berriz konpilatu gabe eguneratu ditzakezu: jarri zure `data` karpeta binarioaren ondoan.

### Datuak eguneratzea

1. Editatu CSVak, goiburua eta identifikatzaile bakarrak mantenduz.
2. Egiaztatu balio bakoitza `source_url`-eko URLEAN.
3. Eguneratu `last_checked` `sources.csv` fitxategian.
4. Exekutatu `check-sources` esteka hautsiak detektatzeko.
5. Berriz konpilatu datuak binarioetan integratuta egon daitezen.

Soilik ofizialki Publikatu informazioa gehitu. Ez sartu datu pertsonal pribaturik, etxeko telefonorik edo anbarraturi publishesk oxeita-korreoak.

## Iturriak egiaztatzea

```bash
prosegur-contact-finder check-sources --timeout 15
```

Komandoak HTTP GET eskaerak paraleloan egiten ditu eta `[OK (200)]` edo dagokion errorea erakusten du. Interneteko konexioa behar du; gainerako komandoek sare gabe funtzionatzen dute.

## Konpilatu eta probatu

Baldintzak: JDK 17+ Java-rako eta .NET SDK 8+ Windows-erako. Java 25 eta .NET 10-rekin probatua; Maven ez da beharrezkoa.

```bash
scripts/build-all.sh          # Java + Windows
scripts/test.sh               # proba funtzionalak (sarerik gabe)
scripts/test.sh --network     # check-sources barne
scripts/package-release.sh    # ZIPa dist/release/ karpetan
```

.NET konpilazioak `win-x64` exekutagarri autosufizientea sortzen du. Beste architektura baterako:

```bash
RID=win-arm64 scripts/build-dotnet.sh
```

## Proiektuaren egitura

```
.
├── data/                  # kontaktu, persona eta iturrien CSVak
├── dotnet/                # .NET inplementazioa (Windows)
├── java/                  # Java inplementazioa (Linux/macOS)
├── linux/                 # JARra abiarazteko shell scripta
├── scripts/               # konpilazio, proba eta paketatze scriptak
├── docs/                  # README eta gida didaktikoa 4 hizkuntzatan
└── .github/               # GitHub -> GitLab ispilu workflow-a
```

## Gida didaktikoa

[Euskarazko gida didaktikoak](GUIA_DIDACTICA.eu.md) instalazioa, erabilera, irteeraren interpretazioa, datuen mantentze-lana eta arazoen konponbidea urratsez urrats azaltzen ditu. Bertsioak daude [gaztelaniaz](GUIA_DIDACTICA.md), [ingelesez](GUIA_DIDACTICA.en.md) eta [asturieraz](GUIA_DIDACTICA.ast.md).

## Biltegiak eta ispilua

- GitHub: <https://github.com/BENDER35/securitas-contact-finder>
- GitLab: <https://gitlab.com/BENDER_5000/securitas-contact-finder>

Bi biltegiak automatikoki sinkronizatzen dira norabide bietan: GitHub Actionsek GitHub-eko aldaketak GitLab-era bidaltzen ditu eta GitLab bost minutuan behin egiaztatzen duhan egindako aldaketak ekartzeko; gainera, GitLab-en push ispilu natiboak GitLab-eko aldaketak GitHub-era errepikatzen ditu. Fusio-gatazkek prozesua gelditzen dute eskuzebabkan.

## Oharra

Proiektu hau ez dago ofizialki Securitas-en lotuta. Datuak orrialde publikak bildu dira eta aldatu daitezke. Egiaztatu informazioa jatorrizko iturrian erabili aurretik. Errespetatu datuen babeserako legea eta erabili kontaktuak helburu legitimoetarako soilik.

## Lizentzia

MIT. Ikusi [LICENSE](../LICENSE).

---

## Lege-oharra

- **Izaki ez-ofiziala:** Proiektu hau herritarren ekimen informatiboa da, eta ez du loturarik datuak biltzen diren administrazio, erakunde edo enpresarekin. Ez da arreta edo tramiteetarako bide ofizial bat.
- **Egiazintasuna eta eguneratzea:** Datuak iturri publiko eta ofizialetatik datoz, hala adierazita dagoenean, baina akatsak izan ditzakete edo eguneratu gabe gelditu daitezke aurretiko abisurik gabe. Egiaztatu informazioa beti iturri ofizialean, erabilera ofizial edo garrantzitsuren aurretik.
- **Datu pertsonalak:** Harremanetarako datu publikoak bakarrik sartzen dira (kargu publikoak, zentralitako eta zerbitzuetako telefonoak, eta erakunde-webguneak). Kaltetutako pertsona bazara eta zure datuen zuzenketa, eguneratzea edo ezabatzea eskatu nahi baduzu, ireki *issue* bat biltegi honetan edo jarri harremanetan proiektuaren titularrarekin. Tratamendua (EB) 2016/679 Erregelamenduaren (DBEO/GDPR) eta 3/2018 Lege Organikoaren (LOPDGDD) arabera egiten da.
- **Jabetza intelektuala eta berrerabilpena:** Kodea `LICENSE` fitxategian adierazitako lizentziaren babesean banatzen da, halakorik badago. Hirugarrenen datuak eta edukiak dagozkien titularrenak dira, eta iturri bakoitzak argitaratutako baldintzak errespetatuz berrerabili behar dira (adibidez, open data baldintzak edo ODbL lizentzia, hala dagokionean).
- **Erantzukizuna:** Egilea ez da informazioaren erabileraz, horretan oinarritutako erabakietatik sortutako kalteez, ezta estekatutako guneetako edukiez ere erantzule egiten. Proiektu hau erabiltzeak lege-oharra onartzea dakar.
- **Larrialdiak eta curriculumak bidaltzea:** Ez erabili direktorio honetako telefonoak, helbide elektronikoak ezta helbideak ere larrialdietarako edo erakunderen edo enpresaren giza baliabideen sailera zure curriculuma bidaltzeko. Larrialdi-kasu batean deitu 112 zenbakira edo jarri harremanetan zuzenean dagokion zerbitzu ofizialarekin, eta zure curriculuma bidaltzeko erabili erakunde edo enpresa bakoitzaren lan-kanal ofizialak bakarrik. Proiektu hau informazio-direktorio bat baino ez da, eta ez da arreta, izapide edo langileen hautaketarako bide ofizial bat.

<!-- email-linkedin-v1.1.0 -->
## Posta elektronikoaren eta LinkedInen bidezko bilaketa (v1.1.0, 2026-12-13)

Serie honetako datu-base guztiek posta elektronikoaren eta LinkedIn kontuaren bidezko bilaketa onartzen dute. Mendekotasunik gabeko tresna komun:

```bash
python3 buscar_contactos.py --email testua
python3 buscar_contactos.py --linkedin enpresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

`email_verificacion` zutabeak posta bakoitzaren egoera erakusten du (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) eta `linkedin` zutabeak egiaztatutako enpresa orria dauka existitzen bada. Xehetasunak: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
