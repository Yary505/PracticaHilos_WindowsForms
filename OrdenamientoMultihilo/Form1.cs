using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Word = Microsoft.Office.Interop.Word;

namespace OrdenamientoMultihilo
{
    public partial class Form1 : Form
    {
        private List<int> listaOriginal;
        private List<int> listaBurbuja;
        private List<int> listaQuick;
        private List<int> listaMerge;
        private List<int> listaSelection;

        private Thread hiloBurbuja;
        private Thread hiloMerge;
        private Thread hiloSelection;

        private Stopwatch relojBurbuja = new Stopwatch();
        private Stopwatch relojQuick = new Stopwatch();
        private Stopwatch relojMerge = new Stopwatch();
        private Stopwatch relojSelection = new Stopwatch();

        private long tiempoBurbuja;
        private long tiempoQuick;
        private long tiempoMerge;
        private long tiempoSelection;

        private bool cancelar = false;

        // Lista para registrar iteraciones
        private List<string> registroIteraciones = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        // ------------------- GENERAR NÚMEROS -------------------
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Por favor ingrese un número válido de elementos.");
                return;
            }

            Random rnd = new Random();
            listaOriginal = new List<int>();
            for (int i = 0; i < cantidad; i++)
            {
                listaOriginal.Add(rnd.Next(0, 100000));
            }

