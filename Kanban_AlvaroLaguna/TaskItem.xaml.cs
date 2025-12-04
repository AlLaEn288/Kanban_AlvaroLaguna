using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Kanban_AlvaroLaguna
{
    public partial class TaskItem : UserControl
    {
        public TaskModel Modelo { get; private set; }

        // Eventos para avisar al padre (TaskBoard)
        public event EventHandler SolicitarEliminacion;
        public event EventHandler SolicitarEdicion;

        // Propiedad para saber dónde se hizo clic dentro del control (para el drag)
        public Point ClickOffset { get; private set; }

        public TaskItem(TaskModel tarea)
        {
            InitializeComponent();
            this.Modelo = tarea;
            ActualizarVista();
        }

        public void ActualizarDatos(string titulo, string descripcion)
        {
            Modelo.Titulo = titulo;
            Modelo.Descripcion = descripcion;
            ActualizarVista();
        }

        private void ActualizarVista()
        {
            lblTitulo.Text = Modelo.Titulo;
            lblDesc.Text = Modelo.Descripcion;
        }

        private void UserControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                // Solo iniciamos drag si NO estamos sobre un botón (simple check)
                if (e.OriginalSource is DependencyObject source &&
                    (FindParent<Button>(source) != null)) return;

                // Guardamos referencia al control
                var data = new DataObject("MiTarea", this);
                DragDrop.DoDragDrop(this, data, DragDropEffects.Move);
            }
        }

        // Helper para detectar clic inicial
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonDown(e);
            ClickOffset = e.GetPosition(this);
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e) => SolicitarEliminacion?.Invoke(this, EventArgs.Empty);
        private void BtnEditar_Click(object sender, RoutedEventArgs e) => SolicitarEdicion?.Invoke(this, EventArgs.Empty);

        // Función auxiliar para encontrar padre
        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);
            if (parentObject == null) return null;
            if (parentObject is T parent) return parent;
            return FindParent<T>(parentObject);
        }
    }
}
