using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Practica_Hilos
{
    public partial class Form1 : Form
    {
        private Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            // Asignar colores distintos a cada barra
            progressBar1.ColorInicio = Color.Red;
            progressBar1.ColorFin = Color.Orange;

            progressBar2.ColorInicio = Color.Blue;
            progressBar2.ColorFin = Color.Cyan;

            progressBar3.ColorInicio = Color.Purple;
            progressBar3.ColorFin = Color.Magenta;
        }

        private void EjecutarHilo(ColoredProgressBar barra, int delayBase)
        {
            for (int i = 0; i <= 100; i++)
            {
                try
                {
                    if (this.IsHandleCreated && !barra.IsDisposed)
                    {
                        this.Invoke((Action)(() =>
                        {
                            barra.Value = i;
                            barra.Refresh();
                        }));
                    }
                }
                catch { break; }

                Thread.Sleep(delayBase + rnd.Next(0, 60));
            }
        }

        private void btnHilo1_Click(object sender, EventArgs e)
        {
            new Thread(() => EjecutarHilo(progressBar1, 10)) { IsBackground = true }.Start();
        }

        private void btnHilo2_Click(object sender, EventArgs e)
        {
            new Thread(() => EjecutarHilo(progressBar2, 20)) { IsBackground = true }.Start();
        }

        private void btnHilo3_Click(object sender, EventArgs e)
        {
            new Thread(() => EjecutarHilo(progressBar3, 30)) { IsBackground = true }.Start();
        }
    }
}




