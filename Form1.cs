using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraphicEditor
{
    public partial class Form1 : Form
    {
        private Bitmap _canvasBitmap;
        private Graphics _canvasGraphics;
        private Tool _activeTool;
        private readonly ImageSaver _imageSaver = new ImageSaver();


        public Form1()
        {
            InitializeComponent();
            InitCanvas();
            SetTool(new PencilTool());
        }

        private void InitCanvas()
        {
            _canvasBitmap = new Bitmap(canvasBox.Width, canvasBox.Height);
            _canvasGraphics = Graphics.FromImage(_canvasBitmap);
            _canvasGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            _canvasGraphics.Clear(Color.White);
            canvasBox.Image = _canvasBitmap;
        }

        private void SetTool(Tool tool)
        {
            if (_activeTool != null)
            {
                tool.Color = _activeTool.Color;
                tool.Width = _activeTool.Width;
            }
            _activeTool = tool;
        }

        private void btnPencil_Click(object sender, EventArgs e) => SetTool(new PencilTool());
        private void btnLine_Click(object sender, EventArgs e) => SetTool(new LineTool());
        private void btnRect_Click(object sender, EventArgs e) => SetTool(new RectangleTool());
        private void btnEllipse_Click(object sender, EventArgs e) => SetTool(new EllipseTool());

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _activeTool.Color = dlg.Color;
                    btnColor.BackColor = dlg.Color;
                }
            }
        }

        private void numWidth_ValueChanged(object sender, EventArgs e)
        {
            if (_activeTool != null)
                _activeTool.Width = (float)numWidth.Value;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _canvasGraphics.Clear(Color.White);
            canvasBox.Invalidate();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _imageSaver.Save(_canvasBitmap);
        }

        private Point ClampToCanvas(Point p)
        {
            int x = Math.Max(0, Math.Min(p.X, canvasBox.Width - 1));
            int y = Math.Max(0, Math.Min(p.Y, canvasBox.Height - 1));
            return new Point(x, y);
        }


        private void canvasBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _activeTool?.OnMouseDown(ClampToCanvas(e.Location), _canvasGraphics);
                canvasBox.Invalidate();
            }
        }

        private void canvasBox_MouseMove(object sender, MouseEventArgs e)
        {
            _activeTool?.OnMouseMove(ClampToCanvas(e.Location), _canvasGraphics);
            canvasBox.Invalidate();
        }

        private void canvasBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _activeTool?.OnMouseUp(ClampToCanvas(e.Location), _canvasGraphics);
                canvasBox.Invalidate();
            }
        }

        private void canvasBox_Paint(object sender, PaintEventArgs e)
        {
            _activeTool?.DrawPreview(e.Graphics);
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
