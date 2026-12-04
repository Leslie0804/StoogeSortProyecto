using System.Globalization;

namespace StoogeSort.Consola;

/// <summary>
/// Mide los algoritmos y muestra las tablas de resultados (R-36 a R-39).
/// </summary>
public static class Benchmark
{
    // ------------------------------------------------------------------
    // Configuración común de las mediciones (R-36)
    // ------------------------------------------------------------------
    private static readonly int[] Tamanos = { 100, 250, 500, 1000, 2000 };
    private static readonly string[] Escenarios = { "Aleatorio", "Ordenado", "Invertido" };
    private const int Repeticiones = 3;
    private const int Semilla = 12345;
    private const int ValorMaximo = 1_000_000;
    private const int TamanoCalentamiento = 100;

    // Los números se escriben con coma de miles y punto decimal (por ejemplo 1,234.567).
    private static readonly CultureInfo Formato = CultureInfo.InvariantCulture;

    /// <summary>
    /// Resultado promedio de medir un algoritmo con un tamaño y un escenario.
    /// </summary>
    private class Resultado
    {
        public string Algoritmo = "";
        public string Complejidad = "";
        public int N;
        public string Escenario = "";
        public double TiempoMs;       // Promedio de las repeticiones
        public double Ticks;          // Promedio de las repeticiones
        public long Comparaciones;
        public long Intercambios;
        public long Llamadas;
        public int ProfundidadMaxima;
        public bool Ordenado;
    }

    /// <summary>
    /// Un algoritmo para medir: su nombre, su complejidad y el método que ordena.
    /// </summary>
    private class Algoritmo
    {
        public string Nombre;
        public string Complejidad;
        public Func<int[], MetricasOrdenamiento> Ordenar;

        public Algoritmo(string nombre, string complejidad, Func<int[], MetricasOrdenamiento> ordenar)
        {
            Nombre = nombre;
            Complejidad = complejidad;
            Ordenar = ordenar;
        }
    }

    // Los cuatro algoritmos, todos con la misma regla de comparación para int.
    private static readonly Algoritmo Stooge =
        new Algoritmo("Stooge Sort", "Θ(n^2.71)", OrdenarConStooge);
    private static readonly Algoritmo Burbuja =
        new Algoritmo("Bubble Sort", "O(n²)", OrdenarConBurbuja);
    private static readonly Algoritmo Mezcla =
        new Algoritmo("Merge Sort", "O(n log n)", OrdenarConMezcla);
    private static readonly Algoritmo Rapido =
        new Algoritmo("Quick Sort", "O(n log n) promedio, O(n²) peor caso", OrdenarConRapido);

    private static MetricasOrdenamiento OrdenarConStooge(int[] datos) =>
        OrdenadorStooge.Ordenar(datos, Comparadores.Enteros, true);
    private static MetricasOrdenamiento OrdenarConBurbuja(int[] datos) =>
        OtrosAlgoritmos.OrdenarBurbuja(datos, Comparadores.Enteros);
    private static MetricasOrdenamiento OrdenarConMezcla(int[] datos) =>
        OtrosAlgoritmos.OrdenarPorMezcla(datos, Comparadores.Enteros);
    private static MetricasOrdenamiento OrdenarConRapido(int[] datos) =>
        OtrosAlgoritmos.OrdenarRapido(datos, Comparadores.Enteros);

    // ==================================================================
    // PARTE 1: BENCHMARK DE STOOGE SORT (R-37)
    // ==================================================================
    public static void EjecutarBenchmarkStooge()
    {
        Console.WriteLine();
        Console.WriteLine("=== PARTE 1: BENCHMARK DE STOOGE SORT ===");
        MostrarConfiguracion();

        Calentar(Stooge);

        List<Resultado> resultados = new List<Resultado>();
        foreach (int n in Tamanos)
        {
            foreach (string escenario in Escenarios)
            {
                int[] datos = CrearDatos(n, escenario);
                resultados.Add(Medir(Stooge, datos, escenario));
            }
        }
        LimpiarLineaDeProgreso();

        // Tabla de resultados.
        string[] encabezados =
        {
            "n", "Escenario", "Tiempo (ms)", "Ticks", "Comparaciones", "C(n)\nesperado", "¿Coincide?",
            "Intercambios", "Llamadas", "Profundidad\nmáx.", "ns por\ncomparación", "Ordenado"
        };
        bool[] aLaDerecha = { true, false, true, true, true, true, false, true, true, true, true, false };

        List<string[]> filas = new List<string[]>();
        foreach (Resultado r in resultados)
        {
            long esperado = ComparacionesEsperadas(r.N);
            filas.Add(new[]
            {
                Numero(r.N),
                r.Escenario,
                r.TiempoMs.ToString("N3", Formato),
                r.Ticks.ToString("N0", Formato),
                Numero(r.Comparaciones),
                Numero(esperado),
                r.Comparaciones == esperado ? "Sí" : "No",
                Numero(r.Intercambios),
                Numero(r.Llamadas),
                Numero(r.ProfundidadMaxima),
                NanosegundosPorComparacion(r).ToString("N3", Formato),
                r.Ordenado ? "OK" : "ERROR"
            });
        }

        Console.WriteLine();
        ImprimirTabla(encabezados, aLaDerecha, filas);
        MostrarResumenStooge(resultados);
    }

