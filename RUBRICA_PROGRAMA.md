# Rúbrica 2: Programa de Stooge Sort en C# .NET 10

Esta rúbrica define todo lo que debe hacer y cumplir el programa del proyecto final: una solución con una aplicación de Windows Forms y una aplicación de consola. Está escrita para que una IA la construya desde cero y para que el alumno verifique cada requisito.

## 1. Cómo usar esta rúbrica y reglas generales

**Instrucciones para la IA que desarrolle el programa:**

- El programa se construye **desde cero**.
- Cada requisito tiene un identificador (por ejemplo, **R-12**). Todos son **OBLIGATORIOS**, salvo los marcados como **RECOMENDADO**.
- **No asumas nada.** Si un requisito no está claro, falta un dato o dos requisitos parecen contradecirse, detente y pregunta al alumno antes de escribir código.
- No agregues funciones que no estén en esta rúbrica sin preguntar primero.
- Al terminar, verifica cada prueba de la sección 7 y cada punto de la lista de la sección 8, y reporta el resultado.

**Reglas generales:**

- **R-01 Plataforma:** C# con **.NET 10**. La consola usa `net10.0` y Windows Forms usa `net10.0-windows`. Debe abrirse y compilar en Visual Studio 2022 o 2026.
- **R-02 Sin dependencias externas:** no se usan paquetes NuGet ni bibliotecas de terceros. Solo lo que incluyen .NET 10 y Windows Forms.
- **R-03 Idioma:** la interfaz, los mensajes, los nombres de los métodos propios y los comentarios van en **español**.
- **R-04 Comentarios:** el código se comenta con palabras sencillas, explicando qué hace cada parte, para que el alumno pueda explicarlo en un video.
- **R-05 Claridad antes que astucia:** el código del algoritmo debe ser corto y fácil de leer, porque se mostrará y explicará en pantalla.
- **R-06 Sin errores:** el programa nunca debe cerrarse por un error. Las entradas inválidas muestran un mensaje claro al usuario.

## 2. Estructura de la solución y respeto a la estructura

**R-07 Solución con dos proyectos:** una sola solución de Visual Studio con exactamente dos proyectos. Los nombres pueden cambiarse si el alumno lo pide antes de empezar.

| Elemento | Nombre | Tipo de proyecto | Propósito |
| --- | --- | --- | --- |
| Solución | `StoogeSortProyecto` | Solución de Visual Studio | Contiene los dos proyectos |
| Proyecto 1 | `StoogeSort.Consola` | Aplicación de consola (.NET 10) | Benchmark con muchos datos y medición exacta |
| Proyecto 2 | `StoogeSort.WinForms` | Aplicación de Windows Forms (.NET 10) | Prueba visual e interactiva del algoritmo |
| Formulario principal | `FormPrincipal` | Formulario de Windows Forms | Ventana única de la app gráfica |

**R-08 Copia del algoritmo:** como son dos proyectos sin biblioteca compartida, cada uno tiene su propia copia del archivo del algoritmo (`StoogeSort.cs`). Las dos copias deben ser **idénticas**, salvo la línea del espacio de nombres. Cualquier cambio en una debe repetirse en la otra.

**R-09 Archivos nuevos:** antes de crear cualquier archivo, la IA presenta la lista completa de archivos de cada proyecto, con su propósito, y espera la aprobación del alumno.

### Respeto a la estructura original del proyecto (IMPORTANTE)

Una vez creada la solución, al generar, modificar, corregir o agregar código, la IA debe respetar estrictamente la estructura del proyecto, independientemente de los nombres de proyectos, carpetas, clases o formularios.

