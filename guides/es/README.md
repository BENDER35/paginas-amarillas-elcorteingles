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