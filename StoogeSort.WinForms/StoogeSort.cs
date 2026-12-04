using System.Diagnostics;
using System.Globalization;

namespace StoogeSort.WinForms;

/// <summary>
/// Los tres tipos de paso que el algoritmo puede avisar al observador.
/// </summary>
public enum TipoPaso
{
    Llamada,      // Se entró a una llamada recursiva con el rango [i..j]
    Comparacion,  // Se compararon A[i] y A[j]
    Intercambio   // Se intercambiaron A[i] y A[j]
}

/// <summary>
/// Un paso del ordenamiento. Sirve para que la ventana pueda repetir
/// el ordenamiento paso a paso en la animación.
/// </summary>
public class PasoOrdenamiento
{
    public TipoPaso Tipo { get; }
    public int I { get; }
    public int J { get; }
    public int Profundidad { get; }

    public PasoOrdenamiento(TipoPaso tipo, int i, int j, int profundidad)
    {
        Tipo = tipo;
        I = i;
        J = j;
        Profundidad = profundidad;
    }
}

/// <summary>
/// Los números que se miden durante un ordenamiento.
/// Los contadores son long porque con muchos datos superan el límite de int.
/// </summary>
public class MetricasOrdenamiento
{
    public long Comparaciones;        // Veces que se comparan dos elementos
    public long Intercambios;         // Veces que se intercambian dos elementos
    public long LlamadasRecursivas;   // Veces que se ejecuta el método recursivo (incluye la primera)
    public int ProfundidadMaxima;     // Nivel más profundo alcanzado (la primera llamada es el nivel 0)
    public double TiempoMilisegundos; // Tiempo del ordenamiento en milisegundos
    public long TiempoTicks;          // Tiempo del ordenamiento en ticks del Stopwatch
}

/// <summary>
/// Implementación propia de Stooge Sort.
/// </summary>
public static class OrdenadorStooge
{
    /// <summary>
    /// Ordena el arreglo en el mismo lugar y devuelve las métricas.
    /// Funciona con cualquier tipo (int, decimal, char, string...) porque
    /// recibe la regla de comparación como parámetro.
    /// </summary>
    public static MetricasOrdenamiento Ordenar<T>(
        T[] datos,
        Comparison<T> comparar,
        bool ascendente,
        Action<PasoOrdenamiento>? observador = null)
    {
        MetricasOrdenamiento metricas = new MetricasOrdenamiento();

        // Con 0 o 1 elementos no hay nada que ordenar.
        if (datos.Length <= 1)
        {
            return metricas;
        }

        // El cronómetro mide solo el ordenamiento.
        Stopwatch cronometro = Stopwatch.StartNew();
        OrdenarRango(datos, 0, datos.Length - 1, 0, comparar, ascendente, observador, metricas);
        cronometro.Stop();

        metricas.TiempoTicks = cronometro.ElapsedTicks;
        metricas.TiempoMilisegundos = cronometro.Elapsed.TotalMilliseconds;
        return metricas;
    }

    /// <summary>
    /// El corazón de Stooge Sort: ordena el rango [i..j] del arreglo.
    /// </summary>
    private static void OrdenarRango<T>(
        T[] a,
        int i,
        int j,
        int profundidad,
        Comparison<T> comparar,
        bool ascendente,
        Action<PasoOrdenamiento>? observador,
        MetricasOrdenamiento metricas)
    {
        // Contamos esta llamada y guardamos la profundidad más grande.
        metricas.LlamadasRecursivas++;
        if (profundidad > metricas.ProfundidadMaxima)
        {
            metricas.ProfundidadMaxima = profundidad;
        }
        if (observador != null)
        {
            observador(new PasoOrdenamiento(TipoPaso.Llamada, i, j, profundidad));
        }

        // Paso 1: comparamos el primer y el último elemento del rango.
        metricas.Comparaciones++;
        if (observador != null)
        {
            observador(new PasoOrdenamiento(TipoPaso.Comparacion, i, j, profundidad));
        }

        // Ascendente: compara (A[i], A[j]). Descendente: invierte el orden de los argumentos.
        int resultado = ascendente ? comparar(a[i], a[j]) : comparar(a[j], a[i]);

        // Si A[i] debe ir después de A[j], los intercambiamos.
        if (resultado > 0)
        {
            T temporal = a[i];
            a[i] = a[j];
            a[j] = temporal;
            metricas.Intercambios++;
            if (observador != null)
            {
                observador(new PasoOrdenamiento(TipoPaso.Intercambio, i, j, profundidad));
            }
        }

        // Paso 2: si el rango tiene más de 2 elementos, se divide en tercios.
        if (j - i + 1 > 2)
        {
            int t = (j - i + 1) / 3; // División entera: un tercio del rango

            OrdenarRango(a, i, j - t, profundidad + 1, comparar, ascendente, observador, metricas); // Primeros 2/3
            OrdenarRango(a, i + t, j, profundidad + 1, comparar, ascendente, observador, metricas); // Últimos 2/3
            OrdenarRango(a, i, j - t, profundidad + 1, comparar, ascendente, observador, metricas); // Primeros 2/3 otra vez
        }
    }

    /// <summary>
    /// Revisa con un ciclo que cada elemento no deba ir después del siguiente.
    /// </summary>
    public static bool EstaOrdenado<T>(T[] datos, Comparison<T> comparar, bool ascendente)
    {
        for (int k = 0; k < datos.Length - 1; k++)
        {
            int resultado = ascendente ? comparar(datos[k], datos[k + 1]) : comparar(datos[k + 1], datos[k]);
            if (resultado > 0)
            {
                return false;
            }
        }
        return true;
    }
}

/// <summary>
/// Reglas de comparación para cada tipo de dato.
/// </summary>
public static class Comparadores
{
    // Comparador de texto en español de México que ignora mayúsculas (orden de diccionario).
    private static readonly StringComparer comparadorEspanol =
        StringComparer.Create(new CultureInfo("es-MX"), ignoreCase: true);

    // Enteros y decimales: comparación numérica normal.
    public static readonly Comparison<int> Enteros = Comparer<int>.Default.Compare;
    public static readonly Comparison<decimal> Decimales = Comparer<decimal>.Default.Compare;

    // Palabras: regla del español.
    public static readonly Comparison<string> Palabras = CompararPalabras;

    // Letras: cada letra se convierte en texto y se usa la misma regla que las palabras,
    // así la ñ va después de la n y la "a" es igual a la "A".
    public static readonly Comparison<char> Letras = CompararLetras;

    private static int CompararPalabras(string a, string b)
    {
        return comparadorEspanol.Compare(a, b);
    }

    private static int CompararLetras(char a, char b)
    {
        return comparadorEspanol.Compare(a.ToString(), b.ToString());
    }
}
