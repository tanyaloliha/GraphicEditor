using System;
using System.Drawing;

namespace GraphicEditor
{
    public class LineTool : Tool
    {
        public override void OnMouseUp(Point location, Graphics bitmapGraphics)
        {
            if (!IsDrawing) return;
            base.OnMouseUp(location, bitmapGraphics);
            using (Pen pen = new Pen(Color, Width))
                bitmapGraphics.DrawLine(pen, StartPoint, CurrentPoint);
        }

        public override void DrawPreview(Graphics g)
        {
            if (!IsDrawing) return;
            using (Pen pen = new Pen(Color, Width))
                g.DrawLine(pen, StartPoint, CurrentPoint);
        }
    }

    public abstract class BoundedShapeTool : Tool
    {
        protected Rectangle GetBounds()
        {
            return new Rectangle(
                Math.Min(StartPoint.X, CurrentPoint.X),
                Math.Min(StartPoint.Y, CurrentPoint.Y),
                Math.Abs(StartPoint.X - CurrentPoint.X),
                Math.Abs(StartPoint.Y - CurrentPoint.Y)
            );
        }
    }

    public class RectangleTool : BoundedShapeTool
    {
        public override void OnMouseUp(Point location, Graphics bitmapGraphics)
        {
            if (!IsDrawing) return;
            base.OnMouseUp(location, bitmapGraphics);
            using (Pen pen = new Pen(Color, Width))
                bitmapGraphics.DrawRectangle(pen, GetBounds());
        }

        public override void DrawPreview(Graphics g)
        {
            if (!IsDrawing) return;
            using (Pen pen = new Pen(Color, Width))
                g.DrawRectangle(pen, GetBounds());
        }
    }

    public class EllipseTool : BoundedShapeTool
    {
        public override void OnMouseUp(Point location, Graphics bitmapGraphics)
        {
            if (!IsDrawing) return;
            base.OnMouseUp(location, bitmapGraphics);
            using (Pen pen = new Pen(Color, Width))
                bitmapGraphics.DrawEllipse(pen, GetBounds());
        }

        public override void DrawPreview(Graphics g)
        {
            if (!IsDrawing) return;
            using (Pen pen = new Pen(Color, Width))
                g.DrawEllipse(pen, GetBounds());
        }
    }
}
