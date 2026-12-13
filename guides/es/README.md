# Páginas Amarillas de la Empresa El Corte Inglés

## Descripción general
Este programa permite buscar datos de contacto y personas de referencia de la empresa Grupo El Corte Inglés y sus filiales a través de directorios empresariales (Páginas Amarillas).

## Características
- Búsqueda de datos de contacto (teléfono, email, dirección)
- Búsqueda de personas de referencia (nombre, cargo, teléfono)
- Compatible con todas las filiales del grupo El Corte Inglés
- Genera archivos JSON con los resultados
- Interfaz de línea de comandos intuitiva

## Requisitos previos

### Versión Windows (.NET)
- .NET 8 SDK o superior
- Sistema operativo Windows 10/11

### Versión Linux (Java)
- Java Development Kit (JDK) 17 o superior
- Maven (opcional, para compilación)
- Sistema operativo Linux (tested en Ubuntu/Debian/Fedora)

## Instalación

### Versión Windows (.NET)
1. Descargar o clonar el repositorio
2. Ejecutar: `dotnet run` desde la carpeta `net/PaginasAmarillasElCorteIngles`
3. O compilar y ejecutar: `dotnet build` seguido de `dotnet run`

### Versión Linux (Java)
1. Descargar o clonar el repositorio
2. Entrar en la carpeta: `cd java/PaginaAmarillasElCorteIngles`
3. Compilar: `mvn compile`
4. Ejecutar: `mvn exec:java`

## Uso
Al ejecutar el programa, se mostrarán las siguientes opciones:

1. **Buscar datos de contacto** - Obtiene teléfonos, emails y direcciones
2. **Buscar personas de referencia** - Obtiene nombres y cargos de contacto
3. **Buscar ambas cosas** - Ejecuta ambas búsquedas
4. **Salir** - Cierra el programa

Los resultados se guardarán automáticamente en la carpeta `results` con nombre de archivo que incluye la fecha y hora.

## Empresas incluidas
El programa busca en las siguientes empresas del grupo El Corte Inglés:
- El Corte Inglés
- El Corte Inglés Viajes
- El Corte Inglés Tecnología
- El Corte Inglés Moda
- El Corte Inglés Hogar
- El Corte Inglés Alimentación
- Cash & Carry
- Compondo
- Médica go
- FloraQueen

## Notas
- La búsqueda actual utiliza datos simulados. Para integración real con Páginas Amarillas, es necesario implementar APIs web o servicios de scraping.
- Se recomienda una pausa entre búsquedas para evitar límites de tasa en el servicio.
- Los resultados se guardan en formato JSON para facilitar su procesamiento posterior.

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
