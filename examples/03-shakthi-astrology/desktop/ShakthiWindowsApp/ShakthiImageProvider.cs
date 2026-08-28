// Shakthi UI images are shipped as project content. Forms load them through
// this provider so they work from any installation folder and do not lock the
// original files while the application is running.

using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    internal static class ShakthiImageProvider
    {
        public static Image LoadLagnam()
        {
            string path = Path.Combine(Application.StartupPath, "Resources", "Lagnam.png");
            using (FileStream stream = File.OpenRead(path))
            using (Image source = Image.FromStream(stream))
            {
                return new Bitmap(source);
            }
        }
    }
}
