using System.Drawing;
using System.Drawing.Drawing2D;

namespace GraphicEditor
{
    public class PencilTool : Tool
    {
        public override void OnMouseMove(Point location, Graphics bitmapGraphics)
        {
            if (!IsDrawing) return;

            using (Pen pen = new Pen(Color, Width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                bitmapGraphics.DrawLine(pen, CurrentPoint, location);
            }
            CurrentPoint = location;
        }
    }
}
