using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Practica_Hilos
{
    public partial class Form1 : Form
    {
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

        private void EjecutarHilo(ColoredProgressBar barra)
        {
            for (int i = 0; i <= 100; i++)
            {
                barra.Invoke((Action)(() =>
                {
                    barra.Value = i;
                    barra.Refresh();
                }));
                Thread.Sleep(50); // Simula trabajo
            }
        }

        private void btnHilo1_Click(object sender, EventArgs e)
        {
            Thread t1 = new Thread(() => EjecutarHilo(progressBar1)) { IsBackground = true };
            t1.Start();
        }

        private void btnHilo2_Click(object sender, EventArgs e)
        {
            Thread t2 = new Thread(() => EjecutarHilo(progressBar2)) { IsBackground = true };
            t2.Start();
        }

        private void btnHilo3_Click(object sender, EventArgs e)
        {
            Thread t3 = new Thread(() => EjecutarHilo(progressBar3)) { IsBackground = true };
            t3.Start();
        }
    }
}


