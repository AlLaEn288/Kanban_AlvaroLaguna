using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kanban_AlvaroLaguna
{
    public partial class TaskBoard : UserControl
    {
        private DragAdorner _adorner;

        public TaskBoard()
        {
            InitializeComponent();
        }

        // --- Método público para obtener los nombres actuales de las cabeceras ---
        public List<string> GetNombresColumnas()
        {
            return new List<string>
            {
                Header1.Text, // 0
                Header2.Text, // 1
                Header3.Text  // 2
            };
        }

        // --- Agregar tarea en columna específica ---
        public void AgregarTarea(string titulo, string descripcion, int columnaIndex = 0)
        {
            var nuevaData = new TaskModel { Titulo = titulo, Descripcion = descripcion, Estado = GetHeaderName(columnaIndex) };

            StackPanel destino = ObtenerStackPanelPorIndice(columnaIndex);
            CrearTarjetaVisual(nuevaData, destino);
        }

        // Helper para obtener el Panel según el índice (0, 1, 2)
        private StackPanel ObtenerStackPanelPorIndice(int index)
        {
            if (index == 1) return ColumnaProceso;
            if (index == 2) return ColumnaCompletado;
            return ColumnaPendiente;
        }

        // Helper para saber el índice de un Panel
        private int ObtenerIndicePorStackPanel(Panel panel)
        {
            if (panel == ColumnaProceso) return 1;
            if (panel == ColumnaCompletado) return 2;
            return 0;
        }

        public void CargarDesdeLista(List<TaskDataJson> lista)
        {
            ColumnaPendiente.Children.Clear();
            ColumnaProceso.Children.Clear();
            ColumnaCompletado.Children.Clear();

            foreach (var item in lista)
            {
                AgregarTarea(item.Titulo, item.Descripcion, item.ColumnaIndex);
            }
        }

        private void CrearTarjetaVisual(TaskModel data, StackPanel columnaDestino)
        {
            var tarjeta = new TaskItem(data);

            tarjeta.SolicitarEliminacion += (s, e) => {
                ((Panel)tarjeta.Parent).Children.Remove(tarjeta);
            };

            // --- LÓGICA DE EDICIÓN MEJORADA ---
            tarjeta.SolicitarEdicion += (s, e) => {
                // 1. Averiguar dónde está ahora
                StackPanel panelActual = (StackPanel)tarjeta.Parent;
                int indiceActual = ObtenerIndicePorStackPanel(panelActual);

                // 2. Abrir diálogo pasando lista de columnas y posición actual
                var dialog = new TaskDialog(
                    tarjeta.Modelo.Titulo,
                    tarjeta.Modelo.Descripcion,
                    indiceActual,
                    GetNombresColumnas() // Pasamos los nombres reales
                );

                if (dialog.ShowDialog() == true)
                {
                    // 3. Actualizar datos
                    tarjeta.ActualizarDatos(dialog.TituloResult, dialog.DescripcionResult);

                    // 4. Si cambió de columna en el combo, MOVER la tarea
                    if (dialog.ColumnaSeleccionadaIndex != indiceActual)
                    {
                        // Quitar de columna vieja
                        panelActual.Children.Remove(tarjeta);

                        // Poner en columna nueva
                        StackPanel nuevoPanel = ObtenerStackPanelPorIndice(dialog.ColumnaSeleccionadaIndex);
                        nuevoPanel.Children.Add(tarjeta);

                        // Actualizar modelo y notificar si es completado
                        tarjeta.Modelo.Estado = GetHeaderName(dialog.ColumnaSeleccionadaIndex);

                        if (dialog.ColumnaSeleccionadaIndex == 2) // Si se movió a completado
                        {
                            MostrarNotificacion(tarjeta.Modelo.Titulo);
                        }
                    }
                }
            };

            columnaDestino.Children.Add(tarjeta);
        }

        private string GetHeaderName(int index)
        {
            if (index == 1) return Header2.Text;
            if (index == 2) return Header3.Text;
            return Header1.Text;
        }

        // --- Drag & Drop ---
        private void Columna_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent("MiTarea"))
            {
                e.Effects = DragDropEffects.Move;
                if (_adorner != null) _adorner.UpdatePosition(e.GetPosition(this));
            }
        }

        protected override void OnPreviewDragOver(DragEventArgs e)
        {
            if (_adorner != null) _adorner.UpdatePosition(e.GetPosition(this));
            base.OnPreviewDragOver(e);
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

                    if (nuevaColumna.Tag.ToString() == "Columna 2")
                    {
                        MostrarNotificacion(tarjeta.Modelo.Titulo);
                    }
                }
            }
        }

        private void MostrarNotificacion(string nombreTarea)
        {
            txtNotificacion.Text = $"¡Enhorabuena por completar: {nombreTarea}!";
            NotificacionOverlay.Tag = "Hide";
            System.Windows.Threading.Dispatcher.CurrentDispatcher.InvokeAsync(() => {
                NotificacionOverlay.Tag = "Show";
            }, System.Windows.Threading.DispatcherPriority.Background);
        }

        // --- Persistencia ---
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
        public int ColumnaIndex { get; set; }
    }
}
