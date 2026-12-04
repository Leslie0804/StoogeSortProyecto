using System.Diagnostics;

namespace StoogeSort.Consola;

/// <summary>
/// Otros algoritmos de ordenamiento, escritos a mano, para comparar con Stooge Sort.
/// Todos ordenan de menor a mayor, usan la misma regla de comparación que Stooge Sort
/// y cuentan las comparaciones y los intercambios de la misma forma.
/// </summary>
public static class OtrosAlgoritmos
{
    // ------------------------------------------------------------------
    // Bubble Sort clásico (sin salida anticipada): hace n(n-1)/2 comparaciones.
    // ------------------------------------------------------------------
    public static MetricasOrdenamiento OrdenarBurbuja<T>(T[] datos, Comparison<T> comparar)
    {
        MetricasOrdenamiento metricas = new MetricasOrdenamiento();
        Stopwatch cronometro = Stopwatch.StartNew();

        int n = datos.Length;
        for (int pasada = 0; pasada < n - 1; pasada++)
        {
            // En cada pasada, el mayor de la parte sin ordenar "sube" hasta el final.
            for (int k = 0; k < n - 1 - pasada; k++)
            {
                metricas.Comparaciones++;
                if (comparar(datos[k], datos[k + 1]) > 0)
                {
                    Intercambiar(datos, k, k + 1, metricas);
                }
            }
        }

        cronometro.Stop();
        GuardarTiempo(cronometro, metricas);
        return metricas;
    }

    // ------------------------------------------------------------------
    // Merge Sort recursivo (de arriba hacia abajo) con arreglo auxiliar.
    // En lugar de intercambios, cuenta las escrituras en el arreglo.
    // ------------------------------------------------------------------
    public static MetricasOrdenamiento OrdenarPorMezcla<T>(T[] datos, Comparison<T> comparar)
    {
        MetricasOrdenamiento metricas = new MetricasOrdenamiento();
        Stopwatch cronometro = Stopwatch.StartNew();

        if (datos.Length > 1)
        {
            T[] auxiliar = new T[datos.Length];
            DividirYMezclar(datos, auxiliar, 0, datos.Length - 1, comparar, metricas);
        }

        cronometro.Stop();
        GuardarTiempo(cronometro, metricas);
        return metricas;
    }

    private static void DividirYMezclar<T>(T[] a, T[] auxiliar, int inicio, int fin,
                                           Comparison<T> comparar, MetricasOrdenamiento metricas)
    {
        if (inicio >= fin)
        {
            return; // Un solo elemento ya está ordenado.
        }

        int medio = inicio + (fin - inicio) / 2;
        DividirYMezclar(a, auxiliar, inicio, medio, comparar, metricas);   // Mitad izquierda
        DividirYMezclar(a, auxiliar, medio + 1, fin, comparar, metricas);  // Mitad derecha
        Mezclar(a, auxiliar, inicio, medio, fin, comparar, metricas);      // Se unen las dos mitades
    }

    private static void Mezclar<T>(T[] a, T[] auxiliar, int inicio, int medio, int fin,
                                   Comparison<T> comparar, MetricasOrdenamiento metricas)
    {
        // Se copia el rango al arreglo auxiliar.
        for (int k = inicio; k <= fin; k++)
        {
            auxiliar[k] = a[k];
        }

        int izquierda = inicio;   // Siguiente elemento de la mitad izquierda
        int derecha = medio + 1;  // Siguiente elemento de la mitad derecha

        // Se escribe de regreso en el arreglo, tomando siempre el menor de las dos mitades.
        for (int k = inicio; k <= fin; k++)
        {
            if (izquierda > medio)
            {
                a[k] = auxiliar[derecha++];
            }
            else if (derecha > fin)
            {
                a[k] = auxiliar[izquierda++];
            }
            else
            {
                metricas.Comparaciones++;
                if (comparar(auxiliar[derecha], auxiliar[izquierda]) < 0)
                {
                    a[k] = auxiliar[derecha++];
                }
                else
                {
                    a[k] = auxiliar[izquierda++];
                }
            }
            metricas.Intercambios++; // Una escritura en el arreglo
        }
    }

    // ------------------------------------------------------------------
    // Quick Sort con partición de Lomuto. El pivote es el elemento central,
    // que se mueve al final antes de particionar.
    // ------------------------------------------------------------------
    public static MetricasOrdenamiento OrdenarRapido<T>(T[] datos, Comparison<T> comparar)
    {
        MetricasOrdenamiento metricas = new MetricasOrdenamiento();
        Stopwatch cronometro = Stopwatch.StartNew();

        OrdenarRapidoRango(datos, 0, datos.Length - 1, comparar, metricas);

        cronometro.Stop();
        GuardarTiempo(cronometro, metricas);
        return metricas;
    }

    private static void OrdenarRapidoRango<T>(T[] a, int inicio, int fin,
                                              Comparison<T> comparar, MetricasOrdenamiento metricas)
    {
        if (inicio >= fin)
        {
            return;
        }

        int posicionPivote = Particionar(a, inicio, fin, comparar, metricas);
        OrdenarRapidoRango(a, inicio, posicionPivote - 1, comparar, metricas); // Menores que el pivote
        OrdenarRapidoRango(a, posicionPivote + 1, fin, comparar, metricas);    // Mayores o iguales
    }

    private static int Particionar<T>(T[] a, int inicio, int fin,
                                      Comparison<T> comparar, MetricasOrdenamiento metricas)
    {
        // El elemento central se usa como pivote y se mueve al final.
        int medio = inicio + (fin - inicio) / 2;
        Intercambiar(a, medio, fin, metricas);
        T pivote = a[fin];

        // "frontera": todo lo que está antes de ella es menor que el pivote.
        int frontera = inicio;
        for (int k = inicio; k < fin; k++)
        {
            metricas.Comparaciones++;
            if (comparar(a[k], pivote) < 0)
            {
                Intercambiar(a, frontera, k, metricas);
                frontera++;
            }
        }

        // El pivote se coloca en su lugar final.
        Intercambiar(a, frontera, fin, metricas);
        return frontera;
    }

    // ------------------------------------------------------------------
    // Ayudantes
    // ------------------------------------------------------------------

    // Intercambia dos posiciones. Solo cuenta los intercambios reales (posiciones distintas).
    private static void Intercambiar<T>(T[] a, int x, int y, MetricasOrdenamiento metricas)
    {
        if (x == y)
        {
            return;
        }
        T temporal = a[x];
        a[x] = a[y];
        a[y] = temporal;
        metricas.Intercambios++;
    }

    private static void GuardarTiempo(Stopwatch cronometro, MetricasOrdenamiento metricas)
    {
        metricas.TiempoTicks = cronometro.ElapsedTicks;
        metricas.TiempoMilisegundos = cronometro.Elapsed.TotalMilliseconds;
    }
}
