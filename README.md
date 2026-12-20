# Paginas Amarillas Elcorteingles

Direutoriu llocal de contactos (serie Páxines Amarilles). Documentación disponible n'español, English, euskera y asturianu/bable.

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

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada **`v2026.12.20-lowres`** pensada para equipos con pocos recursos o hardware antiguo.

### Qué incluye (cuando aplica)
- `*-lowres-linux-x86_64.zip` / `.tar.gz`: paquete portable para Linux (incluye scripts `.py`/`.sh`, `.jar` Java si existe, y datos). Funciona en PCs antiguos con Linux 32/64-bit y pocos recursos.
- `*_lowres_amd64.deb`: paquete Debian/Ubuntu (amd64) que instala el contenido en `/opt/<app>/` y un lanzador en `/usr/local/bin/`.
- Para repos con Java: se incluye JAR ejecutable (`java -jar ...`) compatible con JRE 8+ (apto para equipos antiguos).
- Para repos con Python: script ejecutable con Python 3 (sin dependencias pesadas).
- Para repos con .NET: se incluye código fuente y se recomienda la build framework-dependent para bajo consumo; binarios self-contained solo en arquitecturas soportadas.

### Recomendaciones para equipos antiguos / bajos recursos
- Linux: usar el `.deb` o el `.tar.gz` portable. Preferir el JAR/script (mínimo consumo de RAM).
- Windows antiguo: usar el `.jar` con JRE 8+ o el `.exe` si se incluye.
- Evitar ejecutar varias búsquedas en paralelo; usar `--help` para opciones de límite.
- No requiere GPU ni servicios en segundo plano.

---

## Versión para Linux de bajos recursos / equipos antiguos (release aparte)

Se publica una release separada con artefactos pensados para equipos con pocos recursos o hardware antiguo (x86_64 compatible):

- `busq-git-lowres-linux-x86_64.zip` / `.tar.gz`: incluye `ghrepos` (binario Linux x86_64 autocontenido, no requiere Python instalado) y `ghrepos.py` (script).
- `busq-git-lowres_2026.12.20_amd64.deb`: paquete Debian/Ubuntu que instala `ghrepos` y `ghrepos.py` en `/usr/local/bin/`.

Notas para equipos antiguos/bajos recursos:
- Preferir el binario `ghrepos` (un solo archivo, sin dependencias de Python).
- Usar `--mode tarball` (por defecto) en lugar de `clone` para evitar descargar historial git completo.
- Limitar resultados con `--limit` y descargar bajo demanda.
- No requiere GUI ni librerías externas; funciona en terminal mínima.

