# Verificación email + LinkedIn — paginas_amarillas_elcorteingles (v1.1.0, 2026-12-13)

Actualización masiva de la serie `paginas_amarillas_*`: búsqueda por correo y LinkedIn, verificación de correos e importación desde `sc_env_can (open)/enviados.json`.

- LinkedIn corporativo asignado: `https://www.linkedin.com/company/elcorteingles`
- Filas con LinkedIn tras la actualización: 0
- Correos con MX correcto en esta pasada: 0
- Correos importados desde enviados.json: 0

## Ficheros de datos

- Base creada desde el código: 11 correos (alimentacion@corteingles.es, atencion.cliente@corteingles.es, cash@corteingles.es, compondo@corteingles.es, flora@floraqueen.es, hogar@corteingles.es, medica@corteingles.es, moda@corteingles.es, tecnologia@corteingles.es, viajeces@corteingles.es)

## Avisos

- Base de datos creada extrayendo los correos que ya constaban en el codigo (sin anadir ninguno nuevo).

## Idiomas de documentación

- es: `guides/es/README.md`
- en: `guides/en/README.md`
- eu: `guides/eus/README.md`
- ast: `guides/ba/README.md`

## Búsqueda por correo / LinkedIn

```bash
python3 buscar_contactos.py --email texto
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```


Nota: `email_verificacion` = `ok_mx` (sintaxis + MX), `sintaxis_ok_sin_mx`, `sintaxis_invalida` o `sin_correo_publicado`. La titularidad de los correos importados desde enviados.json se infiere del localpart/dominio y debe confirmarse en la fuente oficial. No se han añadido perfiles personales de LinkedIn sin verificación concluyente.
