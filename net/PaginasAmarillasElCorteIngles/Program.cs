using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace PaginasAmarillasElCorteIngles;

// Clase resultado
public class Resultado
{
    public string Empresa { get; set; } = string.Empty;
    public string TipoBusqueda { get; set; } = string.Empty;
    public Dictionary<string, string> Informacion { get; set; } = new();
}

// Clases principales usando top-level statements
public static class Programa
{
    // Directorios de datos
    private static readonly string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
    private static readonly string resultsDir = Path.Combine(Directory.GetCurrentDirectory(), "results");

    // Lista de empresas del grupo El Corte Inglés y filiales
    private static readonly List<string> empresasGrupo = new()
    {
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
    };

    public static void Main(string[] args)
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("Páginas Amarillas de la Empresa El Corte Inglés");
        Console.WriteLine("=========================================");
        Console.WriteLine();

        // Crear directorios si no existen
        Directory.CreateDirectory(dataDir);
        Directory.CreateDirectory(resultsDir);

        // Mostrar opciones
        Console.WriteLine("Opciones:");
        Console.WriteLine("1. Buscar datos de contacto");
        Console.WriteLine("2. Buscar personas de referencia");
        Console.WriteLine("3. Buscar ambas cosas");
        Console.WriteLine("4. Salir");

