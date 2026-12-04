using System.Text;
using StoogeSort.Consola;

// Para que se vean bien los acentos, la ñ y símbolos como Θ y ².
Console.OutputEncoding = Encoding.UTF8;

#if DEBUG
// R-35: en modo Debug el compilador no optimiza el código, así que los tiempos no sirven para comparar.
Console.WriteLine("AVISO: el programa se compiló en modo Debug. Los tiempos NO son representativos.");
Console.WriteLine("       Para medir de verdad, ejecútalo en modo Release (dotnet run -c Release).");
Console.WriteLine();
#endif

bool salir = false;
while (!salir)
{
    // Menú principal (R-34).
    Console.WriteLine();
    Console.WriteLine("=== BENCHMARK DE STOOGE SORT ===");
    Console.WriteLine("1) Benchmark de Stooge Sort (tamaños y escenarios)");
    Console.WriteLine("2) Comparación con otros algoritmos");
    Console.WriteLine("3) Ejecutar ambos");
    Console.WriteLine("0) Salir");

    bool opcionValida = false;
    while (!opcionValida)
    {
        Console.Write("Elige una opción: ");
        string? opcion = Console.ReadLine();

        // Si ya no hay más entrada (por ejemplo, al usar una tubería), se sale.
        if (opcion == null)
        {
            salir = true;
            break;
        }

        opcionValida = true;
        try
        {
            switch (opcion.Trim())
            {
                case "1":
                    Benchmark.EjecutarBenchmarkStooge();
                    break;
                case "2":
                    Benchmark.EjecutarComparacion();
                    break;
                case "3":
                    Benchmark.EjecutarBenchmarkStooge();
                    Benchmark.EjecutarComparacion();
                    break;
                case "0":
                    salir = true;
                    Console.WriteLine("Hasta luego.");
                    break;
                default:
                    // Opción inválida: se avisa y se vuelve a pedir.
                    Console.WriteLine("Opción no válida. Escribe 1, 2, 3 o 0.");
                    opcionValida = false;
                    break;
            }
        }
        catch (Exception ex)
        {
            // R-06: el programa no se cierra por un error.
            Console.WriteLine();
            Console.WriteLine("Ocurrió un error inesperado: " + ex.Message);
        }
    }
}
