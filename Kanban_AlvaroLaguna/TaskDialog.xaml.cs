using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Kanban_AlvaroLaguna
{
    public partial class TaskDialog : Window
    {
        public string TituloResult { get; private set; }
        public string DescripcionResult { get; private set; }
        public string ResponsableResult { get; private set; }
        public string PrioridadResult { get; private set; }
        public int ColumnaSeleccionadaIndex { get; private set; }

        public TaskDialog(string titulo, string descripcion, string responsable, string prioridad, int indexColumnaActual, List<string> nombresColumnas)
        {
            InitializeComponent();

            txtTitulo.Text = titulo;
            txtDescripcion.Text = descripcion;
            txtResponsable.Text = string.IsNullOrEmpty(responsable) ? "Sin asignar" : responsable;

            // Configurar Combos
            cmbEstado.ItemsSource = nombresColumnas;
            if (indexColumnaActual >= 0 && indexColumnaActual < nombresColumnas.Count)
                cmbEstado.SelectedIndex = indexColumnaActual;
            else
                cmbEstado.SelectedIndex = 0;

            // Configurar Prioridad
            foreach (ComboBoxItem item in cmbPrioridad.Items)
            {
                if (item.Content.ToString() == prioridad)
                {
                    cmbPrioridad.SelectedItem = item;
                    break;
                }
            }
            if (cmbPrioridad.SelectedIndex == -1) cmbPrioridad.SelectedIndex = 1; // Media por defecto

            if (!string.IsNullOrEmpty(titulo)) txtHeaderTitle.Text = "Editar Tarea";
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
            ResponsableResult = txtResponsable.Text;
            PrioridadResult = (cmbPrioridad.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Media";
            ColumnaSeleccionadaIndex = cmbEstado.SelectedIndex;

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}