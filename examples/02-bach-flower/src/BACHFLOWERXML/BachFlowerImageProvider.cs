// The original sample referenced a private image folder that was not included
// with the manuscript. This provider keeps the teaching forms
// functional by creating consistent labelled thumbnails at runtime.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace BACHFLOWERXML
{
    public static class BachFlowerImageProvider
    {
        public static Image CreateThumbnail(string remedyNameOrPath)
        {
            string remedyName = Path.GetFileNameWithoutExtension(remedyNameOrPath ?? "Bach Flower");
            remedyName = string.IsNullOrWhiteSpace(remedyName) ? "Bach Flower" : remedyName;

            Bitmap image = new Bitmap(150, 150);
            using (Graphics graphics = Graphics.FromImage(image))
            using (Font labelFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font captionFont = new Font("Segoe UI", 8f, FontStyle.Regular))
            using (StringFormat centered = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.FromArgb(248, 246, 238));

                int hueSeed = 17;
                foreach (char character in remedyName.ToUpperInvariant())
                {
                    hueSeed = unchecked((hueSeed * 31) + character);
                }
                hueSeed &= int.MaxValue;
                Color petalColor = Color.FromArgb(
                    170,
                    120 + (hueSeed % 100),
                    100 + ((hueSeed / 7) % 120),
                    120 + ((hueSeed / 13) % 100));

                using (SolidBrush petalBrush = new SolidBrush(petalColor))
                using (SolidBrush centreBrush = new SolidBrush(Color.FromArgb(238, 190, 64)))
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(45, 55, 48)))
                using (Pen borderPen = new Pen(Color.FromArgb(120, 80, 90, 82), 1f))
                {
                    for (int index = 0; index < 8; index++)
                    {
                        float angle = index * 45f;
                        graphics.TranslateTransform(75f, 53f);
                        graphics.RotateTransform(angle);
                        graphics.FillEllipse(petalBrush, -13f, -39f, 26f, 42f);
                        graphics.ResetTransform();
                    }

                    graphics.FillEllipse(centreBrush, 58f, 36f, 34f, 34f);
                    graphics.DrawEllipse(borderPen, 58f, 36f, 34f, 34f);
                    graphics.DrawString(remedyName, labelFont, textBrush,
                        new RectangleF(8f, 92f, 134f, 34f), centered);
                    graphics.DrawString("Companion illustration", captionFont, textBrush,
                        new RectangleF(8f, 127f, 134f, 16f), centered);
                }
            }

            return image;
        }
    }
}
