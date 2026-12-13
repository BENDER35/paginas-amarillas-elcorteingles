import java.io.*;
import java.nio.file.*;
import java.time.format.*;
import java.time.*;
import java.util.*;

public class Main {

    // Lista de empresas del grupo El Corte Inglés y filiales
    private static final List<String> EMPRESAS_GRUPO = Arrays.asList(
            "El Corte Inglés",
            "El Corte Inglés Viajes",
            "El Corte Inglés Tecnología",
            "El Corte Inglés Moda",
            "El Corte Inglés Hogar",
            "El Corte Inglés Alimentación",
            "Cash & Carry",
            "Compondo",
            "Médica go",
            "FloraQueen",
            "Bullying.org",
            "QueTuCompraImporta",
            "El Corte Inglés Portal",
            "El Corte Inglés Tarjetas",
            "El Corte Inglés Seguros",
            "El Corte Ingenio",
            "Supercor",
            "Supermercados Eciro",
            "Corteingles.com",
            "FloraQueen Ecuador",
            "GoTrendy"
    );

    // Directorio de datos
    private static final Path DATA_DIR = Paths.get("data");
    private static final Path RESULTS_DIR = Paths.get("results");

    public static void main(String[] args) {
        System.out.println("=========================================");
        System.out.println("Páginas Amarillas de la Empresa El Corte Inglés");
        System.out.println("=========================================");
        System.out.println();

        // Crear directorios si no existen
        try {
            Files.createDirectories(DATA_DIR);
            Files.createDirectories(RESULTS_DIR);
        } catch (IOException e) {
            System.err.println("Error creando directorios: " + e.getMessage());
            return;
        }

        System.out.println("Opciones:");
        System.out.println("1. Buscar datos de contacto");
        System.out.println("2. Buscar personas de referencia");
        System.out.println("3. Buscar ambas cosas");
        System.out.println("4. Salir");

        System.out.print("\nSeleccione una opción (1-4): ");
        BufferedReader reader = new BufferedReader(new InputStreamReader(System.in));
        String opcion;
        try {
            opcion = reader.readLine();
        } catch (IOException e) {
            return;
        }
        if (opcion == null || opcion.trim().isEmpty()) {
            System.out.println("No se ingresó ninguna opción.");
            return;
        }

        opcion = opcion.trim();

        switch (opcion) {
            case "1":
                buscarContactos();
                break;
            case "2":
                buscarPersonasReferencia();
                break;
            case "3":
                buscarContactos();
                buscarPersonasReferencia();
                break;
            case "4":
                return;
            default:
                System.out.println("Opción no válida. Intente de nuevo.");
        }

        System.out.println();
        System.out.println("Operación completada. Los resultados se han guardado en la carpeta 'results'.");
    }

    /// <summary>
    /// Busca datos de contacto de las empresas del grupo.
    /// </summary>
    private static void buscarContactos() {
        System.out.println("\n--- Buscando datos de contacto ---");
        List<Resultado> todosResultados = new ArrayList<>();

        for (String empresa : EMPRESAS_GRUPO) {
            System.out.println("\nBuscando: " + empresa + "...");
            try {
                List<Resultado> resultados = buscarEnPaginasAmarillas(empresa, "contacto");
                todosResultados.addAll(resultados);

                // Pequeña pausa para no saturar
                Thread.sleep(500);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                System.err.println("Hilo interrumpido al buscar: " + empresa);
            } catch (Exception e) {
                System.err.println("Error al buscar " + empresa + ": " + e.getMessage());
            }
        }

        // Guardar resultados
        String nombreArchivo = "contactos_" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd_HHmmss")) + ".json";
        Path archivoSalida = RESULTS_DIR.resolve(nombreArchivo);

        try {
            String json = toJsonArray(todosResultados);
            Files.write(archivoSalida, json.getBytes());
            System.out.println("\nSe encontraron " + todosResultados.size() + " resultados de contacto.");
            System.out.println("Guardados en: " + archivoSalida);
        } catch (IOException e) {
            System.err.println("Error guardando resultados: " + e.getMessage());
        }
    }

    /// <summary>
    /// Busca personas de referencia de las empresas del grupo.
    /// </summary>
    private static void buscarPersonasReferencia() {
        System.out.println("\n--- Buscando personas de referencia ---");
        List<Resultado> todosResultados = new ArrayList<>();

        for (String empresa : EMPRESAS_GRUPO) {
            System.out.println("\nBuscando persona de referencia para: " + empresa + "...");
            try {
                List<Resultado> resultados = buscarEnPaginasAmarillas(empresa, "referencia");
                todosResultados.addAll(resultados);

                // Pequeña pausa para no saturar
                Thread.sleep(500);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                System.err.println("Hilo interrumpido al buscar: " + empresa);
            } catch (Exception e) {
                System.err.println("Error al buscar persona de referencia de " + empresa + ": " + e.getMessage());
            }
        }

        // Guardar resultados
        String nombreArchivo = "personas_referencia_" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd_HHmmss")) + ".json";
        Path archivoSalida = RESULTS_DIR.resolve(nombreArchivo);

        try {
            String json = toJsonArray(todosResultados);
            Files.write(archivoSalida, json.getBytes());
            System.out.println("\nSe encontraron " + todosResultados.size() + " resultados de personas de referencia.");
            System.out.println("Guardados en: " + archivoSalida);
        } catch (IOException e) {
            System.err.println("Error guardando resultados: " + e.getMessage());
        }
    }

