# Verificación email + LinkedIn — paginas_amarillas_securitas (v1.1.0, 2026-12-13)

Actualización masiva de la serie `paginas_amarillas_*`: búsqueda por correo y LinkedIn, verificación de correos e importación desde `sc_env_can (open)/enviados.json`.

- LinkedIn corporativo asignado: `https://www.linkedin.com/company/securitases`
- Filas con LinkedIn tras la actualización: 2
- Correos con MX correcto en esta pasada: 0
- Correos importados desde enviados.json: 0

## Correos con sintaxis inválida (revisar)

- ` 1`
- ` 10`
- ` 105`
- ` 12`
- ` 1200`
- ` 15`
- ` 2`
- ` 248`
- ` 250`
- ` 28`
- ` 41`
- ` 5`
- ` 500`
- ` 526`
- ` 74`
- ` 77`
- ` Chicago`
- ` London`
- ` Los Angeles`
- ` New York`
- ` global`
- `+34900123456`
- `+34912345678`
- `900123456`
- `912345678`
- `944123456`
- `957123456`
- `965123456`
- `968123456`

## Ficheros de datos

- CSV `data/contacts.csv`: 30 filas, 1 con LinkedIn
- CSV `data/people.csv`: 24 filas, 1 con LinkedIn

## Avisos

- Los datos de people.csv/contacts.csv preexistentes son de ejemplo (Juan Perez, telefono ficticio 912345678): marcados en la verificacion; sustituir por datos oficiales reales.

## Idiomas de documentación

- es: `README.md`
- en: `docs/README.en.md`
- eu: `docs/README.eu.md`
- ast: `docs/README.ast.md`

## Búsqueda por correo / LinkedIn

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```


Nota: `email_verificacion` = `ok_mx` (sintaxis + MX), `sintaxis_ok_sin_mx`, `sintaxis_invalida` o `sin_correo_publicado`. La titularidad de los correos importados desde enviados.json se infiere del localpart/dominio y debe confirmarse en la fuente oficial. No se han añadido perfiles personales de LinkedIn sin verificación concluyente.
