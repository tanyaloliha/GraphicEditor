using System.Drawing;
using System.Windows.Forms;

namespace GraphicEditor
{
    public abstract class Tool
    {
        protected Point StartPoint { get; set; }
        protected Point CurrentPoint { get; set; }
        protected bool IsDrawing { get; set; }

        public Color Color { get; set; } = Color.Black;
        public float Width { get; set; } = 2f;

        public virtual void OnMouseDown(Point location, Graphics bitmapGraphics)
        {
            StartPoint = location;
            CurrentPoint = location;
            IsDrawing = true;
        }

        public virtual void OnMouseMove(Point location, Graphics bitmapGraphics)
        {
            if (IsDrawing)
            {
                CurrentPoint = location;
            }
        }

        public virtual void OnMouseUp(Point location, Graphics bitmapGraphics)
        {
            if (IsDrawing)
            {
                CurrentPoint = location;
                IsDrawing = false;
            }
        }

        public virtual void DrawPreview(Graphics g) { }
    }
}