    private static void MostrarResumenStooge(List<Resultado> resultados)
    {
        Console.WriteLine();
        Console.WriteLine("RESUMEN");

        // 1) ¿Las comparaciones son iguales en los tres escenarios?
        bool igualesEnEscenarios = true;
        foreach (int n in Tamanos)
        {
            long? primero = null;
            foreach (Resultado r in resultados)
            {
                if (r.N != n) continue;
                if (primero == null) primero = r.Comparaciones;
                else if (r.Comparaciones != primero) igualesEnEscenarios = false;
            }
        }
        if (igualesEnEscenarios)
        {
            Console.WriteLine("- Para cada tamaño, las comparaciones son iguales en los tres escenarios:");
            Console.WriteLine("  Stooge Sort no es adaptativo, hace el mismo trabajo aunque los datos ya estén ordenados.");
        }
        else
        {
            Console.WriteLine("- ATENCIÓN: las comparaciones cambiaron entre escenarios.");
        }

        // 2) Promedio de nanosegundos por comparación.
        double sumaNs = 0;
        foreach (Resultado r in resultados)
        {
            sumaNs += NanosegundosPorComparacion(r);
        }
        double promedioNs = sumaNs / resultados.Count;
        Console.WriteLine("- En promedio, cada comparación tarda " + promedioNs.ToString("N3", Formato) +
                          " ns. Como ese valor casi no cambia, el tiempo es proporcional a las comparaciones.");

        // 3) Razón entre las comparaciones de tamaños consecutivos (efecto escalón).
        Console.WriteLine("- Crecimiento de las comparaciones entre tamaños consecutivos:");
        for (int k = 1; k < Tamanos.Length; k++)
        {
            int anterior = Tamanos[k - 1];
            int actual = Tamanos[k];
            long cAnterior = ComparacionesEsperadas(anterior);
            long cActual = ComparacionesEsperadas(actual);
            double razon = (double)cActual / cAnterior;
            Console.WriteLine("    de " + Numero(anterior).PadLeft(5) + " a " + Numero(actual).PadLeft(5) +
                              ": ×" + razon.ToString("N2", Formato) +
                              "   (profundidad máxima " + ProfundidadEsperada(anterior) + " → " + ProfundidadEsperada(actual) + ")");
        }
        Console.WriteLine("  Efecto escalón: las comparaciones se multiplican por 3 cada vez que la recursión gana un nivel.");
        Console.WriteLine("  De 500 a 1,000 la recursión gana 1 nivel (×3) y de 1,000 a 2,000 gana 2 niveles (×9).");
    }

