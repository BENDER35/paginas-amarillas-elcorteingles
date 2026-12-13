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