using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Kanban_AlvaroLaguna
{
    public partial class FrmInformeKanban : Window
    {
        private List<TaskModel> _todasLasTareas;
        private List<TaskModel> _tareasFiltradas;

        public FrmInformeKanban(List<TaskModel> tareas)
        {
            InitializeComponent();
            _todasLasTareas = tareas;

            // Suscribirse al evento Loaded para el dibujo inicial
            this.Loaded += (s, e) => FiltrarDatos();
        }

        public void RefrescarDatos(List<TaskModel> nuevasTareas)
        {
            _todasLasTareas = nuevasTareas;
            if (IsLoaded) FiltrarDatos();
        }

        private void CmbFiltroPrioridad_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) FiltrarDatos();
        }

        // --- ESTE ES EL MÉTODO QUE EL XAML ESTÁ BUSCANDO ---
        public void OnChartTypeChanged(object sender, RoutedEventArgs e)
        {
            if (IsLoaded) DibujarGrafico();
        }

        private void FiltrarDatos()
        {
            try
            {
                var item = cmbFiltroPrioridad.SelectedItem as ComboBoxItem;
                string filtro = item?.Content.ToString() ?? "Todas";

                if (filtro == "Todas")
                    _tareasFiltradas = _todasLasTareas;
                else
                    _tareasFiltradas = _todasLasTareas.Where(t => t.Prioridad == filtro).ToList();

                dgTareas.ItemsSource = null;
                dgTareas.ItemsSource = _tareasFiltradas;

                CalcularEstadisticas();
                DibujarGrafico();
            }
            catch (Exception) { }
        }

        private void CalcularEstadisticas()
        {
            int total = _tareasFiltradas.Count;
            int completadas = _tareasFiltradas.Count(t => t.Estado.ToUpper().Contains("COMPLETADO") || t.Estado.ToUpper().Contains("DONE"));
            int pendientes = _tareasFiltradas.Count(t => t.Estado.ToUpper().Contains("PENDIENTE") || t.Estado.ToUpper().Contains("TO DO"));
            int altaPrioridad = _tareasFiltradas.Count(t => t.Prioridad.ToUpper() == "ALTA");

            lblTotalTareas.Text = total.ToString();
            lblPendientes.Text = pendientes.ToString();
            lblAltaPrioridad.Text = altaPrioridad.ToString();

            if (total > 0)
            {
                double porcentaje = (double)completadas / total * 100;
                lblPorcentaje.Text = $"{porcentaje:F0}%";
            }
            else
            {
                lblPorcentaje.Text = "0%";
            }
        }

        private void DibujarGrafico()
        {
            ChartCanvas.Children.Clear();
            if (_tareasFiltradas.Count == 0) return;

            var grupos = _tareasFiltradas.GroupBy(t => t.Estado).Select(g => new { Estado = g.Key, Count = g.Count() }).ToList();
            double total = _tareasFiltradas.Count;

            Func<string, Brush> getColor = (estado) =>
            {
                string est = estado.ToUpper();
                if (est.Contains("PENDIENTE")) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF7675"));
                if (est.Contains("PROCESO")) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FDCB6E"));
                if (est.Contains("COMPLETADO")) return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00B894"));
                return Brushes.LightGray;
            };

            // 1. Lógica BARRAS
            if (rbBar.IsChecked == true)
            {
                double barWidth = 50;
                double maxBarHeight = 200;
                double xPos = 40;
                int maxCount = grupos.Any() ? grupos.Max(g => g.Count) : 1;

                foreach (var g in grupos)
                {
                    double height = (g.Count / (double)maxCount) * maxBarHeight;
                    if (height < 5) height = 5;

                    Rectangle rect = new Rectangle { Width = barWidth, Height = height, Fill = getColor(g.Estado), ToolTip = $"{g.Estado}: {g.Count}", RadiusX = 5, RadiusY = 5 };

                    Canvas.SetLeft(rect, xPos);
                    Canvas.SetBottom(rect, 30);
                    ChartCanvas.Children.Add(rect);

                    TextBlock txt = new TextBlock { Text = g.Count.ToString(), FontWeight = FontWeights.Bold, Foreground = Brushes.Gray, FontSize = 14 };
                    Canvas.SetLeft(txt, xPos + 20);
                    Canvas.SetBottom(txt, 30 + height + 5);
                    ChartCanvas.Children.Add(txt);

                    xPos += barWidth + 40;
                }
            }
            // 2. Lógica CIRCULAR (Donut o Tarta)
            else
            {
                double anguloInicio = 0;
                double centerX = 140, centerY = 140, radius = 110;

                foreach (var g in grupos)
                {
                    double porcentaje = g.Count / total;
                    double anguloBarrido = porcentaje * 360;
                    if (anguloBarrido >= 360) anguloBarrido = 359.9;

                    Path path = new Path { Fill = getColor(g.Estado), Stroke = Brushes.White, StrokeThickness = 3, ToolTip = $"{g.Estado}: {g.Count}" };
                    PathGeometry geom = new PathGeometry();
                    PathFigure fig = new PathFigure();

                    Point startPoint = new Point(centerX + radius * Math.Cos(anguloInicio * Math.PI / 180), centerY + radius * Math.Sin(anguloInicio * Math.PI / 180));
                    double endAngle = anguloInicio + anguloBarrido;
                    Point endPoint = new Point(centerX + radius * Math.Cos(endAngle * Math.PI / 180), centerY + radius * Math.Sin(endAngle * Math.PI / 180));

                    fig.StartPoint = new Point(centerX, centerY);
                    fig.Segments.Add(new LineSegment(startPoint, false));
                    fig.Segments.Add(new ArcSegment(endPoint, new Size(radius, radius), 0, anguloBarrido > 180, SweepDirection.Clockwise, false));
                    fig.Segments.Add(new LineSegment(new Point(centerX, centerY), false));
                    geom.Figures.Add(fig);
                    path.Data = geom;
                    ChartCanvas.Children.Add(path);

                    anguloInicio += anguloBarrido;
                }

                // Si es Donut, dibujamos el hueco
                if (rbDonut.IsChecked == true)
                {
                    Ellipse hole = new Ellipse { Width = 130, Height = 130, Fill = Brushes.White };
                    Canvas.SetLeft(hole, centerX - 65);
                    Canvas.SetTop(hole, centerY - 65);
                    ChartCanvas.Children.Add(hole);

                    TextBlock txtTotal = new TextBlock { Text = total.ToString(), FontSize = 36, FontWeight = FontWeights.Bold, Foreground = Brushes.Gray };
                    Canvas.SetLeft(txtTotal, centerX - 12);
                    Canvas.SetTop(txtTotal, centerY - 25);
                    if (total > 9) Canvas.SetLeft(txtTotal, centerX - 22);
                    ChartCanvas.Children.Add(txtTotal);

                    TextBlock txtLabel = new TextBlock { Text = "Tareas", FontSize = 12, Foreground = Brushes.Gray };
                    Canvas.SetLeft(txtLabel, centerX - 18);
                    Canvas.SetTop(txtLabel, centerY + 15);
                    ChartCanvas.Children.Add(txtLabel);
                }
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true) printDialog.PrintVisual(this.Content as Visual, "Dashboard Kanban");
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}