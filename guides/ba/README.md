# Páginas Amariles de la Empresa El Corte Inglés

## Resumen general
Este programa permite buscar datos de contacto y persons de referencia de la empresa Grupu El Corte Inglés y les sos filialeries dientro de los Directorios Empresariales (Páginas Amariles).

## Característiques
- Búsqueda de datos de contacto (teléfonu, email, dirección)
- Búsqueda de persons de referencia (name, cargo, teléfonu)
- Compatible con toles filialeries del Grupu El Corte Inglés
- Genera ficheros JSON cola resultados
- Interfaz de lliña de comandos intuitiva

## Requisitos prévios

### Versión Windows (.NET)
- .NET 8 SDK o superior
- Sistemu operativu Windows 10/11

### Versión Linux (Java)
- Java Development Kit (JDK) 17 o superior
- Maven (opcional, pa kompilación)
- Sistemu operativu Linux (proba en Ubuntu/Debian/Fedora)

## Instalación

### Versión Windows (.NET)
1. Descargar o clonar el repositorio
2. Ejecutar: `dotnet run` desde la carpeta `net/PaginasAmarillasElCorteIngles`
3. O compilar y ejecutar: `dotnet build` seguido de `dotnet run`

### Versión Linux (Java)
1. Descargar o clonar el repositorio
2. Entrar na carpeta: `cd java/PaginaAmarillasElCorteIngles`
3. Compilar: `mvn compile`
4. Executar: `mvn exec:java`

## Uso
Al executar el programa, ensinye options:

1. **Buscar datos de contacto** - Obté telefuones, emails y direiciones
2. **Buscar persons de referencia** - Obté names y cargos de contautu
3. **Buscar les dues coses** - Ejecuta les dos búsquedas
4. **Salir** - Cierra el programa

Los resultados artisan guardándose automática na carpeta `results` cola nome de fichero que incluye la fecha y hora.

## Empresas incluíes
El programa busca nelos siguientes empresaries del Grupu El Corte Inglés:
- El Corte Inglés
- El Corte Inglés Viaxes
- El Corte Inglés Tecnoloxía
- El Corte Inglés Moda
- El Corte Inglés Home
- El Corte Inglés Alimentación
- Cash & Carry
- Compondo
- Médica go
- FloraQueen

## Notes
- La búsqueda actual ye datos simulados. Pa integración real coles Páginas Amariles, ye necesaria la implementación d'API web o dientro de servicios de scraping.
- Ye recomendable una pausa entre busquedes pa evitar llímits de taxa dientro del serviciu.
- Los resultados artisan guardándose cola forma JSON dientro facilitar el posterior procesamientu.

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
