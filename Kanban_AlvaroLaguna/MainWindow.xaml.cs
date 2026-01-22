using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Kanban_AlvaroLaguna
{
    public partial class MainWindow : Window
    {
        private const string DATA_FILE = "kanban_data.json";

        // Mantenemos una referencia a la ventana de informe para actualizarla
        private FrmInformeKanban _ventanaInforme;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
            this.Closing += MainWindow_Closing;

            // SUSCRIPCIÓN AL EVENTO: Cuando cambie algo en el tablero, ejecutamos Tablero_DatosCambiados
            MiTableroKanban.DatosCambiados += Tablero_DatosCambiados;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CargarDatos();
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            GuardarDatos();
            // Cerrar el informe si está abierto para que no se quede colgado
            if (_ventanaInforme != null) _ventanaInforme.Close();
        }

        // --- MANEJADOR DEL EVENTO DE CAMBIO ---
        private void Tablero_DatosCambiados(object sender, EventArgs e)
        {
            // Si el informe está abierto y visible, le mandamos los datos frescos
            if (_ventanaInforme != null && _ventanaInforme.IsVisible)
            {
                _ventanaInforme.RefrescarDatos(MiTableroKanban.ObtenerTodasLasTareas());
            }
        }

        private void BtnNuevaTarea_Click(object sender, RoutedEventArgs e)
        {
            var columnas = MiTableroKanban.GetNombresColumnas();
            var dialog = new TaskDialog("", "", "", "Media", 0, columnas);

            if (dialog.ShowDialog() == true)
            {
                var nuevaTarea = new TaskModel
                {
                    Titulo = dialog.TituloResult,
                    Descripcion = dialog.DescripcionResult,
                    Responsable = dialog.ResponsableResult,
                    Prioridad = dialog.PrioridadResult
                };

                MiTableroKanban.AgregarTarea(nuevaTarea, dialog.ColumnaSeleccionadaIndex);
            }
        }

        // --- Botón para el Informe (Modificado a No-Modal) ---
        private void BtnInforme_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Si ya existe y está cargada, la traemos al frente
                if (_ventanaInforme != null && _ventanaInforme.IsLoaded)
                {
                    _ventanaInforme.Focus();
                    // Forzar actualización por si acaso
                    _ventanaInforme.RefrescarDatos(MiTableroKanban.ObtenerTodasLasTareas());
                }
                else
                {
                    // Si no, creamos una nueva
                    var tareas = MiTableroKanban.ObtenerTodasLasTareas();
                    _ventanaInforme = new FrmInformeKanban(tareas);
                    _ventanaInforme.Owner = this;

                    // IMPORTANTE: Usamos .Show() en lugar de .ShowDialog() 
                    // para permitir interacción con el tablero (Drag & Drop) mientras se ve el gráfico
                    _ventanaInforme.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el informe: " + ex.Message);
            }
        }

        private void GuardarDatos()
        {
            try
            {
                var datos = MiTableroKanban.ObtenerDatosParaGuardar();
                string jsonString = JsonSerializer.Serialize(datos, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(DATA_FILE, jsonString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
        }

        private void CargarDatos()
        {
            try
            {
                if (File.Exists(DATA_FILE))
                {
                    string jsonString = File.ReadAllText(DATA_FILE);
                    var datos = JsonSerializer.Deserialize<BoardDataJson>(jsonString);
                    MiTableroKanban.CargarConfiguracion(datos);
                }
                else
                {
                    MiTableroKanban.AgregarTareaSimple("Tarea de Ejemplo", "Arrastra y edita.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }
    }
}