using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace holamundo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {  
            string selecccion = comboBox1.SelectedItem.ToString();

            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            if (selecccion == "Suma")
            {
                int resultado = num1 + num2;
                MessageBox.Show("El resultado de la suma es: " + resultado);
            }
            else if (selecccion == "Resta")
            {
                int resultado = num1 - num2;
                MessageBox.Show("El resultado de la resta es: " + resultado);
            }
            else if (selecccion == "Multiplicación")
            {
                int resultado = num1 * num2;
                MessageBox.Show("El resultado de la multiplicación es: " + resultado);
            }
            else if (selecccion == "División")
            {
                if (num2 == 0)
                {
                    MessageBox.Show("No se puede dividir por cero.");
                    return;
                }
                double resultado = (double)num1 / num2;
                MessageBox.Show("El resultado de la división es: " + resultado);
            }

            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
