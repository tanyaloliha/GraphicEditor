using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace GraphicEditor
{
    public class ImageSaver
    {
        public void Save(Bitmap bitmap)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                sfd.Title = "Сохранить изображение";
                sfd.FileName = "drawing";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(sfd.FileName).ToLower();
                    ImageFormat format = ext == ".jpg" ? ImageFormat.Jpeg : ImageFormat.Png;
                    bitmap.Save(sfd.FileName, format);
                    MessageBox.Show("Изображение успешно сохранено", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
