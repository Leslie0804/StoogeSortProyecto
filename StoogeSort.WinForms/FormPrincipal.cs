using System.Diagnostics;
using System.Globalization;

namespace StoogeSort.WinForms
{
    public partial class FormPrincipal : Form
    {
        // ------------------------------------------------------------------
        // Tipos de dato (en el mismo orden que las opciones del ComboBox)
        // ------------------------------------------------------------------
        private const int TipoEnteros = 0;
        private const int TipoDecimales = 1;
        private const int TipoLetras = 2;
        private const int TipoPalabras = 3;

        // ------------------------------------------------------------------
        // Datos preestablecidos (R-20)
        // ------------------------------------------------------------------
        private static readonly string[] EnterosPreestablecidos =
            { "42", "17", "85", "3", "64", "29", "91", "8", "56", "73", "12", "38", "97", "25", "60", "5", "81", "47", "19", "70" };

        private static readonly string[] DecimalesPreestablecidos =
            { "3.75", "12.50", "0.99", "7.25", "15.00", "2.50", "9.99", "4.10", "11.75", "1.05", "6.60", "8.30" };

        private static readonly string[] LetrasPreestablecidas =
            { "m", "A", "z", "ñ", "C", "b", "Q", "e", "n", "T" };

        private static readonly string[] PalabrasPreestablecidas =
            { "Zorro", "árbol", "casa", "Ñandú", "abeja", "Mesa", "niño", "perro", "Elefante", "uva", "Casa", "lápiz" };

        // Letras del alfabeto español para generar al azar (incluye Ñ y ñ).
        private const string AlfabetoEspanol = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyz";

        // Lista interna de palabras para generar al azar (R-21: al menos 40).
        private static readonly string[] PalabrasParaAzar =
        {
            "árbol", "casa", "perro", "gato", "niño", "Ñandú", "mesa", "silla", "lápiz", "cuaderno",
            "ventana", "puerta", "sol", "luna", "estrella", "río", "montaña", "México", "canción", "corazón",
            "jardín", "flor", "manzana", "plátano", "uva", "pera", "limón", "café", "leche", "pan",
            "queso", "ratón", "búho", "águila", "Zorro", "Elefante", "tiburón", "mariposa", "sueño", "año",
            "piña", "Óscar", "Ángel", "camión", "música"
        };

        // ------------------------------------------------------------------
        // Colores de la visualización (los mismos se usan en la leyenda)
        // ------------------------------------------------------------------
        private static readonly Color ColorNormal = Color.SteelBlue;
        private static readonly Color ColorComparando = Color.Orange;
        private static readonly Color ColorIntercambio = Color.Crimson;
        private static readonly Color ColorRango = Color.FromArgb(255, 245, 180);
        private static readonly Color ColorTerminado = Color.ForestGreen;

        // ------------------------------------------------------------------
        // Ajustes de la animación (R-31)
        // ------------------------------------------------------------------
        // Con velocidad 0 se procesan 180 pasos por milisegundo
        // (unos 3,000 pasos por cuadro a 60 cuadros por segundo).
        private const double PasosPorMsConVelocidadCero = 180;

        // Tiempo mínimo entre dos dibujos: unas 60 veces por segundo como máximo.
        private const double MsEntreDibujos = 15;

        // ------------------------------------------------------------------
        // Estado del programa
        // ------------------------------------------------------------------
        private readonly Random azar = new Random();

        private int tipoCargado = TipoEnteros;                 // Tipo de los datos cargados
        private string[] datosCargados = Array.Empty<string>(); // Datos cargados, como texto

        // Lo que se ve en el dibujo (se modifica durante la animación).
        private string[] textosVista = Array.Empty<string>();
        private double[] valoresVista = Array.Empty<double>();

        // Resultado de preparar el ordenamiento.
        private List<PasoOrdenamiento> pasos = new List<PasoOrdenamiento>();
        private MetricasOrdenamiento metricasMedidas = new MetricasOrdenamiento();
        private string[] textosOrdenados = Array.Empty<string>();

