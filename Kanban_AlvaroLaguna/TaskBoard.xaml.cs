using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kanban_AlvaroLaguna
{
    public partial class TaskBoard : UserControl
    {
        // Evento que notifica a la ventana principal cualquier cambio (para actualizar gráfico)
        public event EventHandler DatosCambiados;

        public TaskBoard()
        {
            InitializeComponent();
        }

        // --- MÉTODOS PÚBLICOS DE DATOS ---

        public List<TaskModel> ObtenerTodasLasTareas()
        {
            List<TaskModel> lista = new List<TaskModel>();
            foreach (TaskItem item in ColumnaPendiente.Children) lista.Add(item.Modelo);
            foreach (TaskItem item in ColumnaProceso.Children) lista.Add(item.Modelo);
            foreach (TaskItem item in ColumnaCompletado.Children) lista.Add(item.Modelo);
            return lista;
        }

        public List<string> GetNombresColumnas()
        {
            return new List<string> { Header1.Text, Header2.Text, Header3.Text };
        }

        // Nuevo: Método para compartir la paleta de colores con el informe
        public Brush GetColorColumna(int index)
        {
            if (index == 1) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDCB6E")); // Naranja Pastel
            if (index == 2) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00B894")); // Verde Menta
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF7675")); // Rojo Suave
        }

        // --- GESTIÓN DE TAREAS ---

        public void AgregarTarea(TaskModel modelo, int columnaIndex)
        {
            modelo.Estado = GetHeaderName(columnaIndex);
            StackPanel destino = ObtenerStackPanelPorIndice(columnaIndex);
            CrearTarjetaVisual(modelo, destino);
            DatosCambiados?.Invoke(this, EventArgs.Empty);
        }

        public void AgregarTareaSimple(string titulo, string descripcion, int columnaIndex = 0)
        {
            var modelo = new TaskModel
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Estado = GetHeaderName(columnaIndex),
                Prioridad = "Media",
                Responsable = "Tu"
            };
            AgregarTarea(modelo, columnaIndex);
        }

        private void CrearTarjetaVisual(TaskModel data, StackPanel columnaDestino)
        {
            var tarjeta = new TaskItem(data);

            tarjeta.SolicitarEliminacion += (s, e) => {
                ((Panel)tarjeta.Parent).Children.Remove(tarjeta);
                DatosCambiados?.Invoke(this, EventArgs.Empty);
            };

            tarjeta.SolicitarEdicion += (s, e) => {
                StackPanel panelActual = (StackPanel)tarjeta.Parent;
                int indiceActual = ObtenerIndicePorStackPanel(panelActual);

                var dialog = new TaskDialog(
                    tarjeta.Modelo.Titulo,
                    tarjeta.Modelo.Descripcion,
                    tarjeta.Modelo.Responsable,
                    tarjeta.Modelo.Prioridad,
                    indiceActual,
                    GetNombresColumnas()
                );

                if (dialog.ShowDialog() == true)
                {
                    tarjeta.Modelo.Titulo = dialog.TituloResult;
                    tarjeta.Modelo.Descripcion = dialog.DescripcionResult;
                    tarjeta.Modelo.Responsable = dialog.ResponsableResult;
                    tarjeta.Modelo.Prioridad = dialog.PrioridadResult;

                    tarjeta.ActualizarDatos(dialog.TituloResult, dialog.DescripcionResult);

                    if (dialog.ColumnaSeleccionadaIndex != indiceActual)
                    {
                        panelActual.Children.Remove(tarjeta);
                        StackPanel nuevoPanel = ObtenerStackPanelPorIndice(dialog.ColumnaSeleccionadaIndex);
                        nuevoPanel.Children.Add(tarjeta);
                        tarjeta.Modelo.Estado = GetHeaderName(dialog.ColumnaSeleccionadaIndex);

                        if (dialog.ColumnaSeleccionadaIndex == 2) MostrarNotificacion(tarjeta.Modelo.Titulo);
                    }
                    DatosCambiados?.Invoke(this, EventArgs.Empty);
                }
            };

            columnaDestino.Children.Add(tarjeta);
        }

        // --- LÓGICA DE DRAG & DROP ---

        private void Columna_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("MiTarea")) e.Effects = DragDropEffects.Move;
        }

        private void Columna_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("MiTarea"))
            {
                TaskItem tarjeta = e.Data.GetData("MiTarea") as TaskItem;
                StackPanel nuevaColumna = sender as StackPanel;
                Panel columnaAntigua = tarjeta.Parent as Panel;

                if (columnaAntigua != null && nuevaColumna != null && columnaAntigua != nuevaColumna)
                {
                    columnaAntigua.Children.Remove(tarjeta);
                    nuevaColumna.Children.Add(tarjeta);

                    int nuevoIndice = 0;
                    if (nuevaColumna.Tag.ToString() == "Columna 1") nuevoIndice = 1;
                    if (nuevaColumna.Tag.ToString() == "Columna 2") nuevoIndice = 2;

                    tarjeta.Modelo.Estado = GetHeaderName(nuevoIndice);

                    if (nuevoIndice == 2) MostrarNotificacion(tarjeta.Modelo.Titulo);

                    DatosCambiados?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        // --- HELPERS Y UI ---

        private void MostrarNotificacion(string nombreTarea)
        {
            txtNotificacion.Text = $"¡Enhorabuena: {nombreTarea}!";
            NotificacionOverlay.Tag = "Hide";
            System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeAsync(() => {
                NotificacionOverlay.Tag = "Show";
            }, System.Windows.Threading.DispatcherPriority.Background);
        }

        private StackPanel ObtenerStackPanelPorIndice(int index)
        {
            if (index == 1) return ColumnaProceso;
            if (index == 2) return ColumnaCompletado;
            return ColumnaPendiente;
        }

        private int ObtenerIndicePorStackPanel(Panel panel)
        {
            if (panel == ColumnaProceso) return 1;
            if (panel == ColumnaCompletado) return 2;
            return 0;
        }

        private string GetHeaderName(int index)
        {
            if (index == 1) return Header2.Text;
            if (index == 2) return Header3.Text;
            return Header1.Text;
        }

        // --- PERSISTENCIA ---

        public BoardDataJson ObtenerDatosParaGuardar()
        {
            var datos = new BoardDataJson();
            datos.Header1 = Header1.Text;
            datos.Header2 = Header2.Text;
            datos.Header3 = Header3.Text;

            void ExtraerDeColumna(StackPanel col, int index)
            {
                foreach (TaskItem item in col.Children)
                {
                    datos.Tareas.Add(new TaskDataJson
                    {
                        Titulo = item.Modelo.Titulo,
                        Descripcion = item.Modelo.Descripcion,
                        Prioridad = item.Modelo.Prioridad,
                        Responsable = item.Modelo.Responsable,
                        ColumnaIndex = index
                    });
                }
            }

            ExtraerDeColumna(ColumnaPendiente, 0);
            ExtraerDeColumna(ColumnaProceso, 1);
            ExtraerDeColumna(ColumnaCompletado, 2);

            return datos;
        }

        public void CargarConfiguracion(BoardDataJson datos)
        {
            if (datos == null) return;
            Header1.Text = datos.Header1 ?? "PENDIENTE";
            Header2.Text = datos.Header2 ?? "EN PROCESO";
            Header3.Text = datos.Header3 ?? "COMPLETADO";
            CargarDesdeLista(datos.Tareas);
        }

        public void CargarDesdeLista(List<TaskDataJson> lista)
        {
            ColumnaPendiente.Children.Clear();
            ColumnaProceso.Children.Clear();
            ColumnaCompletado.Children.Clear();

            foreach (var item in lista)
            {
                var modelo = new TaskModel
                {
                    Titulo = item.Titulo,
                    Descripcion = item.Descripcion,
                    Prioridad = item.Prioridad ?? "Media",
                    Responsable = item.Responsable ?? "Sin asignar",
                    Estado = GetHeaderName(item.ColumnaIndex)
                };
                StackPanel destino = ObtenerStackPanelPorIndice(item.ColumnaIndex);
                CrearTarjetaVisual(modelo, destino);
            }
        }
    }

    public class BoardDataJson
    {
        public string Header1 { get; set; }
        public string Header2 { get; set; }
        public string Header3 { get; set; }
        public List<TaskDataJson> Tareas { get; set; } = new List<TaskDataJson>();
    }

    public class TaskDataJson
    {
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Prioridad { get; set; }
        public string Responsable { get; set; }
        public int ColumnaIndex { get; set; }
    }
}