1. **Conserva la estructura original:** no cambies, elimines, renombres ni reorganices archivos, carpetas, clases, formularios o componentes existentes, a menos que el alumno lo solicite explícitamente.
2. **Respeta los archivos del formulario:** en Windows Forms, conserva y respeta los archivos `.Designer.cs`, `.resx` y `.cs` (archivo principal del formulario).
3. **No alteres el Designer:** no modifiques, sobrescribas ni regeneres `.Designer.cs` o `.resx` por iniciativa propia. Contienen el diseño visual, los controles y los recursos del formulario. Para cualquier cambio en ellos, primero explica por qué y solicita autorización.
4. **Compatibilidad con el diseñador:** el código debe permitir que los formularios sigan abriéndose y editándose correctamente en el diseñador visual de Visual Studio.
5. **Respeta los nombres existentes:** usa los nombres originales de formularios, controles, métodos, variables, clases y espacios de nombres. No inventes estructuras nuevas si puedes trabajar con las que ya existen.
6. **Modifica únicamente lo necesario:** cambia solo los archivos y secciones necesarios para cumplir la indicación. No alteres código no relacionado.
7. **Mantén la funcionalidad existente:** no elimines ni modifiques funciones previas que no formen parte de la solicitud. El código nuevo debe integrarse correctamente con el existente.
8. **Revisa las dependencias:** considera las referencias, bibliotecas, clases y métodos que ya usa el proyecto. Evita dependencias innecesarias o incompatibles.
9. **Ante cualquier duda, pregunta:** si falta información sobre la estructura, sobre dónde implementar algo o si una indicación implica tocar archivos protegidos, detente y consulta. No hagas suposiciones.
10. **Entrega el código respetando el proyecto:** indica exactamente en qué archivo va cada fragmento. Si se pide el código completo, entrégalo completo y listo para integrarse, sin omitir partes.

**REGLA PRINCIPAL:** la prioridad es cumplir con la funcionalidad solicitada sin comprometer, alterar o reconstruir innecesariamente la estructura del proyecto, incluyendo sus archivos `.Designer.cs` y `.resx`.

**Autorización para la construcción inicial:** como el proyecto se crea desde cero, la IA está autorizada a escribir `FormPrincipal.Designer.cs` una sola vez, al crear el formulario, con estas condiciones:

- Primero presenta la lista de controles (nombre, tipo, contenedor y ubicación) y espera aprobación.
- Usa solo el formato que genera el diseñador dentro de `InitializeComponent()`: crear controles, asignar propiedades, agregarlos a su contenedor y conectar eventos a métodos. Sin lambdas, ciclos ni lógica del programa.
- Toda la lógica y los métodos de eventos van en `FormPrincipal.cs`.
- No modifica `FormPrincipal.resx` salvo autorización.
- Después de esa primera vez, aplica la regla 3 sin excepción.

## 3. El algoritmo (archivo `StoogeSort.cs`, igual en los dos proyectos)

**R-10 Lógica exacta:** Stooge Sort se implementa exactamente así:

```
Ordenar(A, i, j, profundidad):
    si A[i] debe ir después de A[j]: intercambiar A[i] y A[j]
    si (j - i + 1) > 2:
        t = (j - i + 1) / 3          // división entera
        Ordenar(A, i, j - t, profundidad + 1)   // primeros 2/3
        Ordenar(A, i + t, j, profundidad + 1)   // últimos 2/3
        Ordenar(A, i, j - t, profundidad + 1)   // primeros 2/3 otra vez
```

Es obligatorio usar `t = (j - i + 1) / 3` con división entera. Con otro redondeo, el algoritmo falla.

**R-11 Implementación propia:** está **prohibido** usar `Array.Sort()`, `List<T>.Sort()`, `OrderBy()`, `OrderByDescending()` o cualquier otro método de ordenamiento de .NET o de LINQ, en cualquier parte del programa. Para verificar que un arreglo quedó ordenado, se recorre con un ciclo comparando cada elemento con el siguiente.

**R-12 Genericidad:** el método público es genérico y recibe un delegado `Comparison<T>`:

```csharp
public static MetricasOrdenamiento Ordenar<T>(
    T[] datos,
    Comparison<T> comparar,
    bool ascendente,
    Action<PasoOrdenamiento>? observador = null)
```

- Ordena el arreglo recibido en el mismo lugar (in-place) y devuelve las métricas.
- Si el arreglo tiene 0 o 1 elementos, regresa sin ordenar y con métricas en cero.
- Debe funcionar con los cuatro tipos: `int`, `decimal`, `char` y `string`.