    // ==================================================================
    // PARTE 2: COMPARACIÓN CON OTROS ALGORITMOS (R-38)
    // ==================================================================
    public static void EjecutarComparacion()
    {
        Console.WriteLine();
        Console.WriteLine("=== PARTE 2: COMPARACIÓN CON OTROS ALGORITMOS ===");
        MostrarConfiguracion();

        Algoritmo[] algoritmos = { Stooge, Burbuja, Mezcla, Rapido };
        foreach (Algoritmo algoritmo in algoritmos)
        {
            Calentar(algoritmo);
        }

        List<Resultado> resultados = new List<Resultado>();
        foreach (int n in Tamanos)
        {
            foreach (string escenario in Escenarios)
            {
                // Todos los algoritmos reciben una copia del mismo arreglo.
                int[] datos = CrearDatos(n, escenario);
                foreach (Algoritmo algoritmo in algoritmos)
                {
                    resultados.Add(Medir(algoritmo, datos, escenario));
                }
            }
        }
        LimpiarLineaDeProgreso();

        string[] encabezados =
        {
            "Algoritmo", "n", "Escenario", "Tiempo (ms)", "Ticks", "Comparaciones",
            "Intercambios /\nescrituras", "Complejidad", "Ordenado"
        };
        bool[] aLaDerecha = { false, true, false, true, true, true, true, false, false };

        List<string[]> filas = new List<string[]>();
        foreach (Resultado r in resultados)
        {
            filas.Add(new[]
            {
                r.Algoritmo,
                Numero(r.N),
                r.Escenario,
                r.TiempoMs.ToString("N3", Formato),
                r.Ticks.ToString("N0", Formato),
                Numero(r.Comparaciones),
                Numero(r.Intercambios),
                r.Complejidad,
                r.Ordenado ? "OK" : "ERROR"
            });
        }

        Console.WriteLine();
        ImprimirTabla(encabezados, aLaDerecha, filas);

        // Cuántas veces más lento fue Stooge Sort que Bubble Sort con 2,000 datos aleatorios.
        Resultado? stooge2000 = Buscar(resultados, Stooge.Nombre, 2000, "Aleatorio");
        Resultado? burbuja2000 = Buscar(resultados, Burbuja.Nombre, 2000, "Aleatorio");
        if (stooge2000 != null && burbuja2000 != null && burbuja2000.TiempoMs > 0)
        {
            double veces = stooge2000.TiempoMs / burbuja2000.TiempoMs;
            Console.WriteLine();
            Console.WriteLine("Con 2,000 datos aleatorios, Stooge Sort fue " + veces.ToString("N1", Formato) +
                              " veces más lento que Bubble Sort.");
        }
    }

    // ==================================================================
    // MEDICIÓN
    // ==================================================================

    // Crea los datos de un escenario. Los aleatorios usan semilla fija para poder repetirse.
    private static int[] CrearDatos(int n, string escenario)
    {
        int[] datos = new int[n];

        if (escenario == "Aleatorio")
        {
            Random azar = new Random(Semilla);
            for (int k = 0; k < n; k++)
            {
                datos[k] = azar.Next(1, ValorMaximo + 1); // De 1 a 1,000,000
            }
        }
        else if (escenario == "Ordenado")
        {
            for (int k = 0; k < n; k++)
            {
                datos[k] = k + 1; // 1, 2, 3, ..., n
            }
        }
        else
        {
            for (int k = 0; k < n; k++)
            {
                datos[k] = n - k; // n, n-1, ..., 1
            }
        }

        return datos;
    }

    // Ejecuta el algoritmo una vez con 100 datos, sin guardar el resultado,
    // para que la compilación JIT no afecte la primera medición.
    private static void Calentar(Algoritmo algoritmo)
    {
        Console.Write(("\rCalentando " + algoritmo.Nombre + "…").PadRight(70));
        int[] datos = CrearDatos(TamanoCalentamiento, "Aleatorio");
        algoritmo.Ordenar(datos);
    }

    // Mide un algoritmo 3 veces con copias del mismo arreglo y saca el promedio del tiempo.
    private static Resultado Medir(Algoritmo algoritmo, int[] datosOriginales, string escenario)
    {
        int n = datosOriginales.Length;
        Resultado resultado = new Resultado
        {
            Algoritmo = algoritmo.Nombre,
            Complejidad = algoritmo.Complejidad,
            N = n,
            Escenario = escenario,
            Ordenado = true
        };

        double sumaMs = 0;
        double sumaTicks = 0;

        for (int repeticion = 1; repeticion <= Repeticiones; repeticion++)
        {
            // Línea de progreso.
            Console.Write(("\rMidiendo " + algoritmo.Nombre + ", n = " + n + ", " + escenario +
                           " (" + repeticion + "/" + Repeticiones + ")…").PadRight(70));

            int[] copia = (int[])datosOriginales.Clone();
            MetricasOrdenamiento metricas = algoritmo.Ordenar(copia);

            sumaMs += metricas.TiempoMilisegundos;
            sumaTicks += metricas.TiempoTicks;

            // Los contadores son iguales en cada repetición; se guardan los de la última.
            resultado.Comparaciones = metricas.Comparaciones;
            resultado.Intercambios = metricas.Intercambios;
            resultado.Llamadas = metricas.LlamadasRecursivas;
            resultado.ProfundidadMaxima = metricas.ProfundidadMaxima;

            // Validación con un ciclo: ¿quedó ordenado?
            if (!OrdenadorStooge.EstaOrdenado(copia, Comparadores.Enteros, true))
            {
                resultado.Ordenado = false;
            }
        }

        resultado.TiempoMs = sumaMs / Repeticiones;
        resultado.Ticks = sumaTicks / Repeticiones;
        return resultado;
    }

