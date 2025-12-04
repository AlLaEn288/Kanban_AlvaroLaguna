using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Kanban_AlvaroLaguna
{
    public partial class MainWindow : Window
    {
        private const string DATA_FILE = "kanban_data.json";

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
            this.Closing += MainWindow_Closing;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CargarDatos();
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            GuardarDatos();
        }

        private void BtnNuevaTarea_Click(object sender, RoutedEventArgs e)
        {
            // Obtener los nombres actuales de las columnas del tablero para el combo
            var columnas = MiTableroKanban.GetNombresColumnas();

            // Abrir diálogo (Pasamos -1 o 0 como índice inicial, y la lista de nombres)
            var dialog = new TaskDialog("", "", 0, columnas);

            if (dialog.ShowDialog() == true)
            {
                // Ahora pasamos también el índice seleccionado
                MiTableroKanban.AgregarTarea(
                    dialog.TituloResult,
                    dialog.DescripcionResult,
                    dialog.ColumnaSeleccionadaIndex
                );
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
                    MiTableroKanban.AgregarTarea("Bienvenido", "Esta es tu primera tarea.", 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }
    }
}