**R-13 Dirección del orden:** para el orden descendente se invierte el orden de los argumentos de la comparación, `comparar(b, a)` en lugar de `comparar(a, b)`. No se usa el signo negativo (`-comparar(a, b)`), porque puede desbordarse. Tampoco se ordena en ascendente para luego voltear el arreglo.

**R-14 Comparadores** (en una clase estática `Comparadores`, dentro del mismo archivo):

| Tipo | Regla de comparación | Implementación |
| --- | --- | --- |
| `int` | Numérica | `Comparer<int>.Default.Compare` |
| `decimal` | Numérica | `Comparer<decimal>.Default.Compare` |
| `string` | Español de México, ignorando mayúsculas (orden de diccionario) | `StringComparer.Create(new CultureInfo("es-MX"), ignoreCase: true)` |
| `char` | La misma regla que `string`, para que la ñ vaya después de la n y "a" sea igual a "A" | Convertir cada carácter a texto y usar el comparador de `string` |

**R-15 Métricas:** la clase `MetricasOrdenamiento` tiene estos campos, todos de tipo `long` salvo los indicados:

- `Comparaciones`: una por cada vez que se comparan `A[i]` y `A[j]`.
- `Intercambios`: uno por cada intercambio.
- `LlamadasRecursivas`: una por cada ejecución del método recursivo, incluida la inicial.
- `ProfundidadMaxima` (`int`): el nivel más profundo alcanzado; la llamada inicial es el nivel 0.
- `TiempoMilisegundos` (`double`) y `TiempoTicks` (`long`): medidos con `System.Diagnostics.Stopwatch`, solo alrededor del ordenamiento.

**R-16 Observador de pasos:** si se pasa un `observador`, el algoritmo le avisa de cada paso con un objeto `PasoOrdenamiento` que indica el tipo de paso (llamada, comparación o intercambio), los índices `i` y `j`, y la profundidad. Si el observador es `null`, no se crea ningún objeto, para no afectar la medición del tiempo.

**R-17 Valores grandes:** los contadores son `long`, porque con muchos datos se superan los límites de `int`.

## 4. Windows Forms: tipos de datos y formas de obtenerlos

**R-18 Selector de tipo de dato:** un `ComboBox` de solo selección con cuatro opciones: "Enteros (int)", "Decimales (decimal)", "Letras (char)" y "Palabras (string)". Al cambiar de tipo, se cargan los datos preestablecidos de ese tipo.

**R-19 Tres formas de obtener datos:**

1. **Datos preestablecidos** (botón "Cargar preestablecidos"): carga el conjunto fijo del tipo elegido. Es lo que se carga al abrir el programa, con el tipo "Enteros".
2. **Generar al azar** (`NumericUpDown` de 5 a 100, valor inicial 20, más el botón "Generar al azar"): crea esa cantidad de valores aleatorios del tipo elegido.
3. **Escribir a mano** (`TextBox` más el botón "Cargar datos escritos"): el usuario escribe los valores separados por comas.

**R-20 Datos preestablecidos:**

| Tipo | Valores |
| --- | --- |
| Enteros | 42, 17, 85, 3, 64, 29, 91, 8, 56, 73, 12, 38, 97, 25, 60, 5, 81, 47, 19, 70 |
| Decimales | 3.75, 12.50, 0.99, 7.25, 15.00, 2.50, 9.99, 4.10, 11.75, 1.05, 6.60, 8.30 |
| Letras | m, A, z, ñ, C, b, Q, e, n, T |
| Palabras | Zorro, árbol, casa, Ñandú, abeja, Mesa, niño, perro, Elefante, uva, Casa, lápiz |

Las letras y las palabras incluyen mayúsculas, minúsculas, ñ y acentos a propósito, para demostrar la comparación en español. "casa" y "Casa" se incluyen para mostrar que se consideran iguales.

**R-21 Reglas para generar al azar:**

| Tipo | Rango |
| --- | --- |
| Enteros | De 1 a 100; se permiten repetidos |
| Decimales | De 0.01 a 100.00, con 2 decimales |
| Letras | Letras del alfabeto español, mayúsculas y minúsculas, incluidas Ñ y ñ |
| Palabras | Se eligen al azar de una lista interna de al menos 40 palabras en español, con algunas que tengan acentos, ñ o mayúscula inicial |

