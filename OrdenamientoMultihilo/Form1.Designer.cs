namespace OrdenamientoMultihilo
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.progressBurbuja = new System.Windows.Forms.ProgressBar();
            this.progressQuickSort = new System.Windows.Forms.ProgressBar();
            this.bubbleLabel = new System.Windows.Forms.Label();
            this.quickSortLabel = new System.Windows.Forms.Label();
            this.backgroundWorkerQuickSort = new System.ComponentModel.BackgroundWorker();
            this.progressSelectionSort = new System.Windows.Forms.ProgressBar();
            this.progressMergeSort = new System.Windows.Forms.ProgressBar();
            this.mergeLabel = new System.Windows.Forms.Label();
            this.selectionLabel = new System.Windows.Forms.Label();
            this.chartResultados = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnDetener = new System.Windows.Forms.Button();
            this.textCantidad = new System.Windows.Forms.TextBox();
            this.cantidadLabel = new System.Windows.Forms.Label();
            this.btnGuardarReporte = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(228, 37);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(100, 22);
            this.btnGenerar.TabIndex = 0;
            this.btnGenerar.Text = "Generar Datos";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(12, 76);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(129, 23);
            this.btnIniciar.TabIndex = 1;
            this.btnIniciar.Text = "Iniciar Ordenamientos";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // progressBurbuja
            // 
            this.progressBurbuja.Location = new System.Drawing.Point(12, 128);
            this.progressBurbuja.Name = "progressBurbuja";
            this.progressBurbuja.Size = new System.Drawing.Size(316, 23);
            this.progressBurbuja.TabIndex = 2;
            // 
            // progressQuickSort
            // 
            this.progressQuickSort.Location = new System.Drawing.Point(12, 184);
            this.progressQuickSort.Name = "progressQuickSort";
            this.progressQuickSort.Size = new System.Drawing.Size(316, 23);
            this.progressQuickSort.TabIndex = 3;
            // 
            // bubbleLabel
            // 
            this.bubbleLabel.AutoSize = true;
            this.bubbleLabel.Location = new System.Drawing.Point(12, 112);
            this.bubbleLabel.Name = "bubbleLabel";
            this.bubbleLabel.Size = new System.Drawing.Size(63, 13);
            this.bubbleLabel.TabIndex = 4;
            this.bubbleLabel.Text = "Burbuja: 0%";
            // 
            // quickSortLabel
            // 
            this.quickSortLabel.AutoSize = true;
            this.quickSortLabel.Location = new System.Drawing.Point(12, 168);
            this.quickSortLabel.Name = "quickSortLabel";
            this.quickSortLabel.Size = new System.Drawing.Size(74, 13);
            this.quickSortLabel.TabIndex = 5;
            this.quickSortLabel.Text = "QuickSort: 0%";
            // 
            // backgroundWorkerQuickSort
            // 
            this.backgroundWorkerQuickSort.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorkerQuickSort_DoWork);
            this.backgroundWorkerQuickSort.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backgroundWorkerQuickSort_ProgressChanged);
            this.backgroundWorkerQuickSort.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backgroundWorkerQuickSort_RunWorkerCompleted);
            // 
            // progressSelectionSort
            // 
            this.progressSelectionSort.Location = new System.Drawing.Point(12, 291);
            this.progressSelectionSort.Name = "progressSelectionSort";
            this.progressSelectionSort.Size = new System.Drawing.Size(316, 23);
            this.progressSelectionSort.TabIndex = 6;
            // 
            // progressMergeSort
            // 
            this.progressMergeSort.Location = new System.Drawing.Point(12, 239);
            this.progressMergeSort.Name = "progressMergeSort";
            this.progressMergeSort.Size = new System.Drawing.Size(316, 23);
            this.progressMergeSort.TabIndex = 7;
            // 
            // mergeLabel
            // 
            this.mergeLabel.AutoSize = true;
            this.mergeLabel.Location = new System.Drawing.Point(12, 223);
            this.mergeLabel.Name = "mergeLabel";
            this.mergeLabel.Size = new System.Drawing.Size(79, 13);
            this.mergeLabel.TabIndex = 8;
            this.mergeLabel.Text = "Merge Sort: 0%";
            // 
            // selectionLabel
            // 
            this.selectionLabel.AutoSize = true;
            this.selectionLabel.Location = new System.Drawing.Point(12, 275);
            this.selectionLabel.Name = "selectionLabel";
            this.selectionLabel.Size = new System.Drawing.Size(93, 13);
            this.selectionLabel.TabIndex = 9;
            this.selectionLabel.Text = "Selection Sort: 0%";
            // 
            // chartResultados
            // 
            chartArea3.Name = "ChartArea1";
            this.chartResultados.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartResultados.Legends.Add(legend3);
            this.chartResultados.Location = new System.Drawing.Point(348, 24);
            this.chartResultados.Name = "chartResultados";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartResultados.Series.Add(series3);
            this.chartResultados.Size = new System.Drawing.Size(429, 303);
            this.chartResultados.TabIndex = 10;
            this.chartResultados.Text = "chart1";
            // 
            // btnDetener
            // 
            this.btnDetener.Location = new System.Drawing.Point(253, 76);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(75, 23);
            this.btnDetener.TabIndex = 11;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            // 
            // textCantidad
            // 
            this.textCantidad.Location = new System.Drawing.Point(12, 37);
            this.textCantidad.Name = "textCantidad";
            this.textCantidad.Size = new System.Drawing.Size(208, 20);
            this.textCantidad.TabIndex = 12;
            // 
            // cantidadLabel
            // 
            this.cantidadLabel.AutoSize = true;
            this.cantidadLabel.Location = new System.Drawing.Point(12, 21);
            this.cantidadLabel.Name = "cantidadLabel";
            this.cantidadLabel.Size = new System.Drawing.Size(116, 13);
            this.cantidadLabel.TabIndex = 13;
            this.cantidadLabel.Text = "Cantidad de Elementos";
            // 
            // btnGuardarReporte
            // 
            this.btnGuardarReporte.Location = new System.Drawing.Point(218, 329);
            this.btnGuardarReporte.Name = "btnGuardarReporte";
            this.btnGuardarReporte.Size = new System.Drawing.Size(110, 26);
            this.btnGuardarReporte.TabIndex = 14;
            this.btnGuardarReporte.Text = "Guardar Reporte";
            this.btnGuardarReporte.UseVisualStyleBackColor = true;
            this.btnGuardarReporte.Click += new System.EventHandler(this.btnGuardarReporte_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(789, 367);
            this.Controls.Add(this.btnGuardarReporte);
            this.Controls.Add(this.cantidadLabel);
            this.Controls.Add(this.textCantidad);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.chartResultados);
            this.Controls.Add(this.selectionLabel);
            this.Controls.Add(this.mergeLabel);
            this.Controls.Add(this.progressMergeSort);
            this.Controls.Add(this.progressSelectionSort);
            this.Controls.Add(this.quickSortLabel);
            this.Controls.Add(this.bubbleLabel);
            this.Controls.Add(this.progressQuickSort);
            this.Controls.Add(this.progressBurbuja);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnGenerar);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chartResultados)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.ProgressBar progressBurbuja;
        private System.Windows.Forms.ProgressBar progressQuickSort;
        private System.Windows.Forms.Label bubbleLabel;
        private System.Windows.Forms.Label quickSortLabel;
        private System.ComponentModel.BackgroundWorker backgroundWorkerQuickSort;
        private System.Windows.Forms.ProgressBar progressSelectionSort;
        private System.Windows.Forms.ProgressBar progressMergeSort;
        private System.Windows.Forms.Label mergeLabel;
        private System.Windows.Forms.Label selectionLabel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResultados;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.TextBox textCantidad;
        private System.Windows.Forms.Label cantidadLabel;
        private System.Windows.Forms.Button btnGuardarReporte;
    }
}

