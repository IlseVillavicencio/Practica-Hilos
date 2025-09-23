using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Practica_Hilos
{
    public class ColoredProgressBar : ProgressBar
    {
        // Propiedades para buscar desde Form1
        public Color ColorInicio { get; set; } = Color.Red;
        public Color ColorFin { get; set; } = Color.Green;

        public ColoredProgressBar()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            // Se activa dibujo personalizado
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.Width <= 0 || this.Height <= 0) return;

            Rectangle rect = this.ClientRectangle;

            // Fondo neutro
            using (var back = new SolidBrush(SystemColors.Control))
                e.Graphics.FillRectangle(back, rect);

            // Se calcula porcentaje y ancho efectivo
            float porcentaje = (Maximum > Minimum) ? (float)(Value - Minimum) / (Maximum - Minimum) : 0f;
            int ancho = (int)(rect.Width * porcentaje);

            // gradiente horizontal desde ColorInicio a ColorFin
            if (ancho > 0)
            {
                Rectangle gradRect = new Rectangle(0, 0, Math.Max(1, ancho), rect.Height);

                using (var brush = new LinearGradientBrush(gradRect, ColorInicio, ColorFin, LinearGradientMode.Horizontal))
                {
                    // Relleno del area de progreso
                    e.Graphics.FillRectangle(brush, 0, 0, ancho, rect.Height);
                }
            }

            // Borde
            e.Graphics.DrawRectangle(Pens.Black, 0, 0, rect.Width - 1, rect.Height - 1);

            // muestra texto "Esperando" cuando está en 0%
            string texto = (Value > 0) ? $"{Value}%" : "Esperando...";
            TextRenderer.DrawText(e.Graphics, texto, this.Font, rect, SystemColors.ControlText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}