**R-22 Reglas para escribir a mano:**

- Los valores se separan con comas y se eliminan los espacios sobrantes.
- Se aceptan de 2 a 100 valores.
- Los decimales usan punto como separador (por ejemplo, `3.75`), sin importar la configuración regional de Windows (`CultureInfo.InvariantCulture`).
- Para letras, cada valor debe ser exactamente un carácter.
- Para palabras, ningún valor puede quedar vacío.
- Si algún valor no es válido, se muestra un mensaje que indica cuál es y por qué, y no se cargan los datos.

**R-23 Randomizar posiciones** (botón "Randomizar posiciones"): mezcla los datos actuales sin cambiarlos, usando el algoritmo Fisher-Yates.

**R-24 Reinicio:** cada vez que se cargan, generan o mezclan datos, los contadores se ponen en cero y la vista se redibuja.

## 5. Windows Forms: interfaz, visualización y animación

**R-25 Ventana:** el título es "Visualizador de Stooge Sort", el tamaño inicial es de 1280 × 800 píxeles y la ventana se puede redimensionar. Los controles se acomodan con `Anchor` o `Dock`, sin encimarse.

**R-26 Opciones de ordenamiento:**

- **Dirección:** dos `RadioButton` con `Appearance = Button`, "Ascendente" y "Descendente", que se ven como botones y solo uno puede estar activo. Por defecto: Ascendente.
- **Velocidad:** un `TrackBar` de 0 a 500 milisegundos de espera por paso, con valor inicial de 100. Una etiqueta muestra el valor, por ejemplo: "Velocidad: 100 ms por paso". Se puede cambiar mientras ordena.
- **Botones** "Iniciar" y "Detener".

**R-27 Área de visualización:** un `PictureBox` dibujado con GDI+ en su evento `Paint`, sin parpadeo.

- **Enteros y decimales:** barras verticales con altura proporcional al valor, y el valor escrito sobre cada barra. Si no cabe en horizontal, se escribe en vertical con letra más pequeña.
- **Letras y palabras:** recuadros del mismo tamaño acomodados en una cuadrícula (máximo 10 por fila), con el texto dentro.
- **Colores**, con una leyenda visible:
  - elemento normal;
  - los dos elementos que se están comparando;
  - los dos elementos que se acaban de intercambiar;
  - el rango activo `[i..j]` de la llamada actual, con un fondo sombreado;
  - todos los elementos en verde al terminar.

**R-28 Lista original y lista ordenada:** dos `ListBox` lado a lado, "Lista original" y "Lista ordenada". La original muestra los datos como estaban antes de iniciar. La ordenada se llena al terminar. Así se cumple el requisito de "visualizar listas originales vs. ordenadas" de la rúbrica del profesor.

**R-29 Panel de métricas:** etiquetas que muestran:

- Número de datos.
- Comparaciones.
- Intercambios.
- Llamadas recursivas.
- Profundidad actual y profundidad máxima.
- Rango actual (por ejemplo, "[3..12]").
- Tiempo del algoritmo, en milisegundos y en ticks.
- Estado: "Listo", "Ordenando…", "Detenido" o "Terminado".

Los contadores se actualizan durante la animación.

**R-30 Medición del tiempo en la app gráfica:** el tiempo mostrado debe ser el del algoritmo real, no el de la animación. Al presionar "Iniciar":

1. Se ordena una copia de los datos **sin observador**, para medir el tiempo con `Stopwatch`.
2. Se ordena otra copia **con observador**, para registrar la lista de pasos.
3. La animación reproduce esa lista de pasos.

Las comparaciones e intercambios finales de la animación deben coincidir con los de la medición.

**R-31 Animación sin congelar la ventana:**

- Usa `async`/`await` con `Task.Delay` y un `CancellationToken`.
- Está **prohibido** usar `Thread.Sleep` en el hilo de la interfaz y `Application.DoEvents()`.
- `Task.Delay` tiene una resolución de unos 15 ms en Windows. Por eso, con velocidades bajas o en 0, se procesan varios pasos por cuadro y se redibuja como máximo unas 60 veces por segundo, medido con `Stopwatch`.
- Con 100 elementos y velocidad 0, la animación debe terminar en unos segundos, no en minutos.