            MessageBox.Show($"Lista generada correctamente con {cantidad} números.");
        }

        // ------------------- INICIAR ORDENAMIENTO -------------------
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            cancelar = false;
            registroIteraciones.Clear();
            ConfigurateChart();

            if (listaOriginal == null || listaOriginal.Count == 0)
            {
                MessageBox.Show("Primero genera los datos.");
                return;
            }

            listaBurbuja = new List<int>(listaOriginal);
            listaQuick = new List<int>(listaOriginal);
            listaMerge = new List<int>(listaOriginal);
            listaSelection = new List<int>(listaOriginal);

            // Burbuja
            hiloBurbuja = new Thread(new ThreadStart(OrdenarBurbuja));
            hiloBurbuja.Start();

            // QuickSort
            backgroundWorkerQuickSort.RunWorkerAsync(listaQuick);

            // MergeSort
            hiloMerge = new Thread(new ThreadStart(OrdenarMerge));
            hiloMerge.Start();

            // Selection
            hiloSelection = new Thread(new ThreadStart(OrdenarSelection));
            hiloSelection.Start();
        }

        // ------------------- BURBUJA -------------------
        private void OrdenarBurbuja()
        {
            relojBurbuja.Restart();
            int n = listaBurbuja.Count;

            for (int i = 0; i < n - 1 && !cancelar; i++)
            {
                for (int j = 0; j < n - i - 1 && !cancelar; j++)
                {
                    if (listaBurbuja[j] > listaBurbuja[j + 1])
                    {
                        int temp = listaBurbuja[j];
                        listaBurbuja[j] = listaBurbuja[j + 1];
                        listaBurbuja[j + 1] = temp;
                    }
                }

                // Guardar iteración cada 1000 pasos
                if (i % 1000 == 0)
                {
                    registroIteraciones.Add(
                        $"Burbuja - Iteración {i}: {string.Join(", ", listaBurbuja.GetRange(0, Math.Min(20, listaBurbuja.Count)))} ..."
                    );

                    int progreso = (int)((i / (float)n) * 100);
                    this.Invoke(new Action(() =>
                    {
                        progressBurbuja.Value = Math.Min(progreso, 100);
                        bubbleLabel.Text = $"Burbuja: {progreso}%";
                    }));
                }
            }

            relojBurbuja.Stop();
            tiempoBurbuja = relojBurbuja.ElapsedMilliseconds;

            this.Invoke(new Action(() =>
            {
                progressBurbuja.Value = 100;
                bubbleLabel.Text = $"Burbuja: Completado en {tiempoBurbuja} ms";
            }));

            ActualizarChart("Burbuja", tiempoBurbuja);
        }

        // ------------------- QUICK SORT -------------------
        private void QuickSort(List<int> lista, int izquierda, int derecha, BackgroundWorker worker)
        {
            if (cancelar) return;

            if (izquierda < derecha)
            {
                int pivot = Particionar(lista, izquierda, derecha);
                QuickSort(lista, izquierda, pivot - 1, worker);
                QuickSort(lista, pivot + 1, derecha, worker);
            }

            // Guardar iteraciones cada 5000 elementos
            if (derecha % 5000 == 0)
            {
                registroIteraciones.Add(
                    $"QuickSort - Paso {derecha}: {string.Join(", ", lista.GetRange(0, Math.Min(20, lista.Count)))} ..."
                );

                int progress = (int)(derecha / (float)lista.Count * 100);
                worker.ReportProgress(Math.Min(progress, 100));
            }
        }

        private int Particionar(List<int> lista, int izquierda, int derecha)
        {
            int pivote = lista[derecha];
            int i = izquierda - 1;
            for (int j = izquierda; j < derecha; j++)
            {
                if (lista[j] <= pivote)
                {
                    i++;
                    int temp = lista[i];
                    lista[i] = lista[j];
                    lista[j] = temp;
                }
            }

            int temp2 = lista[i + 1];
            lista[i + 1] = lista[derecha];
            lista[derecha] = temp2;
            return i + 1;
        }

        private void backgroundWorkerQuickSort_DoWork(object sender, DoWorkEventArgs e)
        {
            relojQuick.Restart();
            List<int> lista = (List<int>)e.Argument;
            QuickSort(lista, 0, lista.Count - 1, backgroundWorkerQuickSort);
        }

        private void backgroundWorkerQuickSort_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressQuickSort.Value = e.ProgressPercentage;
            quickSortLabel.Text = $"QuickSort: {e.ProgressPercentage}%";
        }

        private void backgroundWorkerQuickSort_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (cancelar) return;

            relojQuick.Stop();
            tiempoQuick = relojQuick.ElapsedMilliseconds;

            quickSortLabel.Text = $"QuickSort: Completado en {tiempoQuick} ms";
            progressQuickSort.Value = 100;

            ActualizarChart("QuickSort", tiempoQuick);
        }

        // ------------------- MERGE SORT -------------------
        private void OrdenarMerge()
        {
            relojMerge.Restart();
            MergeSort(listaMerge, 0, listaMerge.Count - 1);
            relojMerge.Stop();
            tiempoMerge = relojMerge.ElapsedMilliseconds;

            this.Invoke(new Action(() =>
            {
                progressMergeSort.Value = 100;
                mergeLabel.Text = $"Merge Sort: Completado en {tiempoMerge} ms";
            }));

            ActualizarChart("MergeSort", tiempoMerge);
        }

        private void MergeSort(List<int> lista, int izquierda, int derecha)
        {
            if (cancelar) return;

            if (izquierda < derecha)
            {
                int medio = (izquierda + derecha) / 2;
                MergeSort(lista, izquierda, medio);
                MergeSort(lista, medio + 1, derecha);
                Merge(lista, izquierda, medio, derecha);
            }

            // Guardar iteración por cada 1000 elementos
            if (izquierda % 1000 == 0)
            {
                registroIteraciones.Add(
                    $"MergeSort - Paso {izquierda}: {string.Join(", ", lista.GetRange(0, Math.Min(20, lista.Count)))} ..."
                );
            }
        }

        private void Merge(List<int> lista, int izquierda, int medio, int derecha)
        {
            int n1 = medio - izquierda + 1;
            int n2 = derecha - medio;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++) L[i] = lista[izquierda + i];
            for (int j = 0; j < n2; j++) R[j] = lista[medio + 1 + j];

            int iL = 0, iR = 0, k = izquierda;
            while (iL < n1 && iR < n2)
            {
                lista[k++] = (L[iL] <= R[iR]) ? L[iL++] : R[iR++];
            }
            while (iL < n1) lista[k++] = L[iL++];
            while (iR < n2) lista[k++] = R[iR++];
        }

        // ------------------- SELECTION SORT -------------------
        private void OrdenarSelection()
        {
            relojSelection.Restart();
            int n = listaSelection.Count;

            for (int i = 0; i < n - 1 && !cancelar; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n && !cancelar; j++)
                {
                    if (listaSelection[j] < listaSelection[minIndex])
                        minIndex = j;
                }

                int temp = listaSelection[minIndex];
                listaSelection[minIndex] = listaSelection[i];
                listaSelection[i] = temp;

                if (i % 1000 == 0)
                {
                    registroIteraciones.Add(
                        $"Selection - Iteración {i}: {string.Join(", ", listaSelection.GetRange(0, Math.Min(20, listaSelection.Count)))} ..."
                    );

                    int progreso = (int)((i / (float)n) * 100);
                    this.Invoke(new Action(() =>
                    {
                        progressSelectionSort.Value = Math.Min(progreso, 100);
                        selectionLabel.Text = $"Selection: {progreso}%";
                    }));
                }
            }

            relojSelection.Stop();
            tiempoSelection = relojSelection.ElapsedMilliseconds;

            this.Invoke(new Action(() =>
            {
                progressSelectionSort.Value = 100;
                selectionLabel.Text = $"Selection: Completado en {tiempoSelection} ms";
            }));

            ActualizarChart("SelectionSort", tiempoSelection);
        }

        // ------------------- GUARDAR EN WORD -------------------
        private void btnGuardarReporte_Click(object sender, EventArgs e)
        {
            if (registroIteraciones.Count == 0)
            {
                MessageBox.Show("No hay iteraciones registradas aún.");
                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog
            {
                Filter = "Documento Word (*.docx)|*.docx",
                Title = "Guardar reporte de iteraciones",
                FileName = "IteracionesOrdenamiento.docx"
            };

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                GuardarEnWord(saveFile.FileName);
                MessageBox.Show("Reporte guardado correctamente.");
            }
        }

        private void GuardarEnWord(string ruta)
        {
            Word.Application wordApp = new Word.Application();
            Word.Document doc = wordApp.Documents.Add();

            // Título
            Word.Paragraph titulo = doc.Content.Paragraphs.Add();
            titulo.Range.Text = "Registro de Iteraciones - Algoritmos de Ordenamiento";
            titulo.Range.Font.Bold = 1;
            titulo.Range.Font.Size = 16;
            titulo.Range.InsertParagraphAfter();

            // Fecha
            Word.Paragraph fecha = doc.Content.Paragraphs.Add();
            fecha.Range.Text = $"Generado el {DateTime.Now}";
            fecha.Range.Font.Bold = 0;
            fecha.Range.Font.Size = 12;
            fecha.Range.InsertParagraphAfter();

            // Contenido
            foreach (var linea in registroIteraciones)
            {
                Word.Paragraph parrafo = doc.Content.Paragraphs.Add();
                parrafo.Range.Text = linea;
                parrafo.Range.InsertParagraphAfter();
            }

            doc.SaveAs2(ruta);
            doc.Close();
            wordApp.Quit();
        }

        // ------------------- GRAFICO -------------------
        private void ConfigurateChart()
        {
            chartResultados.Series.Clear();
            chartResultados.ChartAreas.Clear();

            ChartArea area = new ChartArea("Area Principal");
            chartResultados.ChartAreas.Add(area);

            Series serie = new Series("Tiempos")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                Color = System.Drawing.Color.SteelBlue
            };
            chartResultados.Series.Add(serie);

            chartResultados.Titles.Clear();
            chartResultados.Titles.Add("Comparativa de Algoritmos");

            chartResultados.ChartAreas[0].AxisX.Title = "Algoritmos";
            chartResultados.ChartAreas[0].AxisY.Title = "Tiempo (ms)";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = false;
        }

        private void ActualizarChart(string algoritmo, long tiempo)
        {
            this.Invoke(new Action(() =>
            {
                var serie = chartResultados.Series["Tiempos"];
                bool encontrado = false;

                foreach (var punto in serie.Points)
                {
                    if (punto.AxisLabel == algoritmo)
                    {
                        punto.YValues[0] = tiempo;
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                {
                    serie.Points.AddXY(algoritmo, tiempo);
                }

                chartResultados.Invalidate();
            }));
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            cancelar = true;

            try
            {
                if (hiloBurbuja?.IsAlive == true) hiloBurbuja.Join(500);
                if (hiloMerge?.IsAlive == true) hiloMerge.Join(500);
                if (hiloSelection?.IsAlive == true) hiloSelection.Join(500);

                if (backgroundWorkerQuickSort.IsBusy)
                    backgroundWorkerQuickSort.CancelAsync();

                this.Invoke(new Action(() =>
                {
                    bubbleLabel.Text = "Burbuja: Cancelado";
                    quickSortLabel.Text = "QuickSort: Cancelado";
                    mergeLabel.Text = "MergeSort: Cancelado";
                    selectionLabel.Text = "Selection: Cancelado";

                    progressBurbuja.Value = 0;
                    progressQuickSort.Value = 0;
                    progressMergeSort.Value = 0;
                    progressSelectionSort.Value = 0;
                }));

                MessageBox.Show("Procesos cancelados correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al detener los procesos: {ex.Message}");
            }
        }

    }
}
