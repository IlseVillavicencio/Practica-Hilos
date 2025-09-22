using System;
using System.Drawing;
using System.Windows.Forms;

namespace Practica_Hilos
{
    public class ColoredProgressBar : ProgressBar
    {
        public Color ColorInicio { get; set; } = Color.Red;
        public Color ColorFin { get; set; } = Color.Green;

        public ColoredProgressBar()
        {
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var rect = this.ClientRectangle;
            float porcentaje = (Maximum > Minimum) ? (float)(Value - Minimum) / (Maximum - Minimum) : 0f;
            int ancho = (int)(rect.Width * porcentaje);

            Color color = InterpolateColor(ColorInicio, ColorFin, porcentaje);

            using (Brush b = new SolidBrush(color))
                e.Graphics.FillRectangle(b, 0, 0, ancho, rect.Height);

            e.Graphics.DrawRectangle(Pens.Black, 0, 0, rect.Width - 1, rect.Height - 1);

            string texto = $"{Value}%";
            TextRenderer.DrawText(e.Graphics, texto, Font, rect, SystemColors.ControlText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private Color InterpolateColor(Color color1, Color color2, float fraction)
        {
            int r = (int)(color1.R + (color2.R - color1.R) * fraction);
            int g = (int)(color1.G + (color2.G - color1.G) * fraction);
            int b = (int)(color1.B + (color2.B - color1.B) * fraction);
            return Color.FromArgb(r, g, b);
        }
    }
}