**R-32 Comportamiento de los controles:**

- Mientras ordena, se desactivan todos los controles que cambian los datos o las opciones (tipo, cantidad, botones de datos, dirección e "Iniciar"). Solo quedan activos "Detener" y la velocidad.
- "Detener" cancela la animación, deja la vista como está y cambia el estado a "Detenido".
- Si se cierra la ventana mientras ordena, no debe ocurrir ningún error.

**R-33 Fuera del alcance de la app gráfica:** no lleva pestaña de benchmark (el benchmark va en la consola) ni opción para ocultar los valores.

## 6. Consola: benchmark

**R-34 Menú principal:**

```
=== BENCHMARK DE STOOGE SORT ===
1) Benchmark de Stooge Sort (tamaños y escenarios)
2) Comparación con otros algoritmos
3) Ejecutar ambos
0) Salir
```

Después de cada ejecución, el programa vuelve al menú. Una opción inválida muestra un mensaje y vuelve a pedir la opción.

**R-35 Aviso de modo Debug:** si el programa se compiló en modo Debug (`#if DEBUG`), muestra al inicio un aviso de que los tiempos no son representativos y que debe ejecutarse en Release.

**R-36 Configuración de las mediciones (común a las dos partes):**

- **Tipo de dato:** `int`.
- **Tamaños:** 100, 250, 500, 1,000 y 2,000 elementos.
- **Escenarios:** "Aleatorio", "Ordenado" e "Invertido".
- **Datos aleatorios:** generados con semilla fija, `new Random(12345)`, para que los resultados se puedan repetir. Los valores van de 1 a 1,000,000.
- **Mismos datos para todos:** cada algoritmo recibe una copia del mismo arreglo para cada combinación de tamaño y escenario.
- **Calentamiento:** antes de medir, cada algoritmo se ejecuta una vez con 100 elementos sin registrar el resultado, para que la compilación JIT no afecte la primera medición.
- **Repeticiones:** cada combinación se mide 3 veces y se reporta el promedio del tiempo. Las comparaciones e intercambios son iguales en cada repetición.
- **Validación:** después de cada ejecución se verifica con un ciclo que el arreglo quedó ordenado.
- **Progreso:** mientras mide, se muestra una línea como "Midiendo Stooge Sort, n = 2000, Invertido (2/3)…".
- **Por qué no 10,000 o más:** la consola muestra una nota que lo explica. Con 10,000 elementos, Stooge Sort haría 47,071,589,413 comparaciones por ejecución.

**R-37 Parte 1: benchmark de Stooge Sort.** Una tabla con una fila por cada combinación de tamaño y escenario (15 filas), con estas columnas:

| Columna | Contenido |
| --- | --- |
| n | Tamaño |
| Escenario | Aleatorio, Ordenado o Invertido |
| Tiempo (ms) | Promedio, con 3 decimales |
| Ticks | Promedio |
| Comparaciones | Medidas |
| C(n) esperado | Calculado con C(n) = 3 · C(n − ⌊n/3⌋) + 1, donde C(1) = C(2) = 1 |
| ¿Coincide? | "Sí" si las comparaciones medidas son iguales a C(n) |
| Intercambios | Medidos |
| Llamadas | Medidas |
| Profundidad máx. | Medida |
| ns por comparación | Tiempo en nanosegundos dividido entre las comparaciones |
| Ordenado | "OK" o "ERROR" |

Al final de la tabla, un resumen en texto que indique:

- que las comparaciones son iguales en los tres escenarios (el algoritmo no es adaptativo);
- el promedio de nanosegundos por comparación (el tiempo es proporcional a las comparaciones);
- la razón entre las comparaciones de tamaños consecutivos, con una nota sobre el **efecto escalón**: las comparaciones se multiplican por 3 cada vez que la recursión gana un nivel, por eso de 500 a 1,000 crecen ×3 y de 1,000 a 2,000 crecen ×9.

**R-38 Parte 2: comparación con otros algoritmos.** Se miden cuatro algoritmos con la misma configuración. Todos son implementaciones propias, en un archivo aparte de la consola (`OtrosAlgoritmos.cs`), y cuentan comparaciones e intercambios igual que Stooge Sort:

| Algoritmo | Implementación exigida | Complejidad que se muestra |
| --- | --- | --- |
| Stooge Sort | La del archivo `StoogeSort.cs` | Θ(n^2.71) |
| Bubble Sort | Clásico, sin salida anticipada; hace n(n−1)/2 comparaciones | O(n²) |
| Merge Sort | Recursivo (top-down), con arreglo auxiliar. En lugar de intercambios, cuenta las escrituras en el arreglo | O(n log n) |
| Quick Sort | Partición de Lomuto, usando como pivote el elemento central (se mueve al final antes de particionar) | O(n log n) promedio, O(n²) peor caso |

Una tabla con las columnas: Algoritmo, n, Escenario, Tiempo (ms), Ticks, Comparaciones, Intercambios / escrituras, Complejidad y Ordenado. Al final, una línea que diga cuántas veces más lento fue Stooge Sort que Bubble Sort con 2,000 datos aleatorios.

**R-39 Legibilidad en video:** las tablas se alinean en columnas con ancho fijo y separadores, y los números grandes llevan separador de miles. Deben caber en una consola de 160 columnas.

## 7. Pruebas con valores esperados

Los valores numéricos de estas pruebas se obtuvieron ejecutando el algoritmo. Donde dice "(medir)", el programa debe calcularlo y la IA debe reportar el resultado.

**Pruebas del algoritmo y de la app gráfica:**

| ID | Datos | Orden | Resultado esperado | Comparaciones | Intercambios | Llamadas | Profundidad máx. |
| --- | --- | --- | --- | --- | --- | --- | --- |
| T-01 | Escritos a mano: 5, 1, 4, 2, 3 | Ascendente | 1, 2, 3, 4, 5 | 40 | 4 | 40 | 3 |
| T-02 | Escritos a mano: 5, 1, 4, 2, 3 | Descendente | 5, 4, 3, 2, 1 | 40 | 4 | 40 | 3 |
| T-03 | Enteros preestablecidos | Ascendente | 3, 5, 8, 12, 17, 19, 25, 29, 38, 42, 47, 56, 60, 64, 70, 73, 81, 85, 91, 97 | 3,280 | 82 | 3,280 | 7 |
| T-04 | Enteros preestablecidos | Descendente | 97, 91, 85 … 5, 3 | 3,280 | (medir) | 3,280 | 7 |
| T-05 | Escritos a mano: 20, 19, 18 … 1 | Ascendente | 1, 2, 3 … 20 | 3,280 | 140 | 3,280 | 7 |
| T-06 | Escritos a mano: 1, 2, 3 … 20 | Ascendente | Sin cambios | 3,280 | 0 | 3,280 | 7 |
| T-07 | Decimales preestablecidos | Ascendente | 0.99, 1.05, 2.50, 3.75, 4.10, 6.60, 7.25, 8.30, 9.99, 11.75, 12.50, 15.00 | (medir) | (medir) | (medir) | (medir) |
| T-08 | Letras preestablecidas | Ascendente | A, b, C, e, m, n, ñ, Q, T, z | 364 | (medir) | 364 | 5 |
| T-09 | Palabras preestablecidas | Ascendente | Orden de diccionario (ver nota) | (medir) | (medir) | (medir) | (medir) |
| T-10 | Cualquier tipo | Descendente | El inverso exacto del orden ascendente, salvo los valores iguales | — | — | — | — |

**Nota sobre T-09:** en orden ascendente debe cumplirse que "abeja" quede antes que "árbol", "niño" antes que "Ñandú", "casa" y "Casa" queden juntas, y "Zorro" quede al final. La IA debe reportar el orden completo que obtuvo.

**Pruebas de entrada inválida:**

- **T-11:** escribir "5, abc, 3" con tipo Enteros. Debe mostrar un mensaje que señale "abc" y no cargar los datos.
- **T-12:** escribir "ab, c" con tipo Letras. Debe mostrar un mensaje porque "ab" tiene más de un carácter.
- **T-13:** escribir un solo valor. Debe indicar que se necesitan al menos 2.

