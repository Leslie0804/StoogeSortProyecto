namespace StoogeSort.WinForms
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxDatos = new GroupBox();
            labelTipo = new Label();
            comboBoxTipo = new ComboBox();
            buttonCargarPreestablecidos = new Button();
            labelCantidad = new Label();
            numericUpDownCantidad = new NumericUpDown();
            buttonGenerarAzar = new Button();
            buttonRandomizar = new Button();
            labelDatosEscritos = new Label();
            textBoxDatosEscritos = new TextBox();
            buttonCargarEscritos = new Button();
            groupBoxOrdenamiento = new GroupBox();
            radioButtonAscendente = new RadioButton();
            radioButtonDescendente = new RadioButton();
            labelVelocidad = new Label();
            trackBarVelocidad = new TrackBar();
            buttonIniciar = new Button();
            buttonDetener = new Button();
            panelDerecho = new Panel();
            tableLayoutPanelListas = new TableLayoutPanel();
            groupBoxListaOriginal = new GroupBox();
            listBoxOriginal = new ListBox();
            groupBoxListaOrdenada = new GroupBox();
            listBoxOrdenada = new ListBox();
            groupBoxMetricas = new GroupBox();
            labelNumeroDatos = new Label();
            labelComparaciones = new Label();
            labelIntercambios = new Label();
            labelLlamadas = new Label();
            labelProfundidadActual = new Label();
            labelProfundidadMaxima = new Label();
            labelRango = new Label();
            labelTiempoMs = new Label();
            labelTiempoTicks = new Label();
            labelEstado = new Label();
            panelLeyenda = new Panel();
            labelColorNormal = new Label();
            labelTextoNormal = new Label();
            labelColorComparando = new Label();
            labelTextoComparando = new Label();
            labelColorIntercambio = new Label();
            labelTextoIntercambio = new Label();
            labelColorRango = new Label();
            labelTextoRango = new Label();
            labelColorTerminado = new Label();
            labelTextoTerminado = new Label();
            pictureBoxVisualizacion = new PictureBox();
            groupBoxDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCantidad).BeginInit();
            groupBoxOrdenamiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarVelocidad).BeginInit();
            panelDerecho.SuspendLayout();
            tableLayoutPanelListas.SuspendLayout();
            groupBoxListaOriginal.SuspendLayout();
            groupBoxListaOrdenada.SuspendLayout();
            groupBoxMetricas.SuspendLayout();
            panelLeyenda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVisualizacion).BeginInit();
            SuspendLayout();
            //
            // groupBoxDatos
            //
            groupBoxDatos.Controls.Add(labelTipo);
            groupBoxDatos.Controls.Add(comboBoxTipo);
            groupBoxDatos.Controls.Add(buttonCargarPreestablecidos);
            groupBoxDatos.Controls.Add(labelCantidad);
            groupBoxDatos.Controls.Add(numericUpDownCantidad);
            groupBoxDatos.Controls.Add(buttonGenerarAzar);
            groupBoxDatos.Controls.Add(buttonRandomizar);
            groupBoxDatos.Controls.Add(labelDatosEscritos);
            groupBoxDatos.Controls.Add(textBoxDatosEscritos);
            groupBoxDatos.Controls.Add(buttonCargarEscritos);
            groupBoxDatos.Dock = DockStyle.Top;
            groupBoxDatos.Location = new Point(0, 0);
            groupBoxDatos.Name = "groupBoxDatos";
            groupBoxDatos.Size = new Size(1264, 95);
            groupBoxDatos.TabIndex = 0;
            groupBoxDatos.TabStop = false;
            groupBoxDatos.Text = "Datos";
            //
            // labelTipo
            //
            labelTipo.AutoSize = true;
            labelTipo.Location = new Point(12, 29);
            labelTipo.Name = "labelTipo";
            labelTipo.Size = new Size(76, 15);
            labelTipo.TabIndex = 0;
            labelTipo.Text = "Tipo de dato:";
            //
            // comboBoxTipo
            //
            comboBoxTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTipo.FormattingEnabled = true;
            comboBoxTipo.Items.AddRange(new object[] { "Enteros (int)", "Decimales (decimal)", "Letras (char)", "Palabras (string)" });
            comboBoxTipo.Location = new Point(96, 25);
            comboBoxTipo.Name = "comboBoxTipo";
            comboBoxTipo.Size = new Size(180, 23);
            comboBoxTipo.TabIndex = 1;
            comboBoxTipo.SelectedIndexChanged += comboBoxTipo_SelectedIndexChanged;
            //
            // buttonCargarPreestablecidos
            //
            buttonCargarPreestablecidos.Location = new Point(290, 23);
            buttonCargarPreestablecidos.Name = "buttonCargarPreestablecidos";
            buttonCargarPreestablecidos.Size = new Size(170, 28);
            buttonCargarPreestablecidos.TabIndex = 2;
            buttonCargarPreestablecidos.Text = "Cargar preestablecidos";
            buttonCargarPreestablecidos.UseVisualStyleBackColor = true;
            buttonCargarPreestablecidos.Click += buttonCargarPreestablecidos_Click;
            //
            // labelCantidad
            //
            labelCantidad.AutoSize = true;
            labelCantidad.Location = new Point(480, 29);
            labelCantidad.Name = "labelCantidad";
            labelCantidad.Size = new Size(58, 15);
            labelCantidad.TabIndex = 3;
            labelCantidad.Text = "Cantidad:";
            //
            // numericUpDownCantidad
            //
            numericUpDownCantidad.Location = new Point(545, 25);
            numericUpDownCantidad.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numericUpDownCantidad.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDownCantidad.Name = "numericUpDownCantidad";
            numericUpDownCantidad.Size = new Size(70, 23);
            numericUpDownCantidad.TabIndex = 4;
            numericUpDownCantidad.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // buttonGenerarAzar
            //
            buttonGenerarAzar.Location = new Point(630, 23);
            buttonGenerarAzar.Name = "buttonGenerarAzar";
            buttonGenerarAzar.Size = new Size(140, 28);
            buttonGenerarAzar.TabIndex = 5;
            buttonGenerarAzar.Text = "Generar al azar";
            buttonGenerarAzar.UseVisualStyleBackColor = true;
            buttonGenerarAzar.Click += buttonGenerarAzar_Click;
            //
            // buttonRandomizar
            //
            buttonRandomizar.Location = new Point(780, 23);
            buttonRandomizar.Name = "buttonRandomizar";
            buttonRandomizar.Size = new Size(180, 28);
            buttonRandomizar.TabIndex = 6;
            buttonRandomizar.Text = "Randomizar posiciones";
            buttonRandomizar.UseVisualStyleBackColor = true;
            buttonRandomizar.Click += buttonRandomizar_Click;
            //
            // labelDatosEscritos
            //
            labelDatosEscritos.AutoSize = true;
            labelDatosEscritos.Location = new Point(12, 64);
            labelDatosEscritos.Name = "labelDatosEscritos";
            labelDatosEscritos.Size = new Size(155, 15);
            labelDatosEscritos.TabIndex = 7;
            labelDatosEscritos.Text = "Datos separados por comas:";
            //
            // textBoxDatosEscritos
            //
            textBoxDatosEscritos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDatosEscritos.Location = new Point(180, 60);
            textBoxDatosEscritos.Name = "textBoxDatosEscritos";
            textBoxDatosEscritos.Size = new Size(890, 23);
            textBoxDatosEscritos.TabIndex = 8;
            //
            // buttonCargarEscritos
            //
            buttonCargarEscritos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCargarEscritos.Location = new Point(1082, 58);
            buttonCargarEscritos.Name = "buttonCargarEscritos";
            buttonCargarEscritos.Size = new Size(170, 28);
            buttonCargarEscritos.TabIndex = 9;
            buttonCargarEscritos.Text = "Cargar datos escritos";
            buttonCargarEscritos.UseVisualStyleBackColor = true;
            buttonCargarEscritos.Click += buttonCargarEscritos_Click;
            //
            // groupBoxOrdenamiento
            //
            groupBoxOrdenamiento.Controls.Add(radioButtonAscendente);
            groupBoxOrdenamiento.Controls.Add(radioButtonDescendente);
            groupBoxOrdenamiento.Controls.Add(labelVelocidad);
            groupBoxOrdenamiento.Controls.Add(trackBarVelocidad);
            groupBoxOrdenamiento.Controls.Add(buttonIniciar);
            groupBoxOrdenamiento.Controls.Add(buttonDetener);
            groupBoxOrdenamiento.Dock = DockStyle.Top;
            groupBoxOrdenamiento.Location = new Point(0, 95);
            groupBoxOrdenamiento.Name = "groupBoxOrdenamiento";
            groupBoxOrdenamiento.Size = new Size(1264, 75);
            groupBoxOrdenamiento.TabIndex = 1;
            groupBoxOrdenamiento.TabStop = false;
            groupBoxOrdenamiento.Text = "Ordenamiento";
            //
            // radioButtonAscendente
            //
            radioButtonAscendente.Appearance = Appearance.Button;
            radioButtonAscendente.Checked = true;
            radioButtonAscendente.Location = new Point(12, 24);
            radioButtonAscendente.Name = "radioButtonAscendente";
            radioButtonAscendente.Size = new Size(110, 30);
            radioButtonAscendente.TabIndex = 0;
            radioButtonAscendente.TabStop = true;
            radioButtonAscendente.Text = "Ascendente";
            radioButtonAscendente.TextAlign = ContentAlignment.MiddleCenter;
            radioButtonAscendente.UseVisualStyleBackColor = true;
            //
            // radioButtonDescendente
            //
            radioButtonDescendente.Appearance = Appearance.Button;
            radioButtonDescendente.Location = new Point(128, 24);
            radioButtonDescendente.Name = "radioButtonDescendente";
            radioButtonDescendente.Size = new Size(110, 30);
            radioButtonDescendente.TabIndex = 1;
            radioButtonDescendente.Text = "Descendente";
            radioButtonDescendente.TextAlign = ContentAlignment.MiddleCenter;
            radioButtonDescendente.UseVisualStyleBackColor = true;
            //
            // labelVelocidad
            //
            labelVelocidad.AutoSize = true;
            labelVelocidad.Location = new Point(260, 32);
            labelVelocidad.Name = "labelVelocidad";
            labelVelocidad.Size = new Size(156, 15);
            labelVelocidad.TabIndex = 2;
            labelVelocidad.Text = "Velocidad: 100 ms por paso";
            //
            // trackBarVelocidad
            //
            trackBarVelocidad.LargeChange = 50;
            trackBarVelocidad.Location = new Point(440, 22);
            trackBarVelocidad.Maximum = 500;
            trackBarVelocidad.Name = "trackBarVelocidad";
            trackBarVelocidad.Size = new Size(300, 45);
            trackBarVelocidad.SmallChange = 10;
            trackBarVelocidad.TabIndex = 3;
            trackBarVelocidad.TickFrequency = 50;
            trackBarVelocidad.Value = 100;
            trackBarVelocidad.ValueChanged += trackBarVelocidad_ValueChanged;
            //
            // buttonIniciar
            //
            buttonIniciar.Location = new Point(760, 24);
            buttonIniciar.Name = "buttonIniciar";
            buttonIniciar.Size = new Size(120, 30);
            buttonIniciar.TabIndex = 4;
            buttonIniciar.Text = "Iniciar";
            buttonIniciar.UseVisualStyleBackColor = true;
            buttonIniciar.Click += buttonIniciar_Click;
            //
            // buttonDetener
            //
            buttonDetener.Enabled = false;
            buttonDetener.Location = new Point(890, 24);
            buttonDetener.Name = "buttonDetener";
            buttonDetener.Size = new Size(120, 30);
            buttonDetener.TabIndex = 5;
            buttonDetener.Text = "Detener";
            buttonDetener.UseVisualStyleBackColor = true;
            buttonDetener.Click += buttonDetener_Click;
            //
            // panelDerecho
            //
            panelDerecho.Controls.Add(tableLayoutPanelListas);
            panelDerecho.Controls.Add(groupBoxMetricas);
            panelDerecho.Dock = DockStyle.Right;
            panelDerecho.Location = new Point(884, 170);
            panelDerecho.Name = "panelDerecho";
            panelDerecho.Size = new Size(380, 591);
            panelDerecho.TabIndex = 2;
            //
            // tableLayoutPanelListas
            //
            tableLayoutPanelListas.ColumnCount = 2;
            tableLayoutPanelListas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelListas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelListas.Controls.Add(groupBoxListaOriginal, 0, 0);
            tableLayoutPanelListas.Controls.Add(groupBoxListaOrdenada, 1, 0);
            tableLayoutPanelListas.Dock = DockStyle.Fill;
            tableLayoutPanelListas.Location = new Point(0, 255);
            tableLayoutPanelListas.Name = "tableLayoutPanelListas";
            tableLayoutPanelListas.RowCount = 1;
            tableLayoutPanelListas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelListas.Size = new Size(380, 336);
            tableLayoutPanelListas.TabIndex = 1;
            //
            // groupBoxListaOriginal
            //
            groupBoxListaOriginal.Controls.Add(listBoxOriginal);
            groupBoxListaOriginal.Dock = DockStyle.Fill;
            groupBoxListaOriginal.Location = new Point(3, 3);
            groupBoxListaOriginal.Name = "groupBoxListaOriginal";
            groupBoxListaOriginal.Size = new Size(184, 330);
            groupBoxListaOriginal.TabIndex = 0;
            groupBoxListaOriginal.TabStop = false;
            groupBoxListaOriginal.Text = "Lista original";
            //
            // listBoxOriginal
            //
            listBoxOriginal.Dock = DockStyle.Fill;
            listBoxOriginal.FormattingEnabled = true;
            listBoxOriginal.ItemHeight = 15;
            listBoxOriginal.Location = new Point(3, 19);
            listBoxOriginal.Name = "listBoxOriginal";
            listBoxOriginal.Size = new Size(178, 308);
            listBoxOriginal.TabIndex = 0;
            //
            // groupBoxListaOrdenada
            //
            groupBoxListaOrdenada.Controls.Add(listBoxOrdenada);
            groupBoxListaOrdenada.Dock = DockStyle.Fill;
            groupBoxListaOrdenada.Location = new Point(193, 3);
            groupBoxListaOrdenada.Name = "groupBoxListaOrdenada";
            groupBoxListaOrdenada.Size = new Size(184, 330);
            groupBoxListaOrdenada.TabIndex = 1;
            groupBoxListaOrdenada.TabStop = false;
            groupBoxListaOrdenada.Text = "Lista ordenada";
            //
            // listBoxOrdenada
            //
            listBoxOrdenada.Dock = DockStyle.Fill;
            listBoxOrdenada.FormattingEnabled = true;
            listBoxOrdenada.ItemHeight = 15;
            listBoxOrdenada.Location = new Point(3, 19);
            listBoxOrdenada.Name = "listBoxOrdenada";
            listBoxOrdenada.Size = new Size(178, 308);
            listBoxOrdenada.TabIndex = 0;
            //
            // groupBoxMetricas
            //
            groupBoxMetricas.Controls.Add(labelNumeroDatos);
            groupBoxMetricas.Controls.Add(labelComparaciones);
            groupBoxMetricas.Controls.Add(labelIntercambios);
            groupBoxMetricas.Controls.Add(labelLlamadas);
            groupBoxMetricas.Controls.Add(labelProfundidadActual);
            groupBoxMetricas.Controls.Add(labelProfundidadMaxima);
            groupBoxMetricas.Controls.Add(labelRango);
            groupBoxMetricas.Controls.Add(labelTiempoMs);
            groupBoxMetricas.Controls.Add(labelTiempoTicks);
            groupBoxMetricas.Controls.Add(labelEstado);
            groupBoxMetricas.Dock = DockStyle.Top;
            groupBoxMetricas.Location = new Point(0, 0);
            groupBoxMetricas.Name = "groupBoxMetricas";
            groupBoxMetricas.Size = new Size(380, 255);
            groupBoxMetricas.TabIndex = 0;
            groupBoxMetricas.TabStop = false;
            groupBoxMetricas.Text = "Métricas";
            //
            // labelNumeroDatos
            //
            labelNumeroDatos.AutoSize = true;
            labelNumeroDatos.Location = new Point(12, 25);
            labelNumeroDatos.Name = "labelNumeroDatos";
            labelNumeroDatos.Size = new Size(111, 15);
            labelNumeroDatos.TabIndex = 0;
            labelNumeroDatos.Text = "Número de datos: 0";
            //
            // labelComparaciones
            //
            labelComparaciones.AutoSize = true;
            labelComparaciones.Location = new Point(12, 47);
            labelComparaciones.Name = "labelComparaciones";
            labelComparaciones.Size = new Size(104, 15);
            labelComparaciones.TabIndex = 1;
            labelComparaciones.Text = "Comparaciones: 0";
            //
            // labelIntercambios
            //
            labelIntercambios.AutoSize = true;
            labelIntercambios.Location = new Point(12, 69);
            labelIntercambios.Name = "labelIntercambios";
            labelIntercambios.Size = new Size(89, 15);
            labelIntercambios.TabIndex = 2;
            labelIntercambios.Text = "Intercambios: 0";
            //
            // labelLlamadas
            //
            labelLlamadas.AutoSize = true;
            labelLlamadas.Location = new Point(12, 91);
            labelLlamadas.Name = "labelLlamadas";
            labelLlamadas.Size = new Size(126, 15);
            labelLlamadas.TabIndex = 3;
            labelLlamadas.Text = "Llamadas recursivas: 0";
            //
            // labelProfundidadActual
            //
            labelProfundidadActual.AutoSize = true;
            labelProfundidadActual.Location = new Point(12, 113);
            labelProfundidadActual.Name = "labelProfundidadActual";
            labelProfundidadActual.Size = new Size(118, 15);
            labelProfundidadActual.TabIndex = 4;
            labelProfundidadActual.Text = "Profundidad actual: 0";
            //
            // labelProfundidadMaxima
            //
            labelProfundidadMaxima.AutoSize = true;
            labelProfundidadMaxima.Location = new Point(12, 135);
            labelProfundidadMaxima.Name = "labelProfundidadMaxima";
            labelProfundidadMaxima.Size = new Size(126, 15);
            labelProfundidadMaxima.TabIndex = 5;
            labelProfundidadMaxima.Text = "Profundidad máxima: 0";
            //
            // labelRango
            //
            labelRango.AutoSize = true;
            labelRango.Location = new Point(12, 157);
            labelRango.Name = "labelRango";
            labelRango.Size = new Size(89, 15);
            labelRango.TabIndex = 6;
            labelRango.Text = "Rango actual: —";
            //
            // labelTiempoMs
            //
            labelTiempoMs.AutoSize = true;
            labelTiempoMs.Location = new Point(12, 179);
            labelTiempoMs.Name = "labelTiempoMs";
            labelTiempoMs.Size = new Size(180, 15);
            labelTiempoMs.TabIndex = 7;
            labelTiempoMs.Text = "Tiempo del algoritmo (ms): 0.000";
            //
            // labelTiempoTicks
            //
            labelTiempoTicks.AutoSize = true;
            labelTiempoTicks.Location = new Point(12, 201);
            labelTiempoTicks.Name = "labelTiempoTicks";
            labelTiempoTicks.Size = new Size(170, 15);
            labelTiempoTicks.TabIndex = 8;
            labelTiempoTicks.Text = "Tiempo del algoritmo (ticks): 0";
            //
            // labelEstado
            //
            labelEstado.AutoSize = true;
            labelEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelEstado.Location = new Point(12, 223);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(83, 15);
            labelEstado.TabIndex = 9;
            labelEstado.Text = "Estado: Listo";
            //
            // panelLeyenda
            //
            panelLeyenda.Controls.Add(labelColorNormal);
            panelLeyenda.Controls.Add(labelTextoNormal);
            panelLeyenda.Controls.Add(labelColorComparando);
            panelLeyenda.Controls.Add(labelTextoComparando);
            panelLeyenda.Controls.Add(labelColorIntercambio);
            panelLeyenda.Controls.Add(labelTextoIntercambio);
            panelLeyenda.Controls.Add(labelColorRango);
            panelLeyenda.Controls.Add(labelTextoRango);
            panelLeyenda.Controls.Add(labelColorTerminado);
            panelLeyenda.Controls.Add(labelTextoTerminado);
            panelLeyenda.Dock = DockStyle.Bottom;
            panelLeyenda.Location = new Point(0, 727);
            panelLeyenda.Name = "panelLeyenda";
            panelLeyenda.Size = new Size(884, 34);
            panelLeyenda.TabIndex = 3;
            //
            // labelColorNormal
            //
            labelColorNormal.BorderStyle = BorderStyle.FixedSingle;
            labelColorNormal.Location = new Point(12, 9);
            labelColorNormal.Name = "labelColorNormal";
            labelColorNormal.Size = new Size(24, 16);
            labelColorNormal.TabIndex = 0;
            //
            // labelTextoNormal
            //
            labelTextoNormal.AutoSize = true;
            labelTextoNormal.Location = new Point(40, 10);
            labelTextoNormal.Name = "labelTextoNormal";
            labelTextoNormal.Size = new Size(47, 15);
            labelTextoNormal.TabIndex = 1;
            labelTextoNormal.Text = "Normal";
            //
            // labelColorComparando
            //
            labelColorComparando.BorderStyle = BorderStyle.FixedSingle;
            labelColorComparando.Location = new Point(120, 9);
            labelColorComparando.Name = "labelColorComparando";
            labelColorComparando.Size = new Size(24, 16);
            labelColorComparando.TabIndex = 2;
            //
            // labelTextoComparando
            //
            labelTextoComparando.AutoSize = true;
            labelTextoComparando.Location = new Point(148, 10);
            labelTextoComparando.Name = "labelTextoComparando";
            labelTextoComparando.Size = new Size(76, 15);
            labelTextoComparando.TabIndex = 3;
            labelTextoComparando.Text = "Comparando";
            //
            // labelColorIntercambio
            //
            labelColorIntercambio.BorderStyle = BorderStyle.FixedSingle;
            labelColorIntercambio.Location = new Point(250, 9);
            labelColorIntercambio.Name = "labelColorIntercambio";
            labelColorIntercambio.Size = new Size(24, 16);
            labelColorIntercambio.TabIndex = 4;
            //
            // labelTextoIntercambio
            //
            labelTextoIntercambio.AutoSize = true;
            labelTextoIntercambio.Location = new Point(278, 10);
            labelTextoIntercambio.Name = "labelTextoIntercambio";
            labelTextoIntercambio.Size = new Size(86, 15);
            labelTextoIntercambio.TabIndex = 5;
            labelTextoIntercambio.Text = "Intercambiados";
            //
            // labelColorRango
            //
            labelColorRango.BorderStyle = BorderStyle.FixedSingle;
            labelColorRango.Location = new Point(400, 9);
            labelColorRango.Name = "labelColorRango";
            labelColorRango.Size = new Size(24, 16);
            labelColorRango.TabIndex = 6;
            //
            // labelTextoRango
            //
            labelTextoRango.AutoSize = true;
            labelTextoRango.Location = new Point(428, 10);
            labelTextoRango.Name = "labelTextoRango";
            labelTextoRango.Size = new Size(108, 15);
            labelTextoRango.TabIndex = 7;
            labelTextoRango.Text = "Rango activo [i..j]";
            //
            // labelColorTerminado
            //
            labelColorTerminado.BorderStyle = BorderStyle.FixedSingle;
            labelColorTerminado.Location = new Point(570, 9);
            labelColorTerminado.Name = "labelColorTerminado";
            labelColorTerminado.Size = new Size(24, 16);
            labelColorTerminado.TabIndex = 8;
            //
            // labelTextoTerminado
            //
            labelTextoTerminado.AutoSize = true;
            labelTextoTerminado.Location = new Point(598, 10);
            labelTextoTerminado.Name = "labelTextoTerminado";
            labelTextoTerminado.Size = new Size(64, 15);
            labelTextoTerminado.TabIndex = 9;
            labelTextoTerminado.Text = "Terminado";
            //
            // pictureBoxVisualizacion
            //
            pictureBoxVisualizacion.BackColor = Color.White;
            pictureBoxVisualizacion.Dock = DockStyle.Fill;
            pictureBoxVisualizacion.Location = new Point(0, 170);
            pictureBoxVisualizacion.Name = "pictureBoxVisualizacion";
            pictureBoxVisualizacion.Size = new Size(884, 557);
            pictureBoxVisualizacion.TabIndex = 4;
            pictureBoxVisualizacion.TabStop = false;
            pictureBoxVisualizacion.Paint += pictureBoxVisualizacion_Paint;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 761);
            Controls.Add(pictureBoxVisualizacion);
            Controls.Add(panelLeyenda);
            Controls.Add(panelDerecho);
            Controls.Add(groupBoxOrdenamiento);
            Controls.Add(groupBoxDatos);
            MinimumSize = new Size(1100, 700);
            Name = "FormPrincipal";
            Text = "Visualizador de Stooge Sort";
            FormClosing += FormPrincipal_FormClosing;
            groupBoxDatos.ResumeLayout(false);
            groupBoxDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCantidad).EndInit();
            groupBoxOrdenamiento.ResumeLayout(false);
            groupBoxOrdenamiento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarVelocidad).EndInit();
            panelDerecho.ResumeLayout(false);
            tableLayoutPanelListas.ResumeLayout(false);
            groupBoxListaOriginal.ResumeLayout(false);
            groupBoxListaOrdenada.ResumeLayout(false);
            groupBoxMetricas.ResumeLayout(false);
            groupBoxMetricas.PerformLayout();
            panelLeyenda.ResumeLayout(false);
            panelLeyenda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVisualizacion).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxDatos;
        private Label labelTipo;
        private ComboBox comboBoxTipo;
        private Button buttonCargarPreestablecidos;
        private Label labelCantidad;
        private NumericUpDown numericUpDownCantidad;
        private Button buttonGenerarAzar;
        private Button buttonRandomizar;
        private Label labelDatosEscritos;
        private TextBox textBoxDatosEscritos;
        private Button buttonCargarEscritos;
        private GroupBox groupBoxOrdenamiento;
        private RadioButton radioButtonAscendente;
        private RadioButton radioButtonDescendente;
        private Label labelVelocidad;
        private TrackBar trackBarVelocidad;
        private Button buttonIniciar;
        private Button buttonDetener;
        private Panel panelDerecho;
        private TableLayoutPanel tableLayoutPanelListas;
        private GroupBox groupBoxListaOriginal;
        private ListBox listBoxOriginal;
        private GroupBox groupBoxListaOrdenada;
        private ListBox listBoxOrdenada;
        private GroupBox groupBoxMetricas;
        private Label labelNumeroDatos;
        private Label labelComparaciones;
        private Label labelIntercambios;
        private Label labelLlamadas;
        private Label labelProfundidadActual;
        private Label labelProfundidadMaxima;
        private Label labelRango;
        private Label labelTiempoMs;
        private Label labelTiempoTicks;
        private Label labelEstado;
        private Panel panelLeyenda;
        private Label labelColorNormal;
        private Label labelTextoNormal;
        private Label labelColorComparando;
        private Label labelTextoComparando;
        private Label labelColorIntercambio;
        private Label labelTextoIntercambio;
        private Label labelColorRango;
        private Label labelTextoRango;
        private Label labelColorTerminado;
        private Label labelTextoTerminado;
        private PictureBox pictureBoxVisualizacion;
    }
}