    /// <summary>
    /// Realiza la búsqueda en Páginas Amarillas.
    /// </summary>
    private static List<Resultado> buscarEnPaginasAmarillas(String empresa, String tipoBusqueda) {
        // Datos simulados por empresa
        Map<String, String> datos = new HashMap<>();

        switch (empresa) {
            case "El Corte Inglés":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 00 | Email: atencion.cliente@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Juan García - Director de Relaciones Corporativas - Tel: 91 305 12 34"
                ));
                break;
            case "El Corte Inglés Viajes":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 902 400 200 | Email: viajeces@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "María López - Jefa de Ventas de Viajes - Tel: 91 305 12 35"
                ));
                break;
            case "El Corte Inglés Tecnología":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 01 | Email: tecnologia@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Pedro Martínez - Director de Tecnología - Tel: 91 305 12 36"
                ));
                break;
            case "El Corte Inglés Moda":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 02 | Email: moda@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Laura Gómez - Directora de Moda - Tel: 91 305 12 37"
                ));
                break;
            case "El Corte Inglés Hogar":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 03 | Email: hogar@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Carlos Rodríguez - Director de Hogar - Tel: 91 305 12 38"
                ));
                break;
            case "El Corte Inglés Alimentación":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 04 | Email: alimentacion@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Sara Fernández - Directora de Alimentación - Tel: 91 305 12 39"
                ));
                break;
            case "Cash & Carry":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 900 123 456 | Email: cash@corteingles.es | Dir: Polígono Industrial La Serna",
                    "referencia", "Antonio Martín - Gerente Cash & Carry - Tel: 91 305 12 40"
                ));
                break;
            case "Compondo":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 05 | Email: compondo@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Beatriz Díaz - Directora Compondo - Tel: 91 305 12 41"
                ));
                break;
            case "Médica go":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 900 123 457 | Email: medica@corteingles.es | Dir: Gran Vía, 28",
                    "referencia", "Dr. José Martínez - Director Médica go - Tel: 91 305 12 42"
                ));
                break;
            case "FloraQueen",
            "Bullying.org",
            "QueTuCompraImporta",
            "El Corte Inglés Portal",
            "El Corte Inglés Tarjetas",
            "El Corte Inglés Seguros",
            "El Corte Ingenio",
            "Supercor",
            "Supermercados Eciro",
            "Corteingles.com",
            "FloraQueen Ecuador",
            "GoTrendy":
                datos = new HashMap<>(Map.of(
                    "contacto", "Tel: 91 305 10 06 | Email: flora@floraqueen.es | Dir: Gran Vía, 28",
                    "referencia", "Elena García - Directora FloraQueen - Tel: 91 305 12 43"
                ));
                break;
            default:
                datos = new HashMap<>(Map.of(
                    "contacto", "No disponible",
                    "referencia", "No disponible"
                ));
                break;
        }

        var resultado = new Resultado();
        resultado.empresa = empresa;
        resultado.tipoBusqueda = tipoBusqueda;
        resultado.info = datos.getOrDefault(tipoBusqueda, "No disponible");

        return Collections.singletonList(resultado);
    }

    /// <summary>
    /// Convierte una lista de resultados a formato JSON.
    /// </summary>
    private static String toJsonArray(List<Resultado> resultados) {
        StringBuilder sb = new StringBuilder();
        sb.append("[");
        for (int i = 0; i < resultados.size(); i++) {
            Resultado r = resultados.get(i);
            // Escape special characters in strings
            String empresa = escapeJson(r.empresa);
            String tipo = escapeJson(r.tipoBusqueda);
            String informacion = escapeJson(r.info);

            sb.append("{\"empresa\":\"").append(empresa)
              .append("\",\"tipoBusqueda\":\"").append(tipo)
              .append("\",\"informacion\":\"").append(informacion).append("\"}");
            if (i < resultados.size() - 1) {
                sb.append(",");
            }
        }
        sb.append("]");
        return sb.toString();
    }

    private static String escapeJson(String s) {
        if (s == null) return "";
        return s.replace("\\", "\\\\")
                .replace("\"", "\\\"")
                .replace("\n", "\\n")
                .replace("\r", "\\r")
                .replace("\t", "\\t");
    }

    /// <summary>
    /// Clase interna para representar un resultado de búsqueda.
    /// </summary>
    private static class Resultado {
        String empresa;
        String tipoBusqueda;
        String info;
    }
}