        // Contadores que se van llenando durante la animación.
        private long comparacionesAnimadas;
        private long intercambiosAnimados;
        private long llamadasAnimadas;
        private int profundidadActual;
        private int profundidadMaximaAnimada;

        // Posiciones que se resaltan en el dibujo (-1 = ninguna).
        private int comparandoA = -1, comparandoB = -1;
        private int intercambioA = -1, intercambioB = -1;
        private int rangoI = -1, rangoJ = -1;
        private bool terminado;

        // Control de la animación.
        private CancellationTokenSource? cancelacion;
        private bool ordenando;
        private bool cerrando;

        // Letras para el dibujo.
        private readonly Font fuenteValores = new Font("Segoe UI", 9F);
        private readonly Font fuenteValoresChica = new Font("Segoe UI", 7F);
        private readonly Font fuenteRecuadros = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font fuenteRecuadrosChica = new Font("Segoe UI", 8F, FontStyle.Bold);

        public FormPrincipal()
        {
            InitializeComponent();

            // La leyenda usa los mismos colores que el dibujo.
            labelColorNormal.BackColor = ColorNormal;
            labelColorComparando.BackColor = ColorComparando;
            labelColorIntercambio.BackColor = ColorIntercambio;
            labelColorRango.BackColor = ColorRango;
            labelColorTerminado.BackColor = ColorTerminado;

            // Al abrir: tipo "Enteros". Esto dispara la carga de los preestablecidos.
            comboBoxTipo.SelectedIndex = TipoEnteros;
        }

        // ==================================================================
        // EVENTOS DE LOS CONTROLES DE DATOS
        // ==================================================================

        // Al cambiar el tipo de dato se cargan sus datos preestablecidos (R-18).
        private void comboBoxTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarPreestablecidos();
        }

        private void buttonCargarPreestablecidos_Click(object sender, EventArgs e)
        {
            CargarPreestablecidos();
        }

        private void buttonGenerarAzar_Click(object sender, EventArgs e)
        {
            int tipo = comboBoxTipo.SelectedIndex;
            int cantidad = (int)numericUpDownCantidad.Value;
            string[] nuevos = new string[cantidad];

            for (int k = 0; k < cantidad; k++)
            {
                nuevos[k] = GenerarValorAlAzar(tipo);
            }

            CargarDatos(tipo, nuevos);
        }

        // Mezcla las posiciones de los datos actuales con Fisher-Yates (R-23).
        private void buttonRandomizar_Click(object sender, EventArgs e)
        {
            string[] mezclados = (string[])datosCargados.Clone();

            // Se recorre de atrás hacia adelante; cada elemento se cambia
            // por otro elegido al azar entre los que todavía no se mezclan.
            for (int k = mezclados.Length - 1; k > 0; k--)
            {
                int otro = azar.Next(k + 1); // De 0 a k
                string temporal = mezclados[k];
                mezclados[k] = mezclados[otro];
                mezclados[otro] = temporal;
            }

            CargarDatos(tipoCargado, mezclados);
        }

