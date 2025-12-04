using System.Collections.Generic;
using System.Windows;

namespace Kanban_AlvaroLaguna
{
    public partial class TaskDialog : Window
    {
        public string TituloResult { get; private set; }
        public string DescripcionResult { get; private set; }
        public int ColumnaSeleccionadaIndex { get; private set; }

        // Constructor
        public TaskDialog(string titulo, string descripcion, int indexColumnaActual, List<string> nombresColumnas)
        {
            InitializeComponent();

            // Rellenar datos
            txtTitulo.Text = titulo;
            txtDescripcion.Text = descripcion;

            // Configurar el combo
            cmbEstado.ItemsSource = nombresColumnas;

            // Seleccionar el índice actual (si es válido)
            if (indexColumnaActual >= 0 && indexColumnaActual < nombresColumnas.Count)
            {
                cmbEstado.SelectedIndex = indexColumnaActual;
            }
            else
            {
                cmbEstado.SelectedIndex = 0; // Por defecto el primero
            }

            // Cambiar título de la ventana si es edición
            if (!string.IsNullOrEmpty(titulo))
            {
                txtHeaderTitle.Text = "Editar Tarea";
            }

            txtTitulo.Focus();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título es obligatorio.");
                return;
            }

            TituloResult = txtTitulo.Text;
            DescripcionResult = txtDescripcion.Text;
            ColumnaSeleccionadaIndex = cmbEstado.SelectedIndex;

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