**Pruebas de la consola:**

- **T-14:** en todas las filas, la columna "¿Coincide?" dice "Sí". Los valores esperados de C(n) son: 100 → 265,720; 250 → 2,391,484; 500 → 21,523,360; 1,000 → 64,570,081; 2,000 → 581,130,733.
- **T-15:** en el escenario "Ordenado", Stooge Sort reporta 0 intercambios.
- **T-16:** en el escenario "Invertido" con 100 elementos, Stooge Sort reporta 4,530 intercambios; con 250, 29,811; con 500, 121,846.
- **T-17:** Bubble Sort reporta n(n−1)/2 comparaciones: 4,950 con 100 y 1,999,000 con 2,000.
- **T-18:** todas las filas dicen "OK" en la columna "Ordenado".
- **T-19:** en el código no aparece `Array.Sort`, `List.Sort`, `OrderBy` ni `OrderByDescending`.

## 8. Proceso de entrega y lista de aceptación

**R-40 Orden de trabajo de la IA:**

1. **Preguntas:** antes de escribir código, hace todas las preguntas que tenga sobre esta rúbrica.
2. **Plan para aprobar:** presenta, sin código:
   - la lista de archivos de cada proyecto y su propósito;
   - la lista de controles de `FormPrincipal`: nombre, tipo, contenedor y ubicación;
   - un dibujo simple, en texto, de cómo se acomoda la ventana.

   Después espera la aprobación del alumno.
3. **Creación del proyecto:** explica paso a paso cómo crear la solución y los dos proyectos en Visual Studio, con .NET 10.
4. **Código completo:** entrega el código completo de cada archivo e indica exactamente su ruta. No omite partes ni escribe cosas como "// el resto queda igual".
5. **Integración:** explica dónde va cada archivo, cómo compilar y cómo ejecutar la consola en modo Release.
6. **Verificación:** indica cómo realizar cada prueba de la sección 7 y qué debe verse.
7. **Explicación para el video:** al final, señala las líneas exactas que el alumno debe mostrar en el video: el método genérico, el comparador en español, la línea que cambia entre ascendente y descendente, los contadores y el `Stopwatch`.

**Lista de aceptación:**

- [ ] R-07: la solución tiene dos proyectos, Consola y Windows Forms, y ambos compilan sin errores ni advertencias importantes en .NET 10.
- [ ] R-08: las dos copias de `StoogeSort.cs` son idénticas, salvo el espacio de nombres.
- [ ] R-10: el algoritmo usa `t = (j - i + 1) / 3`.
- [ ] R-11 y T-19: no se usa ningún método de ordenamiento de .NET ni de LINQ.
- [ ] R-12 y R-14: el mismo método genérico ordena `int`, `decimal`, `char` y `string`.
- [ ] R-13: ascendente y descendente funcionan con los cuatro tipos.
- [ ] R-15: se cuentan comparaciones, intercambios, llamadas y profundidad, y el tiempo se mide con `Stopwatch` en ms y ticks.
- [ ] R-19 y R-20: funcionan los datos preestablecidos, los generados al azar y los escritos a mano.
- [ ] R-22: las entradas inválidas muestran un mensaje claro y el programa no se cierra.
- [ ] R-27: la animación muestra el paso a paso con colores y leyenda.
- [ ] R-28: se ven la lista original y la ordenada lado a lado.
- [ ] R-29 y R-30: las métricas se actualizan y el tiempo mostrado es el del algoritmo, no el de la animación.
- [ ] R-31 y R-32: la ventana nunca se congela, y "Detener" y cerrar la ventana funcionan sin errores.
- [ ] R-34 a R-37: la consola mide Stooge Sort con 5 tamaños y 3 escenarios, y la columna "¿Coincide?" dice "Sí" en todas las filas.
- [ ] R-38: la consola compara Stooge, Bubble, Merge y Quick Sort con los mismos datos.
- [ ] T-01 a T-18: todas las pruebas dan los valores esperados.
- [ ] Las reglas de estructura de la sección 2 se respetaron en todo momento, y `FormPrincipal` se abre correctamente en el diseñador de Visual Studio.