        private void buttonCargarEscritos_Click(object sender, EventArgs e)
        {
            int tipo = comboBoxTipo.SelectedIndex;
            string? mensajeError;
            string[]? valores = ValidarDatosEscritos(textBoxDatosEscritos.Text, tipo, out mensajeError);

            if (valores == null)
            {
                // Hay un valor inválido: se avisa y no se cargan los datos.
                MessageBox.Show(mensajeError, "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CargarDatos(tipo, valores);
        }

        private void trackBarVelocidad_ValueChanged(object sender, EventArgs e)
        {
            labelVelocidad.Text = "Velocidad: " + trackBarVelocidad.Value + " ms por paso";
        }

        // ==================================================================
        // CARGA Y VALIDACIÓN DE DATOS
        // ==================================================================

        private void CargarPreestablecidos()
        {
            int tipo = comboBoxTipo.SelectedIndex;
            string[] preestablecidos;

            switch (tipo)
            {
                case TipoDecimales: preestablecidos = DecimalesPreestablecidos; break;
                case TipoLetras: preestablecidos = LetrasPreestablecidas; break;
                case TipoPalabras: preestablecidos = PalabrasPreestablecidas; break;
                default: preestablecidos = EnterosPreestablecidos; break;
            }

            CargarDatos(tipo, (string[])preestablecidos.Clone());
        }

        // Guarda los datos nuevos, pone los contadores en cero y redibuja (R-24).
        private void CargarDatos(int tipo, string[] datos)
        {
            tipoCargado = tipo;
            datosCargados = datos;

            // Lista original: los datos tal como se cargaron.
            listBoxOriginal.BeginUpdate();
            listBoxOriginal.Items.Clear();
            listBoxOriginal.Items.AddRange(datosCargados);
            listBoxOriginal.EndUpdate();

            // Lista ordenada: vacía hasta que se termine de ordenar.
            listBoxOrdenada.Items.Clear();

            metricasMedidas = new MetricasOrdenamiento();
            ReiniciarVista();
            labelEstado.Text = "Estado: Listo";
        }

        // Vuelve a mostrar los datos cargados, sin colores especiales y con contadores en cero.
        private void ReiniciarVista()
        {
            textosVista = (string[])datosCargados.Clone();
            valoresVista = new double[textosVista.Length];

            if (EsTipoNumerico(tipoCargado))
            {
                for (int k = 0; k < textosVista.Length; k++)
                {
                    valoresVista[k] = double.Parse(textosVista[k], CultureInfo.InvariantCulture);
                }
            }

            comparacionesAnimadas = 0;
            intercambiosAnimados = 0;
            llamadasAnimadas = 0;
            profundidadActual = 0;
            profundidadMaximaAnimada = 0;
            comparandoA = comparandoB = -1;
            intercambioA = intercambioB = -1;
            rangoI = rangoJ = -1;
            terminado = false;

            ActualizarMetricas();
            pictureBoxVisualizacion.Invalidate();
        }

        private string GenerarValorAlAzar(int tipo)
        {
            switch (tipo)
            {
                case TipoDecimales:
                    // De 0.01 a 100.00: se elige un número de centavos de 1 a 10,000.
                    int centavos = azar.Next(1, 10001);
                    return (centavos / 100m).ToString("0.00", CultureInfo.InvariantCulture);

                case TipoLetras:
                    return AlfabetoEspanol[azar.Next(AlfabetoEspanol.Length)].ToString();

                case TipoPalabras:
                    return PalabrasParaAzar[azar.Next(PalabrasParaAzar.Length)];

                default:
                    // Enteros de 1 a 100 (se permiten repetidos).
                    return azar.Next(1, 101).ToString(CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Revisa el texto escrito por el usuario (R-22).
        /// Si todo está bien, devuelve los valores limpios.
        /// Si hay un error, devuelve null y explica el problema en mensajeError.
        /// </summary>
        private static string[]? ValidarDatosEscritos(string texto, int tipo, out string? mensajeError)
        {
            mensajeError = null;

            if (string.IsNullOrWhiteSpace(texto))
            {
                mensajeError = "No escribiste ningún valor. Escribe al menos 2 valores separados por comas.";
                return null;
            }

            string[] partes = texto.Split(',');

            if (partes.Length < 2)
            {
                mensajeError = "Se necesitan al menos 2 valores, separados por comas.";
                return null;
            }

            if (partes.Length > 100)
            {
                mensajeError = "Se aceptan como máximo 100 valores. Escribiste " + partes.Length + ".";
                return null;
            }

            string[] valores = new string[partes.Length];

            for (int k = 0; k < partes.Length; k++)
            {
                // Se quitan los espacios sobrantes.
                string valor = partes[k].Trim();
                int posicion = k + 1;

                if (valor.Length == 0)
                {
                    mensajeError = "El valor número " + posicion + " está vacío. Revisa que no sobren comas.";
                    return null;
                }

                switch (tipo)
                {
                    case TipoEnteros:
                        int entero;
                        if (!int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out entero))
                        {
                            mensajeError = "El valor \"" + valor + "\" (número " + posicion + ") no es un número entero válido.";
                            return null;
                        }
                        valores[k] = entero.ToString(CultureInfo.InvariantCulture);
                        break;

                    case TipoDecimales:
                        decimal numeroDecimal;
                        if (!decimal.TryParse(valor, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                              CultureInfo.InvariantCulture, out numeroDecimal))
                        {
                            mensajeError = "El valor \"" + valor + "\" (número " + posicion + ") no es un número decimal válido. " +
                                           "Usa punto para los decimales, por ejemplo: 3.75";
                            return null;
                        }
                        valores[k] = numeroDecimal.ToString(CultureInfo.InvariantCulture);
                        break;

                    case TipoLetras:
                        // Se une una letra con su acento, por si vienen separados.
                        string letra = valor.Normalize();
                        if (letra.Length != 1)
                        {
                            mensajeError = "El valor \"" + valor + "\" (número " + posicion + ") tiene más de un carácter. " +
                                           "Cada letra debe ser exactamente un carácter.";
                            return null;
                        }
                        valores[k] = letra;
                        break;

                    default:
                        // Palabras: basta con que no esté vacía (ya se revisó arriba).
                        valores[k] = valor;
                        break;
                }
            }

            return valores;
        }

        private static bool EsTipoNumerico(int tipo)
        {
            return tipo == TipoEnteros || tipo == TipoDecimales;
        }

        // ==================================================================
        // INICIAR Y DETENER
        // ==================================================================

        private async void buttonIniciar_Click(object sender, EventArgs e)
        {
            if (ordenando)
            {
                return;
            }

            try
            {
                // Siempre se parte de los datos cargados (la lista original).
                listBoxOrdenada.Items.Clear();
                ReiniciarVista();

                // Pasos 1 y 2 de R-30: medir el tiempo y registrar los pasos.
                PrepararOrdenamientoSegunTipo();

                // El tiempo que se muestra es el del algoritmo real, no el de la animación.
                labelTiempoMs.Text = "Tiempo del algoritmo (ms): " +
                    metricasMedidas.TiempoMilisegundos.ToString("0.000", CultureInfo.InvariantCulture);
                labelTiempoTicks.Text = "Tiempo del algoritmo (ticks): " + FormatoNumero(metricasMedidas.TiempoTicks);

                ordenando = true;
                CambiarControles(false);
                labelEstado.Text = "Estado: Ordenando…";
                cancelacion = new CancellationTokenSource();

                // Paso 3 de R-30: la animación reproduce los pasos.
                await AnimarAsync(cancelacion.Token);

                MostrarTerminado();
            }
            catch (OperationCanceledException)
            {
                // Se presionó "Detener" o se cerró la ventana: la vista se queda como está.
                if (!cerrando && !IsDisposed)
                {
                    comparandoA = comparandoB = -1;
                    intercambioA = intercambioB = -1;
                    ActualizarMetricas();
                    pictureBoxVisualizacion.Invalidate();
                    labelEstado.Text = "Estado: Detenido";
                }
            }
            catch (Exception ex)
            {
                // R-06: el programa nunca se cierra por un error.
                if (!cerrando && !IsDisposed)
                {
                    MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    labelEstado.Text = "Estado: Detenido";
                }
            }
            finally
            {
                ordenando = false;
                cancelacion?.Dispose();
                cancelacion = null;
                if (!cerrando && !IsDisposed)
                {
                    CambiarControles(true);
                }
            }
        }

        private void buttonDetener_Click(object sender, EventArgs e)
        {
            cancelacion?.Cancel();
        }

        // Si se cierra la ventana mientras ordena, se cancela la animación sin errores.
        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            cerrando = true;
            cancelacion?.Cancel();
        }

        // Convierte los datos cargados a su tipo real y llama al método genérico.
        private void PrepararOrdenamientoSegunTipo()
        {
            int n = datosCargados.Length;

            switch (tipoCargado)
            {
                case TipoEnteros:
                    int[] enteros = new int[n];
                    for (int k = 0; k < n; k++)
                    {
                        enteros[k] = int.Parse(datosCargados[k], CultureInfo.InvariantCulture);
                    }
                    PrepararOrdenamiento(enteros, Comparadores.Enteros, TextoDeEntero);
                    break;

                case TipoDecimales:
                    decimal[] decimales = new decimal[n];
                    for (int k = 0; k < n; k++)
                    {
                        decimales[k] = decimal.Parse(datosCargados[k], CultureInfo.InvariantCulture);
                    }
                    PrepararOrdenamiento(decimales, Comparadores.Decimales, TextoDeDecimal);
                    break;

                case TipoLetras:
                    char[] letras = new char[n];
                    for (int k = 0; k < n; k++)
                    {
                        letras[k] = datosCargados[k][0];
                    }
                    PrepararOrdenamiento(letras, Comparadores.Letras, TextoDeLetra);
                    break;

                default:
                    string[] palabras = (string[])datosCargados.Clone();
                    PrepararOrdenamiento(palabras, Comparadores.Palabras, TextoDePalabra);
                    break;
            }
        }

        /// <summary>
        /// R-30: ordena una copia SIN observador para medir el tiempo,
        /// y otra copia CON observador para guardar la lista de pasos.
        /// </summary>
        private void PrepararOrdenamiento<T>(T[] datos, Comparison<T> comparar, Func<T, string> convertirATexto)
        {
            bool ascendente = radioButtonAscendente.Checked;

            // 1) Medición del tiempo real del algoritmo (sin observador).
            T[] copiaMedicion = (T[])datos.Clone();
            metricasMedidas = OrdenadorStooge.Ordenar(copiaMedicion, comparar, ascendente);

            // 2) Registro de los pasos para la animación (con observador).
            T[] copiaPasos = (T[])datos.Clone();
            pasos = new List<PasoOrdenamiento>();
            OrdenadorStooge.Ordenar(copiaPasos, comparar, ascendente, pasos.Add);

            // Resultado ordenado, para la lista "Lista ordenada".
            textosOrdenados = new string[copiaMedicion.Length];
            for (int k = 0; k < copiaMedicion.Length; k++)
            {
                textosOrdenados[k] = convertirATexto(copiaMedicion[k]);
            }
        }

        private static string TextoDeEntero(int valor) => valor.ToString(CultureInfo.InvariantCulture);
        private static string TextoDeDecimal(decimal valor) => valor.ToString(CultureInfo.InvariantCulture);
        private static string TextoDeLetra(char valor) => valor.ToString();
        private static string TextoDePalabra(string valor) => valor;

        // ==================================================================
        // ANIMACIÓN (R-31)
        // ==================================================================

        /// <summary>
        /// Reproduce la lista de pasos sin congelar la ventana.
        /// Usa Task.Delay con un CancellationToken. Se dibuja como máximo
        /// unas 60 veces por segundo, medido con Stopwatch.
        /// </summary>
        private async Task AnimarAsync(CancellationToken token)
        {
            Stopwatch reloj = Stopwatch.StartNew();
            double momentoAnterior = 0;
            double momentoUltimoDibujo = double.MinValue;
            double pasosPendientes = 1; // El primer paso se muestra de inmediato
            int indice = 0;

            while (indice < pasos.Count)
            {
                // La velocidad se puede cambiar mientras ordena, por eso se lee en cada vuelta.
                int milisegundosPorPaso = trackBarVelocidad.Value;
                double pasosPorMs = milisegundosPorPaso == 0
                    ? PasosPorMsConVelocidadCero
                    : 1.0 / milisegundosPorPaso;

                // Se acumulan los pasos que "tocan" según el tiempo que pasó.
                double ahora = reloj.Elapsed.TotalMilliseconds;
                pasosPendientes += (ahora - momentoAnterior) * pasosPorMs;
                momentoAnterior = ahora;

                // Si la ventana se atrasó, no se intenta recuperar todo de golpe.
                double limite = pasosPorMs * 100 + 1;
                if (pasosPendientes > limite)
                {
                    pasosPendientes = limite;
                }

                // Se aplican varios pasos en este cuadro, si corresponde.
                bool huboCambios = false;
                while (pasosPendientes >= 1 && indice < pasos.Count)
                {
                    AplicarPaso(pasos[indice]);
                    indice++;
                    pasosPendientes--;
                    huboCambios = true;
                }

                // Se redibuja solo si hubo cambios y ya pasó el tiempo mínimo entre dibujos.
                if (huboCambios && ahora - momentoUltimoDibujo >= MsEntreDibujos)
                {
                    ActualizarMetricas();
                    pictureBoxVisualizacion.Invalidate();
                    momentoUltimoDibujo = ahora;
                }

                // Espera sin congelar la ventana. Lanza una excepción si se cancela.
                await Task.Delay(1, token);
            }
        }

        // Aplica un paso a la vista y a los contadores.
        private void AplicarPaso(PasoOrdenamiento paso)
        {
            switch (paso.Tipo)
            {
                case TipoPaso.Llamada:
                    llamadasAnimadas++;
                    profundidadActual = paso.Profundidad;
                    if (profundidadActual > profundidadMaximaAnimada)
                    {
                        profundidadMaximaAnimada = profundidadActual;
                    }
                    rangoI = paso.I;
                    rangoJ = paso.J;
                    comparandoA = comparandoB = -1;
                    intercambioA = intercambioB = -1;
                    break;

                case TipoPaso.Comparacion:
                    comparacionesAnimadas++;
                    comparandoA = paso.I;
                    comparandoB = paso.J;
                    intercambioA = intercambioB = -1;
                    break;

                case TipoPaso.Intercambio:
                    intercambiosAnimados++;
                    IntercambiarEnVista(paso.I, paso.J);
                    intercambioA = paso.I;
                    intercambioB = paso.J;
                    comparandoA = comparandoB = -1;
                    break;
            }
        }

        private void IntercambiarEnVista(int a, int b)
        {
            string texto = textosVista[a];
            textosVista[a] = textosVista[b];
            textosVista[b] = texto;

            double valor = valoresVista[a];
            valoresVista[a] = valoresVista[b];
            valoresVista[b] = valor;
        }

        private void MostrarTerminado()
        {
            terminado = true;
            comparandoA = comparandoB = -1;
            intercambioA = intercambioB = -1;
            rangoI = rangoJ = -1;

            listBoxOrdenada.BeginUpdate();
            listBoxOrdenada.Items.Clear();
            listBoxOrdenada.Items.AddRange(textosOrdenados);
            listBoxOrdenada.EndUpdate();

            ActualizarMetricas();
            pictureBoxVisualizacion.Invalidate();
            labelEstado.Text = "Estado: Terminado";
        }

        // Mientras ordena, solo quedan activos "Detener" y la velocidad (R-32).
        private void CambiarControles(bool activos)
        {
            comboBoxTipo.Enabled = activos;
            numericUpDownCantidad.Enabled = activos;
            buttonCargarPreestablecidos.Enabled = activos;
            buttonGenerarAzar.Enabled = activos;
            buttonRandomizar.Enabled = activos;
            textBoxDatosEscritos.Enabled = activos;
            buttonCargarEscritos.Enabled = activos;
            radioButtonAscendente.Enabled = activos;
            radioButtonDescendente.Enabled = activos;
            buttonIniciar.Enabled = activos;
            buttonDetener.Enabled = !activos;
        }

        // ==================================================================
        // PANEL DE MÉTRICAS (R-29)
        // ==================================================================

        private void ActualizarMetricas()
        {
            labelNumeroDatos.Text = "Número de datos: " + FormatoNumero(datosCargados.Length);
            labelComparaciones.Text = "Comparaciones: " + FormatoNumero(comparacionesAnimadas);
            labelIntercambios.Text = "Intercambios: " + FormatoNumero(intercambiosAnimados);
            labelLlamadas.Text = "Llamadas recursivas: " + FormatoNumero(llamadasAnimadas);
            labelProfundidadActual.Text = "Profundidad actual: " + profundidadActual;
            labelProfundidadMaxima.Text = "Profundidad máxima: " + profundidadMaximaAnimada;
            labelRango.Text = rangoI >= 0 ? "Rango actual: [" + rangoI + ".." + rangoJ + "]" : "Rango actual: —";
            labelTiempoMs.Text = "Tiempo del algoritmo (ms): " +
                metricasMedidas.TiempoMilisegundos.ToString("0.000", CultureInfo.InvariantCulture);
            labelTiempoTicks.Text = "Tiempo del algoritmo (ticks): " + FormatoNumero(metricasMedidas.TiempoTicks);
        }

        private static string FormatoNumero(long numero)
        {
            return numero.ToString("N0", CultureInfo.InvariantCulture);
        }

        // ==================================================================
        // DIBUJO CON GDI+ (R-27)
        // ==================================================================

        private void pictureBoxVisualizacion_Paint(object sender, PaintEventArgs e)
        {
            if (textosVista.Length == 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Área de dibujo con un margen alrededor.
            RectangleF area = new RectangleF(20, 20,
                pictureBoxVisualizacion.ClientSize.Width - 40,
                pictureBoxVisualizacion.ClientSize.Height - 40);

            if (area.Width < 20 || area.Height < 20)
            {
                return;
            }

            if (EsTipoNumerico(tipoCargado))
            {
                DibujarBarras(e.Graphics, area);
            }
            else
            {
                DibujarRecuadros(e.Graphics, area);
            }
        }

        // Elige el color de un elemento según lo que está pasando con él.
        private Color ColorDelElemento(int posicion)
        {
            if (terminado) return ColorTerminado;
            if (posicion == intercambioA || posicion == intercambioB) return ColorIntercambio;
            if (posicion == comparandoA || posicion == comparandoB) return ColorComparando;
            return ColorNormal;
        }

        // Enteros y decimales: barras con altura proporcional al valor.
        private void DibujarBarras(Graphics g, RectangleF area)
        {
            int n = textosVista.Length;
            float anchoBarra = area.Width / n;

            // ¿Caben los números en horizontal? Si alguno no cabe, se escriben en vertical.
            bool vertical = false;
            float largoTextoMaximo = 0;
            for (int k = 0; k < n; k++)
            {
                SizeF medida = g.MeasureString(textosVista[k], fuenteValores);
                if (medida.Width > anchoBarra - 2) vertical = true;
            }

            Font fuente = vertical ? fuenteValoresChica : fuenteValores;
            using StringFormat formatoVertical = new StringFormat(StringFormatFlags.DirectionVertical);
            for (int k = 0; k < n; k++)
            {
                SizeF medida = vertical
                    ? g.MeasureString(textosVista[k], fuente, PointF.Empty, formatoVertical)
                    : g.MeasureString(textosVista[k], fuente);
                if (medida.Height > largoTextoMaximo) largoTextoMaximo = medida.Height;
            }

            // Se deja espacio arriba y abajo para escribir los valores.
            float margenTexto = largoTextoMaximo + 4;
            float alturaUtil = area.Height - 2 * margenTexto;
            if (alturaUtil < 10) alturaUtil = 10;

            // El rango de valores siempre incluye el cero, para dibujar la línea del cero.
            double minimo = 0, maximo = 0;
            for (int k = 0; k < n; k++)
            {
                if (valoresVista[k] < minimo) minimo = valoresVista[k];
                if (valoresVista[k] > maximo) maximo = valoresVista[k];
            }
            if (maximo == minimo) maximo = minimo + 1;

            float escala = (float)(alturaUtil / (maximo - minimo));
            float yCero = area.Top + margenTexto + (float)(maximo * escala);

            // Fondo sombreado del rango activo [i..j].
            if (rangoI >= 0 && !terminado)
            {
                using SolidBrush brochaRango = new SolidBrush(ColorRango);
                g.FillRectangle(brochaRango, area.Left + rangoI * anchoBarra, area.Top,
                                (rangoJ - rangoI + 1) * anchoBarra, area.Height);
            }

            // Línea del cero.
            g.DrawLine(Pens.Gray, area.Left, yCero, area.Right, yCero);

            float separacion = anchoBarra > 6 ? 2 : 0;
            for (int k = 0; k < n; k++)
            {
                float x = area.Left + k * anchoBarra;
                float alto = (float)(Math.Abs(valoresVista[k]) * escala);
                float yArriba = valoresVista[k] >= 0 ? yCero - alto : yCero;

                using (SolidBrush brocha = new SolidBrush(ColorDelElemento(k)))
                {
                    g.FillRectangle(brocha, x + separacion / 2, yArriba, anchoBarra - separacion, alto);
                }

                // Valor escrito sobre la barra (o debajo, si es negativo).
                // Si el valor es 0, se escribe junto a la línea del cero aunque la barra no tenga altura.
                string texto = textosVista[k];
                SizeF medida = vertical
                    ? g.MeasureString(texto, fuente, PointF.Empty, formatoVertical)
                    : g.MeasureString(texto, fuente);
                float xTexto = x + (anchoBarra - medida.Width) / 2;
                float yTexto = valoresVista[k] >= 0 ? yArriba - medida.Height - 1 : yCero + alto + 1;

                if (vertical)
                {
                    g.DrawString(texto, fuente, Brushes.Black, xTexto, yTexto, formatoVertical);
                }
                else
                {
                    g.DrawString(texto, fuente, Brushes.Black, xTexto, yTexto);
                }
            }
        }

        // Letras y palabras: recuadros del mismo tamaño, máximo 10 por fila.
        private void DibujarRecuadros(Graphics g, RectangleF area)
        {
            int n = textosVista.Length;
            int columnas = Math.Min(10, n);
            int filas = (n + columnas - 1) / columnas;

            float anchoCelda = area.Width / columnas;
            float altoCelda = Math.Min(area.Height / filas, 70);

            using StringFormat centrado = new StringFormat();
            centrado.Alignment = StringAlignment.Center;
            centrado.LineAlignment = StringAlignment.Center;
            centrado.FormatFlags = StringFormatFlags.NoWrap;
            centrado.Trimming = StringTrimming.EllipsisCharacter;

            using SolidBrush brochaRango = new SolidBrush(ColorRango);

            for (int k = 0; k < n; k++)
            {
                int fila = k / columnas;
                int columna = k % columnas;
                RectangleF celda = new RectangleF(area.Left + columna * anchoCelda,
                                                  area.Top + fila * altoCelda,
                                                  anchoCelda, altoCelda);

                // Fondo sombreado si el elemento está dentro del rango activo.
                if (!terminado && rangoI >= 0 && k >= rangoI && k <= rangoJ)
                {
                    g.FillRectangle(brochaRango, celda);
                }

                RectangleF recuadro = RectangleF.Inflate(celda, -5, -5);
                using (SolidBrush brocha = new SolidBrush(ColorDelElemento(k)))
                {
                    g.FillRectangle(brocha, recuadro);
                }
                g.DrawRectangle(Pens.DimGray, recuadro.X, recuadro.Y, recuadro.Width, recuadro.Height);

                // Si el texto no cabe con la letra normal, se usa una más chica.
                string texto = textosVista[k];
                Font fuente = g.MeasureString(texto, fuenteRecuadros).Width <= recuadro.Width - 4
                    ? fuenteRecuadros
                    : fuenteRecuadrosChica;
                g.DrawString(texto, fuente, Brushes.White, recuadro, centrado);
            }
        }
    }
}
