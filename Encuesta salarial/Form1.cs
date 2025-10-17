using System;
using System.Windows.Forms;

namespace Encuesta_salarial
{
    public partial class Form1 : Form
    {
     
        private int[] rangosSalariales = new int[9];
      


        public Form1()
        {
            InitializeComponent();
            ConfigurarEventos();
            ConfigurarFormulario();
        }

        private void ConfigurarEventos()
        {
            btnCalcularEntradaSalarial.Click += BtnCalcularEntradaSalarial_Click;
            btnMostrarTotal.Click += BtnMostrarTotal_Click;
        }

        private void ConfigurarFormulario()
        {
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void BtnCalcularEntradaSalarial_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                return;
            }

            if (decimal.TryParse(textBox1.Text, out decimal ventasBrutas) && ventasBrutas >= 0)
            {
          
                decimal salarioBase = 200m;
                decimal comision = ventasBrutas * 0.09m;
                decimal salarioTotal = salarioBase + comision;

                int salarioTruncado = (int)salarioTotal;

          
                textBox2.Text = salarioTruncado.ToString();

                int rangoIndex = DeterminarRangoSalarial(salarioTruncado);
                rangosSalariales[rangoIndex]++;

               
                textBox1.Clear();
                textBox1.Focus();
            }
        }

        private void BtnMostrarTotal_Click(object sender, EventArgs e)
        {
            string reporte = GenerarReporteSimple();
            textBox3.Text = reporte;
        }

        private int DeterminarRangoSalarial(int salario)
        {
            // Determinar en qué rango cae el salario
            if (salario >= 200 && salario <= 299) return 0;
            if (salario >= 300 && salario <= 399) return 1;
            if (salario >= 400 && salario <= 499) return 2;
            if (salario >= 500 && salario <= 599) return 3;
            if (salario >= 600 && salario <= 699) return 4;
            if (salario >= 700 && salario <= 799) return 5;
            if (salario >= 800 && salario <= 899) return 6;
            if (salario >= 900 && salario <= 999) return 7;
            return 8; // $1000 o más
        }

        private string GenerarReporteSimple()
        {
            string reporte = "Survey Results:\r\n";
            reporte += "Salary range:      Total:\r\n";
            reporte += "$200 - 299             " + rangosSalariales[0] + "\r\n";
            reporte += "$300 - 399             " + rangosSalariales[1] + "\r\n";
            reporte += "$400 - 499             " + rangosSalariales[2] + "\r\n";
            reporte += "$500 - 599             " + rangosSalariales[3] + "\r\n";
            reporte += "$600 - 699             " + rangosSalariales[4] + "\r\n";
            reporte += "$700 - 799             " + rangosSalariales[5] + "\r\n";
            reporte += "$800 - 899             " + rangosSalariales[6] + "\r\n";
            reporte += "$900 - 999             " + rangosSalariales[7] + "\r\n";
            reporte += "$1000                  " + rangosSalariales[8] + "\r\n";

            return reporte;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}