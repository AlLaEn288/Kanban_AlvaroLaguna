using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Kanban_AlvaroLaguna
{
    // Esta clase dibuja el "fantasma" visual de la tarjeta mientras se arrastra
    public class DragAdorner : Adorner
    {
        private Brush _visualBrush;
        private Point _center;
        private double _width;
        private double _height;
        private Point _currentPosition;

        public DragAdorner(UIElement adornedElement, UIElement visualElement, Point center, Point initialPosition)
            : base(adornedElement)
        {
            _visualBrush = new VisualBrush(visualElement) { Opacity = 0.7 };
            _width = visualElement.RenderSize.Width;
            _height = visualElement.RenderSize.Height;
            _center = center;
            _currentPosition = initialPosition;
            IsHitTestVisible = false;
        }

        public void UpdatePosition(Point newPosition)
        {
            _currentPosition = newPosition;
            InvalidateVisual(); // Redibujar
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            Point p = new Point(_currentPosition.X - _center.X, _currentPosition.Y - _center.Y);
            drawingContext.DrawRectangle(_visualBrush, null, new Rect(p, new Size(_width, _height)));
        }
    }
}