        Console.Write("\nSeleccione una opción (1-4): ");
        var opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1":
                BuscarContactos();
                break;
            case "2":
                BuscarPersonasReferencia();
                break;
            case "3":
                BuscarContactos();
                BuscarPersonasReferencia();
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Opción no válida. Intente de nuevo.");
                break;
        }

        Console.WriteLine();
        Console.WriteLine("Operación completada. Los resultados se han guardado en la carpeta 'results'.");
    }

    /// <summary>
    /// Busca datos de contacto de las empresas del grupo.
    /// </summary>
    private static void BuscarContactos()
    {
        Console.WriteLine("\n--- Buscando datos de contacto ---");
        var todosResultados = new List<Resultado>();

        foreach (var empresa in empresasGrupo)
        {
            Console.WriteLine($"\nBuscando: {empresa}...");
            try
            {
                var resultados = BuscarEnPaginasAmarillas(empresa, "contacto");
                todosResultados.AddRange(resultados);

                // Pequeña pausa para no saturar
                Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error al buscar {empresa}: {ex.Message}");
            }
        }

        // Guardar resultados
        var archivoSalida = Path.Combine(resultsDir, $"contactos_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(archivoSalida, JsonSerializer.Serialize(todosResultados, jsonOptions));
        Console.WriteLine($"\nSe encontraron {todosResultados.Count} resultados de contacto.");
        Console.WriteLine($"Guardados en: {archivoSalida}");
    }

    /// <summary>
    /// Busca personas de referencia de las empresas del grupo.
    /// </summary>
    private static void BuscarPersonasReferencia()
    {
        Console.WriteLine("\n--- Buscando personas de referencia ---");
        var todosResultados = new List<Resultado>();

        foreach (var empresa in empresasGrupo)
        {
            Console.WriteLine($"\nBuscando persona de referencia para: {empresa}...");
            try
            {
                var resultados = BuscarEnPaginasAmarillas(empresa, "referencia");
                todosResultados.AddRange(resultados);

                // Pequeña pausa para no saturar
                Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error al buscar persona de referencia de {empresa}: {ex.Message}");
            }
        }

        // Guardar resultados
        var archivoSalida = Path.Combine(resultsDir, $"personas_referencia_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(archivoSalida, JsonSerializer.Serialize(todosResultados, jsonOptions));
        Console.WriteLine($"\nSe encontraron {todosResultados.Count} resultados de personas de referencia.");
        Console.WriteLine($"Guardados en: {archivoSalida}");
    }

    /// <summary>
    /// Realiza la búsqueda en Páginas Amarillas (simulación/placeholder).
    /// En un escenario real, esto integraría con APIs web o servicios de scraping.
    /// </summary>
    private static List<Resultado> BuscarEnPaginasAmarillas(string empresa, string tipoBusqueda)
    {
        // Datos simulados por empresa
        var simulaciones = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>
        {
            ["El Corte Inglés"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 00",
                    ["email"] = "atencion.cliente@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Juan García",
                    ["cargo"] = "Director de Relaciones Corporativas",
                    ["telefono"] = "91 305 12 34"
                }
            },
            ["El Corte Inglés Viajes"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "902 400 200",
                    ["email"] = "viajes@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "María López",
                    ["cargo"] = "Jefa de Ventas de Viajes",
                    ["telefono"] = "91 305 12 35"
                }
            },
            ["El Corte Inglés Tecnología"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 01",
                    ["email"] = "tecnologia@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Pedro Martínez",
                    ["cargo"] = "Director de Tecnología",
                    ["telefono"] = "91 305 12 36"
                }
            },
            ["El Corte Inglés Moda"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 02",
                    ["email"] = "moda@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Laura Gómez",
                    ["cargo"] = "Directora de Moda",
                    ["telefono"] = "91 305 12 37"
                }
            },
            ["El Corte Inglés Hogar"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 03",
                    ["email"] = "hogar@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Carlos Rodríguez",
                    ["cargo"] = "Director de Hogar",
                    ["telefono"] = "91 305 12 38"
                }
            },
            ["El Corte Inglés Alimentación"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 04",
                    ["email"] = "alimentacion@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Sara Fernández",
                    ["cargo"] = "Directora de Alimentación",
                    ["telefono"] = "91 305 12 39"
                }
            },
            ["Cash & Carry"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "900 123 456",
                    ["email"] = "cash@corteingles.es",
                    ["direccion"] = "Polígono Industrial La Serna"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Antonio Martín",
                    ["cargo"] = "Gerente Cash & Carry",
                    ["telefono"] = "91 305 12 40"
                }
            },
            ["Compondo"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 05",
                    ["email"] = "compondo@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Beatriz Díaz",
                    ["cargo"] = "Directora Compondo",
                    ["telefono"] = "91 305 12 41"
                }
            },
            ["Médica go"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "900 123 457",
                    ["email"] = "medica@corteingles.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Dr. José Martínez",
                    ["cargo"] = "Director Médica go",
                    ["telefono"] = "91 305 12 42"
                }
            },
            ["FloraQueen"] = new Dictionary<string, Dictionary<string, string>>
            {
                ["contacto"] = new Dictionary<string, string>
                {
                    ["telefono"] = "91 305 10 06",
                    ["email"] = "flora@floraqueen.es",
                    ["direccion"] = "Gran Vía, 28"
                },
                ["referencia"] = new Dictionary<string, string>
                {
                    ["nombre"] = "Elena García",
                    ["cargo"] = "Directora FloraQueen",
                    ["telefono"] = "91 305 12 43"
                }
            }
        };

        if (simulaciones.TryGetValue(empresa, out var empresaData))
        {
            if (empresaData.TryGetValue(tipoBusqueda, out var info))
            {
                return new List<Resultado> { new Resultado
                {
                    Empresa = empresa,
                    TipoBusqueda = tipoBusqueda,
                    Informacion = info
                }};
            }
        }

        // Default - empresa no encontrada
        return new List<Resultado> { newResultadoDesconocido(empresa, tipoBusqueda) };
    }

    private static Resultado newResultadoDesconocido(string empresa, string tipoBusqueda)
    {
        return new Resultado
        {
            Empresa = empresa,
            TipoBusqueda = tipoBusqueda,
            Informacion = new Dictionary<string, string>
            {
                ["telefono"] = "No disponible",
                ["email"] = "No disponible",
                ["direccion"] = "No disponible"
            }
        };
    }
}