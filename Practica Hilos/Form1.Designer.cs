namespace Practica_Hilos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            this.btnHilo1 = new System.Windows.Forms.Button();
            this.btnHilo2 = new System.Windows.Forms.Button();
            this.btnHilo3 = new System.Windows.Forms.Button();

            // Aquí creamos instancias del control personalizado
            this.progressBar1 = new Practica_Hilos.ColoredProgressBar();
            this.progressBar2 = new Practica_Hilos.ColoredProgressBar();
            this.progressBar3 = new Practica_Hilos.ColoredProgressBar();

            this.SuspendLayout();
            // 
            // btnHilo1
            // 
            this.btnHilo1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHilo1.Location = new System.Drawing.Point(30, 40);
            this.btnHilo1.Name = "btnHilo1";
            this.btnHilo1.Size = new System.Drawing.Size(150, 40);
            this.btnHilo1.TabIndex = 0;
            this.btnHilo1.Text = "Iniciar Hilo 1";
            this.btnHilo1.UseVisualStyleBackColor = true;
            this.btnHilo1.Click += new System.EventHandler(this.btnHilo1_Click);
            // 
            // btnHilo2
            // 
            this.btnHilo2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHilo2.Location = new System.Drawing.Point(30, 120);
            this.btnHilo2.Name = "btnHilo2";
            this.btnHilo2.Size = new System.Drawing.Size(150, 40);
            this.btnHilo2.TabIndex = 1;
            this.btnHilo2.Text = "Iniciar Hilo 2";
            this.btnHilo2.UseVisualStyleBackColor = true;
            this.btnHilo2.Click += new System.EventHandler(this.btnHilo2_Click);
            // 
            // btnHilo3
            // 
            this.btnHilo3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHilo3.Location = new System.Drawing.Point(30, 200);
            this.btnHilo3.Name = "btnHilo3";
            this.btnHilo3.Size = new System.Drawing.Size(150, 40);
            this.btnHilo3.TabIndex = 2;
            this.btnHilo3.Text = "Iniciar Hilo 3";
            this.btnHilo3.UseVisualStyleBackColor = true;
            this.btnHilo3.Click += new System.EventHandler(this.btnHilo3_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(200, 45);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(500, 30);
            this.progressBar1.TabIndex = 3;
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(200, 125);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(500, 30);
            this.progressBar2.TabIndex = 4;
            // 
            // progressBar3
            // 
            this.progressBar3.Location = new System.Drawing.Point(200, 205);
            this.progressBar3.Name = "progressBar3";
            this.progressBar3.Size = new System.Drawing.Size(500, 30);
            this.progressBar3.TabIndex = 5;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(750, 280);
            this.Controls.Add(this.progressBar3);
            this.Controls.Add(this.progressBar2);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnHilo3);
            this.Controls.Add(this.btnHilo2);
            this.Controls.Add(this.btnHilo1);
            this.Name = "Form1";
            this.Text = "Proceso de Hilos";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnHilo1;
        private System.Windows.Forms.Button btnHilo2;
        private System.Windows.Forms.Button btnHilo3;
        private Practica_Hilos.ColoredProgressBar progressBar1;
        private Practica_Hilos.ColoredProgressBar progressBar2;
        private Practica_Hilos.ColoredProgressBar progressBar3;
    }
}