    // ==================================================================
    // CÁLCULOS
    // ==================================================================

    // C(n) = 3 · C(n − ⌊n/3⌋) + 1, con C(1) = C(2) = 1.
    public static long ComparacionesEsperadas(int n)
    {
        if (n <= 2)
        {
            return 1;
        }
        return 3 * ComparacionesEsperadas(n - n / 3) + 1;
    }

    // Profundidad máxima esperada: cuántos niveles baja la recursión hasta llegar a 2 elementos.
    private static int ProfundidadEsperada(int n)
    {
        if (n <= 2)
        {
            return 0;
        }
        return 1 + ProfundidadEsperada(n - n / 3);
    }

    private static double NanosegundosPorComparacion(Resultado r)
    {
        return r.TiempoMs * 1_000_000 / r.Comparaciones;
    }

    private static Resultado? Buscar(List<Resultado> resultados, string algoritmo, int n, string escenario)
    {
        foreach (Resultado r in resultados)
        {
            if (r.Algoritmo == algoritmo && r.N == n && r.Escenario == escenario)
            {
                return r;
            }
        }
        return null;
    }

    // ==================================================================
    // PRESENTACIÓN (R-39)
    // ==================================================================

    private static void MostrarConfiguracion()
    {
        Console.WriteLine("Tipo de dato: int | Tamaños: 100, 250, 500, 1,000 y 2,000 | Escenarios: Aleatorio, Ordenado, Invertido");
        Console.WriteLine("Datos aleatorios con semilla fija (12345), valores de 1 a 1,000,000 | " +
                          Repeticiones + " repeticiones por combinación (se promedia el tiempo)");
        Console.WriteLine("Nota: no se usan 10,000 datos o más porque Stooge Sort haría " +
                          Numero(ComparacionesEsperadas(10_000)) + " comparaciones por ejecución con 10,000 elementos.");
    }

    private static void LimpiarLineaDeProgreso()
    {
        Console.Write("\r" + new string(' ', 79) + "\r");
    }

    private static string Numero(long numero)
    {
        return numero.ToString("N0", Formato);
    }

    /// <summary>
    /// Imprime una tabla con columnas de ancho fijo y separadores.
    /// Un encabezado puede tener dos renglones si se separa con "\n".
    /// </summary>
    private static void ImprimirTabla(string[] encabezados, bool[] aLaDerecha, List<string[]> filas)
    {
        int columnas = encabezados.Length;

        // Se separan los renglones de cada encabezado.
        string[][] renglonesEncabezado = new string[columnas][];
        int totalRenglones = 1;
        for (int c = 0; c < columnas; c++)
        {
            renglonesEncabezado[c] = encabezados[c].Split('\n');
            totalRenglones = Math.Max(totalRenglones, renglonesEncabezado[c].Length);
        }

        // El ancho de cada columna es el del texto más largo que contiene.
        int[] anchos = new int[columnas];
        for (int c = 0; c < columnas; c++)
        {
            foreach (string renglon in renglonesEncabezado[c])
            {
                anchos[c] = Math.Max(anchos[c], renglon.Length);
            }
            foreach (string[] fila in filas)
            {
                anchos[c] = Math.Max(anchos[c], fila[c].Length);
            }
        }

        // Encabezado (los de un solo renglón se escriben en el último renglón).
        for (int r = 0; r < totalRenglones; r++)
        {
            string[] celdas = new string[columnas];
            for (int c = 0; c < columnas; c++)
            {
                string[] partes = renglonesEncabezado[c];
                int desfase = totalRenglones - partes.Length;
                celdas[c] = r >= desfase ? partes[r - desfase] : "";
            }
            ImprimirFila(celdas, anchos, aLaDerecha);
        }

        // Línea separadora.
        string[] guiones = new string[columnas];
        for (int c = 0; c < columnas; c++)
        {
            guiones[c] = new string('-', anchos[c]);
        }
        Console.WriteLine(string.Join("-+-", guiones));

        // Filas de datos.
        foreach (string[] fila in filas)
        {
            ImprimirFila(fila, anchos, aLaDerecha);
        }
    }

    private static void ImprimirFila(string[] celdas, int[] anchos, bool[] aLaDerecha)
    {
        string[] alineadas = new string[celdas.Length];
        for (int c = 0; c < celdas.Length; c++)
        {
            alineadas[c] = aLaDerecha[c] ? celdas[c].PadLeft(anchos[c]) : celdas[c].PadRight(anchos[c]);
        }
        Console.WriteLine(string.Join(" | ", alineadas));
    }
}
